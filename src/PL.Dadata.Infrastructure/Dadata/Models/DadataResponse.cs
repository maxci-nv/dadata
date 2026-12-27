namespace PL.Dadata.Infrastructure.Dadata.Models;

internal sealed class DadataResponse<T>
{
    public List<T>? Suggestions { get; set; }
}
