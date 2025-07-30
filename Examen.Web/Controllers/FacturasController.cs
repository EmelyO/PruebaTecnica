using Examen.Web.Models.insurance.Factura;
using Examen.Web.Models.insurance.FacturaDetalle;
using Examen.Web.Services.insurance;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Examen.Web.Controllers
{
    public class FacturasController : Controller
    {
        private readonly IFacturaHttpService _facturaHttpService;
        private readonly IFacturaDetalleHttpService _facturaDetalleHttpService;
        public FacturasController(IFacturaHttpService facturaHttpService, IFacturaDetalleHttpService facturaDetalleHttpService)
        {
            _facturaHttpService = facturaHttpService;
            _facturaDetalleHttpService = facturaDetalleHttpService;
        }

        // GET: FacturasController
        public async Task<IActionResult> Index()
        {
            var result = await _facturaHttpService.GetAllAsync();
            if (result.success)
            {
                var listaFacturas = result.data as List<GetFacturaDto>;
                return View(listaFacturas);
            }
            else
            {
                ViewBag.ErrorMessage = result.message;
                return View("Error");
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var facturaResult = await _facturaHttpService.GetByIdAsync(id);
            var detalleResult = await _facturaDetalleHttpService.GetByFacturaIdAsync(id);

            if (facturaResult.success)
            {
                var factura = facturaResult.data as GetFacturaDto;
                ViewBag.Detalles = detalleResult.success ? detalleResult.data as List<GetFacturaDetalleDto> : new List<GetFacturaDetalleDto>();
                return View(factura);
            }

            ViewBag.ErrorMessage = facturaResult.message;
            return View("Error");
        }

        // GET: FacturasController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: FacturasController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddFacturaDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _facturaHttpService.AddAsync(model);

            if (result.success)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ErrorMessage = result.message;
            return View(model);
        }

        // GET: FacturasController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _facturaHttpService.GetByIdAsync(id);
            if (result.success)
            {
                var listaFacturas = result.data;
                return View(listaFacturas);
            }
            else
            {
                ViewBag.ErrorMessage = result.message;
                return View("Error");
            }
        }

        // POST: FacturasController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GetFacturaDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _facturaHttpService.UpdateAsync(model);
            if (result.success)
            {
                return RedirectToAction("Index");
            }

            ViewBag.ErrorMessage = result.message;
            return View("Error");
        }

        // GET: FacturasController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _facturaHttpService.GetByIdAsync(id);
            if (result.success)
            {
                var factura = result.data as GetFacturaDto;
                return View(factura);
            }

            ViewBag.ErrorMessage = result.message;
            return View("Error");
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _facturaDetalleHttpService.DeleteByFacturaIdAsync(id); 

            var result = await _facturaHttpService.DeleteAsync(id); 

            if (result.success)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ErrorMessage = result.message;
            return View("Error");
        }
    }
}
