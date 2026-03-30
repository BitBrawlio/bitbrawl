using Core.Observers;
using ExitGames.Client.Photon;
using Zenject;

namespace Core.Network
{
    public class MatchmakerInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container
                .BindFactory<ConnectionProtocol, BitbrawlLoadBalancingClient,
                    BitbrawlLoadBalancingClient.BalancingClientFactory>();

            Container.BindInterfacesAndSelfTo<Matchmaker>().FromNew().AsSingle();
            Container.BindInterfacesTo<NetworkConnectionObserver>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<NetworkCallbacksService>().FromNew().AsSingle();

            Container.BindInterfacesTo<PrivateRoomMatchmaker>().FromNew().AsSingle();
            Container.BindInterfacesTo<PublicRoomMatchmaker>().FromNew().AsSingle();
            Container.BindInterfacesTo<TournamentRoomMatchmaker>().FromNew().AsSingle();
        }
    }
}