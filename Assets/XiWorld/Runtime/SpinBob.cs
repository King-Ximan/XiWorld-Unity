// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - slow spin and float for the core and the floating cubes (C++ spinSpeed, bobAmount, bobPhase).
using UnityEngine;

namespace XiWorld
{
    public class SpinBob : MonoBehaviour
    {
        public float spinSpeed;    // radians per second around Y
        public float bobAmount;    // metres
        public float bobPhase;
        Vector3 _home;

        void Start() { _home = transform.localPosition; }

        void Update()
        {
            float t = Time.time;
            if (spinSpeed != 0f) transform.Rotate(0f, spinSpeed * Mathf.Rad2Deg * Time.deltaTime, 0f, Space.World);
            if (bobAmount != 0f) transform.localPosition = _home + new Vector3(0f, Mathf.Sin(t * 1.5f + bobPhase) * bobAmount, 0f);
        }
    }
}
