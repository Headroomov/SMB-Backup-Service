using System.Windows;
using System.Windows.Controls;

namespace SMBBackupService.CustomControls;

/// <summary>
/// Логика взаимодействия для PlayPauseButton.xaml
/// </summary>
public partial class PlayPauseButton : UserControl
{
    public event Action? PlayButtonClicked;
    public event Action? PauseButtonClicked;

    private volatile bool _isPlaying;

    public PlayPauseButton()
    {
        _isPlaying = false;

        InitializeComponent();
    }

    public void SwitchToPlayButton()
    {
        PauseButton.Visibility = Visibility.Hidden;
        PlayButton.Visibility = Visibility.Visible;
    }

    public void SwitchToPauseButton()
    {
        PauseButton.Visibility = Visibility.Visible;
        PlayButton.Visibility = Visibility.Hidden;
    }

    private void PlayButton_Click(object sender, RoutedEventArgs e) => PlayButtonClicked?.Invoke();

    private void PauseButton_Click(object sender, RoutedEventArgs e) => PauseButtonClicked?.Invoke();
}
