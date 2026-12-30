using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

public sealed class DraftTemplate : Entity
{
    private DraftTemplate() { }
    private DraftTemplate(string name, DraftCategory category, string content, string languageCode)
    {
        Name = name;
        Category = category;
        Content = content;
        LanguageCode = languageCode;
    }
    public string Name { get; private set; } = string.Empty;
    public DraftCategory Category { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public string LanguageCode { get; private set; } = "en";

    public static DraftTemplate Create(string name, DraftCategory category, string content, string languageCode = "en")
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("A template name is required.");
        if (string.IsNullOrWhiteSpace(content)) throw new DomainException("Template content is required.");
        return new DraftTemplate(name.Trim(), category, content, string.IsNullOrWhiteSpace(languageCode) ? "en" : languageCode.Trim());
    }
}
