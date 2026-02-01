using Fishing_Test.Player;
using UnityEngine;

namespace Fishing_Test.Fishes
{
    public class fishAnimationController : MonoBehaviour
    {
        #region Private Fields
        private Animator _animator;
        #endregion

        #region Mono
        private void Awake()
        {
            getReferences();
            subscribeToEvents();
        }
        private void OnDestroy()
        {
            unsubscribeFromEvents();
        }
        #endregion

        #region Private Methods
        private void getReferences()
        {
            _animator = GetComponentInChildren<Animator>();
        }
        private void subscribeToEvents()
        {
            fishHookDetectorController.OnFishBite += OnFishBite;
            playerHookController.OnFishGotLoose += OnFishGotLoose;
        }
        private void unsubscribeFromEvents()
        {
            fishHookDetectorController.OnFishBite -= OnFishBite;
            playerHookController.OnFishGotLoose -= OnFishGotLoose;
        }
        #endregion

        #region Events
        private void OnFishGotLoose(fishHookDetectorController obj)
        {
            _animator.Play("Idle");
        }
        private void OnFishBite(fishHookDetectorController obj)
        {
            if (gameObject == obj.gameObject.gameObject)
                _animator.Play("Bite");
        }
        #endregion
    }
}
