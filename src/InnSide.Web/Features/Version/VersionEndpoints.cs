using System.Reflection;
using InnSide.Contracts;

namespace InnSide.Web.Features.Version;

public static class VersionEndpoints
{
    public static IEndpointRouteBuilder MapVersionEndpoints(this IEndpointRouteBuilder app)
    {
        var version = app.MapGroup(ApiRoutes.Version).AllowAnonymous().WithTags("Version");
        version.MapGet("/", GetVersionAsync);

        return app;
    }

    private static Task<VersionDto> GetVersionAsync(CancellationToken cancellationToken)
    {
        var versionInfo = typeof(Program).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
        var versionNumberOrHash = versionInfo?.InformationalVersion?.Contains('+') == true 
            ? versionInfo?.InformationalVersion?.Split('+').LastOrDefault() 
            : versionInfo?.InformationalVersion;
        return Task.FromResult(new VersionDto(versionNumberOrHash));
    }
}
