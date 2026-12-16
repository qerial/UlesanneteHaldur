using Microsoft.AspNetCore.Mvc;
using Ulesannete.Core.ServiceInterface;
using UlesanneteHaldur.Models.Haldur;

namespace UlesanneteHaldur.Controllers
{
    public class HaldurController : Controller
    {
        private readonly IHaldurServices _haldurServices;

        public HaldurController
            (
                IHaldurServices haldurServices
            )
        {
            _haldurServices = haldurServices;
        }


        public IActionResult Index()
        {
            //loome baheinstantsi domaini ja viewmodeli vahel
            var result = _haldurServices.Haldurs
                .Select(x => new HaldurIndexViewModel
                {
                    Id = x.Id,
                    HomeworkAssignments = x.HomeworkAs,
                    Subject = x.Subject,
                    Date = x.Date
                });


            return View(result);
        }
    }
}
