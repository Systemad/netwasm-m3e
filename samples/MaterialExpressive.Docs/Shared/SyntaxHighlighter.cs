using System;
using System.Collections.Generic;
using NetWasm.UI;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Docs.Shared;

/// <summary>
/// Zero-JS pure C# syntax highlighter for <c>.nwui</c> / HTML / Razor markup and <c>dotnet nwui</c> shell commands,
/// styled exclusively with <c>--m3-*</c> dynamic theme tokens.
/// </summary>
public static class SyntaxHighlighter
{
    private const string TagClass = "font-semibold text-m3-primary";
    private const string AttrClass = "text-m3-tertiary";
    private const string StringClass = "text-m3-secondary";
    private const string ExprClass = "text-m3-primary";
    private const string PunctClass = "text-m3-on-surface-variant";
    private const string CommentClass = "italic text-m3-on-surface-variant";

    public static Node Highlight(string? source)
    {
        if (string.IsNullOrEmpty(source)) return Text("");
        var s = source!;
        var trimmed = s.TrimStart();
        if (!trimmed.Contains('<') && (trimmed.StartsWith("dotnet ", StringComparison.Ordinal) || trimmed.StartsWith("# ", StringComparison.Ordinal)))
        {
            return HighlightShell(s);
        }

        return HighlightMarkup(s);
    }

    private static Node HighlightShell(string s)
    {
        var nodes = new List<Content>();
        var i = 0;
        var lineStart = true;

        while (i < s.Length)
        {
            if (s[i] == '\n' || s[i] == '\r')
            {
                var start = i;
                while (i < s.Length && (s[i] == '\n' || s[i] == '\r')) i++;
                nodes.Add(Text(s.Substring(start, i - start)));
                lineStart = true;
                continue;
            }

            if (char.IsWhiteSpace(s[i]))
            {
                var start = i;
                while (i < s.Length && char.IsWhiteSpace(s[i]) && s[i] != '\n' && s[i] != '\r') i++;
                nodes.Add(Text(s.Substring(start, i - start)));
                continue;
            }

            if (lineStart && s[i] == '#')
            {
                var start = i;
                while (i < s.Length && s[i] != '\n' && s[i] != '\r') i++;
                nodes.Add(Span(Class(CommentClass), s.Substring(start, i - start)));
                lineStart = false;
                continue;
            }

            var tokStart = i;
            while (i < s.Length && !char.IsWhiteSpace(s[i])) i++;
            var tok = s.Substring(tokStart, i - tokStart);

            if (lineStart || tok is "dotnet" or "nwui" or "add" or "registry" or "init" or "build" or "run" or "tool" or "restore")
            {
                nodes.Add(Span(Class(TagClass), tok));
            }
            else if (tok.StartsWith("-", StringComparison.Ordinal))
            {
                nodes.Add(Span(Class(StringClass), tok));
            }
            else if (tok.StartsWith("@", StringComparison.Ordinal) || tok.StartsWith("http", StringComparison.Ordinal))
            {
                nodes.Add(Span(Class(AttrClass), tok));
            }
            else
            {
                nodes.Add(Text(tok));
            }

            lineStart = false;
        }

        return Span(Spread([.. nodes]));
    }

    private static Node HighlightMarkup(string s)
    {
        var nodes = new List<Content>();
        var i = 0;
        var len = s.Length;

        while (i < len)
        {
            // Razor comment @* ... *@
            if (s[i] == '@' && i + 1 < len && s[i + 1] == '*')
            {
                var end = s.IndexOf("*@", i + 2, StringComparison.Ordinal);
                var stop = end < 0 ? len : end + 2;
                nodes.Add(Span(Class(CommentClass), s.Substring(i, stop - i)));
                i = stop;
                continue;
            }

            // HTML comment <!-- ... -->
            if (s[i] == '<' && i + 3 < len && s[i + 1] == '!' && s[i + 2] == '-' && s[i + 3] == '-')
            {
                var end = s.IndexOf("-->", i + 4, StringComparison.Ordinal);
                var stop = end < 0 ? len : end + 3;
                nodes.Add(Span(Class(CommentClass), s.Substring(i, stop - i)));
                i = stop;
                continue;
            }

            // Razor directive or inline expression @(...) / @ident
            if (s[i] == '@')
            {
                var start = i;
                i++;
                if (i < len && s[i] == '(')
                {
                    var depth = 1;
                    i++;
                    while (i < len && depth > 0)
                    {
                        if (s[i] == '(') depth++;
                        else if (s[i] == ')') depth--;
                        i++;
                    }
                    nodes.Add(Span(Class(ExprClass), s.Substring(start, i - start)));
                    continue;
                }

                while (i < len && (char.IsLetterOrDigit(s[i]) || s[i] == '_' || s[i] == '.')) i++;
                var expr = s.Substring(start, i - start);
                var cls = expr is "@if" or "@else" or "@foreach" or "@code" or "@prop" or "@using" or "@namespace" or "@render"
                    ? TagClass
                    : ExprClass;
                nodes.Add(Span(Class(cls), expr));
                continue;
            }

            // Opening or closing tag <Tag ...>
            if (s[i] == '<' && i + 1 < len && (char.IsLetter(s[i + 1]) || s[i + 1] == '/'))
            {
                var openEnd = s[i + 1] == '/' ? i + 2 : i + 1;
                nodes.Add(Span(Class(PunctClass), s.Substring(i, openEnd - i)));
                i = openEnd;

                // Tag name
                var nameStart = i;
                while (i < len && (char.IsLetterOrDigit(s[i]) || s[i] == '-' || s[i] == '_' || s[i] == '.')) i++;
                if (i > nameStart)
                {
                    nodes.Add(Span(Class(TagClass), s.Substring(nameStart, i - nameStart)));
                }

                // Attributes until '>' or '/>'
                while (i < len)
                {
                    if (s[i] == '>')
                    {
                        nodes.Add(Span(Class(PunctClass), ">"));
                        i++;
                        break;
                    }

                    if (s[i] == '/' && i + 1 < len && s[i + 1] == '>')
                    {
                        nodes.Add(Span(Class(PunctClass), "/>"));
                        i += 2;
                        break;
                    }

                    if (char.IsWhiteSpace(s[i]))
                    {
                        var wsStart = i;
                        while (i < len && char.IsWhiteSpace(s[i])) i++;
                        nodes.Add(Text(s.Substring(wsStart, i - wsStart)));
                        continue;
                    }

                    // Attribute name (including @onclick, @ref, aria-*, data-*)
                    var attrStart = i;
                    while (i < len && !char.IsWhiteSpace(s[i]) && s[i] != '=' && s[i] != '>' && !(s[i] == '/' && i + 1 < len && s[i + 1] == '>')) i++;
                    if (i > attrStart)
                    {
                        var attrName = s.Substring(attrStart, i - attrStart);
                        nodes.Add(Span(Class(attrName.StartsWith("@", StringComparison.Ordinal) ? ExprClass : AttrClass), attrName));
                    }

                    // Optional = and quoted value
                    while (i < len && char.IsWhiteSpace(s[i]))
                    {
                        nodes.Add(Text(s[i].ToString()));
                        i++;
                    }

                    if (i < len && s[i] == '=')
                    {
                        nodes.Add(Span(Class(PunctClass), "="));
                        i++;

                        while (i < len && char.IsWhiteSpace(s[i]))
                        {
                            nodes.Add(Text(s[i].ToString()));
                            i++;
                        }

                        if (i < len && (s[i] == '"' || s[i] == '\''))
                        {
                            var quote = s[i];
                            var valStart = i;
                            i++;
                            while (i < len && s[i] != quote) i++;
                            if (i < len) i++;
                            var rawVal = s.Substring(valStart, i - valStart);
                            var isExprVal = rawVal.Length > 2 && rawVal[1] == '@';
                            nodes.Add(Span(Class(isExprVal ? ExprClass : StringClass), rawVal));
                        }
                    }
                }

                continue;
            }

            // Plain text run
            var textStart = i;
            i++;
            while (i < len && s[i] != '<' && s[i] != '@') i++;
            nodes.Add(Text(s.Substring(textStart, i - textStart)));
        }

        return Span(Spread([.. nodes]));
    }
}
