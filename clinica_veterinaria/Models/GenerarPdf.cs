using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace clinica_veterinaria.Models
{
    public class GenerarPdf : IGenerarPdf
    {
        public byte[] GenerarInformeCitas(List<Cita> citas, List<Mascota> mascotas, List<Veterinario> veterinarios)
        {
            using (MemoryStream flujo = new MemoryStream())
            {
                PdfWriter escritor = new PdfWriter(flujo);
                PdfDocument pdf = new PdfDocument(escritor);
                Document documento = new Document(pdf);

                documento.Add(new Paragraph("Informe de citas").SetFontSize(20));
                documento.Add(new Paragraph($"Citas encontradas: {citas.Count}"));

                Table tabla = new Table(new float[] { 1, 3, 2, 2, 2 })
                    .UseAllAvailableWidth();

                tabla.AddHeaderCell("Cita");
                tabla.AddHeaderCell("Mascota");
                tabla.AddHeaderCell("Fecha y hora");
                tabla.AddHeaderCell("Estado");
                tabla.AddHeaderCell("Servicio");
                tabla.AddHeaderCell("Veterinario");

                foreach (Cita cita in citas)
                {
                    Mascota? mascota = mascotas.FirstOrDefault(m => m.IdMascota == cita.IdMascota);
                    Veterinario? veterinario = veterinarios.FirstOrDefault(v => v.IdVeterinario == cita.IdVeterinario);
                    tabla.AddCell(cita.IdCita.ToString());
                    tabla.AddCell(mascota?.Nombre ?? "Desconocida");
                    tabla.AddCell(cita.FechaInicio.ToString("dd/MM/yyyy HH:mm"));
                    tabla.AddCell(cita.Estado.ToString());
                    tabla.AddCell(cita.IdServicio.ToString());
                    tabla.AddCell(veterinario?.Nombre ?? "Desconocido");
                }

                documento.Add(tabla);

                if (citas.Count == 0)
                {
                    documento.Add(new Paragraph("No hay citas para los filtros seleccionados."));
                }

                documento.Close();
                return flujo.ToArray();
            }
        }
    }
}