using System.Threading.Tasks;
using Kentico.Content.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Kentico.PageBuilder.Web.Mvc.PageTemplates;
using Kentico.Xperience.Boilerplate1.Features.LandingPages;
using Kickstart;
using Microsoft.AspNetCore.Mvc;

[assembly: RegisterWebPageRoute(contentTypeName:LandingPage.CONTENT_TYPE_NAME,
    controllerType:typeof(LandingPageController))]

namespace Kentico.Xperience.Boilerplate1.Features.LandingPages;

public class LandingPageController : Controller
{
    private readonly IContentRetriever _contentRetriever;
    public LandingPageController(IContentRetriever contentRetriever)
    {
        _contentRetriever = contentRetriever;
    }
    // GET
    public async Task<IActionResult> Index()
    {
        var parameters = new RetrieveCurrentPageParameters()
        {
            LinkedItemsMaxLevel = 1,
        };
        var page = await _contentRetriever.RetrieveCurrentPage<LandingPage>(parameters);
        var model = LandingPageViewModel.GetViewModel(page);
        return new TemplateResult(model);
    }
}