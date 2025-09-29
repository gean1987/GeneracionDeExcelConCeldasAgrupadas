namespace crearExcelYEditarExcelParaCombinarCeldas.Models
{
    public class CargaMasivaDeEdificios
    {
        public int Fila { get; set; }
        public string nombre { get; set; }
        public string ubicacion { get; set; }
        public string observacion { get; set; } = "";

    }

    public class RegistrosAgrupados
    {
        public List<int> FilasAgrupados { get; set; }
    }

    public class LogsDeErrores
    {
        public List<int> Filas { get; set; }
        public string MensajeDeError { get; set; }
    }


}


