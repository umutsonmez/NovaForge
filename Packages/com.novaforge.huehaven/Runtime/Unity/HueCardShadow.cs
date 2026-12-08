using System;
using NovaForge.UI;
using NovaForge.Unity.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    /// <summary>
    /// Soft shadow drawn behind a card: a sibling placed just before it that follows the card's rect (so it also works
    /// for cards placed by layout groups).
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class HueCardShadow : MonoBehaviour
    {
        public float spread = 20f, alpha = 0.055f, drop = 10f;
        private RectTransform _shadow, _rt;
        private Vector3 _lastPos;
        private Vector2 _lastSize;

        private void LateUpdate()
        {
            if (_rt == null) _rt = (RectTransform)transform;
            if (_shadow == null)
            {
                if (_rt.parent == null) return;
                var go = new GameObject(name + "Shadow", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                go.GetComponent<LayoutElement>().ignoreLayout = true;
                _shadow = (RectTransform)go.transform;
                _shadow.SetParent(_rt.parent, false);
                var img = go.GetComponent<Image>();
                img.sprite = HueUI.A != null ? HueUI.A.softShadow : null;
                img.type = Image.Type.Sliced;
                img.color = new Color(0, 0, 0, HueUI.S.Dark ? alpha * 2.5f : alpha);
                img.raycastTarget = false;
            }
            if (_shadow.GetSiblingIndex() != _rt.GetSiblingIndex() - 1)
            {
                int i = _rt.GetSiblingIndex();
                _shadow.SetSiblingIndex(i);
            }
            _shadow.gameObject.SetActive(_rt.gameObject.activeInHierarchy);
            if (_rt.localPosition == _lastPos && _rt.rect.size == _lastSize) return;
            _lastPos = _rt.localPosition;
            _lastSize = _rt.rect.size;
            _shadow.anchorMin = _shadow.anchorMax = new Vector2(0.5f, 0.5f);
            _shadow.pivot = new Vector2(0.5f, 0.5f);
            var center = _rt.localPosition + (Vector3)(Vector2.Scale(new Vector2(0.5f, 0.5f) - _rt.pivot, _rt.rect.size));
            _shadow.localPosition = center + new Vector3(0, -drop, 0);
            _shadow.sizeDelta = _rt.rect.size + new Vector2(spread * 2, spread * 2);
            _shadow.localScale = _rt.localScale;
        }

        private void OnDisable()
        {
            if (_shadow != null) _shadow.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_shadow != null) Destroy(_shadow.gameObject);
        }
    }
}
