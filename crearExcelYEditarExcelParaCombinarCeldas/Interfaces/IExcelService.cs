using crearExcelYEditarExcelParaCombinarCeldas.Models;

namespace crearExcelYEditarExcelParaCombinarCeldas.Interfaces
{
    public interface IExcelService
    {
        byte[] CrearExcelOriginal(List<CargaMasivaDeEdificios> data);
        byte[] EditarExcelObservaciones(
            byte[] archivoOriginal,
            List<LogsDeErrores> errores,
            List<RegistrosAgrupados> agrupados);

    }
}
