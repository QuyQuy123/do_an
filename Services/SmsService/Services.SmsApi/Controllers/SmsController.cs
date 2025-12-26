using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmsService.Service.Dtos;
using SmsService.Service.Services;

namespace SmsServices.SmsApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SmsController : ControllerBase
    {
        private readonly ISendSMSService _smsService;
        public SmsController(ISendSMSService smsService)
        {
            _smsService = smsService;
        }

        [HttpPost("SendSms")]
        public async Task SendSMS([FromBody] SmsDto rq)
        {
            await _smsService.SendSMS("", rq);
            return;
        }


        [HttpPost("PushSmsToQueue")]
        public async Task PushSmsToQueue(PushSMSRequest request)
        {
            await _smsService.PushSmsToQueue(request);
            return;
        }
        [HttpPost("CreateMessage")]
        public async Task<IActionResult> CreateMessage(SmsModel request)
        {
            return Ok(await _smsService.CreateSms(request, HttpContext));
        }
        /// <summary>
        /// Api tìm kiếm các sms đã khai báo
        /// </summary>
        /// <param name="rq"></param>
        /// <returns></returns>
        [HttpPost("SearchSms")]
        public async Task<IActionResult> SearchSms([FromBody]SearchSms rq)
        {
            return Ok(await _smsService.SearchSms(rq));
        }
        /// <summary>
        /// Api tìm kiếm các sms đã được gửi
        /// </summary>
        /// <param name="rq"></param>
        /// <returns></returns>
        [HttpPost("SearchSmsTransaction")]
        public async Task<IActionResult> SearchSmsTransaction([FromBody] SearchSmsTransaction rq)
        {
            return Ok(await _smsService.SearchSmsTransaction(rq));
        }
    }
}