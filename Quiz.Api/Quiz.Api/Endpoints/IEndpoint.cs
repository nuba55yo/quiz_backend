using Microsoft.AspNetCore.Routing;

namespace Quiz.Api.Endpoints;

public interface IEndpoint
{
    void Map(IEndpointRouteBuilder app);
}
