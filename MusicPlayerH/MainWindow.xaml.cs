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
            _ = Meter(life.Token);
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

        private async System.Threading.Tasks.Task Meter(System.Threading.CancellationToken token)
        {
            NAudio.Wave.AudioFileReader? reader=null;
            string? last=null;
            var samples=new float[4096];
            try {
                while(!token.IsCancellationRequested)
                {
                    await System.Threading.Tasks.Task.Delay(110,token);
                    var path=_viewModel.CurrentTrack?.FilePath;
                    var time=_viewModel.MediaPlayer.Time;
                    if(!_viewModel.IsPlaying || path==null || time<0){
                        Signal.Value=0;
                        if(reader!=null){reader.Dispose();reader=null;last=null;}
                        continue;
                    }
                    var peak=await System.Threading.Tasks.Task.Run(()=>{
                        try{
                            if(last!=path){
                                last=path;reader?.Dispose();reader=null;
                                reader=new NAudio.Wave.AudioFileReader(path);
                            }
                            if(reader==null)return 0f;
                            reader.CurrentTime=System.TimeSpan.FromMilliseconds(time);
                            int count=reader.Read(samples,0,samples.Length);
                            float max=0;
                            for(int i=0;i<count;i++)max=System.Math.Max(max,System.Math.Abs(samples[i]));
                            return max;
                        }catch{reader?.Dispose();reader=null;return 0f;}
                    },token);
                    Signal.Value=System.Math.Max(peak,Signal.Value*.67);
                }
            }catch(System.OperationCanceledException){}
            finally{reader?.Dispose();}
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
