using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceFlow.Business.DTOs;

namespace ServiceFlow.Web.ViewModels.Reports
{
    public class ServiceJobReportViewModel
    {
        public ServiceJobReportDto Report { get; set; } = new();

        public IEnumerable<SelectListItem> Technicians { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Customers { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Categories { get; set; }
            = new List<SelectListItem>();
    }
}