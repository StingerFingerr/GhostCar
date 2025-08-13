using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace _Project.Scripts
{
    public class Bootstrap : MonoBehaviour
    {
        private GameLoop _gameLoop;

        [Inject]
        private void Construct(GameLoop gameLoop)
        {
            _gameLoop = gameLoop;
        }
        
        private void Start()
        {
            //load scene

            _gameLoop.StartLoop(this.GetCancellationTokenOnDestroy()).Forget();
        }
    }
}