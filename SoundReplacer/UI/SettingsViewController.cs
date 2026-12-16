using System;
using System.IO;
using System.Linq;
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.ViewControllers;
using IPA.Utilities;
using SoundReplacer.Patches;
using Zenject;

namespace SoundReplacer.UI
{
    [ViewDefinition("SoundReplacer.SettingsView.bsml")]
    [HotReload(RelativePathToLayout = "SettingsView.bsml")]
    internal class SettingsViewController : BSMLAutomaticViewController
    {
        private SongPreviewPlayer _songPreviewPlayer = null!;
        private BasicUIAudioManager _basicUIAudioManager = null!;
        private MenuMusicPatch _menuMusicPatch = null!;
        private PluginConfig _config = null!;

        [Inject]
        private void Construct(SongPreviewPlayer songPreviewPlayer, MenuMusicPatch menuMusicPatch, PluginConfig config)
        {
            _songPreviewPlayer = songPreviewPlayer;
            _basicUIAudioManager = BeatSaberUI.BasicUIAudioManager;
            _menuMusicPatch = menuMusicPatch;
            _config = config;
        }

        public void RefreshSoundList()
        {
            try
            {
                var directoryInfo = new DirectoryInfo(Path.Combine(UnityGame.UserDataPath, nameof(SoundReplacer)));
                directoryInfo.Create();
                SoundList = SoundLoader.DefaultSounds
                    .Concat(directoryInfo
                        .EnumerateFiles("*", SearchOption.AllDirectories)
                        .Where(f => f.Extension is ".ogg" or ".mp3" or ".wav")
                        .Select(f => f.Name))
                    .ToArray();

                NotifyPropertyChanged(nameof(SoundList));
            }
            catch (Exception ex)
            {
                Plugin.Log.Error($"Could not load sounds. {ex}");
            }
        }

        [UIValue("sound-list")]
        protected string[] SoundList { get; private set; } = SoundLoader.DefaultSounds;

        [UIValue("good-hitsound")]
        protected string SettingCurrentGoodHitSound
        {
            get => _config.CutSound;
            set => _config.CutSound = value;
        }

        [UIValue("bad-hitsound")]
        protected string SettingCurrentBadHitSound
        {
            get => _config.BadCutSound;
            set => _config.BadCutSound = value;
        }

        [UIValue("menu-music")]
        protected string SettingCurrentMenuMusic
        {
            get => _config.MenuMusic;
            set
            {
                _config.MenuMusic = value;
                _menuMusicPatch.ReplaceMenuMusic();
                _songPreviewPlayer.CrossfadeToDefault();
            }
        }

        [UIValue("click-sound")]
        protected string SettingCurrentClickSound
        {
            get => _config.ClickSound;
            set
            {
                _config.ClickSound = value;
                _basicUIAudioManager.Start();
            }
        }

        [UIValue("success-sound")]
        protected string SettingCurrentSuccessSound
        {
            get => _config.LevelClearedSound;
            set => _config.LevelClearedSound = value;
        }

        [UIValue("fail-sound")]
        protected string SettingCurrentFailSound
        {
            get => _config.LevelFailedSound;
            set => _config.LevelFailedSound = value;
        }
    }
}
