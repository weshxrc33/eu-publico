// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UserKeyActionManager : SingletonModule<UserKeyActionManager> // TypeDefIndex: 38805
{

	// Fields
	private List<uint> m_ActionGroupStack; // 0x18
	private Dictionary<string, List<UIButton>> m_ActionButtons; // 0x20
	private Dictionary<string, KeyActionSettingData> m_KeyCodeMapping; // 0x28
	[CompilerGenerated]
	private string <KeyActionForEscape>k__BackingField; // 0x30
	public Dictionary<string, KeyCode> ChangedKeyActionSettingMapping; // 0x38
	private Dictionary<string, KeyCode> m_DefaultKeyCodeMapping; // 0x40
	private Dictionary<uint, KeyCodeDescSettingData> m_KeyCodeDescMapping; // 0x48
	private static readonly string[] ActionGroupKey; // 0x0
	public const string KEY_ACTION_SETTING_CHANGE_SAVE_KEY = "KeyActionSetting_ChangeSaveKey";

	// Properties
	public string KeyActionForEscape { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x71610B4 Offset: 0x71610B4 VA: 0x71610B4
	public string get_KeyActionForEscape() { }

	[CompilerGenerated]
	// RVA: 0x71610BC Offset: 0x71610BC VA: 0x71610BC
	private void set_KeyActionForEscape(string value) { }

	// RVA: 0x71610C4 Offset: 0x71610C4 VA: 0x71610C4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x71617C4 Offset: 0x71617C4 VA: 0x71617C4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x71610F8 Offset: 0x71610F8 VA: 0x71610F8
	private void LoadPresetKeyCodeMapping() { }

	// RVA: 0x71615D4 Offset: 0x71615D4 VA: 0x71615D4
	private void LoadKeyCodeDescMapping() { }

	// RVA: 0x7161318 Offset: 0x7161318 VA: 0x7161318
	private void LoadChangedKeyActionSettingFromKeyValue() { }

	// RVA: 0x716194C Offset: 0x716194C VA: 0x716194C
	public KeyCodeDescSettingData GetKeyCodeDescData(KeyCode keyCode) { }

	// RVA: 0x71619D0 Offset: 0x71619D0 VA: 0x71619D0
	public void UpdateKeyCodeMappingToInputSDK() { }

	// RVA: 0x71619D8 Offset: 0x71619D8 VA: 0x71619D8
	public Dictionary<string, KeyActionSettingData> GetKeyCodeMap() { }

	// RVA: 0x71619E0 Offset: 0x71619E0 VA: 0x71619E0
	public void ResetDefaultKeyActionSetting() { }

	// RVA: 0x7161C20 Offset: 0x7161C20 VA: 0x7161C20
	public KeyCode GetBindKeyCode(string name) { }

	// RVA: 0x7161868 Offset: 0x7161868 VA: 0x7161868
	public void RebindKeyCode(string name, KeyCode kc) { }

	// RVA: 0x7161CBC Offset: 0x7161CBC VA: 0x7161CBC
	public void RegisterActionButton(string name, UIButton btn) { }

	// RVA: 0x7162188 Offset: 0x7162188 VA: 0x7162188
	public Dictionary<string, List<UIButton>> GetKeyActionButtons() { }

	// RVA: 0x7162190 Offset: 0x7162190 VA: 0x7162190
	public bool ShouldLockCameraRotation() { }

	// RVA: 0x7162300 Offset: 0x7162300 VA: 0x7162300
	public bool ShouldLockKeyCodeAction(string kcMapName) { }

	// RVA: 0x7162504 Offset: 0x7162504 VA: 0x7162504
	public void SetCursorLocked(bool b) { }

	// RVA: 0x7162590 Offset: 0x7162590 VA: 0x7162590
	public void ClearActionGroup() { }

	// RVA: 0x7162648 Offset: 0x7162648 VA: 0x7162648
	public void SetCurActionGroup(uint cur) { }

	// RVA: 0x7162778 Offset: 0x7162778 VA: 0x7162778
	private void SetCurActionGroupInternal(uint cur) { }

	// RVA: 0x715DED0 Offset: 0x715DED0 VA: 0x715DED0
	public bool IgnoreWhenUIHover(string kcName) { }

	// RVA: 0x7162284 Offset: 0x7162284 VA: 0x7162284
	public uint CurActionGroup() { }

	// RVA: 0x71628AC Offset: 0x71628AC VA: 0x71628AC
	public void SetPreviousActiveGroup(uint requestCurGroup = 0) { }

	// RVA: 0x7161E74 Offset: 0x7161E74 VA: 0x7161E74
	public UILabel SetButtonKeyCodeNameLabel(string kcName, Transform parent) { }

	// RVA: 0x7162A4C Offset: 0x7162A4C VA: 0x7162A4C
	public string GetKeyCodeDescByKeyAction(string keyAction) { }

	// RVA: 0x7162C08 Offset: 0x7162C08 VA: 0x7162C08
	public void Clean() { }

	// RVA: 0x7162C5C Offset: 0x7162C5C VA: 0x7162C5C
	public void .ctor() { }

	// RVA: 0x7162E68 Offset: 0x7162E68 VA: 0x7162E68
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EActionGroup // TypeDefIndex: 38803
{

	// Fields
	public int value__; // 0x0
	public const UserKeyActionManager.EActionGroup Normal = 0;
	public const UserKeyActionManager.EActionGroup Inventory = 1;
	public const UserKeyActionManager.EActionGroup MiniMap = 2;
	public const UserKeyActionManager.EActionGroup Shopping = 3;
	public const UserKeyActionManager.EActionGroup Setting = 4;
	public const UserKeyActionManager.EActionGroup ChatRoulette = 5;
	public const UserKeyActionManager.EActionGroup ChatMenu = 6;
	public const UserKeyActionManager.EActionGroup Grenade = 7;
	public const UserKeyActionManager.EActionGroup TeamParachute = 8;
	public const UserKeyActionManager.EActionGroup MedKit = 9;
	public const UserKeyActionManager.EActionGroup AuxAim = 10;
	public const UserKeyActionManager.EActionGroup Chat = 11;
	public const UserKeyActionManager.EActionGroup Observer = 12;
	public const UserKeyActionManager.EActionGroup MatchResult = 13;
	public const UserKeyActionManager.EActionGroup TeamLeaderChangeMenu = 14;
	public const UserKeyActionManager.EActionGroup DualActiveSkillSelect = 15;
	public const UserKeyActionManager.EActionGroup All = 16;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 38804
{

	// Fields
	public uint requestCurGroup; // 0x10

	// Methods

	// RVA: 0x7162A44 Offset: 0x7162A44 VA: 0x7162A44
	public void .ctor() { }

	// RVA: 0x7162FE4 Offset: 0x7162FE4 VA: 0x7162FE4
	internal bool <SetPreviousActiveGroup>b__0(uint a) { }
}
