using SoundReplacer.Patches;
using SoundReplacer.UI;
using Zenject;

namespace SoundReplacer.Installers
{
    internal class MenuInstaller : Installer
    {
        public override void InstallBindings()
        {
            Container.Bind<SettingsViewController>().FromNewComponentAsViewController().AsSingle();
            Container.Bind<UI.SettingsFlowCoordinator>().FromNewComponentOnNewGameObject().AsSingle();
            Container.BindInterfacesTo<MenuButtonManager>().AsSingle();

            Container.BindInterfacesTo<ClickSoundPatch>().AsSingle();
            Container.BindInterfacesAndSelfTo<MenuMusicPatch>().AsSingle();
            Container.BindInterfacesTo<LevelClearedSoundPatch>().AsSingle();
        }
    }
}
