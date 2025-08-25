

using Kentico.PageBuilder.Web.Mvc.PageTemplates;
using Kentico.Xperience.Boilerplate1.Features.LandingPages;
using Kickstart;

[assembly:RegisterPageTemplate(identifier:LandingPagePageTemplate.IDENTIFIER,
name:"Landing page content type template",
customViewName:"~/Features/LandingPages/LandingPagePageTemplate.cshtml",
ContentTypeNames = [LandingPage.CONTENT_TYPE_NAME],
IconClass = "xp-market")]
namespace Kentico.Xperience.Boilerplate1.Features.LandingPages;

public class LandingPagePageTemplate
{
    public const string IDENTIFIER = "Kickstart.LandingPagePageTemplate";
}