using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using ZenCommand.Models;
using ZenCommand.Services;

namespace ZenCommand
{
    // The input fields of the "before running" window: a text box, or a drop-down of what exists on this PC.
    public partial class MainWindow
    {
        private class InputField
        {
            public CommandParameter Parameter;
            public TextBox Box;
            public ComboBox List; // Null when the value can only be typed.

            public bool IsTyped { get { return List == null || List.Visibility != Visibility.Visible; } }
            public Control Active { get { return IsTyped ? (Control)Box : List; } }
            public string Value { get { return (IsTyped ? Box.Text : ((Choice)List.SelectedItem).Value ?? "").Trim(); } }
        }

        private List<InputField> _inputs = new List<InputField>();

        private void BuildInputFields(CommandItem cmd)
        {
            PreRunFields.Children.Clear();
            _inputs = new List<InputField>();
            foreach (var p in cmd.Parameters)
            {
                var label = new TextBlock { Text = p.Label.ToUpperInvariant(), FontSize = 10, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 8, 0, 3) };
                label.SetResourceReference(TextBlock.ForegroundProperty, "DynTextSecondary");
                PreRunFields.Children.Add(label);

                var field = new InputField { Parameter = p, Box = CreateTextBox(p) };
                _inputs.Add(field);
                if (!string.IsNullOrEmpty(p.List)) AddList(field, _inputs, cmd.Parameters.Count == 1);
                PreRunFields.Children.Add(field.Box);
            }
        }

        private TextBox CreateTextBox(CommandParameter p)
        {
            var box = new TextBox { Text = p.Default, FontSize = 12, Padding = new Thickness(4, 3, 4, 3), BorderThickness = new Thickness(1) };
            box.SetResourceReference(BackgroundProperty, "DynBgInput");
            box.SetResourceReference(ForegroundProperty, "DynTextPrimary");
            box.SetResourceReference(System.Windows.Controls.Primitives.TextBoxBase.CaretBrushProperty, "DynTextPrimary");
            box.SetResourceReference(BorderBrushProperty, "DynBorderAccent");
            AutomationProperties.SetName(box, p.Label);
            box.KeyDown += RunOnEnter;
            return box;
        }

        private void RunOnEnter(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            BtnPreRunGo_Click(sender, e);
        }

        private async void AddList(InputField field, List<InputField> owner, bool openWhenReady)
        {
            var p = field.Parameter;
            var list = new ComboBox { Style = (Style)FindResource("RetroComboBox"), FontSize = 12, Height = 26, MaxDropDownHeight = 260 };
            AutomationProperties.SetName(list, p.Label);
            TextSearch.SetTextPath(list, "Text"); // Typing the first letters jumps to the name.
            list.Items.Add(new Choice { Text = "Loading the list..." });
            list.SelectedIndex = 0;
            field.List = list;
            field.Box.Visibility = Visibility.Collapsed;
            PreRunFields.Children.Add(list);

            List<Choice> choices;
            try
            {
                choices = _demoMode ? DemoChoices() : await Task.Run(() => PickLists.Get(p.List));
            }
            catch (Exception ex)
            {
                AppInfo.Log("List '" + p.List + "' failed: " + ex.Message);
                choices = new List<Choice>();
            }
            if (owner != _inputs) return; // Another command was opened meanwhile.

            if (choices.Count == 0)
            {
                bool hadFocus = list.IsKeyboardFocusWithin;
                SwitchToTyping(field);
                var note = new TextBlock { Text = "Nothing was found to choose from. Type it here if you know it.", FontSize = 10, Margin = new Thickness(0, 3, 0, 0), TextWrapping = TextWrapping.Wrap };
                note.SetResourceReference(TextBlock.ForegroundProperty, "DynTextSecondary");
                PreRunFields.Children.Insert(PreRunFields.Children.IndexOf(field.Box) + 1, note);
                if (hadFocus) field.Box.Focus();
                return;
            }

            var typeIt = new Choice { Text = "Type it instead..." };
            list.Items.Clear();
            list.Items.Add(new Choice { Text = "Choose from the list (" + choices.Count + ")..." });
            foreach (var c in choices) list.Items.Add(c);
            list.Items.Add(typeIt);
            var start = choices.FirstOrDefault(c => string.Equals(c.Value, p.Default, StringComparison.OrdinalIgnoreCase))
                ?? (p.PreferCurrent ? choices.FirstOrDefault(c => c.IsCurrent) : null);
            list.SelectedItem = start ?? list.Items[0];

            list.SelectionChanged += (s, e) =>
            {
                TxtPreRunError.Text = "";
                if (list.SelectedItem != typeIt) return;
                SwitchToTyping(field);
                field.Box.Focus();
                field.Box.SelectAll();
            };
            list.PreviewKeyDown += (s, e) => { if (!list.IsDropDownOpen) RunOnEnter(s, e); };
            if (openWhenReady && start == null && ModalPreRun.Visibility == Visibility.Visible && IsActive) list.IsDropDownOpen = true;
        }

        private static void SwitchToTyping(InputField field)
        {
            field.List.Visibility = Visibility.Collapsed;
            field.Box.Visibility = Visibility.Visible;
        }

        private static List<Choice> DemoChoices()
        {
            return new List<Choice>
            {
                new Choice { Value = "HP LaserJet Front Desk", Text = "HP LaserJet Front Desk  [current default]", IsCurrent = true },
                new Choice { Value = "Canon Color 2nd Floor", Text = "Canon Color 2nd Floor" },
                new Choice { Value = "Microsoft Print to PDF", Text = "Microsoft Print to PDF" },
                new Choice { Value = "Warehouse Label Printer", Text = "Warehouse Label Printer  [offline]" }
            };
        }

        private void FocusFirstInput()
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (_inputs.Count == 0) { BtnPreRunGo.Focus(); return; }
                _inputs[0].Active.Focus();
                if (_inputs[0].IsTyped) _inputs[0].Box.SelectAll();
            }));
        }

        /// <summary>The entered values, or null when a required one is missing.</summary>
        private Dictionary<string, string> ReadInputs()
        {
            var values = new Dictionary<string, string>();
            foreach (var f in _inputs)
            {
                if (f.Value.Length == 0 && !f.Parameter.Optional)
                {
                    TxtPreRunError.Text = (f.IsTyped ? "Please fill in: " : "Please choose: ") + f.Parameter.Label;
                    f.Active.Focus();
                    return null;
                }
                values[f.Parameter.Name] = f.Value;
            }
            return values;
        }

        // Esc closes an open list first, and the window only after that.
        private bool CloseOpenList()
        {
            var open = _inputs.FirstOrDefault(f => f.List != null && f.List.IsDropDownOpen);
            if (open == null) return false;
            open.List.IsDropDownOpen = false;
            return true;
        }
    }
}
