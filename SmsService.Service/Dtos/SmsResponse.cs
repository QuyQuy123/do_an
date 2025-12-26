using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmsService.Service.Dtos
{
    public class SmsResponse
    {
        [JsonProperty("code")]
        public string Code;

        [JsonProperty("message")]
        public string Message;

        [JsonProperty("requestId")]
        public string RequestId;

        [JsonProperty("totalRecord")]
        public int TotalRecord;

        [JsonProperty("data")]
        public List<Data> Data;
    }

    public class Data
    {
        [JsonProperty("msisdn")]
        public string Msisdn;

        [JsonProperty("idMT")]
        public string IdMT;

        [JsonProperty("status")]
        public int Status;
    }
}
