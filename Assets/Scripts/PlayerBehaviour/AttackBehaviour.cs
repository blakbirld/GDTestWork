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

        _animationEventHandler.BasicAttackHitEvent += TryPerformAttack;
        _animationEventHandler.DoubleAttackFirstHitEvent += TryPerformSuperAttack;
        _animationEventHandler.HitAnimationCompletedEvent += HitAnimationCompletedHandler;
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
    }

    private void TryPerformSuperAttack()
    {
        if(!CanPerformDoubleAttack())
            return;
    }

    private bool CanPerformBaseAttack()
    {
        if (_isAttackInProgress)
            return false;
        
        throw new System.NotImplementedException();
    }
    
    private bool CanPerformDoubleAttack()
    {
        if (_isAttackInProgress)
            return false;
        
        return _superAttackCooldownTimeLeft > 0;
    }
    
}