using System.Windows;
using LibVLCSharp.WPF;
using MusicPlayerH.Services;

namespace MusicPlayerH
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;
        private VideoView? _videoView;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            // Initialize VideoView for video playback
            InitializeVideoView();

            Closed += (_, _) => { if (_videoView != null) _videoView.MediaPlayer = null; _viewModel.Dispose(); };
        }

        private void PlaySelected(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is System.Windows.Controls.ListBox { SelectedItem: MusicPlayerH.Models.MediaTrack track })
                _viewModel.PlayTrackCommand.Execute(track);
        }

        private void InitializeVideoView()
        {
            _videoView = new VideoView
            {
                MediaPlayer = _viewModel.MediaPlayer
            };
            
            VideoView.Content = _videoView;
        }
    }
}
