using Gaia.Services;

namespace Cromwell.Models;

public sealed record CromwellSettings : ObjectStorageValue<CromwellSettings>
{
    public string GeneralKey { get; set; } = DefaultGeneralKey;

    private static readonly string DefaultGeneralKey = Guid.NewGuid().ToString().ToUpper();
}
