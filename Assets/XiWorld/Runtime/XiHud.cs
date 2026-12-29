// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - the clean screen: nothing on screen while you play, the header only for a moment at
// start and while a menu is open, titles shown only for the selected item (Xi's rules). Holds the Gamebar,
// the controls card (H), the Muse profile card (F2) and settings. On a flat screen these draw with IMGUI;
// in a headset the Gamebar is a floating panel in front of you.
using UnityEngine;

namespace XiWorld
{
    public class XiHud : MonoBehaviour
    {
        struct Entry
        {
            public string name, blurb; public Act action; public System.Action callback;
            public Entry(string n, string b, Act a, System.Action cb = null) { name = n; blurb = b; action = a; callback = cb; }
        }
        enum Act { None, Close, Settings, Profile, Callback }
        enum Panel { None, Gamebar, Settings, Profile }

        // Lantern, Redline and Sentinel are full games inside XiWorld, not quests.
        static readonly Entry[] BaseGames =
        {
            new Entry("XiWorld", "The hologram street. You are here.", Act.Close),
            new Entry("Quests", "Nine quests as yourself. Coming to Unity XiWorld next.", Act.None),
            new Entry("Theatre", "Watch together on an extra-large browser wall. Coming soon.", Act.None),
            new Entry("XiRo: Lantern Over Victoria", "Full game, played inside XiWorld. Coming soon.", Act.None),
            new Entry("XiRo: Redline", "Full racing game, played inside XiWorld. Coming soon.", Act.None),
            new Entry("XiRo: Sentinel", "Full first-person game, played inside XiWorld. Coming soon.", Act.None),
            new Entry("Muse profile", "Your Muse name and avatar.", Act.Profile),
            new Entry("Settings", "Voice, graphics and turning.", Act.Settings),
        };

        // Base entries first, then anything an add-on registered (XiGamebar.Add), then profile and settings.
        Entry[] Games = BaseGames;

        void BuildEntries()
        {
            var list = new System.Collections.Generic.List<Entry>();
            for (int i = 0; i < BaseGames.Length - 2; ++i) list.Add(BaseGames[i]);
            foreach (var x in XiGamebar.Extras) list.Add(new Entry(x.name, x.blurb, Act.Callback, x.onChoose));
            list.Add(BaseGames[BaseGames.Length - 2]);
            list.Add(BaseGames[BaseGames.Length - 1]);
            Games = list.ToArray();
        }

        public XiPlayer player;
        Panel _panel = Panel.None;
        int _sel;
        int _settingsSel;
        bool _controlsCard;
        float _headerUntil;
        string _nameField = "", _avatarField = "xiro";
        GUIStyle _title, _item, _itemSel, _small, _box;
        TextMesh _vrText;
        Transform _vrPanel;

        void Start()
        {
            BuildEntries();
            _headerUntil = Time.unscaledTime + 4f;
            // First start on a flat screen asks for the Muse name and avatar. In a headset you start as
            // XiRo and set the profile from the PC (typing in VR comes with the Quest version).
            if (!MuseProfile.IsSet && !XiInput.XrActive) OpenProfile();
            else LockCursor(true);
        }

        void Update()
        {
            var f = player != null ? player.LastInput : default;

            if (f.gamebar) { if (_panel == Panel.Gamebar) Close(); else OpenGamebar(); }
            if (f.controlsCard && _panel == Panel.None) _controlsCard = !_controlsCard;
            if (f.profile) OpenProfile();

            if (_panel == Panel.Gamebar)
            {
                if (f.menuUp) _sel = (_sel + Games.Length - 1) % Games.Length;
                if (f.menuDown) _sel = (_sel + 1) % Games.Length;
                if (f.select) Choose(Games[_sel]);
                if (f.back) Close();
            }
            else if (_panel == Panel.Settings)
            {
                if (f.menuUp) _settingsSel = (_settingsSel + 2) % 3;
                if (f.menuDown) _settingsSel = (_settingsSel + 1) % 3;
                if (f.select) ToggleSetting(_settingsSel);
                if (f.back) { XiSettings.Save(); OpenGamebar(); }
            }
            else if (_panel == Panel.Profile)
            {
                if (f.back || (XiInput.XrActive && f.select)) Close();
            }
            else if (_panel == Panel.None && f.releaseCursor) LockCursor(false);

            if (_panel == Panel.None && !XiInput.XrActive && Cursor.lockState != CursorLockMode.Locked && f.click)
                LockCursor(true);

            if (player != null) player.MenuOpen = _panel != Panel.None;
            UpdateVrPanel();
        }

        void OpenGamebar() { _panel = Panel.Gamebar; _sel = Mathf.Clamp(_sel, 0, Games.Length - 1); LockCursor(false); }
        void Close() { _panel = Panel.None; LockCursor(true); _headerUntil = 0f; }

        void OpenProfile()
        {
            _panel = Panel.Profile;
            _nameField = MuseProfile.Name;
            _avatarField = string.IsNullOrEmpty(MuseProfile.Avatar) ? "xiro" : MuseProfile.Avatar;
            LockCursor(false);
        }

        void Choose(Entry e)
        {
            switch (e.action)
            {
                case Act.Close: Close(); break;
                case Act.Settings: _panel = Panel.Settings; _settingsSel = 0; break;
                case Act.Profile: OpenProfile(); break;
                case Act.Callback: Close(); e.callback?.Invoke(); break;
            }
        }

        void ToggleSetting(int i)
        {
            if (i == 0) XiSettings.Voice = !XiSettings.Voice;
            else if (i == 1) XiSettings.Graphics = (GraphicsLevel)(((int)XiSettings.Graphics + 1) % 3);
            else XiSettings.SnapTurn = !XiSettings.SnapTurn;
            XiSettings.Save();
            XiWorldBoot.ApplyGraphics();
        }

        static void LockCursor(bool locked)
        {
            if (XiInput.XrActive) return;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        string SettingLabel(int i)
        {
            if (i == 0) return "Voice control: " + (XiSettings.Voice ? "On" : "Off");
            if (i == 1) return "Graphics: " + XiSettings.Graphics;
            return "Turning in VR: " + (XiSettings.SnapTurn ? "Snap" : "Smooth");
        }

        void Styles()
        {
            if (_title != null) return;
            _title = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            _title.normal.textColor = new Color(0.6f, 0.95f, 1f);
            _item = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            _item.normal.textColor = new Color(0.75f, 0.85f, 0.95f, 0.85f);
            _itemSel = new GUIStyle(_item) { fontStyle = FontStyle.Bold };
            _itemSel.normal.textColor = new Color(0.1f, 0.9f, 1f);
            _small = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            _small.normal.textColor = new Color(0.8f, 0.88f, 0.95f, 0.9f);
            _box = new GUIStyle(GUI.skin.box);
            var bg = new Texture2D(1, 1); bg.SetPixel(0, 0, new Color(0.01f, 0.03f, 0.07f, 0.72f)); bg.Apply();
            _box.normal.background = bg;
        }

        void OnGUI()
        {
            Styles();
            bool header = _panel != Panel.None || Time.unscaledTime < _headerUntil;
            if (header) GUI.Label(new Rect(24, 16, 600, 32), "XiWorld · " + MuseProfile.DisplayName, _title);

            if (_panel == Panel.Gamebar)
            {
                var r = new Rect(24, 60, 420, 64 + Games.Length * 30);
                GUI.Box(r, GUIContent.none, _box);
                for (int i = 0; i < Games.Length; ++i)
                {
                    var row = new Rect(r.x + 16, r.y + 12 + i * 30, r.width - 32, 28);
                    if (GUI.Button(row, Games[i].name, i == _sel ? _itemSel : _item)) { _sel = i; Choose(Games[i]); }
                }
                GUI.Label(new Rect(r.x + 16, r.yMax - 46, r.width - 32, 40), Games[_sel].blurb, _small);
            }
            else if (_panel == Panel.Settings)
            {
                var r = new Rect(24, 60, 420, 150);
                GUI.Box(r, GUIContent.none, _box);
                for (int i = 0; i < 3; ++i)
                    if (GUI.Button(new Rect(r.x + 16, r.y + 14 + i * 32, r.width - 32, 28), SettingLabel(i), i == _settingsSel ? _itemSel : _item))
                    { _settingsSel = i; ToggleSetting(i); }
                GUI.Label(new Rect(r.x + 16, r.yMax - 30, r.width - 32, 24), "Back: Esc or B", _small);
            }
            else if (_panel == Panel.Profile)
            {
                var r = new Rect(24, 60, 440, 220);
                GUI.Box(r, GUIContent.none, _box);
                GUI.Label(new Rect(r.x + 16, r.y + 12, r.width - 32, 24), "Your Muse name", _item);
                _nameField = GUI.TextField(new Rect(r.x + 16, r.y + 40, r.width - 32, 26), _nameField, 24);
                GUI.Label(new Rect(r.x + 16, r.y + 76, r.width - 32, 24), "Avatar", _item);
                string[] avatars = { "xiro", "jaguar", "custom" };
                for (int i = 0; i < avatars.Length; ++i)
                {
                    bool on = _avatarField == avatars[i] || (i == 2 && _avatarField.StartsWith("custom"));
                    if (GUI.Button(new Rect(r.x + 16 + i * 130, r.y + 104, 120, 28), avatars[i], on ? _itemSel : _item))
                        _avatarField = i == 2 ? "custom:avatar.png" : avatars[i];
                }
                GUI.Label(new Rect(r.x + 16, r.y + 138, r.width - 32, 40),
                    "Custom: put your picture as avatar.png in the Avatars folder.", _small);
                if (GUI.Button(new Rect(r.x + 16, r.y + 180, 120, 28), "Save", _itemSel))
                {
                    MuseProfile.Save(_nameField, _avatarField);
                    Close();
                }
                if (GUI.Button(new Rect(r.x + 150, r.y + 180, 160, 28), "Play as XiRo", _item)) Close();
            }
            else if (_controlsCard)
            {
                var r = new Rect(24, Screen.height - 190, 360, 166);
                GUI.Box(r, GUIContent.none, _box);
                GUI.Label(new Rect(r.x + 16, r.y + 12, r.width - 32, r.height - 24),
                    "Move: WASD or left stick\nLook: mouse or right stick\nJump: Space or A\nGamebar: Tab or View\nProfile: F2\nHide this card: H or Y", _small);
            }
        }

        // In a headset IMGUI is not visible, so the Gamebar list floats 1.2 m in front of you.
        void UpdateVrPanel()
        {
            bool show = XiInput.XrActive && _panel != Panel.None && player != null;
            if (!show) { if (_vrPanel != null) _vrPanel.gameObject.SetActive(false); return; }
            if (_vrPanel == null)
            {
                var go = new GameObject("VR menu");
                _vrPanel = go.transform;
                _vrText = go.AddComponent<TextMesh>();
                var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                _vrText.font = font;
                go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
                _vrText.characterSize = 0.012f; _vrText.fontSize = 64; _vrText.anchor = TextAnchor.MiddleCenter;
                _vrText.color = new Color(0.6f, 0.95f, 1f);
            }
            _vrPanel.gameObject.SetActive(true);
            var eye = player.Eye.transform;
            Vector3 fwd = Vector3.ProjectOnPlane(eye.forward, Vector3.up).normalized;
            if (fwd.sqrMagnitude < 0.01f) fwd = player.transform.forward;
            _vrPanel.position = eye.position + fwd * 1.2f;
            _vrPanel.rotation = Quaternion.LookRotation(fwd, Vector3.up);

            var sb = new System.Text.StringBuilder("XiWorld · " + MuseProfile.DisplayName + "\n\n");
            if (_panel == Panel.Profile)
                sb.Append("Set your Muse name on the PC.\nPress A or B to go on as ").Append(MuseProfile.DisplayName).Append('.');
            else if (_panel == Panel.Settings)
                for (int i = 0; i < 3; ++i) sb.Append(i == _settingsSel ? "> " : "  ").Append(SettingLabel(i)).Append('\n');
            else
            {
                for (int i = 0; i < Games.Length; ++i) sb.Append(i == _sel ? "> " : "  ").Append(Games[i].name).Append('\n');
                sb.Append('\n').Append(Games[_sel].blurb);
            }
            _vrText.text = sb.ToString();
        }
    }
}
