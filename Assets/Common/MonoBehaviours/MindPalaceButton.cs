using Common.Data;
using UnityEngine;

namespace Common.MonoBehaviours
{
    public class MindPalaceButton : MonoBehaviour
    {
        public BoolWrapper isNewFragmentPresent;

        public BoolWrapper isUsableFragmentPresent;

        public BoolWrapper isMindPalaceButtonInteractable;

        private void Awake()
        {
            Debug.Assert(isNewFragmentPresent != null, $"{nameof(isNewFragmentPresent)} expected to be non-null");
            Debug.Assert(isUsableFragmentPresent != null, $"{nameof(isUsableFragmentPresent)} expected to be non-null");
            Debug.Assert(isMindPalaceButtonInteractable != null, $"{nameof(isMindPalaceButtonInteractable)} expected to be non-null");
            isNewFragmentPresent.Changed += OneFlagChanged;
            isUsableFragmentPresent.Changed += OneFlagChanged;
        }

        private void OnDestroy()
        {
            isNewFragmentPresent.Changed -= OneFlagChanged;
            isUsableFragmentPresent.Changed -= OneFlagChanged;
        }

        private void OneFlagChanged()
        {
            if (isNewFragmentPresent || isUsableFragmentPresent)
            {
                Debug.Log($"Mind Palace button enabled; new frag: {isNewFragmentPresent.currentValue}; usable frag: {isUsableFragmentPresent.currentValue}.\");");
                isMindPalaceButtonInteractable.Set(true);
            }
            else
            {
                Debug.Log($"Mind Palace button disabled; new frag: {isNewFragmentPresent.currentValue}; usable frag: {isUsableFragmentPresent.currentValue}.\");");
                isMindPalaceButtonInteractable.Set(false);
            }
        }
    }
}