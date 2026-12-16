using SiraUtil.Affinity;
using UnityEngine;

namespace SoundReplacer.Patches
{
    internal class ClickSoundPatch : IAffinity
    {
        private readonly SoundLoader _soundLoader;
        private readonly PluginConfig _config;

        private readonly AudioClip[] _clickSounds = new AudioClip[1];
        private AudioClip[]? _originalClickSounds;

        private ClickSoundPatch(SoundLoader soundLoader, PluginConfig config)
        {
            _soundLoader = soundLoader;
            _config = config;
        }

        [AffinityPatch(typeof(BasicUIAudioManager), nameof(BasicUIAudioManager.Start))]
        [AffinityPrefix]
        private void ReplaceClickSounds(BasicUIAudioManager __instance)
        {
            _originalClickSounds ??= __instance._clickSounds;

            if (_config.ClickSound == SoundLoader.NoSoundID)
            {
                _clickSounds[0] = SoundLoader.Empty;
                __instance._clickSounds = _clickSounds;
            }
            else if (_config.ClickSound == SoundLoader.DefaultSoundID)
            {
                __instance._clickSounds = _originalClickSounds;
            }
            else
            {
                _clickSounds[0] = _soundLoader.Load(_config.ClickSound);
                __instance._clickSounds = _clickSounds;
            }
        }
    }
}
