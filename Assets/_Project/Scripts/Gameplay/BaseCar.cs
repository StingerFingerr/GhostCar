using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts
{
    public abstract class BaseCar : MonoBehaviour
    {
        public abstract UniTask WaitFinish();

        public abstract void RespawnCar();
    }
}