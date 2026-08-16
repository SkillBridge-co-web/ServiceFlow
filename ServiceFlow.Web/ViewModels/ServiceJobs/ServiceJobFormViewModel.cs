using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceFlow.Business.DTOs;

namespace ServiceFlow.Web.ViewModels.ServiceJobs
{
    public class ServiceJobFormViewModel
    {
        public ServiceJobDto ServiceJob { get; set; }
            = new();

        public IEnumerable<SelectListItem> Customers { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Products { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Technicians { get; set; }
            = new List<SelectListItem>();
    }
}