using crearExcelYEditarExcelParaCombinarCeldas.Models;

namespace crearExcelYEditarExcelParaCombinarCeldas.DatosDePrueba
{
    public  class DatosDePrueba
    {
        public static List<CargaMasivaDeEdificios> ObtenerEdificios()
        {
            return new List<CargaMasivaDeEdificios>
            {
                new CargaMasivaDeEdificios { Fila = 2, nombre = "Edificio Central", ubicacion = "Av. Principal 123", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 3, nombre = "Torre Norte", ubicacion = "Jr. Los Andes 456", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 4, nombre = "Condominio Sol", ubicacion = "Calle Lima 789", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 5, nombre = "Edificio Mirador", ubicacion = "Av. Grau 150", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 6, nombre = "Residencial Las Flores", ubicacion = "Psj. Tulipán 33", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 7, nombre = "Torre Azul", ubicacion = "Av. Arequipa 505", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 8, nombre = "Complejo San Juan", ubicacion = "Av. San Juan 999", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 9, nombre = "Condominio Los Pinos", ubicacion = "Calle Pinos 777", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 10, nombre = "Residencial Primavera", ubicacion = "Av. Primavera 250", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 11, nombre = "Edificio Libertad", ubicacion = "Av. Libertad 321", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 12, nombre = "Edificio Libertad B", ubicacion = "Av. Libertad 321", observacion = "" },
                new CargaMasivaDeEdificios { Fila = 13, nombre = "Edificio Libertad C ", ubicacion = "Av. Libertad 321", observacion = "" }
            };
        }

        public static List<RegistrosAgrupados> ObtenerAgrupados()
        {
            return new List<RegistrosAgrupados>
            {
                new RegistrosAgrupados { FilasAgrupados = new List<int> { 2, 3, 4 } },   // consecutivos
                new RegistrosAgrupados { FilasAgrupados = new List<int> { 7, 8, 9 } },   // dos consecutivos + uno diferente
            };
        }

        public static List<LogsDeErrores> ObtenerErrores()
        {
            return new List<LogsDeErrores>
            {
                new LogsDeErrores { Filas = new List<int> { 2, }, MensajeDeError = "Dirección incompleta" },
                new LogsDeErrores { Filas = new List<int> {2,3,10}, MensajeDeError = "Nombre duplicado en la base de datos" },
                new LogsDeErrores { Filas = new List<int> {7,8,9}, MensajeDeError = "Mensaje A" },
                new LogsDeErrores { Filas = new List<int> {8,2,6}, MensajeDeError = "Mensaje B" },
                new LogsDeErrores { Filas = new List<int> {10  }, MensajeDeError = "Mensaje C" }
            };
        }
    }
}
