using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using UniversityManagement.Common;
using UniversityManagement.Models.Payment;
using UniversityManagement.Services.Services;

namespace UniversityManagement.CMSControllers
{
    [Route("Admin/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class PaymentController : Controller
    {
        private readonly HttpClient _client;
        private readonly IPaymentService _paymentService;

        public PaymentController(IHttpClientFactory httpClientFactory, IPaymentService paymentService)
        {
            _client = httpClientFactory.CreateClient();
            _paymentService = paymentService;
        }
      
        [HttpPost("add")]
        public async Task<IActionResult> AddPayment([FromBody] AddPaymentRequestBody model)
        {
            {
                var resp = await _paymentService.AddPayment(model);

                return Ok(resp);
            }
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetPayment(string searchString, PaymentType? paymentType, PaymentStatus? paymentStatus, int? gradeId, int? classId, int pageIndex, int pageSize)
        {
            {
                var resp = await _paymentService.SearchPaymentList(searchString, paymentType, paymentStatus, gradeId, classId, pageIndex, pageSize);

                return Ok(resp);
            }
        }
        [HttpGet("ConfirmPaid")]
        public async Task<IActionResult> ConfirmPaid(int idPayment)
        {
            {
                var resp = await _paymentService.ConfirmPaid(idPayment);

                return Ok(resp);
            }
        }
    }
}
