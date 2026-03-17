using Microsoft.Maui.Controls;
using System;
#if WINDOWS
using Microsoft.UI;
using Microsoft.UI.Windowing;
using WinRT.Interop;
#endif

namespace StudentPicker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();

            Microsoft.Maui.Handlers.WindowHandler.Mapper.AppendToMapping("CustomTitleBar", (handler, view) =>
            {
                #if WINDOWS
                    var nativeWindow = handler.PlatformView;
                    nativeWindow.Activate();
                    IntPtr windowHandle = WindowNative.GetWindowHandle(nativeWindow);
                    WindowId windowId = Win32Interop.GetWindowIdFromWindow(windowHandle);
                    AppWindow appWindow = AppWindow.GetFromWindowId(windowId);
                
                    if (appWindow != null && appWindow.TitleBar != null)
                    {
                        var titleBar = appWindow.TitleBar;
                        
                        var limeColor = global::Windows.UI.Color.FromArgb(255, 66, 245, 81);
                
                        titleBar.BackgroundColor = limeColor;
                        titleBar.ButtonBackgroundColor = limeColor;
                        
                        titleBar.InactiveBackgroundColor = limeColor;
                        titleBar.ButtonInactiveBackgroundColor = limeColor;
                
                        titleBar.ForegroundColor = Microsoft.UI.Colors.Black;
                        titleBar.ButtonForegroundColor = Microsoft.UI.Colors.Black;
                        
                        titleBar.ButtonHoverBackgroundColor = global::Windows.UI.Color.FromArgb(50, 0, 0, 0);
                        titleBar.ButtonHoverForegroundColor = Microsoft.UI.Colors.Black;
                        
                        titleBar.ExtendsContentIntoTitleBar = false; 
                    }
                
                    if (appWindow != null && appWindow.TitleBar != null)
                    {
                        var titleBar = appWindow.TitleBar;
                        
                        titleBar.IconShowOptions = (Microsoft.UI.Windowing.IconShowOptions)1; 
                        
                        appWindow.Title = "Bingo Ucznia";
                    }
                #endif
            });
        }
    }
}
