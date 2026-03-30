using System.Threading.Tasks;
using Core.Audio;
using Core.Manager.Interfaces;
using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using GameUI.Base;

namespace Core.Quantum
{
    public class QuantumSessionDestroyCommand
    {
        private readonly IMatchmaker _matchmaker;
        private readonly ISceneManager _sceneManager;
        private readonly UIWorld _uiWorld;

        public QuantumSessionDestroyCommand(IMatchmaker matchmaker, ISceneManager sceneManager, UIWorld uiWorld)
        {
            _matchmaker = matchmaker;
            _sceneManager = sceneManager;
            _uiWorld = uiWorld;
        }

        public async UniTask Execute()
        {
            _matchmaker.LeaveRoom();
            _uiWorld.CloseCurrentScreen();
            QuantumRunner.ShutdownAll();
            await _sceneManager.LoadScene(ActiveScenes.Menu);
        }
    }
}