using InputService;
using PlayerBehaviour;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int _addHpOnEnemyKill = 5;

    public float Hp;
    private float lastAttackTime = 0;
    private bool isDead = false;
    public Animator AnimatorController;
    private IInputService _playerInputService;

    private AttackBehaviour _attackBehaviour;
    private MovementBehaviour _movementBehaviour;

    private void Awake()
    {
        //Should be replaced with DI
        _playerInputService = new PCInputService();
        _attackBehaviour = GetComponent<AttackBehaviour>();
        _movementBehaviour = GetComponent<MovementBehaviour>();

        if (_attackBehaviour == null || _movementBehaviour == null)
        {
            Debug.LogError("Missing behaviour components");
            return;            
        }
        
        _attackBehaviour.SetInputService(_playerInputService);
        _movementBehaviour.SetInputService(_playerInputService);

        SceneManager.Instance.EnemyKilledEvent += AddHpOnEnemyKill;
    }

    private void OnDestroy()
    {
        SceneManager.Instance.EnemyKilledEvent -= AddHpOnEnemyKill;
    }

    private void AddHpOnEnemyKill()
    {
        ChangeHP(_addHpOnEnemyKill);
    }

    private void ChangeHP(int value) => Hp += value;

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        if (Hp <= 0)
        {
            Die();
            return;
        }
    }

    private void Die()
    {
        isDead = true;
        AnimatorController.SetTrigger("Die");

        SceneManager.Instance.GameOver();
    }
}
