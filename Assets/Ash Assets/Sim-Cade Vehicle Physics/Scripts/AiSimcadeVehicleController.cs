using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

namespace Ashsvp
{
    public class AiSimcadeVehicleController : SimcadeVehicleController
    {
        public Spline spline;
        private int _currentPointIndex;
        private float progress;

        protected override void FixedUpdate()
        {
            var targetPoint = spline[_currentPointIndex].Position;
            targetPoint.y = transform.position.y;
            var dist = Vector3.Distance(transform.position, targetPoint);
            if (dist <= 5f)
            {
                _currentPointIndex++;
                if (_currentPointIndex >= spline.Count)
                    _currentPointIndex = spline.Count - 1;
            }
            base.FixedUpdate();
        }

        protected override float GetSteerInput()
        {
            var targetPosition = spline[_currentPointIndex].Position;
            Vector3 nextTargetPosition;
            if (_currentPointIndex >= spline.Count - 1)
                nextTargetPosition = targetPosition;
            else 
                nextTargetPosition = spline[_currentPointIndex + 1].Position;
            
            targetPosition.y = transform.position.y;
            nextTargetPosition.y = transform.position.y;

            var dist = Vector3.Distance(transform.position, targetPosition);
            var distValue = 1 - Mathf.InverseLerp(0, 30, dist);

            var midPoint = Vector3.Lerp(targetPosition, nextTargetPosition, distValue);
            
            var angle = Vector3.SignedAngle(transform.forward, midPoint - transform.position, Vector3.up);
            return Mathf.InverseLerp(0, 45, Mathf.Abs(angle)) * Mathf.Sign(angle);
        }

        protected override float GetBrakeInput() => 0;

        protected override float GetAccelerationInput() => 1;
    }
}