using Refit;

namespace RefitSourceCodeGeneratorProblem;

public interface IApiClient
{
    [Get("/search/person?id={id}")]
    Task<string> GetPersonName([AliasAs("id")] int id);
}