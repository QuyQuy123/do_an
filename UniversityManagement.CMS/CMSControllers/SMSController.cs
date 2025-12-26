using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Renci.SshNet.Messages.Authentication;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UniversityManagement.CMSControllers
{
    [Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class SMSController : Controller
    {
        private readonly HttpClient _client;

        public SMSController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
        }
        public class SMSContent
        {
            public string Content { get; set; }
            public List<string> Phones { get; set; }
        }
        [HttpPost("send")]
        public async Task<IActionResult> SendSms([FromBody] SMSContent sMSContent)
        {
            {
                //string apiKey = "eyJhbGciOiJIUzM4NCJ9.eyJzdWIiOiIxMGpTa3VTUHo4VURtQ2RwMDIxSTBXNFJGZ0EyIiwiZXhwIjoxNzY1MjA2MDAzfQ.IGyxqtsl0avhPjHGJcTrFlJHL5Oo4MZLQ8ElZsMcnjCUYhXH4s1RxPkHmUZiWm1N";   // 🔥 sửa vào đây

                //var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"apikey:{apiKey}"));
                //_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);
                foreach (var item in sMSContent.Phones)
                {
                    var body = new
                    { phone = item, message = sMSContent.Content };

                    var content = new StringContent(System.Text.Json.JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

                    var response = await _client.PostAsync("http://192.168.1.4:8080/send-sms", content);
                    var result = await response.Content.ReadAsStringAsync();
                    return Ok(response);
                }
                return StatusCode(200);
            }
        }
    }
}
