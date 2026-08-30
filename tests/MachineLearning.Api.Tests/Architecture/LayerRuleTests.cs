using System.Reflection;
using MachineLearning.Api.Domain;
using NetArchTest.Rules;
using Xunit;

namespace MachineLearning.Api.Tests.Architecture;

public sealed class LayerRuleTests
{
    private const string DomainNamespace = "MachineLearning.Api.Domain";
    private const string FeaturesNamespace = "MachineLearning.Api.Features";
    private const string SharedNamespace = "MachineLearning.Api.Shared";

    private static readonly Assembly ApiAssembly = typeof(FaceVerdict).Assembly;

    [Fact]
    public void Domain_DoesNotDependOnOtherBoundaries()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace(DomainNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(FeaturesNamespace, SharedNamespace)
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Domain_DoesNotDependOnFrameworks()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace(DomainNamespace)
            .ShouldNot()
            .HaveDependencyOnAny("Microsoft.AspNetCore", "Microsoft.ML", "MediatR", "FluentValidation")
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Shared_DoesNotDependOnFeatures()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace(SharedNamespace)
            .ShouldNot()
            .HaveDependencyOn(FeaturesNamespace)
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Handlers_AreNotPublic()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .HaveNameEndingWith("Handler")
            .Should()
            .NotBePublic()
            .GetResult();

        AssertSuccessful(result);
    }

    private static void AssertSuccessful(TestResult result) =>
        Assert.True(
            result.IsSuccessful,
            string.Join(", ", result.FailingTypeNames ?? []));
}
