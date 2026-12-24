using System.Net.Http.Json;

namespace SolutionToken.PanelToken.Services.ServiceCategoryToken;

internal sealed class UpdateItemNameClient(HttpClient client) : IUpdateItemName
{
    public async Task UpdateAsync(KeyTypeToken key, UpdateItemNameRequest dto, CancellationToken cancellationToken)
    {
        var response = await client.PutAsJsonAsync($"api/ResourceRouteToken/{key}", dto, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
