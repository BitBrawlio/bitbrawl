using Core.Network.Regions;
using UnityEngine;
using Zenject;

namespace GameUI.Installers
{
    [CreateAssetMenu(menuName = "Installers/RegionsServiceInstaller")]
    public class RegionsServiceInstallerScriptableObject : ScriptableObjectInstaller
    {
        [SerializeField]
        private RegionInfo[] _regionsData;

        public override void InstallBindings()
        {
            Container.BindInstance(_regionsData).AsSingle();
            Container.BindInterfacesTo<PhotonRegionsService>().AsSingle().WithArguments(_regionsData);
        }
    }
}