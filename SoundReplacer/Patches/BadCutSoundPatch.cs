using System;
using SiraUtil.Affinity;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SoundReplacer.Patches
{
    internal class BadCutSoundPatch : IAffinity, IDisposable
    {
        private readonly SoundLoader _soundLoader;
        private readonly PluginConfig _config;

        private readonly AudioClip[] _badCutSounds = new AudioClip[1];

        private BadCutSoundPatch(SoundLoader soundLoader, PluginConfig config)
        {
            _soundLoader = soundLoader;
            _config = config;
        }

        public void Dispose()
        {
            _soundLoader.Unload(SoundType.BadCut);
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
                : _soundLoader.Load(_badCutSounds[0], SoundType.BadCut);

            __instance._noteCutSoundEffectPrefab = Object.Instantiate(__instance._noteCutSoundEffectPrefab, __instance.transform);
            __instance._noteCutSoundEffectPrefab._badCutSoundEffectAudioClips = _badCutSounds;
        }
    }
}
