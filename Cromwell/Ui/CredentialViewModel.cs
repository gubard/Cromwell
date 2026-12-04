using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.Input;
using Cromwell.Models;
using Cromwell.Services;
using FluentIcons.Common;
using Gaia.Helpers;
using Gaia.Models;
using Gaia.Services;
using Inanna.Helpers;
using Inanna.Models;
using Inanna.Services;

namespace Cromwell.Ui;

public sealed partial class CredentialViewModel
    : MultiCredentialsViewModelBase,
        IHeader,
        IRefresh,
        IInit,
        ISave,
        ICredentialListViewModel
{
    public CredentialViewModel(
        ICredentialUiService credentialUiService,
        IDialogService dialogService,
        IStringFormater stringFormater,
        IAppResourceService appResourceService,
        CredentialNotify credential,
        ICromwellViewModelFactory factory,
        InannaCommands inannaCommands,
        CromwellCommands cromwellCommands,
        ViewModelServices services
    )
        : base(
            credentialUiService,
            dialogService,
            stringFormater,
            appResourceService,
            services,
            factory
        )
    {
        _dialogService = dialogService;
        Credential = credential;
        InannaCommands = inannaCommands;
        CromwellCommands = cromwellCommands;

        Header = factory.CreateCredentialHeader(
            credential,
            new AvaloniaList<InannaCommand>
            {
                new(
                    ShowMultiEditCommand,
                    null,
                    appResourceService.GetResource<string>("Lang.Edit"),
                    Symbol.Edit
                ),
                new(
                    ShowMultiDeleteCommand,
                    null,
                    appResourceService.GetResource<string>("Lang.Delete"),
                    Symbol.Delete,
                    ButtonType.Danger
                ),
            }
        );
    }

    public CredentialNotify Credential { get; }
    public CredentialHeaderViewModel Header { get; }
    public InannaCommands InannaCommands { get; }
    public CromwellCommands CromwellCommands { get; }
    object IHeader.Header => Header;

    public ConfiguredValueTaskAwaitable InitAsync(CancellationToken ct)
    {
        Selected.PropertyChanged += SelectedCredentialsPropertyChanged;

        return RefreshAsync(ct);
    }

    public ConfiguredValueTaskAwaitable RefreshAsync(CancellationToken ct)
    {
        return WrapCommandAsync(
            () =>
                CredentialUiService
                    .GetAsync(
                        new() { GetChildrenIds = [Credential.Id], GetParentsIds = [Credential.Id] },
                        ct
                    )
                    .ToResultAsync(),
            ct
        );
    }

    private readonly IDialogService _dialogService;

    private void SelectedCredentialsPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(Selected.Count))
        {
            return;
        }

        if (Selected.Count == 0)
        {
            foreach (var headerCommand in Header.MultiAdaptiveButtons.Commands)
            {
                headerCommand.IsEnable = false;
            }
        }
        else
        {
            foreach (var headerCommand in Header.MultiAdaptiveButtons.Commands)
            {
                headerCommand.IsEnable = true;
            }
        }
    }

    [RelayCommand]
    private async Task ShowCreateViewAsync(CancellationToken ct)
    {
        var credential = Factory.CreateCredentialParameters(ValidationMode.ValidateAll, false);

        await WrapCommandAsync(
            () =>
                DialogService.ShowMessageBoxAsync(
                    StringFormater
                        .Format(
                            AppResourceService.GetResource<string>("Lang.CreatingNewItem"),
                            AppResourceService.GetResource<string>("Lang.Credential")
                        )
                        .DispatchToDialogHeader(),
                    credential,
                    ct,
                    new DialogButton(
                        AppResourceService.GetResource<string>("Lang.Create"),
                        CreateCommand,
                        credential,
                        DialogButtonType.Primary
                    ),
                    _dialogService.CancelButton
                ),
            ct
        );
    }

    [RelayCommand]
    private async Task CreateAsync(CredentialParametersViewModel parameters, CancellationToken ct)
    {
        await WrapCommandAsync(() => CreateCore(parameters, ct).ConfigureAwait(false), ct);
    }

    private async ValueTask<Result> CreateCore(
        CredentialParametersViewModel parameters,
        CancellationToken ct
    )
    {
        parameters.StartExecute();

        if (parameters.HasErrors)
        {
            return Result.Ok;
        }

        var credential = parameters.CreateCredential(Guid.NewGuid(), Credential.Id);
        await DialogService.CloseMessageBoxAsync(ct);

        return await CredentialUiService
            .PostAsync(Guid.NewGuid(), new() { CreateCredentials = [credential] }, ct)
            .ToResultAsync();
    }

    public ConfiguredValueTaskAwaitable SaveAsync(CancellationToken ct)
    {
        Selected.PropertyChanged -= SelectedCredentialsPropertyChanged;

        return TaskHelper.ConfiguredCompletedTask;
    }
}
