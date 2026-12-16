using System;
using SiraUtil.Affinity;
using UnityEngine;

namespace SoundReplacer.Patches
{
    internal class CutSoundPatch : IAffinity, IDisposable
    {
        private readonly SoundLoader _soundLoader;
        private readonly PluginConfig _config;

        private readonly AudioClip[] _cutSounds = new AudioClip[1];

        private CutSoundPatch(SoundLoader soundLoader, PluginConfig config)
        {
            _soundLoader = soundLoader;
            _config = config;
        }

        public void Dispose()
        {
            _soundLoader.Unload(SoundType.Cut);
        }

        [AffinityPatch(typeof(NoteCutSoundEffectManager), nameof(NoteCutSoundEffectManager.Start))]
        [AffinityPrefix]
        private void ReplaceCutSounds(NoteCutSoundEffectManager __instance)
        {
            if (_config.CutSound == SoundLoader.DefaultSoundID)
            {
                return;
            }

            _cutSounds[0] = _config.CutSound == SoundLoader.NoSoundID
                ? SoundLoader.Empty
                : _soundLoader.Load(_cutSounds[0], SoundType.Cut);

            __instance._shortCutEffectsAudioClips = _cutSounds;
            __instance._longCutEffectsAudioClips = _cutSounds;
        }
    }
}
