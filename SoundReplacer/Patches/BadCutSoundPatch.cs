using SiraUtil.Affinity;
using UnityEngine;

namespace SoundReplacer.Patches
{
    internal class BadCutSoundPatch : IAffinity
    {
        private readonly SoundLoader _soundLoader;
        private readonly PluginConfig _config;

        private readonly AudioClip[] _badCutSounds = new AudioClip[1];

        private BadCutSoundPatch(SoundLoader soundLoader, PluginConfig config)
        {
            _soundLoader = soundLoader;
            _config = config;
        }

        [AffinityPatch(typeof(EffectPoolsManualInstaller), nameof(EffectPoolsManualInstaller.ManualInstallBindings))]
        [AffinityPrefix]
        private void ReplaceBadCutSounds(EffectPoolsManualInstaller __instance)
        {
            if (_config.BadCutSound == SoundLoader.DefaultSoundID)
            {
                return;
            }

            _badCutSounds[0] = _config.BadCutSound == SoundLoader.NoSoundID
                ? SoundLoader.Empty
                : _soundLoader.Load(_config.BadCutSound);

            __instance._noteCutSoundEffectPrefab = Object.Instantiate(__instance._noteCutSoundEffectPrefab, __instance.transform);
            __instance._noteCutSoundEffectPrefab._badCutSoundEffectAudioClips = _badCutSounds;
        }
    }
}
