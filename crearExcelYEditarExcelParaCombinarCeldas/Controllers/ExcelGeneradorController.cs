using crearExcelYEditarExcelParaCombinarCeldas.Interfaces;
using Microsoft.AspNetCore.Mvc;
using crearExcelYEditarExcelParaCombinarCeldas.DatosDePrueba;

namespace crearExcelYEditarExcelParaCombinarCeldas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelGeneradorController : ControllerBase
    {
        private readonly IExcelService _excelService;

        public ExcelGeneradorController(IExcelService excelService)
        {
            _excelService = excelService;
        }

        [HttpPost("generar")]
        public IActionResult GenerarExcel()
        {
            var data = DatosDePrueba.DatosDePrueba.ObtenerEdificios();
            var errores = DatosDePrueba.DatosDePrueba.ObtenerErrores();
            var agrupados = DatosDePrueba.DatosDePrueba.ObtenerAgrupados();


            // 2️⃣ Crear Excel original
            byte[] excelOriginal = _excelService.CrearExcelOriginal(data);

            // 3️⃣ Editar Excel con agrupados (ejemplo: usar solo los índices)
            var filasAgrupadas = agrupados.Select(a => a.FilasAgrupados).ToList();

            byte[] excelEditado = _excelService.EditarExcelObservaciones(excelOriginal, errores, agrupados);

            // 4️⃣ Retornar como FileResult
            return File(
                excelEditado,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Personas.xlsx"
            );
        }
    }
}
