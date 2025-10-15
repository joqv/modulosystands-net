using QuestPDF.Fluent;

namespace WebAPI_MyS.Controllers
{
    public interface IGeneradorPDF
    {
        Document GeneratePdfQuest();
    }
}
