// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[NativeHeader("IMGUIScriptingClasses.h")]
[RequiredByNativeCode]
[NativeHeader("Modules/IMGUI/GUIStyle.bindings.h")]
[Serializable]
public sealed class GUIStyle // TypeDefIndex: 43997
{

	// Fields
	internal IntPtr m_Ptr; // 0x10
	private GUIStyleState m_Normal; // 0x18
	private GUIStyleState m_Hover; // 0x20
	private GUIStyleState m_Active; // 0x28
	private GUIStyleState m_Focused; // 0x30
	private GUIStyleState m_OnNormal; // 0x38
	private GUIStyleState m_OnHover; // 0x40
	private GUIStyleState m_OnActive; // 0x48
	private GUIStyleState m_OnFocused; // 0x50
	private RectOffset m_Border; // 0x58
	private RectOffset m_Padding; // 0x60
	private RectOffset m_Margin; // 0x68
	private RectOffset m_Overflow; // 0x70
	private string m_Name; // 0x78
	internal static bool showKeyboardFocus; // 0x0
	private static GUIStyle s_None; // 0x8

	// Properties
	[NativeProperty("Name", false)]
	internal string rawName { get; set; }
	[NativeProperty("m_Alignment", false)]
	public TextAnchor alignment { set; }
	[NativeProperty("m_WordWrap", false)]
	public bool wordWrap { set; }
	[NativeProperty("m_FixedWidth", false)]
	public float fixedWidth { get; }
	[NativeProperty("m_FixedHeight", false)]
	public float fixedHeight { get; }
	[NativeProperty("m_StretchWidth", false)]
	public bool stretchWidth { get; }
	[NativeProperty("m_StretchHeight", false)]
	public bool stretchHeight { get; set; }
	[NativeProperty("m_FontSize", false)]
	public int fontSize { set; }
	public string name { get; set; }
	public GUIStyleState normal { get; }
	public RectOffset margin { get; }
	public RectOffset padding { get; }
	public static GUIStyle none { get; }

	// Methods

	// RVA: 0x8DE1394 Offset: 0x8DE1394 VA: 0x8DE1394
	internal string get_rawName() { }

	// RVA: 0x8DE13E4 Offset: 0x8DE13E4 VA: 0x8DE13E4
	internal void set_rawName(string value) { }

	// RVA: 0x8DE1448 Offset: 0x8DE1448 VA: 0x8DE1448
	public void set_alignment(TextAnchor value) { }

	// RVA: 0x8DE14AC Offset: 0x8DE14AC VA: 0x8DE14AC
	public void set_wordWrap(bool value) { }

	// RVA: 0x8DE1510 Offset: 0x8DE1510 VA: 0x8DE1510
	public float get_fixedWidth() { }

	// RVA: 0x8DE1560 Offset: 0x8DE1560 VA: 0x8DE1560
	public float get_fixedHeight() { }

	// RVA: 0x8DE15B0 Offset: 0x8DE15B0 VA: 0x8DE15B0
	public bool get_stretchWidth() { }

	// RVA: 0x8DE1600 Offset: 0x8DE1600 VA: 0x8DE1600
	public bool get_stretchHeight() { }

	// RVA: 0x8DE092C Offset: 0x8DE092C VA: 0x8DE092C
	public void set_stretchHeight(bool value) { }

	// RVA: 0x8DE1650 Offset: 0x8DE1650 VA: 0x8DE1650
	public void set_fontSize(int value) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Create", IsThreadSafe = true)]
	// RVA: 0x8DE16B4 Offset: 0x8DE16B4 VA: 0x8DE16B4
	private static IntPtr Internal_Create(GUIStyle self) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Destroy", IsThreadSafe = true)]
	// RVA: 0x8DE1704 Offset: 0x8DE1704 VA: 0x8DE1704
	private static void Internal_Destroy(IntPtr self) { }

	[FreeFunction(Name = "GUIStyle_Bindings::GetStyleStatePtr", IsThreadSafe = true, HasExplicitThis = true)]
	// RVA: 0x8DE1754 Offset: 0x8DE1754 VA: 0x8DE1754
	private IntPtr GetStyleStatePtr(int idx) { }

	[FreeFunction(Name = "GUIStyle_Bindings::GetRectOffsetPtr", HasExplicitThis = true)]
	// RVA: 0x8DE17B8 Offset: 0x8DE17B8 VA: 0x8DE17B8
	private IntPtr GetRectOffsetPtr(int idx) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Draw", HasExplicitThis = true)]
	// RVA: 0x8DE181C Offset: 0x8DE181C VA: 0x8DE181C
	private void Internal_Draw(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Draw2", HasExplicitThis = true)]
	// RVA: 0x8DE195C Offset: 0x8DE195C VA: 0x8DE195C
	private void Internal_Draw2(Rect position, GUIContent content, int controlID, bool on) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_GetSelectedRenderedText", HasExplicitThis = true)]
	// RVA: 0x8DE1A68 Offset: 0x8DE1A68 VA: 0x8DE1A68
	internal string Internal_GetSelectedRenderedText(Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_CalcSize", HasExplicitThis = true)]
	// RVA: 0x8DE1B74 Offset: 0x8DE1B74 VA: 0x8DE1B74
	internal Vector2 Internal_CalcSize(GUIContent content) { }

	[FreeFunction(Name = "GUIStyle_Bindings::SetMouseTooltip")]
	// RVA: 0x8DDA5DC Offset: 0x8DDA5DC VA: 0x8DDA5DC
	internal static void SetMouseTooltip(string tooltip, Rect screenRect) { }

	[FreeFunction(Name = "GUIStyle_Bindings::IsTooltipActive")]
	// RVA: 0x8DDA58C Offset: 0x8DDA58C VA: 0x8DDA58C
	internal static bool IsTooltipActive(string tooltip) { }

	[FreeFunction(Name = "GUIStyle::SetDefaultFont")]
	// RVA: 0x8DDD56C Offset: 0x8DDD56C VA: 0x8DDD56C
	internal static void SetDefaultFont(Font font) { }

	// RVA: 0x8DDE730 Offset: 0x8DDE730 VA: 0x8DDE730
	public void .ctor() { }

	// RVA: 0x8DE1CB0 Offset: 0x8DE1CB0 VA: 0x8DE1CB0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8DE08A0 Offset: 0x8DE08A0 VA: 0x8DE08A0
	public string get_name() { }

	// RVA: 0x8DDE7EC Offset: 0x8DDE7EC VA: 0x8DDE7EC
	public void set_name(string value) { }

	// RVA: 0x8DE0990 Offset: 0x8DE0990 VA: 0x8DE0990
	public GUIStyleState get_normal() { }

	// RVA: 0x8DE1DC8 Offset: 0x8DE1DC8 VA: 0x8DE1DC8
	public RectOffset get_margin() { }

	// RVA: 0x8DE1E9C Offset: 0x8DE1E9C VA: 0x8DE1E9C
	public RectOffset get_padding() { }

	// RVA: 0x8DDA494 Offset: 0x8DDA494 VA: 0x8DDA494
	public void Draw(Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	// RVA: 0x8DE1F70 Offset: 0x8DE1F70 VA: 0x8DE1F70
	private void Draw(Rect position, GUIContent content, int controlId, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	// RVA: 0x8DDB33C Offset: 0x8DDB33C VA: 0x8DDB33C
	public static GUIStyle get_none() { }

	// RVA: 0x8DE206C Offset: 0x8DE206C VA: 0x8DE206C
	public Vector2 CalcSize(GUIContent content) { }

	// RVA: 0x8DE20D8 Offset: 0x8DE20D8 VA: 0x8DE20D8 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DE21E4 Offset: 0x8DE21E4 VA: 0x8DE21E4
	private static void .cctor() { }

	// RVA: 0x8DE18B8 Offset: 0x8DE18B8 VA: 0x8DE18B8
	private void Internal_Draw_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	// RVA: 0x8DE19E0 Offset: 0x8DE19E0 VA: 0x8DE19E0
	private void Internal_Draw2_Injected(ref Rect position, GUIContent content, int controlID, bool on) { }

	// RVA: 0x8DE1AEC Offset: 0x8DE1AEC VA: 0x8DE1AEC
	private string Internal_GetSelectedRenderedText_Injected(ref Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex) { }

	// RVA: 0x8DE1BE0 Offset: 0x8DE1BE0 VA: 0x8DE1BE0
	private void Internal_CalcSize_Injected(GUIContent content, out Vector2 ret) { }

	// RVA: 0x8DE1C4C Offset: 0x8DE1C4C VA: 0x8DE1C4C
	private static void SetMouseTooltip_Injected(string tooltip, ref Rect screenRect) { }
}
