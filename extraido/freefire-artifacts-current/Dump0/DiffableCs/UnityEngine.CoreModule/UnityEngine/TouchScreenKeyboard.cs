// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeConditional("ENABLE_ONSCREEN_KEYBOARD")]
[NativeHeader("Runtime/Export/TouchScreenKeyboard/TouchScreenKeyboard.bindings.h")]
[NativeHeader("Runtime/Input/KeyboardOnScreen.h")]
public class TouchScreenKeyboard // TypeDefIndex: 42484
{

	// Fields
	internal IntPtr m_Ptr; // 0x10
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static bool <disableInPlaceEditing>k__BackingField; // 0x0

	// Properties
	public static bool isSupported { get; }
	public string text { get; set; }
	public static bool hideInput { set; }
	public bool active { get; set; }
	public TouchScreenKeyboard.Status status { get; }

	// Methods

	[FreeFunction("TouchScreenKeyboard_Destroy", IsThreadSafe = true)]
	// RVA: 0x8DA6FD8 Offset: 0x8DA6FD8 VA: 0x8DA6FD8
	private static void Internal_Destroy(IntPtr ptr) { }

	// RVA: 0x8DA7028 Offset: 0x8DA7028 VA: 0x8DA7028
	private void Destroy() { }

	// RVA: 0x8DA70F4 Offset: 0x8DA70F4 VA: 0x8DA70F4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8DA7214 Offset: 0x8DA7214 VA: 0x8DA7214
	public void .ctor(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	[FreeFunction("TouchScreenKeyboard_InternalConstructorHelper")]
	// RVA: 0x8DA7374 Offset: 0x8DA7374 VA: 0x8DA7374
	private static IntPtr TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder) { }

	// RVA: 0x8DA73E0 Offset: 0x8DA73E0 VA: 0x8DA73E0
	public static bool get_isSupported() { }

	// RVA: 0x8DA74C0 Offset: 0x8DA74C0 VA: 0x8DA74C0
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	[ExcludeFromDocs]
	// RVA: 0x8DA757C Offset: 0x8DA757C VA: 0x8DA757C
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder) { }

	[ExcludeFromDocs]
	// RVA: 0x8DA7634 Offset: 0x8DA7634 VA: 0x8DA7634
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure) { }

	[NativeName("GetText")]
	// RVA: 0x8DA7708 Offset: 0x8DA7708 VA: 0x8DA7708
	public string get_text() { }

	[NativeName("SetText")]
	// RVA: 0x8DA7758 Offset: 0x8DA7758 VA: 0x8DA7758
	public void set_text(string value) { }

	[NativeName("SetInputHidden")]
	// RVA: 0x8DA77BC Offset: 0x8DA77BC VA: 0x8DA77BC
	public static void set_hideInput(bool value) { }

	[NativeName("IsActive")]
	// RVA: 0x8DA780C Offset: 0x8DA780C VA: 0x8DA780C
	public bool get_active() { }

	[NativeName("SetActive")]
	// RVA: 0x8DA785C Offset: 0x8DA785C VA: 0x8DA785C
	public void set_active(bool value) { }

	[NativeName("GetKeyboardStatus")]
	// RVA: 0x8DA78C0 Offset: 0x8DA78C0 VA: 0x8DA78C0
	public TouchScreenKeyboard.Status get_status() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public enum Status // TypeDefIndex: 42483
{

	// Fields
	public int value__; // 0x0
	public const TouchScreenKeyboard.Status Visible = 0;
	public const TouchScreenKeyboard.Status Done = 1;
	public const TouchScreenKeyboard.Status Canceled = 2;
	public const TouchScreenKeyboard.Status LostFocus = 3;
}
