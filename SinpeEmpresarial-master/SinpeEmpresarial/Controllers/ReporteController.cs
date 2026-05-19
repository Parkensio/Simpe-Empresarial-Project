using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SinpeEmpresarial.Business;
[Authorize(Roles = "Administrador")]
public class ReporteController : Controller
{
    private readonly ReporteBusiness _reporteBusiness;

    public ReporteController(ReporteBusiness reporteBusiness)
    {
        _reporteBusiness = reporteBusiness;
    }

    public IActionResult Index()
    {
        var reportes = _reporteBusiness.ObtenerReportes();
        return View(reportes);
    }

    public IActionResult Generar()
    {
        _reporteBusiness.GenerarReportes();
        return RedirectToAction("Index");
    }
}