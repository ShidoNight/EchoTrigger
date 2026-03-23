using System.Windows;
using System.Windows.Input;

namespace EchoTrigger
{
    public partial class SettingsWindow : Window
    {
        private string _hotkey = "F9";
        private bool   _capturing;

        public SettingsWindow()
        {
            InitializeComponent();
            Loaded += (_, _) => Load();
        }

        private void Load()
        {
            var s = App.Settings;
            _hotkey = s.Hotkey;
            BtnHotkey.Content    = s.Hotkey;
            RbToggle.IsChecked   = s.Mode == RecordMode.Toggle;
            RbHold.IsChecked     = s.Mode == RecordMode.Hold;
            ChkCorrect.IsChecked = s.AutoCorrect;
            ChkCopy.IsChecked    = s.AutoCopy;
            ChkClear.IsChecked   = s.AutoClear;
            SlOpacity.Value      = s.Opacity;
            LblOpacity.Text      = $"{(int)(s.Opacity * 100)}%";
        }

        private void BtnHotkey_Click(object s, RoutedEventArgs e)
        {
            if (_capturing) return;
            _capturing = true;
            BtnHotkey.Content = "нажми...";
            PreviewKeyDown += Capture;
        }

        private void Capture(object s, KeyEventArgs e)
        {
            e.Handled = true;
            var parts = new System.Collections.Generic.List<string>();
            if (Keyboard.IsKeyDown(Key.LeftCtrl)  || Keyboard.IsKeyDown(Key.RightCtrl))  parts.Add("Ctrl");
            if (Keyboard.IsKeyDown(Key.LeftAlt)   || Keyboard.IsKeyDown(Key.RightAlt))   parts.Add("Alt");
            if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift)) parts.Add("Shift");

            var k = e.Key == Key.System ? e.SystemKey : e.Key;
            if (k is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt
                  or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin) return;

            parts.Add(k.ToString());
            _hotkey = string.Join("+", parts);
            BtnHotkey.Content = _hotkey;
            _capturing = false;
            PreviewKeyDown -= Capture;
        }

        private void SlOpacity_Changed(object s, RoutedPropertyChangedEventArgs<double> e)
        {
            if (LblOpacity != null)
                LblOpacity.Text = $"{(int)(e.NewValue * 100)}%";
        }

        private void Save_Click(object s, RoutedEventArgs e)
        {
            var cfg = App.Settings;
            cfg.Hotkey      = _hotkey;
            cfg.Mode        = RbHold.IsChecked == true ? RecordMode.Hold : RecordMode.Toggle;
            cfg.AutoCorrect = ChkCorrect.IsChecked == true;
            cfg.AutoCopy    = ChkCopy.IsChecked    == true;
            cfg.AutoClear   = ChkClear.IsChecked   == true;
            cfg.Opacity     = SlOpacity.Value;
            cfg.Save();
            Close();
        }
    }
}
