using System;
using Animation;
using PlayerBehaviour.Configs;
using UnityEngine;

public class CombatBehaviour : MonoBehaviour
{
    [SerializeField] private Animator _animatorController;
    [SerializeField] private AttackConfig _config;
          
    private IInputService _inputService;
    private float _attackCooldownTimeLeft;
    private float _superAttackCooldownTimeLeft;

    private PlayerAnimationEventHandler _animationEventHandler;

    private void Awake()
    {
        _animationEventHandler = GetComponent<PlayerAnimationEventHandler>();
        SubscribeAnimationEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeAnimationEvents();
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
    
    private void TryPerformAttack()
    {
        if(_attackCooldownTimeLeft > 0)
            return;
    }

    private void TryPerformSuperAttack()
    {
        if(_superAttackCooldownTimeLeft > 0)
            return;
        
    }
    
    private void SubscribeAnimationEvents()
    {
        if (!_animationEventHandler)
        {
            Debug.LogError("Animation handler is missing");
            return;
        }

        _animationEventHandler.BasicAttackHitEvent += TryPerformAttack;
        _animationEventHandler.DoubleAttackFirstHitEvent += TryPerformSuperAttack;
    }
    
    private void UnsubscribeAnimationEvents()
    {
        if (!_animationEventHandler)
        {
            Debug.LogError("Animation handler is missing");
            return;
        }

        _animationEventHandler.BasicAttackHitEvent -= TryPerformAttack;
        _animationEventHandler.DoubleAttackFirstHitEvent -= TryPerformSuperAttack;
    }
}