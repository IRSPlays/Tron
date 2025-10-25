using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System;
using System.Runtime.InteropServices;
using WinRT.Interop;

namespace Tron.App
{
    public sealed partial class MainWindow : Window
    {
        private const int WM_HOTKEY = 0x0312;
        private const int HOTKEY_F9 = 1;
        private const int HOTKEY_CTRL_ALT_T = 2;
        private const int HOTKEY_CTRL_ALT_V = 3;
        private const int HOTKEY_CTRL_ALT_C = 4;

        private IntPtr _hwnd;
        private bool _isPushToTalkActive = false;

        public MainWindow()
        {
            this.InitializeComponent();
            
            _hwnd = WindowNative.GetWindowHandle(this);
            RegisterHotkeys();
            
            // Subscribe to window close to unregister hotkeys
            this.Closed += MainWindow_Closed;
        }

        private void RegisterHotkeys()
        {
            try
            {
                // F9 for push-to-talk
                RegisterHotKey(_hwnd, HOTKEY_F9, 0, 0x78); // VK_F9 = 0x78
                
                // Ctrl+Alt+T for open chat
                RegisterHotKey(_hwnd, HOTKEY_CTRL_ALT_T, 0x0002 | 0x0001, 0x54); // MOD_CONTROL | MOD_ALT, VK_T = 0x54
                
                // Ctrl+Alt+V for toggle vision
                RegisterHotKey(_hwnd, HOTKEY_CTRL_ALT_V, 0x0002 | 0x0001, 0x56); // VK_V = 0x56
                
                // Ctrl+Alt+C for toggle control
                RegisterHotKey(_hwnd, HOTKEY_CTRL_ALT_C, 0x0002 | 0x0001, 0x43); // VK_C = 0x43

                // Hook window proc to receive hotkey messages
                var subclass = new WinProc(HotkeyWndProc);
                SetWindowSubclass(_hwnd, subclass, IntPtr.Zero, IntPtr.Zero);
            }
            catch (Exception ex)
            {
                AddChatMessage($"Failed to register hotkeys: {ex.Message}", isError: true);
            }
        }

        private delegate IntPtr WinProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, IntPtr uIdSubclass, IntPtr dwRefData);

        private IntPtr HotkeyWndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, IntPtr uIdSubclass, IntPtr dwRefData)
        {
            if (msg == WM_HOTKEY)
            {
                int hotkeyId = wParam.ToInt32();
                DispatcherQueue.TryEnqueue(() =>
                {
                    HandleHotkey(hotkeyId);
                });
            }
            return DefSubclassProc(hWnd, msg, wParam, lParam);
        }

        private void HandleHotkey(int hotkeyId)
        {
            switch (hotkeyId)
            {
                case HOTKEY_F9:
                    TogglePushToTalk();
                    break;
                case HOTKEY_CTRL_ALT_T:
                    this.Activate();
                    InputBox.Focus(FocusState.Programmatic);
                    break;
                case HOTKEY_CTRL_ALT_V:
                    ToggleVision();
                    break;
                case HOTKEY_CTRL_ALT_C:
                    ToggleControl();
                    break;
            }
        }

        private void TogglePushToTalk()
        {
            _isPushToTalkActive = !_isPushToTalkActive;
            UpdateMicStatus(_isPushToTalkActive);
            
            if (_isPushToTalkActive)
            {
                AddChatMessage("🎤 Listening...", isSystem: true);
                // TODO: Start mic capture and STT
            }
            else
            {
                AddChatMessage("🎤 Stopped listening.", isSystem: true);
                // TODO: Stop mic capture
            }
        }

        private void ToggleVision()
        {
            bool isActive = VisionStatusText.Text.Contains("On");
            UpdateVisionStatus(!isActive);
            AddChatMessage($"👁️ Vision: {(!isActive ? "Enabled" : "Disabled")}", isSystem: true);
        }

        private void ToggleControl()
        {
            bool isActive = ControlStatusText.Text.Contains("On");
            UpdateControlStatus(!isActive);
            AddChatMessage($"🖱️ Control: {(!isActive ? "Enabled" : "Disabled")}", isSystem: true);
        }

        private void UpdateMicStatus(bool isActive)
        {
            MicStatusIndicator.Background = isActive 
                ? (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronPrimaryBrush"]
                : (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronMutedBrush"];
            MicStatusText.Text = $"Mic: {(isActive ? "On" : "Off")}";
            MicStatusText.Foreground = isActive
                ? (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronPrimaryBrush"]
                : (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronMutedBrush"];
        }

        private void UpdateVisionStatus(bool isActive)
        {
            VisionStatusIndicator.Background = isActive
                ? (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronPrimaryBrush"]
                : (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronMutedBrush"];
            VisionStatusText.Text = $"Vision: {(isActive ? "On" : "Off")}";
            VisionStatusText.Foreground = isActive
                ? (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronPrimaryBrush"]
                : (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronMutedBrush"];
        }

        private void UpdateControlStatus(bool isActive)
        {
            ControlStatusIndicator.Background = isActive
                ? (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronPrimaryBrush"]
                : (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronMutedBrush"];
            ControlStatusText.Text = $"Control: {(isActive ? "On" : "Off")}";
            ControlStatusText.Foreground = isActive
                ? (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronPrimaryBrush"]
                : (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronMutedBrush"];
        }

        private void AddChatMessage(string message, bool isError = false, bool isSystem = false)
        {
            var textBlock = new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                Foreground = isError 
                    ? (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronDangerBrush"]
                    : isSystem
                        ? (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronMutedBrush"]
                        : (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TronForegroundBrush"]
            };
            ChatMessages.Children.Add(textBlock);
        }

        private void InputBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                SendMessage();
                e.Handled = true;
            }
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void SendMessage()
        {
            string text = InputBox.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            AddChatMessage($"You: {text}");
            InputBox.Text = string.Empty;
            
            // TODO: Send to LLM and get response
            AddChatMessage("TRON: (Response will appear here)", isSystem: true);
        }

        private void MainWindow_Closed(object sender, WindowEventArgs args)
        {
            UnregisterHotKey(_hwnd, HOTKEY_F9);
            UnregisterHotKey(_hwnd, HOTKEY_CTRL_ALT_T);
            UnregisterHotKey(_hwnd, HOTKEY_CTRL_ALT_V);
            UnregisterHotKey(_hwnd, HOTKEY_CTRL_ALT_C);
        }

        #region Win32 Interop
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("comctl32.dll", SetLastError = true)]
        private static extern bool SetWindowSubclass(IntPtr hWnd, WinProc pfnSubclass, IntPtr uIdSubclass, IntPtr dwRefData);

        [DllImport("comctl32.dll", SetLastError = true)]
        private static extern IntPtr DefSubclassProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);
        #endregion
    }
}
