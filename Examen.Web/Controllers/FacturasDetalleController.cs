using Examen.Web.Models.insurance.FacturaDetalle;
using Examen.Web.Services.insurance;
using Microsoft.AspNetCore.Mvc;

namespace Examen.Web.Controllers
{
    public class FacturasDetalleController : Controller
    {
        private readonly IFacturaDetalleHttpService _service;

        public FacturasDetalleController(IFacturaDetalleHttpService service)
        {
            _service = service;
        }

        // GET: FacturasDetalle/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FacturasDetalle/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddFacturaDetalleDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _service.AddAsync(model);
            if (result.success)
            {
                return RedirectToAction("Index", "Facturas");
            }

            ViewBag.ErrorMessage = result.message;
            return View(model);
        }

        public async Task<IActionResult> AddDetalle(int facturaId)
        {
            var model = new AddFacturaDetalleDto { FacturaId = facturaId };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDetalle(AddFacturaDetalleDto model)
        {
            var result = await _service.AddAsync(model);
            if (result.success)
            {
                return RedirectToAction("Details", "Facturas", new { id = model.FacturaId });
            }

            ViewBag.ErrorMessage = result.message;
            return View("Error");
        }

        // GET: FacturasDetalle/Delete/5
        public async Task<IActionResult> Delete(int id, int facturaId)
        {
            var result = await _service.DeleteByFacturaIdAsync(id);
            if (result.success)
            {
                return RedirectToAction("Details", "Facturas", new { id = facturaId });
            }

            ViewBag.ErrorMessage = result.message;
            return View("Error");
        }


        // GET: FacturasDetalle/Edit/5
        public IActionResult Edit(int id)
        {
            ViewBag.DetalleId = id;
            return View(); 
        }

        // POST: FacturasDetalle/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateFacturaDetalleDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _service.UpdateAsync(model);
            if (result.success)
            {
                return RedirectToAction("Index", "Facturas");
            }

            ViewBag.ErrorMessage = result.message;
            return View(model);
        }
    }
}
