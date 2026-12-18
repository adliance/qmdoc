using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Adliance.QmDoc.Processors.MarkdownProcessors;
using Markdig;
using Markdig.Extensions.Yaml;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Adliance.QmDoc.Processors;

public class Frontmatter
{
    public string? Title { get; set; }
    public string? Theme { get; set; }
    public string? Author { get; set; }
    public int? PdfWidth { get; set; }
    public int? PdfHeight { get; set; }
    public double? PdfScale { get; set; }
    public int? PdfTimeoutSeconds { get; set; }
    public bool? EnableHeader { get; set; }
    public bool? EnableFooter { get; set; }
    public bool? EnableHeaderNumbering { get; set; }
    public bool? EnableDocumentTitle { get; set; }

    /// <summary>
    /// Optional text (eg. "Internal Draft - do not publish") that is stamped diagonally over every page of the PDF.
    /// </summary>
    public string? Watermark { get; set; }

    /// <summary>
    /// Culture (eg. "de-AT" or "en-US") used to parse and format numbers in calculations, default is "de-DE".
    /// </summary>
    public string? Culture { get; set; }

    /// <summary>
    /// All key/value pairs found in the frontmatter (including the ones already exposed as typed properties above),
    /// usable as {{KEY}} placeholders in the document.
    /// </summary>
    public IReadOnlyDictionary<string, string> Custom { get; set; } = new Dictionary<string, string>();

    public string MarkdownWithoutFrontmatter = "";
}

public static partial class FrontmatterParser
{
    [GeneratedRegex(@"\A---[ \t]*\r?\n(?:[ \t]*\r?\n)*---[ \t]*(?:\r?\n|\z)")]
    private static partial Regex EmptyFrontmatterRegex();

    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    private static readonly IDeserializer RawDeserializer = new DeserializerBuilder().Build();

    public static Frontmatter Parse(MarkdownProcessorContext markdownContext)
    {
        var markdown = markdownContext.SourceMarkdown;
        var document = Markdown.Parse(markdown, markdownContext.Pipeline);
        var block = document.OfType<YamlFrontMatterBlock>().FirstOrDefault();

        if (block == null)
        {
            // Markdig doesn't recognize an empty frontmatter, which would otherwise end up as two page breaks
            var emptyFrontmatter = EmptyFrontmatterRegex().Match(markdown);
            return new Frontmatter
            {
                MarkdownWithoutFrontmatter = emptyFrontmatter.Success ? markdown[emptyFrontmatter.Length..].TrimStart('\n') : markdown,
                Theme = null
            };
        }

        var sb = new StringBuilder();
        for (var i = 0; i < block.Lines.Count; i++)
        {
            sb.AppendLine(block.Lines.Lines[i].ToString());
        }

        var yaml = sb.ToString();
        var markdownAfterFrontmatter = RemoveRestOfLine(markdown[(block.Span.End + 1)..]).TrimStart('\n');

        var raw = RawDeserializer.Deserialize<object?>(yaml);
        // only blank lines or comments
        if (raw == null)
        {
            return new Frontmatter { MarkdownWithoutFrontmatter = markdownAfterFrontmatter };
        }
        // a document that starts with "---\nText\n---" looks like a frontmatter to Markdig, but it's text between two page breaks
        if (raw is not IDictionary)
        {
            return new Frontmatter { MarkdownWithoutFrontmatter = markdown };
        }

        var result = Deserializer.Deserialize<Frontmatter>(yaml);
        result.Custom = ParseAllValues(yaml);
        result.MarkdownWithoutFrontmatter = markdownAfterFrontmatter;
        return result;
    }

    /// <summary>
    /// Removes whitespace after the closing "---" of the frontmatter.
    /// </summary>
    private static string RemoveRestOfLine(string markdown)
    {
        var newline = markdown.IndexOf('\n');
        var restOfLine = newline < 0 ? markdown : markdown[..newline];
        if (!string.IsNullOrWhiteSpace(restOfLine))
        {
            return markdown;
        }

        return newline < 0 ? "" : markdown[(newline + 1)..];
    }

    private static IReadOnlyDictionary<string, string> ParseAllValues(string yaml)
    {
        var raw = RawDeserializer.Deserialize<Dictionary<string, object?>>(yaml) ?? new Dictionary<string, object?>();
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (key, value) in raw)
        {
            if (value is IEnumerable && value is not string)
            {
                continue; // skip lists/nested mappings, only scalars are supported as placeholders
            }

            result[key] = value?.ToString() ?? ""; // empty values (eg. "watermark:") are deserialized as null
        }

        return result;
    }
}
