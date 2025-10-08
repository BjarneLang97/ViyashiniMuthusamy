using TinyUrlProject.Models;

namespace TinyUrlProject.Services
{
    public interface ITinyUrlService
    {
        string AddTinyUrlInDB(string url);

        string RedirectToOriginalPage(string urlCode);

        bool DeleteTinyUrlInDB(string urlCode);

        List<Tinyurldetail> GetTinyUrlDetails();
    }
}