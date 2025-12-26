using LinqKit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using RabbitMQ.Client;
using Serilog;
using SmsService.Service.Data;
using SmsService.Service.Dtos;
using SmsService.Service.Helper;
using SmsService.Service.Models;
using System.Data.Entity;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace SmsService.Service.Services
{
    public interface ISendSMSService
    {
        Task SendSMS(string input, SmsDto rq = null);
        Task<string> CreateSms(SmsModel model, HttpContext httpContext);
        Task<ResponseModel> SearchSms(SearchSms model);
        Task<ResponseModel> SearchSmsTransaction(SearchSmsTransaction model);
        Task PushSmsToQueue(PushSMSRequest request, CallContext context = default);
    }

    public class SendSMSService : ISendSMSService
    {

        public long _eventId = DateTime.Now.EpochTime();
        private readonly SmsDbContext _dbContext;
        private readonly IConfiguration _configuration;
        private static SmsConfig _smsConfig;
        private static QueueConfig _queueConfig;
        private readonly HttpClient _httpClient;

        public SendSMSService(SmsDbContext dbContext, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _dbContext = dbContext;
            _configuration = configuration;
            _queueConfig = configuration.GetSection("QueueConfig").Get<QueueConfig>();
            _smsConfig = configuration.GetSection("SmsConfig").Get<SmsConfig>();
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_smsConfig.UrlV2);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }
        public async Task SendSMS(string input, SmsDto rq = null)
        {
            var model = new SmsDto();
            try
            {
                model = rq != null ? rq : JsonConvert.DeserializeObject<SmsDto>(input);
                if (model == null)
                {
                    Log.Error(_eventId + " | Sms không hợp lệ, input: {@input}", input);
                    return;
                }
                var message = _dbContext.Sms.FirstOrDefault(x => x.Code == model.MessageCode);
                if (message == null)
                {
                    Log.Error(_eventId + " | Gửi tin nhắn thất bại do: message {@code} không tồn tại.", model.MessageCode);
                    return;
                }
                Log.Information(_eventId + " | Nội dung SMS với mã {@messageCode} là: {@content}", model.MessageCode, message.Content);
                var content = string.Format(message.Content, model.Params);
                var result = new ResponseModel();
                if (_smsConfig.SmsVersion == "v1")
                {
                    var request = new SmsRequest()
                    {
                        Msisdn = model.PhoneNumber.ToVNPhoneNumber(),
                        BrandName = model.BrandName,
                        Content = model.IsUnsigned ? content.VNToUnsignedString() : content,
                        IsUnsigned = model.IsUnsigned
                    };
                    result = await PostData(request, false); 
                }
                else
                {
                    var request = new SmsRequestV2()
                    {
                        AliasName = model.BrandName,
                        Content = content,
                        Msisdn = new string[] { model.PhoneNumber },
                        Token = model.Token
                    };
                    result = await PostDataV2(request);
                }
                var smsTransaction = new SmsTransaction()
                {
                    BrandName = model.BrandName,
                    Content = content,
                    ErrorCode = result.Message ?? "",
                    ErrorMessage = result.Data?.ToString() ?? string.Empty,
                    Description = "Gửi sms cho Cổng bảo hiểm",
                    MessageCode = model.MessageCode,
                    Msisdn = model.PhoneNumber.ToVNPhoneNumber(),
                    SendTime = DateTime.Now,
                    SmsId = message.Id
                };
                _dbContext.SmsTransactions.Add(smsTransaction);
                _dbContext.SaveChanges();
                return;
            }
            catch (Exception ex)
            {
                Log.Error(_eventId + " | Gửi tin nhắn thất bại {@input}, ex: {@ex}", input, ex);
                return;
            }
        }
        
        
        
        public async Task PushSmsToQueue(PushSMSRequest model, CallContext context = default)

        {
            var factory = new ConnectionFactory
            {
                HostName = _queueConfig.Host,
                Port = _queueConfig.Port,
                UserName = _queueConfig.UserName,
                Password = _queueConfig.Password,
                VirtualHost = _queueConfig.VirtualHost
            };
            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();
            string queueName = "sms_queue";
            channel.QueueDeclare(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);
            string message = JsonConvert.SerializeObject(model); // Nội dung của tin nhắn

            var body = System.Text.Encoding.UTF8.GetBytes(message);

            channel.BasicPublish(exchange: "", routingKey: queueName, basicProperties: null, body: body);
            channel.QueueDeclare(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);
            return;
        }

        public async Task<string> CreateSms(SmsModel model, HttpContext httpContext)
        {
            try
            {
                var authorDefines = new List<string>() { "NGHIANV", "CBHVT", "CPLVT" };
                var author = httpContext.Request.Headers["author"];
                if (!authorDefines.Contains(author))
                    return "Không có quyền thêm sms";
                var sms = new Sms
                {
                    Code = model.Code,
                    Content = model.Content,
                    CreatedBy = author,
                    CreatedDate = DateTime.Now,
                    Description = model.Description
                };
                await _dbContext.Sms.AddAsync(sms);
                await _dbContext.SaveChangesAsync();
                return "Thêm sms thành công";
            }
            catch (Exception ex)
            {
                Log.Error(_eventId + " | Có lỗi trong quá trình thêm sms: {@ex}", ex);
                return $"Có lỗi trong quá trình thêm sms: {ex.Message}";
            }
        }
        private async Task<ResponseModel> PostData(SmsRequest soapData, bool isCheckBalance)
        {
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(@"" + _smsConfig.Url + "");
            webRequest.ContentType = "text/xml;charset=UTF-8;action=\"SOAP:Action\"";
            webRequest.Method = "POST";
            webRequest.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            var sign = string.Empty;
            XmlDocument soapEnvelopeXml = CreateSoapEnvelope(soapData, isCheckBalance);
            Log.Information(_eventId + " | XML sms :request: {@request}", soapEnvelopeXml.InnerXml);
            using (Stream stream = webRequest.GetRequestStream())
            {
                soapEnvelopeXml.Save(stream);
            }
            try
            {
                using (WebResponse response = webRequest.GetResponse())
                {
                    using (StreamReader rd = new StreamReader(response.GetResponseStream()))
                    {
                        string soapResult = await rd.ReadToEndAsync();

                        var xDoc = XDocument.Parse(soapResult);
                        var resultMsg = xDoc?.Descendants("return")?.FirstOrDefault()?.Value ?? "";
                        Log.Information(_eventId + " | Kết quả gửi tin nhắn:request: {@request}, result: {@return}", soapData, resultMsg);
                        if (isCheckBalance)
                        {
                            if (xDoc.Descendants("errCode").Single().Value == "1")
                            {
                                return new ResponseModel
                                {
                                    Message = resultMsg,
                                    Status = false
                                };
                            }
                            return new ResponseModel
                            {
                                Message = resultMsg,
                                Status = true,
                                Data = new { Balance = xDoc.Descendants("balance").Single().Value }
                            };
                        }
                        else
                        {
                            if (xDoc.Descendants("result").Single().Value == "0")
                            {
                                return new ResponseModel
                                {
                                    Message = resultMsg,
                                    Status = false
                                };
                            }
                            return new ResponseModel
                            {
                                Message = resultMsg,
                                Status = true
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(_eventId + " | Có lỗi trong quá trình gửi sms: {@ex}", ex);
                throw new Exception(ex.Message);
            }
        }

        private async Task<ResponseModel> PostDataV2(SmsRequestV2 model)
        {
            try
            {
                string dataObj = JsonConvert.SerializeObject(model);
                var content = new StringContent(dataObj, Encoding.UTF8, "application/json");
                content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await _httpClient.PostAsync(_smsConfig.ApiSendSMS, content);
                var responseStream = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<SmsResponse>(responseStream);
                return new ResponseModel
                {
                    Message = result.Message,
                    Status = true
                };
            }
            catch(Exception ex)
            {
                Log.Error(_eventId + " | Gửi tin nhắn thất bại {@input}, ex: {@ex}", model, ex);
                throw new Exception(ex.Message);
            }
        } 

        private static XmlDocument CreateSoapEnvelopeGetId()
        {
            XmlDocument soapEnvelopeDocument = new XmlDocument();
            soapEnvelopeDocument.LoadXml(
              @"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:impl=""http://impl.bulkSms.ws/"">
                    <soapenv:Header/>
                    <soapenv:Body>
                       <impl:getIp/>
                    </soapenv:Body>
                  </soapenv:Envelope>");
            return soapEnvelopeDocument;
        }

        private static XmlDocument CreateSoapEnvelope(SmsRequest data, bool isCheckBalance)
        {
            XmlDocument soapEnvelopeDocument = new XmlDocument();
            if (isCheckBalance)
            {
                soapEnvelopeDocument.LoadXml(string.Format(
                    @$"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:impl=""http://impl.bulkSms.ws/"">
                        <soapenv:Header/>
                        <soapenv:Body>
                           <impl:checkBalance>
                             <User>{_smsConfig.UserName}</User>
                             <Password>{_smsConfig.Password}</Password>
                             <CPCode>{_smsConfig.CpCode}</CPCode>
                           </impl:checkBalance>
                        </soapenv:Body>
                     </soapenv:Envelope>"
                    ));
            }
            else
            {
                soapEnvelopeDocument.LoadXml(string.Format(
                    @$"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:impl=""http://impl.bulkSms.ws/"">
                        <soapenv:Header/>
                        <soapenv:Body>
                           <impl:wsCpMt>
                             <User>{_smsConfig.UserName}</User>
                             <Password>{_smsConfig.Password}</Password>
                             <CPCode>{_smsConfig.CpCode}</CPCode>
                             <RequestID>1</RequestID>
                             <UserID>{{0}}</UserID>
                             <ReceiverID>{{1}}</ReceiverID>
                             <ServiceID>{{2}}</ServiceID>
                             <CommandCode>bulksms</CommandCode>
                             <Content>{{3}}</Content>
                             <ContentType>{{4}}</ContentType>
                           </impl:wsCpMt>
                        </soapenv:Body>
                     </soapenv:Envelope>", data.Msisdn, data.Msisdn, data.BrandName, data.Content, data.IsUnsigned ? "0" : "1"
                    ));
            }
            return soapEnvelopeDocument;
        }

        public async Task<ResponseModel> SearchSms(SearchSms rq)
        {
            var _eventId = Guid.NewGuid();
            try
            {
                var predicate = PredicateBuilder.New<Sms>(x =>
                    (string.IsNullOrEmpty(rq.SearchString) || x.Content.Contains(rq.SearchString) || x.Code.Contains(rq.SearchString) || x.Description.Contains(rq.SearchString))
                    );
                var data = _dbContext.Sms.Where(predicate).OrderByDescending(x => x.CreatedDate).AsQueryable();
                return new ResponseModel
                {
                    Data = new SearchResult<Sms, SearchSms>
                    {
                        Total = data.Count(),
                        Models = data.Skip(rq.PageSize * (rq.PageIndex - 1)).Take(rq.PageSize).ToList(),
                        Search = rq
                    },
                    Status = true
                };
            }
            catch (Exception ex)
            {
                Log.Error(_eventId + " | Tìm kiếm sms thất bại {@model}, ex {@ex}", rq, ex);
                return new ResponseModel()
                {
                    Message = ex.Message,
                };
            }
        }

        public async Task<ResponseModel> SearchSmsTransaction(SearchSmsTransaction rq)
        {
            var _eventId = Guid.NewGuid();
            try
            {
                var predicate = PredicateBuilder.New<SmsTransaction>(x =>
                    (string.IsNullOrEmpty(rq.SearchString) || x.Content.Contains(rq.SearchString) || x.Description.Contains(rq.SearchString)) &&
                    (string.IsNullOrEmpty(rq.PhoneNumber) || rq.PhoneNumber.Contains(x.Msisdn)) &&
                    (rq.SendTimeFrom.HasValue || rq.SendTimeFrom <= x.SendTime.Date) &&
                    (rq.SendTimeTo.HasValue || rq.SendTimeTo >= x.SendTime.Date)
                    );
                var data = _dbContext.SmsTransactions.Where(predicate).OrderByDescending(x => x.SendTime).AsQueryable();
                return new ResponseModel
                {
                    Data = new SearchResult<SmsTransaction, SearchSmsTransaction>
                    {
                        Total = data.Count(),
                        Models = data.Skip(rq.PageSize * (rq.PageIndex - 1)).Take(rq.PageSize).ToList(),
                        Search = rq
                    },
                    Status = true
                };
            }
            catch (Exception ex)
            {
                Log.Error(_eventId + " | Tìm kiếm lịch sử gửi sms thất bại {@model}, ex {@ex}", rq, ex);
                return new ResponseModel()
                {
                    Message = ex.Message,
                };
            }
        }


    }

}
