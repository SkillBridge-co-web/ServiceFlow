using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

using ServiceFlow.Business.DTOs;

namespace ServiceFlow.Web.Documents
{
    public class ServiceJobReportPdfDocument
        : IDocument
    {
        private readonly ServiceJobReportDto _report;

        public ServiceJobReportPdfDocument(
            ServiceJobReportDto report)
        {
            _report = report;
        }

        public DocumentMetadata GetMetadata()
        {
            return DocumentMetadata.Default;
        }

        public void Compose(
            IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header()
                    .Element(ComposeHeader);

                page.Content()
                    .PaddingVertical(10)
                    .Element(ComposeContent);

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Page ");

                        text.CurrentPageNumber();

                        text.Span(" of ");

                        text.TotalPages();
                    });
            });
        }

        private void ComposeHeader(
            IContainer container)
        {
            container.Column(column =>
            {
                column.Item()
                    .Text("ServiceFlow")
                    .FontSize(20)
                    .Bold();

                column.Item()
                    .Text("Service Job Report")
                    .FontSize(16)
                    .SemiBold();

                column.Item()
                    .Text(
                        $"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}")
                    .FontSize(9);
            });
        }

        private void ComposeContent(
            IContainer container)
        {
            container.Column(column =>
            {
                // ==============================================
                // FILTER INFORMATION
                // ==============================================

                column.Item()
                    .PaddingBottom(10)
                    .Element(
                        ComposeFilters);

                // ==============================================
                // SUMMARY
                // ==============================================

                column.Item()
                    .PaddingBottom(15)
                    .Element(
                        ComposeSummary);

                // ==============================================
                // JOB TABLE
                // ==============================================

                column.Item()
                    .Element(
                        ComposeJobTable);
            });
        }

        private void ComposeFilters(
            IContainer container)
        {
            container.Column(column =>
            {
                column.Item()
                    .Text("Applied Filters")
                    .Bold()
                    .FontSize(12);

                column.Item()
                    .PaddingTop(5)
                    .Text(
                        $"From Date: " +
                        $"{(_report.FromDate.HasValue ? _report.FromDate.Value.ToString("dd/MM/yyyy") : "All")}");

                column.Item()
                    .Text(
                        $"To Date: " +
                        $"{(_report.ToDate.HasValue ? _report.ToDate.Value.ToString("dd/MM/yyyy") : "All")}");

                column.Item()
                    .Text(
                        $"Status: " +
                        $"{(_report.Status.HasValue ? _report.Status.Value.ToString() : "All")}");

                column.Item()
                    .Text(
                        $"Priority: " +
                        $"{(_report.Priority.HasValue ? _report.Priority.Value.ToString() : "All")}");
            });
        }

        private void ComposeSummary(
            IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                SummaryCell(
                    table,
                    "Total",
                    _report.TotalJobs.ToString());

                SummaryCell(
                    table,
                    "Open",
                    _report.OpenJobs.ToString());

                SummaryCell(
                    table,
                    "Completed",
                    _report.CompletedJobs.ToString());

                SummaryCell(
                    table,
                    "Cancelled",
                    _report.CancelledJobs.ToString());

                SummaryCell(
                    table,
                    "Overdue",
                    _report.OverdueJobs.ToString());

                SummaryCell(
                    table,
                    "Job Value",
                    _report.TotalJobValue.ToString("0.00"));
            });
        }

        private static void SummaryCell(
            TableDescriptor table,
            string title,
            string value)
        {
            table.Cell()
                .Border(1)
                .Padding(5)
                .Column(column =>
                {
                    column.Item()
                        .Text(title)
                        .FontSize(8);

                    column.Item()
                        .Text(value)
                        .Bold()
                        .FontSize(11);
                });
        }

        private void ComposeJobTable(
            IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.5f);
                });

                // ==============================================
                // HEADER
                // ==============================================

                table.Header(header =>
                {
                    HeaderCell(
                        header,
                        "Title");

                    HeaderCell(
                        header,
                        "Customer");

                    HeaderCell(
                        header,
                        "Products");

                    HeaderCell(
                        header,
                        "Technician");

                    HeaderCell(
                        header,
                        "Scheduled");

                    HeaderCell(
                        header,
                        "Status");

                    HeaderCell(
                        header,
                        "Priority");

                    HeaderCell(
                        header,
                        "Price");
                });

                // ==============================================
                // ROWS
                // ==============================================

                foreach (ServiceJobDto job
                         in _report.Jobs)
                {
                    string products =
                        job.Items is not null &&
                        job.Items.Any()
                            ? string.Join(
                                ", ",
                                job.Items.Select(
                                    item =>
                                        $"{item.ProductName} x {item.Quantity}"))
                            : "No products";

                    BodyCell(
                        table,
                        job.Title);

                    BodyCell(
                        table,
                        job.CustomerName);

                    BodyCell(
                        table,
                        products);

                    BodyCell(
                        table,
                        string.IsNullOrWhiteSpace(
                            job.TechnicianName)
                            ? "Not assigned"
                            : job.TechnicianName);

                    BodyCell(
                        table,
                        job.ScheduledDate
                            .ToString(
                                "dd/MM/yyyy HH:mm"));

                    BodyCell(
                        table,
                        job.Status.ToString());

                    BodyCell(
                        table,
                        job.Priority.ToString());

                    BodyCell(
                        table,
                        job.NetPrice.ToString(
                            "0.00"));
                }
            });
        }

        private static void HeaderCell(
            TableCellDescriptor header,
            string text)
        {
            header.Cell()
                .Background(
                    Colors.Grey.Lighten2)
                .Border(1)
                .Padding(5)
                .Text(text)
                .Bold()
                .FontSize(8);
        }

        private static void BodyCell(
            TableDescriptor table,
            string value)
        {
            table.Cell()
                .BorderBottom(1)
                .BorderColor(
                    Colors.Grey.Lighten2)
                .Padding(4)
                .Text(value)
                .FontSize(7);
        }
    }
}