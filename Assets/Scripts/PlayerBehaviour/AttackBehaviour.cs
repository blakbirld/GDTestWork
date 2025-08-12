using System.Collections.Generic;
using Animation;
using PlayerBehaviour.Configs;
using UnityEngine;

public class CombatBehaviour : MonoBehaviour
{
    [SerializeField] private Animator _animatorController;
    [SerializeField] private AttackConfig _config;

    private PlayerAnimationEventHandler _animationEventHandler;
    private IInputService _inputService;
    
    private float _attackCooldownTimeLeft;
    private float _superAttackCooldownTimeLeft;
    private bool _isAttackInProgress = false;

    private void Awake()
    {
        _animationEventHandler = GetComponent<PlayerAnimationEventHandler>();
        SubscribeAnimationEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeAnimationEvents();
    }
    
    private void SubscribeAnimationEvents()
    {
        if (!_animationEventHandler)
        {
            Debug.LogError("Animation handler is missing");
            return;
        }

        _animationEventHandler.BasicAttackHitEvent += BasicAttackHitHandler;
        _animationEventHandler.DoubleAttackFirstHitEvent += DoubleAttackHitHandler;
        _animationEventHandler.HitAnimationCompletedEvent += HitAnimationCompletedHandler;
    }

    private void UnsubscribeAnimationEvents()
    {
        if (!_animationEventHandler)
        {
            Debug.LogError("Animation handler is missing");
            return;
        }

        _animationEventHandler.BasicAttackHitEvent -= BasicAttackHitHandler;
        _animationEventHandler.DoubleAttackFirstHitEvent -= DoubleAttackHitHandler;
    }

    private void Update()
    {
        UpdateCooldowns();
        
        if (_inputService.IsAttackKeyPressed)
            TryPerformAttack();

        if (_inputService.IsSuperAttackKeyPressed)
            TryPerformSuperAttack();
    }

    private void UpdateCooldowns()
    {
        _attackCooldownTimeLeft -= Time.deltaTime;
        _superAttackCooldownTimeLeft -= Time.deltaTime;
    }
    
    private void HitAnimationCompletedHandler() => _isAttackInProgress = false;

    private void TryPerformAttack()
    {
        if(!CanPerformBaseAttack())
            return;

        _isAttackInProgress = true;
    }

    private void TryPerformSuperAttack()
    {
        if(!CanPerformDoubleAttack())
            return;

        _isAttackInProgress = true;
    }

    private bool CanPerformBaseAttack()
    {
        return !_isAttackInProgress;
    }
    
    private bool CanPerformDoubleAttack()
    {
        if (_isAttackInProgress)
            return false;
        
        return _superAttackCooldownTimeLeft > 0;
    }
    
    private List<Enemie> GetEnemiesInRange(float range)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, range);
        var enemies = new List<Enemie>(hits.Length);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out Enemie enemy))
                enemies.Add(enemy);
        }

        return enemies;
    }
    
    private void BasicAttackHitHandler()
    {
        var enemies = GetEnemiesInRange(_config.attackRange);
        if (enemies.Count == 0)
            return;

        for (var index = 0; index < enemies.Count; index++)
        {
            var enemy = enemies[index];
            enemy.TakeDamage(_config.attackDamage);
        }
    }

    private void DoubleAttackHitHandler()
    {
        var enemies = GetEnemiesInRange(_config.superAttackRange);
        if (enemies.Count == 0)
            return;

        for (var index = 0; index < enemies.Count; index++)
        {
            var enemy = enemies[index];
            enemy.TakeDamage(_config.superAttackDamage);
        }
    }
}