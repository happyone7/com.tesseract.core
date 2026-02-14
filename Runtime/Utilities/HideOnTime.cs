using UnityEngine;

namespace Tesseract.Core
{
    public class HideOnTime : MonoBehaviour
    {
        [Tooltip("Time in seconds before auto-deactivation")]
        public float hideDelay = 3f;

        private void OnEnable()
        {
            Invoke(nameof(HideObject), hideDelay);
        }

        private void HideObject()
        {
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(HideObject));
        }
    }
}
