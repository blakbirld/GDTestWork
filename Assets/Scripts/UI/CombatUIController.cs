using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CombatUIController: MonoBehaviour
    {
        [SerializeField] private Text killedEnemiesText;
        [SerializeField] private Text wavesText;
        [SerializeField] private SceneManager sceneManager;

        private int _totalWavesCount;
        
        private void OnEnable()
        {
            sceneManager.EnemyKilledEvent += AddKilledEnemy;
            sceneManager.WaveStartedEvent += UpdateWaveCount;

            _totalWavesCount = sceneManager.GetTotalWavesCount;
        }
        
        private void UpdateWaveCount(int currentWave)
        {
            wavesText.text = $"Total: {_totalWavesCount}, Current: {currentWave}";
        }

        private void OnDestroy()
        {
            sceneManager.EnemyKilledEvent -= AddKilledEnemy;
            sceneManager.WaveStartedEvent -= UpdateWaveCount;
        }

        private readonly StringBuilder _stringBuilder = new();

        private void AddKilledEnemy(string enemyName)
        {
            _stringBuilder.AppendLine(enemyName);
            killedEnemiesText.text = _stringBuilder.ToString();
        }
    }
}