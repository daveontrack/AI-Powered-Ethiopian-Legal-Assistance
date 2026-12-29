namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// Input data for one article when a source version is added.
/// </summary>
/// <param name="ArticleNumber">Article number, for example <c>Article 5</c>.</param>
/// <param name="Heading">Optional article heading.</param>
/// <param name="Content">Article text. Required.</param>
/// <param name="Sequence">1-based order inside the version.</param>
public sealed record LegalArticleDraft(string ArticleNumber, string? Heading, string Content, int Sequence);
