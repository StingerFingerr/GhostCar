using System.Collections.Generic;
using System.Threading;
using Ashsvp;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Triggers;
using UnityEngine;
using UnityEngine.Splines;
using Zenject;

namespace _Project.Scripts
{
    public class GhostCar : MonoBehaviour
    {
        private AiSimcadeVehicleController _controller;
        private GhostCarSpawnPoint _spawnPoint;
        private AsyncTriggerEnterTrigger _triggerEnter;

        [Inject]
        private void Construct(GhostCarSpawnPoint spawnPoint)
        {
            _spawnPoint = spawnPoint;
            _triggerEnter = this.GetAsyncTriggerEnterTrigger();
            _controller = GetComponent<AiSimcadeVehicleController>();
            gameObject.SetActive(false);
        }

        public async UniTaskVoid RideToFinish(CancellationToken token)
        {
            AllowDriving();
            while (true)
            {
                var trigger = await _triggerEnter.OnTriggerEnterAsync(token);
                if (trigger.TryGetComponent(out FinishLine finishLine))
                    break;
            }
            DisallowDriving();
        }
        
        public void RespawnCar()
        {
            gameObject.SetActive(false);
            transform.position = _spawnPoint.transform.position;
            transform.rotation = _spawnPoint.transform.rotation;
            gameObject.SetActive(true);
        }

        public void SetSpline(Spline spline) => 
            _controller.spline = spline;

        private void AllowDriving()
        {
            _controller.CanDrive = true;
            _controller.CanAccelerate = true;
        }

        private void DisallowDriving()
        {
            _controller.CanDrive = false;
            _controller.CanAccelerate = false;
        }
    }
}