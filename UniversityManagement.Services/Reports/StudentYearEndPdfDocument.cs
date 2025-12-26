using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using UniversityManagement.Models;

namespace UniversityManagement.Services.Reports
{
    public class StudentYearEndPdfDocument : IDocument
    {
        private readonly StudentYearEndReportDto _d;

        public StudentYearEndPdfDocument(StudentYearEndReportDto data)
        {
            _d = data;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeBody);
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Trang ").FontSize(9);
                    x.CurrentPageNumber().FontSize(9);
                    x.Span(" / ").FontSize(9);
                    x.TotalPages().FontSize(9);
                });
            });
        }

        private void ComposeHeader(IContainer c)
        {
            c.Column(col =>
            {
                col.Item().AlignCenter().Text("BÁO CÁO CUỐI NĂM HỌC")
                    .SemiBold().FontSize(16);

                col.Item().AlignCenter().Text($"Năm học: {_d.Year}")
                    .FontSize(11);

                col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
            });
        }

        private void ComposeBody(IContainer c)
        {
            c.Column(col =>
            {
                col.Spacing(10);

                col.Item().Element(ComposeStudentInfo);

                col.Item().Text("1) Kết quả học tập").SemiBold().FontSize(12);
                col.Item().Element(ComposeSubjectsTable);

                col.Item().Text("2) Đánh giá năng lực & phẩm chất").SemiBold().FontSize(12);

                col.Item().Element(x => ComposeEvalSection(x, "Năng lực chung", _d.GeneralCompetencies));
                col.Item().Element(x => ComposeEvalSection(x, "Năng lực đặc thù", _d.SpecialCompetencies));
                col.Item().Element(x => ComposeEvalSection(x, "Phẩm chất", _d.Virtues));
            });
        }

        private void ComposeStudentInfo(IContainer c)
        {
            c.Table(t =>
            {
                t.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                });

                void Row(string left, string right)
                {
                    t.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(left);
                    t.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(right);
                }

                Row($"Lớp: {_d.ClassName}", "");
                Row($"Họ tên: {_d.StudentName}", "");
                Row($"Ngày sinh: {_d.Dob ?? ""}", $"Giới tính: {_d.Gender ?? ""}");
            });
        }


        private void ComposeSubjectsTable(IContainer c)
        {
            c.Table(t =>
            {
                t.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(2); // môn
                    cols.RelativeColumn(1); // mức đạt
                    cols.RelativeColumn(1); // điểm
                    cols.RelativeColumn(2); // nx hk1
                    cols.RelativeColumn(2); // nx hk2
                    cols.RelativeColumn(2); // ghi chú
                });

                // Header
                t.Header(h =>
                {
                    h.Cell().Element(HeaderCell).Text("Môn");
                    h.Cell().Element(HeaderCell).Text("Mức đạt");
                    h.Cell().Element(HeaderCell).Text("Điểm");
                    h.Cell().Element(HeaderCell).Text("Nhận xét HK1");
                    h.Cell().Element(HeaderCell).Text("Nhận xét HK2");
                    h.Cell().Element(HeaderCell).Text("Ghi chú");
                });

                foreach (var s in _d.Subjects)
                {
                    t.Cell().Element(BodyCell).Text(s.SubjectName);
                    t.Cell().Element(BodyCell).Text(s.Level ?? "");
                    t.Cell().Element(BodyCell).Text(s.Score?.ToString() ?? "");
                    t.Cell().Element(BodyCell).Text(s.Comment1 ?? "");
                    t.Cell().Element(BodyCell).Text(s.Comment2 ?? "");
                    t.Cell().Element(BodyCell).Text(s.Note ?? "");
                }

                static IContainer HeaderCell(IContainer x) =>
                    x.Border(1).BorderColor(Colors.Grey.Lighten2)
                     .Background(Colors.Grey.Lighten4)
                     .Padding(6).DefaultTextStyle(t => t.SemiBold());

                static IContainer BodyCell(IContainer x) =>
                    x.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6);
            });
        }

        private void ComposeEvalSection(IContainer c, string title, System.Collections.Generic.List<EvalRowDto> rows)
        {
            c.Column(col =>
            {
                col.Item().Text(title).SemiBold();

                if (rows == null || rows.Count == 0)
                {
                    col.Item().Text("Không có dữ liệu.").Italic().FontColor(Colors.Grey.Darken1);
                    return;
                }

                col.Item().Table(t =>
                {
                    t.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(1);
                        cols.RelativeColumn(3);
                    });

                    t.Header(h =>
                    {
                        h.Cell().Element(HeaderCell).Text("Nội dung");
                        h.Cell().Element(HeaderCell).Text("Mức");
                        h.Cell().Element(HeaderCell).Text("Nhận xét");
                    });

                    foreach (var r in rows)
                    {
                        t.Cell().Element(BodyCell).Text(r.Name);
                        t.Cell().Element(BodyCell).Text(r.Level ?? "");
                        t.Cell().Element(BodyCell).Text(r.Comment ?? "");
                    }

                    static IContainer HeaderCell(IContainer x) =>
                        x.Border(1).BorderColor(Colors.Grey.Lighten2)
                         .Background(Colors.Grey.Lighten4)
                         .Padding(6).DefaultTextStyle(t => t.SemiBold());

                    static IContainer BodyCell(IContainer x) =>
                        x.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(6);
                });
            });
        }
    }
}
