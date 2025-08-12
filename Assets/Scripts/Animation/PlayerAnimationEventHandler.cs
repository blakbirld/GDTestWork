using System;
using UnityEngine;

namespace Animation
{
    public class PlayerAnimationEventHandler: MonoBehaviour
    {
        public event Action OnBasicAttackHit;
        public event Action OnSuperAttackHit;

        public void RegularAttackHitHandler() => OnBasicAttackHit?.Invoke();
        public void DoubleAttackFirstHitHandler() => OnSuperAttackHit?.Invoke();
        public void DoubleAttackSecondHitHandler() => OnSuperAttackHit?.Invoke();
    }
}