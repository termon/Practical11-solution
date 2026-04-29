using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Common.TagHelpers;

[HtmlTargetElement("a", Attributes = "asp-nav-active")]
public class NavLinkTagHelper : TagHelper
{
    private readonly IUrlHelperFactory _urlHelperFactory;

    public NavLinkTagHelper(IUrlHelperFactory urlHelperFactory)
    {
        _urlHelperFactory = urlHelperFactory;
    }

    [HtmlAttributeName("asp-controller")]
    public string? Controller { get; set; }

    [HtmlAttributeName("asp-action")]
    public string? Action { get; set; }

    [HtmlAttributeName("asp-nav-active")]
    public string ActiveClass { get; set; } = "nav-active";

    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = default!;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var routeValues = ViewContext.RouteData.Values;

        var currentController = routeValues["controller"]?.ToString();
        var currentAction = routeValues["action"]?.ToString();

        var controllerMatch = string.Equals(
            Controller ?? currentController,
            currentController,
            StringComparison.OrdinalIgnoreCase);

        var actionMatch = string.Equals(
            Action ?? currentAction,
            currentAction,
            StringComparison.OrdinalIgnoreCase);

        if (controllerMatch && actionMatch)
        {
            if (output.Attributes.TryGetAttribute("class", out var classAttr))
            {
                output.Attributes.SetAttribute(
                    "class",
                    $"{classAttr.Value} {ActiveClass}");
            }
            else
            {
                output.Attributes.SetAttribute("class", ActiveClass);
            }
        }
    }
}
