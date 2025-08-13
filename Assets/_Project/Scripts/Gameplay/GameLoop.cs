using System.Threading;
using _Project.Scripts.UI;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts
{
    public class GameLoop
    {
        private PlayerCar _playerCar;
        private GhostCar _ghostCar;
        private UiMenu _menu;

        public GameLoop(PlayerCar playerCar, GhostCar ghostCar, UiMenu menu)
        {
            _playerCar = playerCar;
            _ghostCar = ghostCar;
            _menu = menu;
        }
        
        public async UniTaskVoid StartLoop(CancellationToken token)
        {
            while (true)
            {
                _playerCar.RespawnCar();
                _menu.ShowInfo("Race 1!\nPress start");
                await _menu.WaitStart(token);
                _menu.ShowInfo("Race 1");
                await _playerCar.WaitFinish(token);
                _menu.ShowInfo("Race 1 ended!\nPress continue");

                await _menu.WaitContinue(token);
                _playerCar.RespawnCar();
                _ghostCar.RespawnCar();
                _ghostCar.SetSpline(_playerCar.spline);
                _menu.ShowInfo("Race 2!\nPress start");
                await _menu.WaitStart(token);
                _menu.ShowInfo("Race 2");
                _ghostCar.RideToFinish(token).Forget();
                await _playerCar.WaitFinish(token);
                _menu.ShowInfo("Race 2 ended!\nPress continue");
                await _menu.WaitContinue(token);
                _ghostCar.gameObject.SetActive(false);
            }
        }
    }
}