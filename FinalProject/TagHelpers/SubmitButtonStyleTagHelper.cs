using Microsoft.AspNetCore.Razor.TagHelpers;

namespace FinalProject.TagHelpers;

[HtmlTargetElement("button", Attributes = "btn-style")]
public class SubmitButtonStyleTagHelper : TagHelper
{

    [HtmlAttributeName("btn-style")] 
    public string Style { get; set; } = "primary";
    
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.SetAttribute("type", "submit");
        string newClass = $"btn btn-{Style}";
        output.Attributes.SetAttribute("class", newClass);
    }
}