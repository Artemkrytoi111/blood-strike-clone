// Слайд (подкат): стрельба во время слайда разрешена, инерция сохраняется,
// прыжок отменяет слайд (slide-cancel). Скорость — по чистой логике SlidePhysics.
// PROPOSED: начальная скорость слайда 9 м/с, спад 4 м/с².
using System;
using BloodStrikeClone.Logic;
using UnityEngine;

namespace BloodStrikeClone.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class SlideController : MonoBehaviour
    {
        public float slideInitialSpeed = 9f;
        public float slideDecayPerSecond = 4f;

        public bool IsSliding { get; private set; }

        /// <summary>Множитель следующего слайда (Power Slide Ethan — 1.6, PROPOSED).</summary>
        public float NextSlideSpeedMultiplier { get; private set; } = 1f;

        /// <summary>Постоянный множитель скорости слайда (пассивка Ethan).</summary>
        public float PassiveSpeedMultiplier { get; set; } = 1f;

        public event Action OnSlideStarted;
        public event Action OnSlideEnded;

        private MovementController _movement;
        private float _slideTime;
        private float _currentInitialSpeed;

        private void Awake()
        {
            _movement = GetComponent<MovementController>();
        }

        /// <summary>Усилить следующий слайд (пассивка Ethan). Сбрасывается после слайда.</summary>
        public void ApplyPowerSlide(float multiplier)
        {
            NextSlideSpeedMultiplier = Mathf.Max(1f, multiplier);
        }

        public void TryStartSlide()
        {
            if (IsSliding)
            {
                return;
            }

            if (_movement == null || _movement.CurrentSpeed < 4f)
            {
                return;
            }

            _currentInitialSpeed = slideInitialSpeed * NextSlideSpeedMultiplier * PassiveSpeedMultiplier;
            NextSlideSpeedMultiplier = 1f;
            _slideTime = 0f;
            IsSliding = true;
            OnSlideStarted?.Invoke();
        }

        public void CancelSlide()
        {
            if (!IsSliding)
            {
                return;
            }

            IsSliding = false;
            if (_movement != null)
            {
                _movement.OverrideActive = false;
            }

            OnSlideEnded?.Invoke();
        }

        private void Update()
        {
            if (!IsSliding || _movement == null)
            {
                return;
            }

            _slideTime += Time.deltaTime;
            float speed = SlidePhysics.SpeedAt(_currentInitialSpeed, _slideTime, slideDecayPerSecond);
            if (speed < 2.5f)
            {
                CancelSlide();
                return;
            }

            Vector3 slideDir = transform.forward;
            slideDir.y = 0f;
            slideDir.Normalize();
            _movement.OverrideVelocity = slideDir * speed;
            _movement.OverrideActive = true;
        }
    }
}
