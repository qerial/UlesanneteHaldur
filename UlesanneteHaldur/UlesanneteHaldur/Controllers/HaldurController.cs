using Microsoft.AspNetCore.Mvc;
using Ulesannete.Core.Dto;
using Ulesannete.Core.ServiceInterface;
using Ulesannete.Data;
using UlesanneteHaldur.Models.Haldur;
using static System.Net.Mime.MediaTypeNames;

namespace UlesanneteHaldur.Controllers
{
    public class HaldurController : Controller
    {
        private readonly IHaldurServices _haldurServices;
        private readonly HaldurContext _context;

        public HaldurController
            (
                IHaldurServices haldurServices,
                HaldurContext haldurContext
            )
        {
            _haldurServices = haldurServices;
            _context = haldurContext;
        }



        public IActionResult Index()
        {
            var result = _context.Haldurs
                .Select(x => new HaldurIndexViewModel
                {
                    Id = x.Id,
                    HomeworkAssignments = x.HomeworkAssignments,
                    Subject = x.Subject,
                    Date = x.Date
                });


            return View(result);
        }



        [HttpGet]
        public IActionResult Create()
        {
            HaldurCreateViewModel vm = new();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(HaldurCreateViewModel vm)
        {
            var dto = new HaldurDto
            {
               HomeworkAssignments = vm.HomeworkAssignments,
                Subject = vm.Subject,
                Date = vm.Date
            };

            var result = await _haldurServices.Create(dto);

            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public async Task<IActionResult> Details(Guid Id)
        {
            var haldur = await _haldurServices.Details(Id);

            if (haldur == null)
            {
                return NotFound();
            }

            var vm = new HaldurDetailsViewModel();

            vm.Id = haldur.Id;
            vm.HomeworkAssignments = haldur.HomeworkAssignments;
            vm.Subject = haldur.Subject;
            vm.Date = haldur.Date;

            return View(vm);
        }



        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            var haldur = await _haldurServices.Details(id);

            if (haldur == null)
            {
                return NotFound();
            }

            var vm = new HaldurUpdateViewModel();

            vm.Id = haldur.Id;
            vm.HomeworkAssignments = haldur.HomeworkAssignments;
            vm.Subject = haldur.Subject;
            vm.Date = haldur.Date;


            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Update(HaldurUpdateViewModel vm)
        {
            var dto = new HaldurDto

            {
                Id = vm.Id,
                HomeworkAssignments = vm.HomeworkAssignments,
                Subject = vm.Subject,
                Date = vm.Date
            };

            var result = await _haldurServices.Update(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var haldur = await _haldurServices.Details(Id);
            if (haldur == null)
            {
                return NotFound();
            }


            var vm = new HaldurDeleteViewModel();

            vm.Id = haldur.Id;
            vm.HomeworkAssignments = haldur.HomeworkAssignments;
            vm.Subject = haldur.Subject;
            vm.Date = haldur.Date;


            return View(vm);

        }

        [HttpPost]

        public async Task<IActionResult> DeleteConfirmation(Guid Id)
        {
            var result = await _haldurServices.Delete(Id);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));

            }
            return RedirectToAction(nameof(Index));
        }
    }
}
