using ControlR.DesktopClient.Common.ViewModels;
using ControlR.Libraries.Viewer.Common.Options;
using ControlR.Viewer.Avalonia.Services.Navigation;

namespace ControlR.DesktopClient.ViewModels;

public interface IRemoteViewerViewModel : IViewModelBase
{
  ViewerPage ActivePage { get; set; }
  IRelayCommand ConnectCommand { get; }
  string DeviceIdText { get; set; }
  IRelayCommand DisconnectCommand { get; }
  bool IsLoginVisible { get; }
  bool IsViewerVisible { get; }
  string PersonalAccessToken { get; set; }
  string ServerUrl { get; set; }
  string StatusMessage { get; }
  ControlrViewerOptions ViewerOptions { get; }
}

/// <summary>
///   Hosts an embedded <c>ControlrViewer</c> control so the universal client can
///   initiate outgoing remote-control sessions against another device. Connection
///   parameters (server URL, device id, personal access token) are entered manually;
///   an "ID + temporary password" pairing flow is intentionally out of scope for the
///   current skeleton.
/// </summary>
public partial class RemoteViewerViewModel : ViewModelBase<RemoteViewerView>, IRemoteViewerViewModel
{
  [ObservableProperty]
  private ViewerPage _activePage = ViewerPage.RemoteControl;

  [ObservableProperty]
  private string _deviceIdText = string.Empty;

  [ObservableProperty]
  [NotifyPropertyChangedFor(nameof(IsLoginVisible))]
  private bool _isViewerVisible;

  [ObservableProperty]
  private string _personalAccessToken = string.Empty;

  [ObservableProperty]
  private string _serverUrl = string.Empty;

  [ObservableProperty]
  private string _statusMessage = string.Empty;

  public bool IsLoginVisible => !IsViewerVisible;

  public ControlrViewerOptions ViewerOptions { get; } = new()
  {
    AuthenticationMethod = ViewerAuthenticationMethod.PersonalAccessToken,
    BaseUrl = new Uri("https://localhost"),
    DeviceId = Guid.Empty,
    PersonalAccessToken = null
  };

  [RelayCommand]
  private void Connect()
  {
    if (!Uri.TryCreate(ServerUrl?.Trim(), UriKind.Absolute, out var baseUrl))
    {
      StatusMessage = Localization.RemoteViewerInvalidServerUrl;
      return;
    }

    if (!Guid.TryParse(DeviceIdText?.Trim(), out var deviceId) || deviceId == Guid.Empty)
    {
      StatusMessage = Localization.RemoteViewerInvalidDeviceId;
      return;
    }

    var token = PersonalAccessToken?.Trim();
    if (string.IsNullOrWhiteSpace(token))
    {
      StatusMessage = Localization.RemoteViewerMissingToken;
      return;
    }

    ViewerOptions.BaseUrl = baseUrl;
    ViewerOptions.DeviceId = deviceId;
    ViewerOptions.AuthenticationMethod = ViewerAuthenticationMethod.PersonalAccessToken;
    ViewerOptions.PersonalAccessToken = token;

    ActivePage = ViewerPage.RemoteControl;
    StatusMessage = string.Empty;
    IsViewerVisible = true;
  }

  [RelayCommand]
  private void Disconnect()
  {
    IsViewerVisible = false;
    ViewerOptions.PersonalAccessToken = null;
    StatusMessage = string.Empty;
  }
}
