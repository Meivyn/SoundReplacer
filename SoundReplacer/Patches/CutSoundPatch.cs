using SiraUtil.Affinity;
using UnityEngine;

namespace SoundReplacer.Patches
{
    internal class CutSoundPatch : IAffinity
    {
        private readonly SoundLoader _soundLoader;
        private readonly PluginConfig _config;

        private readonly AudioClip[] _cutSounds = new AudioClip[1];

        private CutSoundPatch(SoundLoader soundLoader, PluginConfig config)
        {
            _soundLoader = soundLoader;
            _config = config;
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
                : _soundLoader.Load(_config.CutSound);

            __instance._shortCutEffectsAudioClips = _cutSounds;
            __instance._longCutEffectsAudioClips = _cutSounds;
        }
    }
}
