// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - one place that reads keyboard and mouse, a gamepad and VR controllers, so the rest of
// the game only asks "move", "look", "open the Gamebar". The Input System package (added by the setup
// step) is used when it is there; otherwise the old Input Manager. VR controllers come through Unity's
// built-in XR input, which works with OpenXR on PC VR and on Meta Quest.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using XRDevice = UnityEngine.XR.InputDevice;
using XRUsages = UnityEngine.XR.CommonUsages;
#if XI_INPUTSYSTEM
using UnityEngine.InputSystem;
#endif

namespace XiWorld
{
    public struct XiFrameInput
    {
        public Vector2 move;        // -1..1, x = strafe, y = forward
        public Vector2 lookDelta;   // degrees this frame (yaw, pitch)
        public float snapTurn;      // -1, 0 or 1 this frame (VR right stick)
        public bool jump;
        public bool gamebar;        // pressed this frame: Tab, View on a gamepad, Menu on the left VR controller
        public bool controlsCard;   // H, or Y on a gamepad
        public bool profile;        // F2
        public bool menuUp, menuDown, select, back;
        public bool releaseCursor;  // Esc
        public bool click;          // left mouse button pressed this frame
    }

    public static class XiInput
    {
        static readonly List<XRDevice> s_devices = new List<XRDevice>();
        static bool s_prevLeftMenu, s_prevRightA, s_prevRightB, s_prevUp, s_prevDown, s_snapArmed = true;

        public static bool XrActive => XRSettings.isDeviceActive;

        public static XiFrameInput Read(bool menuOpen)
        {
            var f = new XiFrameInput();
            float dt = Time.unscaledDeltaTime;

#if XI_INPUTSYSTEM
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            var pad = Gamepad.current;
            if (kb != null)
            {
                f.move += new Vector2((kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0), (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0));
                f.jump |= kb.spaceKey.wasPressedThisFrame && !menuOpen;
                f.gamebar |= kb.tabKey.wasPressedThisFrame;
                f.controlsCard |= kb.hKey.wasPressedThisFrame;
                f.profile |= kb.f2Key.wasPressedThisFrame;
                f.menuUp |= kb.upArrowKey.wasPressedThisFrame || (menuOpen && kb.wKey.wasPressedThisFrame);
                f.menuDown |= kb.downArrowKey.wasPressedThisFrame || (menuOpen && kb.sKey.wasPressedThisFrame);
                f.select |= kb.enterKey.wasPressedThisFrame || (menuOpen && kb.spaceKey.wasPressedThisFrame);
                f.back |= kb.escapeKey.wasPressedThisFrame;
                f.releaseCursor |= kb.escapeKey.wasPressedThisFrame;
            }
            if (mouse != null) f.click |= mouse.leftButton.wasPressedThisFrame;
            if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
                f.lookDelta += mouse.delta.ReadValue() * 0.08f * XiSettings.MouseSpeed;
            if (pad != null)
            {
                f.move += pad.leftStick.ReadValue();
                f.lookDelta += pad.rightStick.ReadValue() * 140f * dt;
                f.jump |= pad.buttonSouth.wasPressedThisFrame && !menuOpen;
                f.gamebar |= pad.selectButton.wasPressedThisFrame;
                f.controlsCard |= pad.buttonNorth.wasPressedThisFrame;
                f.menuUp |= pad.dpad.up.wasPressedThisFrame;
                f.menuDown |= pad.dpad.down.wasPressedThisFrame;
                f.select |= menuOpen && pad.buttonSouth.wasPressedThisFrame;
                f.back |= pad.buttonEast.wasPressedThisFrame;
            }
#else
            f.move += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Cursor.lockState == CursorLockMode.Locked)
                f.lookDelta += new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 2.0f * XiSettings.MouseSpeed;
            f.jump |= Input.GetKeyDown(KeyCode.Space) && !menuOpen;
            f.gamebar |= Input.GetKeyDown(KeyCode.Tab);
            f.controlsCard |= Input.GetKeyDown(KeyCode.H);
            f.profile |= Input.GetKeyDown(KeyCode.F2);
            f.menuUp |= Input.GetKeyDown(KeyCode.UpArrow) || (menuOpen && Input.GetKeyDown(KeyCode.W));
            f.menuDown |= Input.GetKeyDown(KeyCode.DownArrow) || (menuOpen && Input.GetKeyDown(KeyCode.S));
            f.select |= Input.GetKeyDown(KeyCode.Return) || (menuOpen && Input.GetKeyDown(KeyCode.Space));
            f.back |= Input.GetKeyDown(KeyCode.Escape);
            f.releaseCursor |= Input.GetKeyDown(KeyCode.Escape);
            f.click |= Input.GetMouseButtonDown(0);
#endif

            if (XrActive) ReadXr(ref f, menuOpen);

            if (f.move.sqrMagnitude > 1f) f.move.Normalize();
            if (menuOpen) { f.move = Vector2.zero; f.lookDelta = Vector2.zero; f.snapTurn = 0f; }
            return f;
        }

        static void ReadXr(ref XiFrameInput f, bool menuOpen)
        {
            var left = Device(InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller);
            var right = Device(InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller);

            if (left.isValid && left.TryGetFeatureValue(XRUsages.primary2DAxis, out Vector2 l))
            {
                f.move += Dead(l);
                bool up = l.y > 0.7f, down = l.y < -0.7f;
                f.menuUp |= up && !s_prevUp; f.menuDown |= down && !s_prevDown;
                s_prevUp = up; s_prevDown = down;
            }
            if (left.isValid && left.TryGetFeatureValue(XRUsages.menuButton, out bool menu))
            {
                f.gamebar |= menu && !s_prevLeftMenu;
                s_prevLeftMenu = menu;
            }
            if (right.isValid && right.TryGetFeatureValue(XRUsages.primary2DAxis, out Vector2 r))
            {
                if (XiSettings.SnapTurn)
                {
                    if (Mathf.Abs(r.x) > 0.75f && s_snapArmed) { f.snapTurn = Mathf.Sign(r.x); s_snapArmed = false; }
                    else if (Mathf.Abs(r.x) < 0.3f) s_snapArmed = true;
                }
                else f.lookDelta.x += Dead(r).x * 90f * Time.unscaledDeltaTime;
            }
            if (right.isValid && right.TryGetFeatureValue(XRUsages.primaryButton, out bool a))
            {
                bool pressed = a && !s_prevRightA;
                if (menuOpen) f.select |= pressed; else f.jump |= pressed;
                s_prevRightA = a;
            }
            if (right.isValid && right.TryGetFeatureValue(XRUsages.secondaryButton, out bool b))
            {
                f.back |= b && !s_prevRightB;
                s_prevRightB = b;
            }
        }

        static Vector2 Dead(Vector2 v) => v.magnitude < 0.15f ? Vector2.zero : v;

        public static XRDevice Device(InputDeviceCharacteristics c)
        {
            s_devices.Clear();
            InputDevices.GetDevicesWithCharacteristics(c, s_devices);
            return s_devices.Count > 0 ? s_devices[0] : default;
        }

        public static bool TryHeadPose(out Vector3 pos, out Quaternion rot)
        {
            pos = Vector3.zero; rot = Quaternion.identity;
            var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            if (!head.isValid) return false;
            bool okP = head.TryGetFeatureValue(XRUsages.devicePosition, out pos);
            bool okR = head.TryGetFeatureValue(XRUsages.deviceRotation, out rot);
            return okP && okR;
        }
    }
}
