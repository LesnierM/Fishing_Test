using Fishing_Test.Fishes;
using Fishing_Test.Logic;
using System;
using UnityEngine;

namespace Fishing_Test.Player
{
    public class playerHookController : MonoBehaviour
    {
        #region Actions
        public static event Action<fishHookDetectorController> OnFishGotLoose;
        #endregion

        #region Private Fields
        private Animator _animator;

        private fishHookDetectorController _currentCatchingFish;

        private static bool _isCatching;
        #endregion

        #region Mono
        private void Awake()
        {
            subscribeToEvents();
            getReferences();
        }
        #endregion

        #region Private Methods
        private void subscribeToEvents()
        {
            fishHookDetectorController.OnFishBite += OnFishBite;
            fishCatchController.OnTimeElapsed += OnTimeElapsed;
        }
        private void getReferences()
        {
            _animator = GetComponentInChildren<Animator>();
        }
        #endregion

        #region Events
        private void OnTimeElapsed()
        {
            _isCatching = false;

            OnFishGotLoose?.Invoke(_currentCatchingFish);
            _animator.Play("FishingIdle");
        }
        private void OnFishBite(fishHookDetectorController obj)
        {
            _isCatching = true;
            _currentCatchingFish = obj;

            _animator.Play("Bite");
        }
        #endregion

        #region Properties
        public static bool IsCatching { get => _isCatching; }
        #endregion
    }

}
