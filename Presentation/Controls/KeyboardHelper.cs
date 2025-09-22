using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace BookingApp.Presentation.Controls
{
    public static class KeyboardHelper
    {
        public static void AttachVirtualKeyboard(Page page, Control virtualKeyboard, Grid mainGrid, Grid bottomNavigationBar)
        {
            if (page == null || virtualKeyboard == null || mainGrid == null || bottomNavigationBar == null)
                return;

            // Sakrij tastaturu klikom van TextBox-a
            mainGrid.PreviewMouseDown += (s, e) =>
            {
                var clickedElement = e.OriginalSource as DependencyObject;
                if (!IsClickInsideTextBoxOrKeyboard(clickedElement, virtualKeyboard, mainGrid))
                {
                    virtualKeyboard.Visibility = Visibility.Collapsed;
                    bottomNavigationBar.Visibility = Visibility.Visible;
                }
            };

            // Registruj sve TextBox-e u Grid-u
            RegisterTextBoxes(mainGrid, virtualKeyboard, bottomNavigationBar);
        }

        private static void RegisterTextBoxes(Grid mainGrid, Control virtualKeyboard, Grid bottomNavigationBar)
        {
            foreach (var child in FindVisualChildren<TextBox>(mainGrid))
            {
                child.GotFocus += (s, e) =>
                {
                    
                    virtualKeyboard.Visibility = Visibility.Visible;
                    bottomNavigationBar.Visibility = Visibility.Collapsed;

                    // Postavi cilj tastature
                    if (virtualKeyboard is VirtualKeyboardControl vk)
                        vk.TargetTextBox = child;
                };

                child.LostFocus += (s, e) =>
                {
                    // Tastatura ostaje vidljiva ako fokus ide na tastaturu
                    if (!(virtualKeyboard.IsKeyboardFocusedOrChild()))
                    {
                        virtualKeyboard.Visibility = Visibility.Collapsed;
                        bottomNavigationBar.Visibility = Visibility.Visible;
                    }
                };
            }
        }

        private static bool IsClickInsideTextBoxOrKeyboard(DependencyObject obj, Control virtualKeyboard, Grid mainGrid)
        {
            while (obj != null)
            {
                if (obj is TextBox || obj == virtualKeyboard)
                    return true;

                obj = VisualTreeHelper.GetParent(obj);
            }
            return false;
        }

        // Pronađi sve TextBox-e unutar vizuelnog stabla
        private static System.Collections.Generic.IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T t)
                        yield return t;

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                        yield return childOfChild;
                }
            }
        }

        // Extension metoda da tastatura i njeni child elementi mogu da zadrže fokus
        public static bool IsKeyboardFocusedOrChild(this UIElement element)
        {
            if (element.IsKeyboardFocused) return true;

            if (element is Panel panel)
            {
                foreach (UIElement child in panel.Children)
                {
                    if (child.IsKeyboardFocusedOrChild()) return true;
                }
            }
            else if (element is ContentControl contentControl)
            {
                if (contentControl.Content is UIElement child && child.IsKeyboardFocusedOrChild())
                    return true;
            }

            return false;
        }
    }
}
