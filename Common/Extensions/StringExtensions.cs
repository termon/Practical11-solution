


using Markdig;

namespace Common.Extensions;

public static class StringExtensions
{
    public static string ParseMarkdown(this string markdown) {
        var pipeline = new MarkdownPipelineBuilder()
                    .UseAdvancedExtensions()
                    .DisableHtml()
                    .Build();
        var html =  Markdown.ToHtml(markdown, pipeline);
        return html;
    }
}