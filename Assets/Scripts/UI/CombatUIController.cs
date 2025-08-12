using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CombatUIController: MonoBehaviour
    {
        [SerializeField] private Text killedEnemiesText;
        [SerializeField] private SceneManager sceneManager;
        
        private void OnEnable()
        {
            sceneManager.EnemyKilledEvent += AddKilledEnemy;
        }

        private void OnDestroy()
        {
            sceneManager.EnemyKilledEvent -= AddKilledEnemy;
        }

        private readonly StringBuilder _stringBuilder = new();

        private void AddKilledEnemy(string enemyName)
        {
            _stringBuilder.AppendLine(enemyName);
            killedEnemiesText.text = _stringBuilder.ToString();
        }
    }
}