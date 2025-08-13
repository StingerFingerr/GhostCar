using System.Threading;
using Ashsvp;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Triggers;
using UnityEngine;
using UnityEngine.Splines;
using Zenject;

namespace _Project.Scripts
{
    public class PlayerCar : MonoBehaviour
    {
        private SimcadeVehicleController _controller;
        private AsyncTriggerEnterTrigger _triggerEnter;
        private PlayerSpawnPoint _spawnPoint;
        public Spline spline;

        private bool _isRecordingTrack;
        private float _recordingDelay = .5f;
        
        [Inject]
        private void Construct(PlayerSpawnPoint spawnPoint)
        {
            _spawnPoint = spawnPoint;
            _triggerEnter = this.GetAsyncTriggerEnterTrigger();
            _controller = GetComponent<SimcadeVehicleController>();
        }

        public async UniTask WaitFinish(CancellationToken token)
        {
            StartRecordingTrack(token).Forget();
            AllowDriving();
            while (true)
            {
                var trigger = await _triggerEnter.OnTriggerEnterAsync(token);
                if (trigger.TryGetComponent(out FinishLine finishLine))
                    break;
            }
            DisallowDriving();
            StopRecordingTrack();
        }

        public void RespawnCar()
        {
            gameObject.SetActive(false);
            transform.position = _spawnPoint.transform.position;
            transform.rotation = _spawnPoint.transform.rotation;
            gameObject.SetActive(true);
        }

        private async UniTaskVoid StartRecordingTrack(CancellationToken token)
        {
            spline = new Spline();
        
            _isRecordingTrack = true;
            spline.Add(new BezierKnot(transform.position));
            while (_isRecordingTrack)
            {
                await UniTask.WaitForSeconds(_recordingDelay, cancellationToken: token);
                if(Vector3.Distance(spline[^1].Position, transform.position) >= 20)
                {
                    spline.Add(new BezierKnot(transform.position));
                }
            }
        }

        private void OnDrawGizmos()
        {
            if (spline is null)
                return;
            if (spline.Count <= 2)
                return;
            for (int i = 1; i < spline.Count; i++)
            {
                Gizmos.DrawLine(spline[i -1].Position, spline[i].Position);
            }
        }

        private void StopRecordingTrack() => 
            _isRecordingTrack = false;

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