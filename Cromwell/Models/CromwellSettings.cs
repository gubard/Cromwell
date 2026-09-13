using Gaia.Services;

namespace Cromwell.Models;

public sealed record CromwellSettings
    : ObjectStorageValue<CromwellSettings>,
        IStaticFactory<CromwellSettings>
{
    public string GeneralKey { get; set; } = DefaultGeneralKey;

    public static CromwellSettings Create()
    {
        return new() { GeneralKey = DefaultGeneralKey };
    }

    private static readonly string DefaultGeneralKey = Guid.NewGuid().ToString().ToUpper();
}
