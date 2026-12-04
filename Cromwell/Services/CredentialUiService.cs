using Gaia.Models;
using Inanna.Services;
using Turtle.Contract.Models;
using Turtle.Contract.Services;

namespace Cromwell.Services;

public interface ICredentialUiService
    : IUiService<TurtleGetRequest, TurtlePostRequest, TurtleGetResponse, TurtlePostResponse>;

public sealed class CredentialUiService(
    ICredentialHttpService credentialHttpService,
    ICredentialDbService dbService,
    ICredentialUiCache uiCache,
    INavigator navigator,
    string serviceName,
    IStatusBarService statusBarService,
    IInannaViewModelFactory factory
)
    : UiService<
        TurtleGetRequest,
        TurtlePostRequest,
        TurtleGetResponse,
        TurtlePostResponse,
        ICredentialHttpService,
        ICredentialDbService,
        ICredentialUiCache
    >(credentialHttpService, dbService, uiCache, navigator, serviceName, statusBarService, factory),
        ICredentialUiService
{
    protected override async ValueTask<Result> RefreshServiceCore(CancellationToken ct)
    {
        var request = new TurtleGetRequest
        {
            IsGetBookmarks = true,
            IsGetRoots = true,
            IsGetSelectors = true,
        };

        var result = await DbService.GetAsync(request, ct);

        if (!result.TryGet(out var response, out var error))
        {
            return error;
        }
        await UiCache.UpdateAsync(response, ct);

        return Result.Ok;
    }
}
