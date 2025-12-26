using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Infrastructure.Models
{
    public class TelegramConfig
    {
        public bool IsLive { get; set; }
        public string BotToken { get { return "6742138982:AAGM0_B9TJXimLDAOOjYCQgZ4QtwFZKdNRg"; } }
        //Group cảnh báo kết nối Production
        public string WarningConnectProd  { get { return"-4016799738"; } }
        //Group cảnh báo kết nối UAT
        public string WarningConnectUAT  { get { return"-4058457980"; } }
        public string WarningConnect  { get { return IsLive ? WarningConnectProd : WarningConnectUAT; } }

        //Group cảnh báo đối soát hàng ngày MB
        public string WarningForControlProd  { get { return"-4003865112"; } }
        //Group cảnh báo đối soát hàng ngày MB UAT
        public string WarningForControlUAT  { get { return"-4087640300"; } }
        public string WarningForControl  { get { return IsLive ? WarningForControlProd : WarningForControlUAT; } }
        //Group cảnh báo job
        public string WarningJobProd  { get { return"-4038706537"; } }
        //Group cảnh báo job UAT
        public string WarningJobUAT  { get { return"-4043723202"; } }
        public string WarningJob { get { return IsLive ? WarningJobProd : WarningJobUAT; } }



        public string WarningJobContent
        {
            get
            {
                return "<b><code> [CẢNH BÁO] </code></b>\n\n" +
                "<b>Job {0} gặp sự cố do {1}. </b>\n\n";
            }
        }

        public string WarningJobActive
        {
            get
            {
                return "<b><code> [THÔNG BÁO] </code></b>\n\n" +
                "<b>Job {0} đang được tác động chạy lại từ {1}.</b> \n\n";
            }
        }

        public string WarningConnectParner
        {
            get
            {
                return "<b><code> [CẢNH BÁO] </code></b>\n\n" +
                "<b>Lỗi kết nối tới đối tác. </b>\n\n" +
                "<b>Sản phẩm/đối tác: </b>{0}\n\n" +
                "<b>Url: </b>{1}\n\n" +
                "<b>Header: </b>{2}\n\n" +
                "<b>Input: </b>{3}\n\n" +
                "<b>Output: </b>{4}";
            }
        }
        public string WarningForControlMB
        {
            get
            {
                return "<b><code> [CẢNH BÁO] </code></b>\n\n" +
                "<b>Chênh lệch đối soát hàng ngày với MB. </b>\n\n";
            }
        }
        
        public string WarningCreatePolicy
        {
            get
            {
                return "<b><code> [CẢNH BÁO] </code></b>\n\n" +
                "<b>Tạo hợp đồng sản phẩm {0} cho đơn {1} thất bại. </b>\n\n" +
                "<b>Lỗi: {2} </b>\n\n";
            }
        }

        public string WarningCreateOrderImport
        {
            get
            {
                return "<b><code> [CẢNH BÁO] </code></b>\n\n" +
                "<b>Tạo đơn sản phẩm {0} từ file import cho KH với mã cif:{1} thất bại. </b>\n\n" +
                "<b>Lỗi: {2} </b>\n\n";
            }
        }

        public string WarningSendZNSToVinNet
        {
            get
            {
                return "<b><code> [CẢNH BÁO] </code></b>\n\n" +
               "<b>Lỗi kết nối tới VinNet. </b>\n\n" +
               "<b>Input: </b>{0}\n\n" +
               "<b>Output: </b>{1}";
            }
        }
    }
}
