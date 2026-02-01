using Fishing_Test.Player;
using System;
using UnityEngine;

namespace Fishing_Test.Fishes
{
    public class fishHookDetectorController : MonoBehaviour
    {
        #region Actions
        public static event Action<fishHookDetectorController> OnFishBite;
        #endregion

        #region Serialized Fields
        [SerializeField, Range(0, 1)]
        private float _hookBiteProbability;
        #endregion

        #region Mono
        private void OnTriggerEnter(Collider other)
        {
            Debug.Log($"{this.name}:Collided with hook.");

            if (canBite())
            {
                Debug.Log($"{this.name}:Bit hook.");
                OnFishBite?.Invoke(this);
            }
        }
        #endregion

        #region Private Methods
        private bool canBite()
        {
            return UnityEngine.Random.Range(float.MinValue, 1f) <= _hookBiteProbability&&!playerHookController.IsCatching;
        }
        #endregion

        #region Events
        #endregion
    }
}
