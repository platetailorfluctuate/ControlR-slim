global using Xunit;

#if IS_WINDOWS
global using ControlR.DesktopClient.Windows;
#elif IS_LINUX
global using ControlR.DesktopClient.Linux;
#endif