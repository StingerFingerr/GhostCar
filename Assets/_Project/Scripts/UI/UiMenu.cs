using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.UI
{
    public class UiMenu : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Text info;

        public void ShowInfo(string text) => 
            info.text = text;

        public async UniTask WaitContinue(CancellationToken token)
        {
            continueButton.gameObject.SetActive(true);
            await continueButton.OnClickAsync(token);
            continueButton.gameObject.SetActive(false);
        }

        public async UniTask WaitStart(CancellationToken token)
        {
            startButton.gameObject.SetActive(true);
            await startButton.OnClickAsync(token);
            startButton.gameObject.SetActive(false);
        }
    }
}