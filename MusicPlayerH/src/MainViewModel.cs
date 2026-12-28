using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibVLCSharp.Shared;
using Newtonsoft.Json;
using MediaTrack = MusicPlayerH.Models.MediaTrack;


namespace MusicPlayerH.Services
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly LibVLC _libVLC;
        private readonly MediaPlayer _mediaPlayer;
        private readonly DispatcherTimer _positionTimer = new(DispatcherPriority.Background);
        private readonly CompanionStatus.Publisher _publisher;
        private bool _syncing, _disposed;
        [ObservableProperty]
        private bool _isTrafficWatchConnected;
        private readonly LanguageService _languageService;

        [ObservableProperty]
        private ObservableCollection<MediaTrack> _playlist = new();

        [ObservableProperty]
        private MediaTrack? _currentTrack;

        [ObservableProperty]
        private bool _isPlaying;

        [ObservableProperty]
        private double _position;

        [ObservableProperty]
        private double _duration;

        [ObservableProperty]
        private string _currentTime = "0:00";

        [ObservableProperty]
        private string _totalTime = "0:00";

        [ObservableProperty]
        private string _connectionStatus = "Disconnected";

        [ObservableProperty]
        private bool _isMuted;

        [ObservableProperty]
        private double _volume = 50;

        [ObservableProperty]
        private string _nowPlayingText = "No track selected";

        [ObservableProperty]
        private bool _isLanguageMenuOpen;

        [ObservableProperty]
        private string _currentLanguageDisplay = "فارسی";

        // Expose MediaPlayer for VideoView
        public MediaPlayer MediaPlayer => _mediaPlayer;

        public MainViewModel()
        {
            // Initialize Language Service
            _languageService = LanguageService.Instance;
            _languageService.Initialize();
            _currentLanguageDisplay = _languageService.CurrentLanguageName;

            // Initialize LibVLC for audio and video support
            Core.Initialize();
            _libVLC = new LibVLC(enableDebugLogs: false);
            _mediaPlayer = new MediaPlayer(_libVLC);

            var ui = Dispatcher.CurrentDispatcher;
            void Post(Action action) => ui.InvokeAsync(() => { if (!_disposed) action(); });
            _mediaPlayer.Playing += (_, _) => Post(() => IsPlaying = true);
            _mediaPlayer.Paused += (_, _) => Post(() => IsPlaying = false);
            _mediaPlayer.Stopped += (_, _) => Post(() => IsPlaying = false);
            _mediaPlayer.EndReached += (_, _) => Post(PlayNext);
            _mediaPlayer.LengthChanged += (_, e) =>
            {
                double seconds = e.Length / 1000.0;
                Post(() => { Duration = seconds; TotalTime = FormatTime(seconds); });
            };
            _mediaPlayer.Volume = (int)Volume;
            _positionTimer.Interval = TimeSpan.FromMilliseconds(400);
            _positionTimer.Tick += (_, _) =>
            {
                if (!IsPlaying || _disposed) return;
                _syncing = true;
                try
                {
                    Position = Math.Clamp(_mediaPlayer.Position * 100, 0, 100);
                    CurrentTime = FormatTime(_mediaPlayer.Time / 1000.0);
                }
                finally { _syncing = false; }
            };
            _positionTimer.Start();
            UpdateUiTexts();
            _publisher = new CompanionStatus.Publisher("music-player", () => (int)Position,
                connected => { IsTrafficWatchConnected = connected; UpdateUiTexts(); });
        }

        [RelayCommand]
        private void ToggleMute()
        {
            IsMuted = !IsMuted;
            _mediaPlayer.Mute = IsMuted;
        }

        private string FormatTime(double seconds)
        {
            if (double.IsNaN(seconds) || seconds < 0) return "0:00";
            
            var minutes = (int)(seconds / 60);
            var secs = (int)(seconds % 60);
            return $"{minutes}:{secs:D2}";
        }

        [RelayCommand]
        private async Task AddFiles()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Media|*.mp3;*.wav;*.flac;*.aac;*.ogg;*.wma;*.mp4;*.avi;*.mkv;*.mov;*.wmv;*.flv;*.webm|All|*.*",
                Multiselect = true
            };
            if (dialog.ShowDialog() == true) await Import(dialog.FileNames);
        }

        [RelayCommand]
        private async Task AddFolder()
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog();
            if (dialog.ShowDialog() != true) return;
            var folder = dialog.FolderName;
            try
            {
                var files = await Task.Run(() => Directory.EnumerateFiles(folder)
                    .Where(IsMediaFile).OrderBy(f => f).ToArray());
                await Import(files);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                if (!_disposed) MessageBox.Show(ex.Message);
            }
        }

        private async Task Import(string[] files)
        {
            if (_disposed) return;
            var known = new System.Collections.Generic.HashSet<string>(
                Playlist.Select(t => t.FilePath), StringComparer.OrdinalIgnoreCase);
            int added = 0;
            foreach (var file in files)
            {
                if (_disposed) return;
                if (!known.Add(file)) continue;
                Playlist.Add(new MediaTrack
                {
                    FilePath = file, FileName = Path.GetFileName(file),
                    Title = Path.GetFileNameWithoutExtension(file),
                    Artist = "—", Album = GetLocalizedString("UnknownAlbum"), Duration = "—"
                });
                if (++added % 64 == 0) await Dispatcher.Yield(DispatcherPriority.Background);
            }
            if (!_disposed && CurrentTrack == null && Playlist.Count > 0) PlayTrack(Playlist[0]);
        }

        private bool IsMediaFile(string path)
        {
            var extensions = new[] { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", 
                                    ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".webm" };
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return extensions.Contains(ext);
        }

        [RelayCommand]
        private void PlayTrack(MediaTrack? track)
        {
            if (track == null) return;

            CurrentTrack = track;
            NowPlayingText = $"{track.Title} - {track.Artist}";

            using var media = new Media(_libVLC, track.FilePath, FromType.FromPath);
            _mediaPlayer.Play(media);
        }

        [RelayCommand]
        private void PlayPause()
        {
            if (_mediaPlayer.IsPlaying)
                _mediaPlayer.Pause();
            else if (CurrentTrack != null)
                _mediaPlayer.Play();
            else if (Playlist.Count > 0)
                PlayTrack(Playlist[0]);
        }

        [RelayCommand]
        private void Stop()
        {
            _mediaPlayer.Stop();
            IsPlaying = false;
            Position = 0;
            CurrentTime = "0:00";
        }

        [RelayCommand]
        private void PlayNext()
        {
            if (CurrentTrack == null || Playlist.Count == 0) return;

            var currentIndex = Playlist.IndexOf(CurrentTrack);
            var nextIndex = (currentIndex + 1) % Playlist.Count;
            PlayTrack(Playlist[nextIndex]);
        }

        [RelayCommand]
        private void PlayPrevious()
        {
            if (CurrentTrack == null || Playlist.Count == 0) return;

            var currentIndex = Playlist.IndexOf(CurrentTrack);
            var prevIndex = currentIndex > 0 ? currentIndex - 1 : Playlist.Count - 1;
            PlayTrack(Playlist[prevIndex]);
        }

        [RelayCommand]
        private void RemoveSelectedTrack(MediaTrack? track)
        {
            if (track == null) return;

            var wasPlaying = CurrentTrack == track;
            Playlist.Remove(track);

            if (wasPlaying)
            {
                Stop();
                CurrentTrack = null;
                NowPlayingText = GetLocalizedString("NoTrackSelected");
            }
        }

        [RelayCommand]
        private void ClearPlaylist()
        {
            Stop();
            Playlist.Clear();
            CurrentTrack = null;
            NowPlayingText = GetLocalizedString("NoTrackSelected");
        }

        partial void OnVolumeChanged(double value)
        {
            _mediaPlayer.Volume = (int)value;
        }

        partial void OnPositionChanged(double value)
        {
            if (_syncing || _disposed || !_mediaPlayer.IsPlaying) return;
            _mediaPlayer.Position = (float)(value / 100.0);
        }

        partial void OnCurrentLanguageDisplayChanged(string value)
        {
            // Update UI texts when language changes
            UpdateUiTexts();
        }

        private void UpdateUiTexts()
        {
            // Update connection status based on current language
            ConnectionStatus = !CompanionStatus.Publisher.Enabled ? "TrafficWatch · Off" : IsTrafficWatchConnected 
                ? GetLocalizedString("ConnectedStatus") 
                : GetLocalizedString("DisconnectedStatus");
            
            NowPlayingText = CurrentTrack != null 
                ? $"{CurrentTrack.Title} - {CurrentTrack.Artist}" 
                : GetLocalizedString("NoTrackSelected");
        }

        private string GetLocalizedString(string key)
        {
            try
            {
                if (Application.Current.Resources[key] is string value)
                {
                    return value;
                }
            }
            catch { }
            return key;
        }

        [RelayCommand]
        private void SetLanguageFA()
        {
            _languageService.LoadLanguage(SupportedLanguage.FA);
            CurrentLanguageDisplay = _languageService.CurrentLanguageName;
            IsLanguageMenuOpen = false;
        }

        [RelayCommand]
        private void SetLanguageAR()
        {
            _languageService.LoadLanguage(SupportedLanguage.AR);
            CurrentLanguageDisplay = _languageService.CurrentLanguageName;
            IsLanguageMenuOpen = false;
        }

        [RelayCommand]
        private void SetLanguageEN()
        {
            _languageService.LoadLanguage(SupportedLanguage.EN);
            CurrentLanguageDisplay = _languageService.CurrentLanguageName;
            IsLanguageMenuOpen = false;
        }

        [RelayCommand]
        private void ToggleLanguageMenu()
        {
            IsLanguageMenuOpen = !IsLanguageMenuOpen;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _publisher.Dispose();
            _positionTimer.Stop();
            _mediaPlayer.Dispose();
            _libVLC.Dispose();
        }
    }
}
