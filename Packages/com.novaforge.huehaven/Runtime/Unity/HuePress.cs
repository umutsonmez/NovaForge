using System;
using NovaForge.UI;
using NovaForge.Unity.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>Press feedback for every Hue button: gentle scale, click sound, light haptic.</summary>
    public sealed class HuePress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private float _target = 1f, _scale = 1f;
        private Button _button;

        private void Awake() => _button = GetComponent<Button>();

        public void OnPointerDown(PointerEventData e)
        {
            if (_button != null && !_button.interactable) return;
            _target = 0.96f;
            enabled = true;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (_target < 1f && _button != null && _button.interactable) Click();
            _target = 1f;
            enabled = true;
        }

        public void OnPointerExit(PointerEventData e)
        {
            _target = 1f;
            enabled = true;
        }

        public static void Click()
        {
            if (AudioService.Instance != null) AudioService.Instance.PlaySfx(SoundIds.ButtonClick);
            Haptics.Play(HapticStrength.Light);
        }

        private void Update()
        {
            _scale = Mathf.MoveTowards(_scale, _target, Time.unscaledDeltaTime * 1.6f);
            transform.localScale = new Vector3(_scale, _scale, 1f);
            if (Mathf.Approximately(_scale, _target)) enabled = false;
        }
    }
}
