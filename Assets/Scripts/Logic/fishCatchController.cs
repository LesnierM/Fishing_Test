using Fishing_Test.Fishes;
using Fishing_Test.Input;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Fishing_Test.Logic
{
    public class fishCatchController : MonoBehaviour
    {
        #region Actions
        public static event Action OnTimeElapsed;
        #endregion

        #region Serialized Fields
        [SerializeField, Header("Speeds")]
        private float _indicatorSpeed;
        [SerializeField]
        private float _indicatorAcelerationDuration;
        [SerializeField, Space(5)]
        private float _fishSpeed;
        [SerializeField]
        private float _fishCatchTime;
        [SerializeField]
        private RectTransform _catchingFishUiContainer;
        [SerializeField, Header("Fields")]
        private Image _timerImageField;
        [SerializeField]
        private Image _indicatorImageField;
        [SerializeField]
        private Image _fishImageField;
        #endregion

        #region Private Fields
        private Coroutine _fishCoroutine;

        private InputActions _input;

        private float _currentAcelerationStartTime;
        #endregion

        #region Mono
        private void Awake()
        {
            subscribeToEvents();
            initialize();
        }
        #endregion

        #region Private Corroutines
        private IEnumerator indicatorRoutine()
        {
            while (true)
            {
               var aceleration = Mathf.InverseLerp(_currentAcelerationStartTime, _currentAcelerationStartTime + _indicatorAcelerationDuration, Time.time);

                Debug.Log($"{this.name}:Current aceleration-{aceleration}");

                if (_input.Player.OnClick.IsPressed())
                {
                    var maxPosition = _catchingFishUiContainer.sizeDelta.y - _indicatorImageField.rectTransform.sizeDelta.y * _indicatorImageField.rectTransform.localScale.y;

                    if (_indicatorImageField.rectTransform.anchoredPosition.y < maxPosition)
                        _indicatorImageField.rectTransform.anchoredPosition = _indicatorImageField.rectTransform.anchoredPosition + new Vector2(0, _indicatorSpeed * aceleration * Time.deltaTime);
                }
                else
                {
                    if(_indicatorImageField.rectTransform.anchoredPosition.y>0)
                        _indicatorImageField.rectTransform.anchoredPosition = _indicatorImageField.rectTransform.anchoredPosition - new Vector2(0, _indicatorSpeed * aceleration * Time.deltaTime);
                }

                yield return null;
            }
        }
        private IEnumerator moveFishRoutine(float position)
        {
            float direction = position > _fishImageField.rectTransform.anchoredPosition.y ? 1 : -1;

            while (MathF.Abs(_fishImageField.rectTransform.anchoredPosition.y - position) > 10f)
            {
                _fishImageField.rectTransform.anchoredPosition = _fishImageField.rectTransform.anchoredPosition + new Vector2(0, direction * _fishSpeed * Time.deltaTime);
                yield return null;
            }

            moveFish();
        }
        private IEnumerator timerRoutine()
        {
            var startTime = Time.time;
            var targetTime = startTime + _fishCatchTime;

            while (Time.time <= targetTime)
            {
                _timerImageField.transform.localScale = new Vector3(1, UnityEngine.Mathf.InverseLerp(startTime, targetTime, Time.time), 1);
                yield return null;
            }

            StopAllCoroutines();

            OnTimeElapsed?.Invoke();
            _catchingFishUiContainer.gameObject.SetActive(false);
        }
        #endregion

        #region Private Methods
        [ContextMenu("Start timer")]
        private void startTimer()
        {
            StartCoroutine(timerRoutine());
        }
        [ContextMenu("Move Fish")]
        private void moveFish()
        {
            if (_fishCoroutine != null)
                StopCoroutine(_fishCoroutine);

            UnityEngine.Random.InitState(DateTime.Now.Millisecond);
            var yPosition = UnityEngine.Random.Range(0, _catchingFishUiContainer.sizeDelta.y - _fishImageField.rectTransform.sizeDelta.y);

            _fishCoroutine = StartCoroutine(moveFishRoutine(yPosition));
        }
        [ContextMenu("Simulate bite")]
        private void simulateBite()
        {
            OnFishBite(default);
        }
        private void initialize()
        {
            _input = new InputActions();
            _input.Enable();
            _input.Player.OnClick.performed += OnClick_performed;
            _input.Player.OnClick.canceled += OnClick_canceled;
        }
        private void setAcelerationStartTime()
        {
            _currentAcelerationStartTime = Time.time;
        }
        private void subscribeToEvents()
        {
            fishHookDetectorController.OnFishBite += OnFishBite;
        }
        #endregion

        #region Events
        private void OnClick_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            setAcelerationStartTime();
        }
        private void OnClick_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            setAcelerationStartTime();
        }
        private void OnFishBite(fishHookDetectorController obj)
        {
            _catchingFishUiContainer.gameObject.SetActive(true);
            setAcelerationStartTime();
            startTimer();
            moveFish();
            StartCoroutine(indicatorRoutine());
        }
        #endregion
    }
}
