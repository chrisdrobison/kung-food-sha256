using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;

namespace KungFood.Web.Tests;

internal sealed class ExtraEndpoints : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        next(app);
        var routes = (IEndpointRouteBuilder)app.Properties["__EndpointRouteBuilder"]!;
        routes.MapGet("/api/recipes", () => "recipes");
        routes.MapGet("/api/open", () => "open").AllowAnonymous();
    };
}
