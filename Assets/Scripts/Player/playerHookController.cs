using Fishing_Test.Fishes;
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
        }
        private void getReferences()
        {
            _animator = GetComponentInChildren<Animator>();
        }
        #endregion

        #region Events
        private void OnFishBite(fishHookDetectorController obj)
        {
            _currentCatchingFish = obj;
            _animator.Play("Bite");
        }
        #endregion
    }
}
