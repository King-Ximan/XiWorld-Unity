// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - the player: first person on a flat screen (mouse or gamepad), or a VR headset over
// OpenXR (PC VR over Link, or Meta Quest on its own). The player is their Muse avatar; XiRo only when
// no Muse name is set. Walking, jumping and gravity use a CharacterController so the street is solid.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace XiWorld
{
    [RequireComponent(typeof(CharacterController))]
    public class XiPlayer : MonoBehaviour
    {
        public const float EyeHeight = 1.6f;
        public float walkSpeed = 3.2f;
        public float jumpSpeed = 4.6f;
        public float gravity = 14f;

        public Camera Eye { get; private set; }
        public bool MenuOpen { get; set; }
        public XiFrameInput LastInput { get; private set; }

        CharacterController _cc;
        Transform _head;
        float _yaw, _pitch, _vy;
        bool _xrOriginSet;

        public static XiPlayer Create(Transform parent, Vector3 start, float yawDegrees)
        {
            var go = new GameObject("Player (Muse avatar)");
            go.transform.SetParent(parent, false);
            go.transform.position = start;
            var cc = go.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.3f; cc.center = new Vector3(0, 0.9f, 0); cc.stepOffset = 0.4f;
            var p = go.AddComponent<XiPlayer>();
            p._yaw = yawDegrees;

            var head = new GameObject("Head");
            head.transform.SetParent(go.transform, false);
            head.transform.localPosition = new Vector3(0, EyeHeight, 0);
            var cam = head.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 400f;
            cam.clearFlags = CameraClearFlags.Skybox;
            head.AddComponent<AudioListener>();
            p._head = head.transform;
            p.Eye = cam;
            return p;
        }

        void Awake() { _cc = GetComponent<CharacterController>(); }

        void OnEnable() { Application.onBeforeRender += ApplyHeadPose; }
        void OnDisable() { Application.onBeforeRender -= ApplyHeadPose; }

        void Update()
        {
            var input = XiInput.Read(MenuOpen);
            LastInput = input;
            bool xr = XiInput.XrActive;
            if (xr && !_xrOriginSet) _xrOriginSet = SetFloorOrigin();

            // Turning: mouse/stick turn the body; in VR the head turns itself and the right stick snaps 45°.
            _yaw += input.lookDelta.x + input.snapTurn * 45f;
            if (!xr) _pitch = Mathf.Clamp(_pitch - input.lookDelta.y, -85f, 85f);
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);

            // Walk toward where you look (head yaw in VR).
            float lookYaw = xr ? _head.eulerAngles.y : _yaw;
            Quaternion facing = Quaternion.Euler(0f, lookYaw, 0f);
            Vector3 move = facing * new Vector3(input.move.x, 0f, input.move.y) * walkSpeed;

            if (_cc.isGrounded)
            {
                _vy = -1f;
                if (input.jump) _vy = jumpSpeed;
            }
            else _vy -= gravity * Time.deltaTime;
            move.y = _vy;
            _cc.Move(move * Time.deltaTime);

            if (!xr) _head.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            if (transform.position.y < -30f) Respawn();
        }

        void ApplyHeadPose()
        {
            if (!XiInput.XrActive || _head == null) return;
            if (XiInput.TryHeadPose(out var pos, out var rot))
            {
                // Floor origin: the headset reports height above the floor.
                _head.localPosition = _xrOriginSet ? pos : pos + new Vector3(0, EyeHeight, 0);
                _head.localRotation = rot;
            }
        }

        static bool SetFloorOrigin()
        {
            var subsystems = new List<XRInputSubsystem>();
            SubsystemManager.GetSubsystems(subsystems);
            bool ok = false;
            foreach (var s in subsystems)
                if ((s.GetSupportedTrackingOriginModes() & TrackingOriginModeFlags.Floor) != 0)
                    ok |= s.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
            return ok;
        }

        public void Respawn()
        {
            _cc.enabled = false;
            transform.position = new Vector3(0f, 0.1f, -6f);
            _yaw = 0f; _pitch = 0f; _vy = 0f;
            _cc.enabled = true;
        }
    }
}
