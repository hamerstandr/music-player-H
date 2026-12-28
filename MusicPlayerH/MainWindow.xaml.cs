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
            H.UI.Glass.Attach(this,true);
            var life=new System.Threading.CancellationTokenSource();
            Closed+=(_,_)=>life.Cancel();
            _=H.Core.Bus.Listen(true,code=>{
                if(_viewModel.Playlist.Count==0) return false;
                switch(code){
                    case H.Core.ActionCode.Toggle: _viewModel.PlayPauseCommand.Execute(null); break;
                    case H.Core.ActionCode.Stop: _viewModel.StopCommand.Execute(null); break;
                    case H.Core.ActionCode.Next: _viewModel.PlayNextCommand.Execute(null); break;
                    case H.Core.ActionCode.Previous: _viewModel.PlayPreviousCommand.Execute(null); break;
                    default: return false;
                }
                return true;
            },life.Token);

            // Initialize VideoView for video playback
            InitializeVideoView();

            Closed += (_, _) => { if (_videoView != null) _videoView.MediaPlayer = null; _viewModel.Dispose(); };
        }

        private Studio? studio;
        private void OpenStudio(object sender,RoutedEventArgs args)
        {
            if(studio!=null){ studio.Activate(); return; }
            studio=new Studio(_viewModel){Owner=this};
            studio.Closed+=(_,_)=>studio=null;
            studio.Show();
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
