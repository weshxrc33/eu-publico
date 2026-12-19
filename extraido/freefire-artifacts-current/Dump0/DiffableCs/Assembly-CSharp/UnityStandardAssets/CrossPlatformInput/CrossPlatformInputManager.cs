// Dll : Assembly-CSharp.dll
// Namespace: UnityStandardAssets.CrossPlatformInput
public static class CrossPlatformInputManager // TypeDefIndex: 1416
{

	// Fields
	private static VirtualInput activeInput; // 0x0
	private static VirtualInput s_TouchInput; // 0x8
	private static VirtualInput s_HardwareInput; // 0x10
	private static VirtualInput s_MobileHardwareInput; // 0x18
	[CompilerGenerated]
	private static CrossPlatformInputManager.ActiveInputMethod <CurActiveInputMethod>k__BackingField; // 0x20
	[CompilerGenerated]
	private static int <LastButtonChangedFc>k__BackingField; // 0x24
	public static bool ForceCheckButtonChange; // 0x28

	// Properties
	public static CrossPlatformInputManager.ActiveInputMethod CurActiveInputMethod { get; set; }
	public static int LastButtonChangedFc { get; set; }
	public static Vector3 mousePosition { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1FF5570 Offset: 0x1FF5570 VA: 0x1FF5570
	public static CrossPlatformInputManager.ActiveInputMethod get_CurActiveInputMethod() { }

	[CompilerGenerated]
	// RVA: 0x1FF55EC Offset: 0x1FF55EC VA: 0x1FF55EC
	private static void set_CurActiveInputMethod(CrossPlatformInputManager.ActiveInputMethod value) { }

	[CompilerGenerated]
	// RVA: 0x1FF5678 Offset: 0x1FF5678 VA: 0x1FF5678
	public static int get_LastButtonChangedFc() { }

	[CompilerGenerated]
	// RVA: 0x1FF56F4 Offset: 0x1FF56F4 VA: 0x1FF56F4
	private static void set_LastButtonChangedFc(int value) { }

	// RVA: 0x1FF5780 Offset: 0x1FF5780 VA: 0x1FF5780
	private static void .cctor() { }

	// RVA: 0x1FF5918 Offset: 0x1FF5918 VA: 0x1FF5918
	public static void SwitchActiveInputMethod(CrossPlatformInputManager.ActiveInputMethod activeInputMethod) { }

	// RVA: 0x1FF5A50 Offset: 0x1FF5A50 VA: 0x1FF5A50
	public static bool AxisExists(string name) { }

	// RVA: 0x1FF5B78 Offset: 0x1FF5B78 VA: 0x1FF5B78
	public static bool ButtonExists(string name) { }

	// RVA: 0x1FF5CA0 Offset: 0x1FF5CA0 VA: 0x1FF5CA0
	public static void RegisterVirtualAxis(CrossPlatformInputManager.VirtualAxis axis) { }

	// RVA: 0x1FF5F04 Offset: 0x1FF5F04 VA: 0x1FF5F04
	public static void RegisterVirtualButton(CrossPlatformInputManager.VirtualButton button) { }

	// RVA: 0x1FF6168 Offset: 0x1FF6168 VA: 0x1FF6168
	public static void UnRegisterVirtualAxis(string name) { }

	// RVA: 0x1FF6338 Offset: 0x1FF6338 VA: 0x1FF6338
	public static void UnRegisterVirtualButton(string name) { }

	// RVA: 0x1FF64D8 Offset: 0x1FF64D8 VA: 0x1FF64D8
	public static CrossPlatformInputManager.VirtualAxis VirtualAxisReference(string name) { }

	// RVA: 0x1FF6680 Offset: 0x1FF6680 VA: 0x1FF6680
	public static CrossPlatformInputManager.VirtualButton VirtualButtonReference(string name) { }

	// RVA: 0x1FF6828 Offset: 0x1FF6828 VA: 0x1FF6828
	public static float GetAxis(string name) { }

	// RVA: 0x1FF69BC Offset: 0x1FF69BC VA: 0x1FF69BC
	public static float GetAxisRaw(string name) { }

	// RVA: 0x1FF6914 Offset: 0x1FF6914 VA: 0x1FF6914
	private static float GetAxis(string name, bool raw) { }

	// RVA: 0x1FF6AA8 Offset: 0x1FF6AA8 VA: 0x1FF6AA8
	public static bool GetButton(string name) { }

	// RVA: 0x1FF6B48 Offset: 0x1FF6B48 VA: 0x1FF6B48
	public static bool GetButtonDown(string name) { }

	// RVA: 0x1FF6BE8 Offset: 0x1FF6BE8 VA: 0x1FF6BE8
	public static bool GetButtonUp(string name) { }

	// RVA: 0x1FF4C74 Offset: 0x1FF4C74 VA: 0x1FF4C74
	public static void SetButtonDown(string name) { }

	// RVA: 0x1FF4ED0 Offset: 0x1FF4ED0 VA: 0x1FF4ED0
	public static void SetButtonUp(string name) { }

	// RVA: 0x1FF6C88 Offset: 0x1FF6C88 VA: 0x1FF6C88
	public static void SetButtonClick(string name) { }

	// RVA: 0x1FF6D28 Offset: 0x1FF6D28 VA: 0x1FF6D28
	public static void UseButtonClick(string name) { }

	// RVA: 0x1FF6DC8 Offset: 0x1FF6DC8 VA: 0x1FF6DC8
	public static bool GetKeyCodeButton(KeyCode kc) { }

	// RVA: 0x1FF5194 Offset: 0x1FF5194 VA: 0x1FF5194
	public static void SetAxisPositive(string name) { }

	// RVA: 0x1FF54C0 Offset: 0x1FF54C0 VA: 0x1FF54C0
	public static void SetAxisNegative(string name) { }

	// RVA: 0x1FF5328 Offset: 0x1FF5328 VA: 0x1FF5328
	public static void SetAxisZero(string name) { }

	// RVA: 0x1FF6E6C Offset: 0x1FF6E6C VA: 0x1FF6E6C
	public static void SetAxis(string name, float value) { }

	// RVA: 0x1FF6F20 Offset: 0x1FF6F20 VA: 0x1FF6F20
	public static Vector3 get_mousePosition() { }

	// RVA: 0x1FF6FB4 Offset: 0x1FF6FB4 VA: 0x1FF6FB4
	public static void SetVirtualMousePositionX(float f) { }

	// RVA: 0x1FF7048 Offset: 0x1FF7048 VA: 0x1FF7048
	public static void SetVirtualMousePositionY(float f) { }

	// RVA: 0x1FF70DC Offset: 0x1FF70DC VA: 0x1FF70DC
	public static void SetVirtualMousePositionZ(float f) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ActiveInputMethod // TypeDefIndex: 1413
{

	// Fields
	public int value__; // 0x0
	public const CrossPlatformInputManager.ActiveInputMethod Hardware = 0;
	public const CrossPlatformInputManager.ActiveInputMethod Touch = 1;
	public const CrossPlatformInputManager.ActiveInputMethod MobileHardware = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VirtualAxis // TypeDefIndex: 1414
{

	// Fields
	[CompilerGenerated]
	private string <name>k__BackingField; // 0x10
	private float m_Value; // 0x18
	[CompilerGenerated]
	private bool <matchWithInputManager>k__BackingField; // 0x1C

	// Properties
	public string name { get; set; }
	public bool matchWithInputManager { get; set; }
	public float GetValue { get; }
	public float GetValueRaw { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1FF7170 Offset: 0x1FF7170 VA: 0x1FF7170
	public string get_name() { }

	[CompilerGenerated]
	// RVA: 0x1FF7178 Offset: 0x1FF7178 VA: 0x1FF7178
	private void set_name(string value) { }

	[CompilerGenerated]
	// RVA: 0x1FF7180 Offset: 0x1FF7180 VA: 0x1FF7180
	public bool get_matchWithInputManager() { }

	[CompilerGenerated]
	// RVA: 0x1FF7188 Offset: 0x1FF7188 VA: 0x1FF7188
	private void set_matchWithInputManager(bool value) { }

	// RVA: 0x1FF7190 Offset: 0x1FF7190 VA: 0x1FF7190
	public void .ctor(string name) { }

	// RVA: 0x1FF71D0 Offset: 0x1FF71D0 VA: 0x1FF71D0
	public void .ctor(string name, bool matchToInputSettings) { }

	// RVA: 0x1FF7218 Offset: 0x1FF7218 VA: 0x1FF7218
	public void Remove() { }

	// RVA: 0x1FF72A0 Offset: 0x1FF72A0 VA: 0x1FF72A0
	public void Update(float value) { }

	// RVA: 0x1FF72A8 Offset: 0x1FF72A8 VA: 0x1FF72A8
	public float get_GetValue() { }

	// RVA: 0x1FF72B0 Offset: 0x1FF72B0 VA: 0x1FF72B0
	public float get_GetValueRaw() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VirtualButton // TypeDefIndex: 1415
{

	// Fields
	[CompilerGenerated]
	private string <name>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <matchWithInputManager>k__BackingField; // 0x18
	private int m_LastPressedFrame; // 0x1C
	private int m_ReleasedFrame; // 0x20
	private bool m_Pressed; // 0x24
	private bool m_PressedDirty; // 0x25
	private bool m_Clicked; // 0x26
	private bool m_UseClicked; // 0x27

	// Properties
	public string name { get; set; }
	public bool matchWithInputManager { get; set; }
	public bool GetButton { get; }
	public bool PressDirty { get; set; }
	public bool Clicked { get; set; }
	public bool UseClicked { get; set; }
	public bool GetButtonDown { get; }
	public bool GetButtonUp { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1FF72B8 Offset: 0x1FF72B8 VA: 0x1FF72B8
	public string get_name() { }

	[CompilerGenerated]
	// RVA: 0x1FF72C0 Offset: 0x1FF72C0 VA: 0x1FF72C0
	private void set_name(string value) { }

	[CompilerGenerated]
	// RVA: 0x1FF72C8 Offset: 0x1FF72C8 VA: 0x1FF72C8
	public bool get_matchWithInputManager() { }

	[CompilerGenerated]
	// RVA: 0x1FF72D0 Offset: 0x1FF72D0 VA: 0x1FF72D0
	private void set_matchWithInputManager(bool value) { }

	// RVA: 0x1FF72D8 Offset: 0x1FF72D8 VA: 0x1FF72D8
	public void .ctor(string name) { }

	// RVA: 0x1FF7320 Offset: 0x1FF7320 VA: 0x1FF7320
	public void .ctor(string name, bool matchToInputSettings) { }

	// RVA: 0x1FF7370 Offset: 0x1FF7370 VA: 0x1FF7370
	public void Pressed() { }

	// RVA: 0x1FF73AC Offset: 0x1FF73AC VA: 0x1FF73AC
	public void Released() { }

	// RVA: 0x1FF73D8 Offset: 0x1FF73D8 VA: 0x1FF73D8
	public void Remove() { }

	// RVA: 0x1FF7460 Offset: 0x1FF7460 VA: 0x1FF7460
	public bool get_GetButton() { }

	// RVA: 0x1FF7468 Offset: 0x1FF7468 VA: 0x1FF7468
	public bool get_PressDirty() { }

	// RVA: 0x1FF7470 Offset: 0x1FF7470 VA: 0x1FF7470
	public void set_PressDirty(bool value) { }

	// RVA: 0x1FF7478 Offset: 0x1FF7478 VA: 0x1FF7478
	public bool get_Clicked() { }

	// RVA: 0x1FF7480 Offset: 0x1FF7480 VA: 0x1FF7480
	public void set_Clicked(bool value) { }

	// RVA: 0x1FF7488 Offset: 0x1FF7488 VA: 0x1FF7488
	public bool get_UseClicked() { }

	// RVA: 0x1FF7490 Offset: 0x1FF7490 VA: 0x1FF7490
	public void set_UseClicked(bool value) { }

	// RVA: 0x1FF7498 Offset: 0x1FF7498 VA: 0x1FF7498
	public bool get_GetButtonDown() { }

	// RVA: 0x1FF74C8 Offset: 0x1FF74C8 VA: 0x1FF74C8
	public bool get_GetButtonUp() { }
}
