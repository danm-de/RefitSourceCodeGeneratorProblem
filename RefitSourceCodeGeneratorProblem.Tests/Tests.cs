using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace RefitSourceCodeGeneratorProblem.Tests;

[TestFixture]
public class If_I_want_to_use_an_internal_class
{
    [Test]
    public void It_should_work_since_I_have_enabled_InternalsVisibleTo() =>
        Assert.DoesNotThrow(() => _ = new SomeInternalClass { SomeProperty = "Hello" });
}

[TestFixture]
public class When_I_create_an_API_client_using_Refit
{
    private readonly ServiceCollection _serviceCollection = new();

    [Test]
    public void It_should_work() =>
        Assert.DoesNotThrow(() => _serviceCollection.RegisterApiClient(_ => new RefitSettings()));
}