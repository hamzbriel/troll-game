using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;

namespace SKILL_ISSUE.Audio
{
    /// <summary>
    /// Manages audio playback for sound effects and background music.
    /// Provides volume control and audio state management.
    /// </summary>
    public class AudioManager
    {
        private Dictionary<string, SoundEffect> _soundEffects;
        private Dictionary<string, Song> _songs;

        private float _sfxVolume;
        private float _musicVolume;
        private bool _sfxEnabled;
        private bool _musicEnabled;

        private Song _currentSong;

        public AudioManager()
        {
            _soundEffects = new Dictionary<string, SoundEffect>();
            _songs = new Dictionary<string, Song>();

            _sfxVolume = 0.7f;
            _musicVolume = 0.5f;
            _sfxEnabled = true;
            _musicEnabled = true;
        }

        /// <summary>
        /// Load a sound effect and register it by name.
        /// </summary>
        public void LoadSoundEffect(string name, SoundEffect sound)
        {
            if (!_soundEffects.ContainsKey(name))
            {
                _soundEffects.Add(name, sound);
            }
        }

        /// <summary>
        /// Load a song and register it by name.
        /// </summary>
        public void LoadSong(string name, Song song)
        {
            if (!_songs.ContainsKey(name))
            {
                _songs.Add(name, song);
            }
        }

        /// <summary>
        /// Play a sound effect by name.
        /// </summary>
        public void PlaySound(string name)
        {
            if (!_sfxEnabled) return;

            if (_soundEffects.TryGetValue(name, out SoundEffect sound))
            {
                sound.Play(_sfxVolume, 0f, 0f);
            }
        }

        /// <summary>
        /// Play a sound effect with custom volume and pitch.
        /// </summary>
        public void PlaySound(string name, float volume, float pitch)
        {
            if (!_sfxEnabled) return;

            if (_soundEffects.TryGetValue(name, out SoundEffect sound))
            {
                sound.Play(_sfxVolume * volume, pitch, 0f);
            }
        }

        /// <summary>
        /// Play or switch to a music track by name.
        /// </summary>
        public void PlayMusic(string name, bool loop = true)
        {
            if (!_musicEnabled) return;

            if (_songs.TryGetValue(name, out Song song))
            {
                if (_currentSong != song)
                {
                    MediaPlayer.Stop();
                    MediaPlayer.IsRepeating = loop;
                    MediaPlayer.Volume = _musicVolume;
                    MediaPlayer.Play(song);
                    _currentSong = song;
                }
            }
        }

        /// <summary>
        /// Stop currently playing music.
        /// </summary>
        public void StopMusic()
        {
            MediaPlayer.Stop();
            _currentSong = null;
        }

        /// <summary>
        /// Pause music.
        /// </summary>
        public void PauseMusic()
        {
            if (MediaPlayer.State == MediaState.Playing)
            {
                MediaPlayer.Pause();
            }
        }

        /// <summary>
        /// Resume paused music.
        /// </summary>
        public void ResumeMusic()
        {
            if (MediaPlayer.State == MediaState.Paused)
            {
                MediaPlayer.Resume();
            }
        }

        /// <summary>
        /// Set sound effects volume (0.0 to 1.0).
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            _sfxVolume = System.Math.Clamp(volume, 0f, 1f);
        }

        /// <summary>
        /// Set music volume (0.0 to 1.0).
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            _musicVolume = System.Math.Clamp(volume, 0f, 1f);
            MediaPlayer.Volume = _musicVolume;
        }

        /// <summary>
        /// Enable or disable sound effects.
        /// </summary>
        public void SetSFXEnabled(bool enabled)
        {
            _sfxEnabled = enabled;
        }

        /// <summary>
        /// Enable or disable music.
        /// </summary>
        public void SetMusicEnabled(bool enabled)
        {
            _musicEnabled = enabled;
            if (!enabled)
            {
                MediaPlayer.Stop();
            }
        }

        public float SFXVolume => _sfxVolume;
        public float MusicVolume => _musicVolume;
        public bool SFXEnabled => _sfxEnabled;
        public bool MusicEnabled => _musicEnabled;
    }
}
