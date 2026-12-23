using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace ZenCommand
{
    // The search bar above the console: finds a term in the output, marks every match and jumps between them.
    public partial class MainWindow
    {
        private List<int> _matches = new List<int>(); // Start positions in the console text, in order.
        private int _currentMatch = -1;
        private string _lastRunHeader;
        private bool _highlightQueued;

        public static List<int> FindMatches(string text, string term)
        {
            var found = new List<int>();
            if (string.IsNullOrEmpty(term)) return found;
            for (int i = text.IndexOf(term, StringComparison.OrdinalIgnoreCase); i >= 0; i = text.IndexOf(term, i + term.Length, StringComparison.OrdinalIgnoreCase))
                found.Add(i);
            return found;
        }

        private void FocusOutputSearch()
        {
            string selected = TxtConsoleOutput.SelectedText;
            if (TxtConsoleOutput.IsKeyboardFocusWithin && selected.Length > 0 && selected.IndexOf('\n') < 0) TxtFindOutput.Text = selected;
            TxtFindOutput.Focus();
            TxtFindOutput.SelectAll();
        }

        private void TxtFindOutput_TextChanged(object sender, TextChangedEventArgs e)
        {
            string text = TxtConsoleOutput.Text;
            _matches = FindMatches(text, TxtFindOutput.Text);
            _currentMatch = -1;
            if (_matches.Count > 0)
            {
                // Start with the output of the latest command. Older output is still reachable with the arrows.
                int header = _lastRunHeader == null ? -1 : text.LastIndexOf(_lastRunHeader, StringComparison.Ordinal);
                GoToMatch(FirstMatchFrom(header < 0 ? 0 : header + _lastRunHeader.Length));
            }
            ShowSearchState();
        }

        private void TxtConsoleOutput_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtFindOutput.Text.Length == 0) return;
            int position = _currentMatch < 0 ? -1 : _matches[_currentMatch];
            _matches = FindMatches(TxtConsoleOutput.Text, TxtFindOutput.Text);
            _currentMatch = position < 0 || _matches.Count == 0 ? -1 : FirstMatchFrom(position);
            ShowSearchState();
        }

        private void TxtConsoleOutput_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            QueueHighlight();
        }

        private int FirstMatchFrom(int position)
        {
            int i = _matches.BinarySearch(position);
            if (i < 0) i = ~i;
            return i < _matches.Count ? i : 0;
        }

        private void StepMatch(int step)
        {
            if (_matches.Count == 0) return;
            if (_currentMatch < 0) GoToMatch(step > 0 ? 0 : _matches.Count - 1);
            else GoToMatch((_currentMatch + step + _matches.Count) % _matches.Count);
            ShowSearchState();
        }

        private void GoToMatch(int index)
        {
            _currentMatch = index;
            var box = TxtConsoleOutput;
            int start = _matches[index];
            box.ScrollToLine(box.GetLineIndexFromCharacterIndex(start));
            box.UpdateLayout();
            Rect left = box.GetRectFromCharacterIndex(start);
            Rect right = box.GetRectFromCharacterIndex(start + TxtFindOutput.Text.Length);
            if (left.IsEmpty || right.IsEmpty) return;

            // Keep some lines visible around a match that is close to the edge.
            if (left.Top < 40 || left.Bottom > box.ViewportHeight - 40)
                box.ScrollToVerticalOffset(box.VerticalOffset + left.Top - box.ViewportHeight / 2);
            if (left.Left < 0 || right.Left > box.ViewportWidth)
                box.ScrollToHorizontalOffset(box.HorizontalOffset + right.Left < box.ViewportWidth ? 0 : box.HorizontalOffset + left.Left - box.ViewportWidth / 3);
        }

        private void ShowSearchState()
        {
            bool searching = TxtFindOutput.Text.Length > 0;
            TxtFindPlaceholder.Visibility = searching ? Visibility.Collapsed : Visibility.Visible;
            BtnFindClear.Visibility = searching ? Visibility.Visible : Visibility.Collapsed;
            BtnFindPrevious.IsEnabled = BtnFindNext.IsEnabled = _matches.Count > 0;
            TxtFindCount.Text = !searching ? "" : _matches.Count == 0 ? "NO MATCH"
                : _currentMatch < 0 ? _matches.Count + " FOUND" : string.Format("{0} OF {1}", _currentMatch + 1, _matches.Count);
            QueueHighlight();
        }

        // Positions are only known after the layout pass, so the marks are drawn right after it.
        private void QueueHighlight()
        {
            if (_highlightQueued) return;
            _highlightQueued = true;
            Dispatcher.BeginInvoke(new Action(() => { _highlightQueued = false; DrawHighlights(); }), DispatcherPriority.Loaded);
        }

        private void DrawHighlights()
        {
            var box = TxtConsoleOutput;
            var marks = new List<Rect>();
            int current = -1;
            int firstLine = _matches.Count == 0 ? -1 : box.GetFirstVisibleLineIndex();
            if (firstLine >= 0)
            {
                int lastLine = box.GetLastVisibleLineIndex();
                int end = box.GetCharacterIndexFromLineIndex(lastLine) + box.GetLineLength(lastLine);
                int i = _matches.BinarySearch(box.GetCharacterIndexFromLineIndex(firstLine));
                for (i = i < 0 ? ~i : i; i < _matches.Count && _matches[i] < end; i++)
                {
                    Rect left = box.GetRectFromCharacterIndex(_matches[i]);
                    Rect right = box.GetRectFromCharacterIndex(_matches[i] + TxtFindOutput.Text.Length);
                    if (left.IsEmpty || right.IsEmpty || right.Left <= left.Left || right.Left < 0 || left.Left > box.ActualWidth) continue;
                    if (i == _currentMatch) current = marks.Count;
                    marks.Add(new Rect(left.TopLeft, right.BottomLeft));
                }
            }
            OutputHighlights.Show(marks, current, new Size(box.ViewportWidth + box.Padding.Left, box.ViewportHeight + box.Padding.Top));
        }

        private void TxtFindOutput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Down || e.Key == Key.Up)
            {
                StepMatch(e.Key == Key.Up || Keyboard.Modifiers == ModifierKeys.Shift ? -1 : 1);
                e.Handled = true;
            }
        }

        private void BtnFindPrevious_Click(object sender, RoutedEventArgs e)
        {
            StepMatch(-1);
        }

        private void BtnFindNext_Click(object sender, RoutedEventArgs e)
        {
            StepMatch(1);
        }

        private void BtnFindClear_Click(object sender, RoutedEventArgs e)
        {
            TxtFindOutput.Clear();
            TxtFindOutput.Focus();
        }
    }

    // Transparent layer over the console that paints the search marks.
    public class HighlightLayer : FrameworkElement
    {
        private static readonly Brush MatchBrush = Frozen(Color.FromArgb(0x50, 0xFF, 0xD0, 0x00));
        private static readonly Brush CurrentBrush = Frozen(Color.FromArgb(0x48, 0xFF, 0x50, 0x00));
        private static readonly Pen CurrentPen = new Pen(Frozen(Color.FromRgb(0xFF, 0x80, 0x00)), 1.5);

        private List<Rect> _marks = new List<Rect>();
        private int _current = -1;
        private Size _area;

        public HighlightLayer()
        {
            IsHitTestVisible = false;
        }

        public int MarkCount { get { return _marks.Count; } }
        public bool HasCurrent { get { return _current >= 0; } }

        public void Show(List<Rect> marks, int current, Size area)
        {
            if (marks.Count == 0 && _marks.Count == 0) return;
            _marks = marks;
            _current = current;
            _area = area;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            dc.PushClip(new RectangleGeometry(new Rect(_area))); // Never paint over the scroll bars.
            for (int i = 0; i < _marks.Count; i++)
                dc.DrawRectangle(i == _current ? CurrentBrush : MatchBrush, i == _current ? CurrentPen : null, _marks[i]);
            dc.Pop();
        }

        private static Brush Frozen(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
