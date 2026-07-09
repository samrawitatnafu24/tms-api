using System.Collections.Generic;

namespace TmsApi.Dtos; // Fixed namespace

public class LinkDto
{
    public string Rel { get; set; } = string.Empty;
    public string Href { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;

    public LinkDto(string rel, string href, string method)
    {
        Rel = rel;
        Href = href;
        Method = method;
    }
}
