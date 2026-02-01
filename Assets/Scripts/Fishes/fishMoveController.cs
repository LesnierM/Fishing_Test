using Fishing_Test.Player;
using UnityEngine;

namespace Fishing_Test.Fishes
{
    public class fishMoveController : MonoBehaviour
    {
        #region Serialized Fields
        [SerializeField]
        private float _speed;
        [SerializeField]
        private float _distanceFromDestination;
        #endregion

        #region Private Filds
        private fishPoolController _poolController;

        private Vector3 _currentDestination;

        private bool _isbitting;
        #endregion

        #region Mono
        private void Awake()
        {
            subscribeToEvents();
            getReferences();
            defineDestination();
        }
        private void FixedUpdate()
        {
            move();
        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_currentDestination, 0.05f);
        }
        private void OnDestroy()
        {
            unsubscribeFromEvents();
        }
        #endregion

        #region Private Methods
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
        private void getReferences()
        {
            _poolController = GetComponentInParent<fishPoolController>();
        }
        private void defineDestination()
        {
            _currentDestination = _poolController.GetRandomPosition();
        }
        private void move()
        {
            if (_isbitting)
                return;

            if (Vector3.Distance(transform.position, _currentDestination) < _distanceFromDestination)
                defineDestination();

            var direction = (_currentDestination - transform.position).normalized;

            transform.position = transform.position + (direction * _speed * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(direction);
        }
        #endregion

        #region Events
        private void OnFishGotLoose(fishHookDetectorController obj)
        {
            _isbitting = false;
        }
        private void OnFishBite(fishHookDetectorController obj)
        {
            _isbitting = obj.gameObject == gameObject;
        }
        #endregion
    }
}
