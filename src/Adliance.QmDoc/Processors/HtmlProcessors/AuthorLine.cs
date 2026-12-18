using System.Net;
using System.Text.RegularExpressions;

namespace Adliance.QmDoc.Processors.HtmlProcessors;

public class AuthorLine(string? author) : IHtmlProcessor
{
    public HtmlProcessorResult Apply(string html)
    {
        if (!string.IsNullOrWhiteSpace(author))
        {
            var authorSnippet = $"<div class=\"document-author\"><span class=\"name\">{WebUtility.HtmlEncode(author)}</span></div>";
            html = authorSnippet + html;
            return new HtmlProcessorResult(html);
        }

        var result = html;

        foreach (Match? match in Regex.Matches(html, @"<h4.*?>(.*?) \| (.*?) \| (.*?)</h4>", RegexOptions.Multiline | RegexOptions.IgnoreCase))
        {
            if (match == null)
            {
                continue;
            }

            var authorSnippet = $"<div class=\"document-author\">" +
                                $"<span class=\"name\">{match.Groups[1].Value}</span>, <span class=\"company\">{match.Groups[2].Value}</span><br />" +
                                $"<span class=\"email\"><a href=\"mailto:{match.Groups[3].Value}\">{match.Groups[3].Value}</a></span>" +
                                "</div>";
            result = result.Replace(match.Value, authorSnippet);
        }

        return new HtmlProcessorResult(result);
    }
}
