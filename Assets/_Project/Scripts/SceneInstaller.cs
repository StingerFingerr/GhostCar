using _Project.Scripts.UI;
using UnityEngine;
using Zenject;

namespace _Project.Scripts
{
    public class SceneInstaller : MonoInstaller
    {
        [SerializeField] private PlayerCar playerPrefab;
        [SerializeField] private GhostCar ghostCarPrefab;
        [SerializeField] private PlayerSpawnPoint playerSpawnPoint;
        [SerializeField] private GhostCarSpawnPoint ghostCarSpawnPoint;
        [SerializeField] private FinishLine finishLine;
        [SerializeField] private UiMenu uiMenuPrefab;
        
        public override void InstallBindings()
        {
            Container.Bind<GameLoop>().FromNew().AsSingle();
            Container.Bind<PlayerCar>().FromComponentInNewPrefab(playerPrefab).AsSingle();
            Container.Bind<GhostCar>().FromComponentInNewPrefab(ghostCarPrefab).AsSingle();
            Container.Bind<PlayerSpawnPoint>().FromInstance(playerSpawnPoint).AsSingle();
            Container.Bind<GhostCarSpawnPoint>().FromInstance(ghostCarSpawnPoint).AsSingle();
            Container.Bind<FinishLine>().FromInstance(finishLine).AsSingle();
            Container.Bind<UiMenu>().FromComponentInNewPrefab(uiMenuPrefab).AsSingle();
        }
    }
}