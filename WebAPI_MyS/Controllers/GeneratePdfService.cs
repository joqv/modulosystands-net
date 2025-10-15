using MyS.BusinessLogic.Logic;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace WebAPI_MyS.Controllers
{
    public class GeneratePdfService : IGeneradorPDF
    {
        private readonly ClienteLogic clienteBL;

        public GeneratePdfService(ClienteLogic clienteLogic)
        {
            clienteBL = clienteLogic;
        }

        public Document GeneratePdfQuest()
        {
            var report = Document.Create(
                container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(30);
                        page.Size(PageSizes.A4);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header()
                            .AlignCenter()
                            .Text("REPORTE DE CLIENTES")
                            .SemiBold().FontSize(20).FontColor(Colors.Blue.Darken2);

                        page.Content().Padding(10)
                            .Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(3);

                                });

                                table.Header(header =>
                                {
                                    header.Cell().BorderBottom(1).Padding(5).Text("Id").Bold();
                                    header.Cell().BorderBottom(1).Padding(5).Text("Nombre Cliente").Bold();
                                    header.Cell().BorderBottom(1).Padding(5).Text("País").Bold();
                                    header.Cell().BorderBottom(1).Padding(5).Text("Contacto").Bold();
                                    header.Cell().BorderBottom(1).Padding(5).Text("Telefono").Bold();
                                    header.Cell().BorderBottom(1).Padding(5).Text("Correo Electrónico").Bold();
                                });


                                foreach(var cliente in clienteBL.Listar())
                                {
                                    table.Cell().Padding(5).Text(cliente.IdCliente.ToString());
                                    table.Cell().Padding(5).Text(cliente.NombreCliente);
                                    table.Cell().Padding(5).Text(cliente.NombrePais);
                                    table.Cell().Padding(5).Text(cliente.Contacto);
                                    table.Cell().Padding(5).Text(cliente.Telefono);
                                    table.Cell().Padding(5).Text(cliente.Correo);

                                }
                            });


                    });
                } 
                );



            return report;
        }
    }
}
