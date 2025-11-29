using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SMBBackupService.Extensions;

public static class ValidationVisualExtensions
{
    public static void SetValidationError(this Control control, string? message)
    {
        if (message == null)
        {
            ClearValidationError(control);
            return;
        }

        ShowValidationError(control, message);
    }

    public static void ShowValidationError(this Control control, string message)
    {
        control.BorderBrush = Brushes.Red;
        control.BorderThickness = new Thickness(2);
        control.ToolTip = message;
    }

    public static void ClearValidationError(this Control control)
    {
        control.ClearValue(Control.BorderBrushProperty);
        control.ClearValue(Control.BorderThicknessProperty);
        control.ClearValue(FrameworkElement.ToolTipProperty);
    }
}