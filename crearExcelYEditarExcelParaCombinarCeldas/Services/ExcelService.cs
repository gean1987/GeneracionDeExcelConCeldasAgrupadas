using ClosedXML.Excel;
using crearExcelYEditarExcelParaCombinarCeldas.Interfaces;
using crearExcelYEditarExcelParaCombinarCeldas.Models;
using System.ComponentModel;

namespace crearExcelYEditarExcelParaCombinarCeldas.Services
{
    public class ExcelService : IExcelService
    {
        public byte[] CrearExcelOriginal(List<CargaMasivaDeEdificios> data)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Edificios");

            // Cabecera
            ws.Cell(1, 1).Value = "Nombre";
            ws.Cell(1, 2).Value = "Ubicación";
            ws.Cell(1, 3).Value = "Observaciones";

            int row = 2;
            foreach (var p in data)
            {
                p.Fila = row; // Guardamos fila
                ws.Cell(row, 1).Value = p.nombre;
                ws.Cell(row, 2).Value = p.ubicacion;
                ws.Cell(row, 3).Value = ""; // vacío inicialmente
                row++;
            }

            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();

        }

        public byte[] EditarExcelObservaciones(
       byte[] archivoOriginal,
       List<LogsDeErrores> errores,
       List<RegistrosAgrupados> agrupados)
        {
            using var ms = new MemoryStream(archivoOriginal);
            using var workbook = new XLWorkbook(ms);
            var ws = workbook.Worksheet("Edificios");

            // 1) Combinar filas agrupadas
            foreach (var grupo in agrupados)
            {
                if (grupo.FilasAgrupados.Count > 1)
                {
                    int inicio = grupo.FilasAgrupados.Min();
                    int fin = grupo.FilasAgrupados.Max();

                    var rango = ws.Range(inicio, 3, fin, 3);
                    rango.Merge();
                    rango.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    rango.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                }
            }

            // 2) Pegar mensajes de error evitando duplicados
            var erroresPorFila = new Dictionary<int, HashSet<string>>();

            foreach (var error in errores)
            {
                foreach (var fila in error.Filas)
                {
                    if (!erroresPorFila.ContainsKey(fila))
                        erroresPorFila[fila] = new HashSet<string>();

                    erroresPorFila[fila].Add(error.MensajeDeError);
                }
            }

            // 3) Escribir errores y aplicar estilos
            foreach (var kvp in erroresPorFila)
            {
                int fila = kvp.Key;
                string mensajeFinal = string.Join(Environment.NewLine, kvp.Value); // con saltos de línea

                var celda = ws.Cell(fila, 3);
                celda.Value = mensajeFinal;

                // Permitir texto en varias líneas
                celda.Style.Alignment.WrapText = true;

                // Pintar toda la fila con fondo rosado
                var filaCompleta = ws.Row(fila);
                filaCompleta.Style.Fill.BackgroundColor = XLColor.FromArgb(255, 230, 230); // rojo pálido / rosado claro

                // Ajustar alto de fila según contenido
                filaCompleta.AdjustToContents();
            }

            ws.Columns().AdjustToContents();

            using var msOut = new MemoryStream();
            workbook.SaveAs(msOut);
            return msOut.ToArray();
        }



    }
}
