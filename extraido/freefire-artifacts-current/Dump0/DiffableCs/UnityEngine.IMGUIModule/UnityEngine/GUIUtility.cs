// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Camera/RenderLayers/GUITexture.h")]
[NativeHeader("Modules/IMGUI/GUIUtility.h")]
[NativeHeader("Modules/IMGUI/GUIManager.h")]
[NativeHeader("Runtime/Input/InputBindings.h")]
[NativeHeader("Runtime/Utilities/CopyPaste.h")]
[NativeHeader("Runtime/Input/InputManager.h")]
public class GUIUtility // TypeDefIndex: 43999
{

	// Fields
	internal static int s_ControlCount; // 0x0
	internal static int s_SkinMode; // 0x4
	internal static int s_OriginalID; // 0x8
	internal static Action takeCapture; // 0x10
	internal static Action releaseCapture; // 0x18
	internal static Func<int, IntPtr, bool> processEvent; // 0x20
	internal static Func<Exception, bool> endContainerGUIFromException; // 0x28
	internal static Action guiChanged; // 0x30
	internal static Action<EventType, KeyCode> beforeEventProcessed; // 0x38
	private static Event m_Event; // 0x40
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static bool <guiIsExiting>k__BackingField; // 0x48

	// Properties
	[NativeProperty("GetGUIState().m_PixelsPerPoint", true)]
	internal static float pixelsPerPoint { get; }
	[NativeProperty("GetGUIState().m_OnGUIDepth", true)]
	internal static int guiDepth { get; }
	public static string systemCopyBuffer { get; set; }
	internal static bool guiIsExiting { set; }
	public static int hotControl { get; }

	// Methods

	// RVA: 0x8DDC828 Offset: 0x8DDC828 VA: 0x8DDC828
	internal static float get_pixelsPerPoint() { }

	// RVA: 0x8DE23E8 Offset: 0x8DE23E8 VA: 0x8DE23E8
	internal static int get_guiDepth() { }

	[FreeFunction("GetCopyBuffer")]
	// RVA: 0x8DE2428 Offset: 0x8DE2428 VA: 0x8DE2428
	public static string get_systemCopyBuffer() { }

	[FreeFunction("SetCopyBuffer")]
	// RVA: 0x8DE2468 Offset: 0x8DE2468 VA: 0x8DE2468
	public static void set_systemCopyBuffer(string value) { }

	// RVA: 0x8DE24B8 Offset: 0x8DE24B8 VA: 0x8DE24B8
	private static int Internal_GetHotControl() { }

	// RVA: 0x8DE24F8 Offset: 0x8DE24F8 VA: 0x8DE24F8
	private static object Internal_GetDefaultSkin(int skinMode) { }

	// RVA: 0x8DE2548 Offset: 0x8DE2548 VA: 0x8DE2548
	private static void Internal_ExitGUI() { }

	[RequiredByNativeCode]
	// RVA: 0x8DE2588 Offset: 0x8DE2588 VA: 0x8DE2588
	private static void MarkGUIChanged() { }

	[CompilerGenerated]
	// RVA: 0x8DE2618 Offset: 0x8DE2618 VA: 0x8DE2618
	internal static void set_guiIsExiting(bool value) { }

	// RVA: 0x8DE26A4 Offset: 0x8DE26A4 VA: 0x8DE26A4
	public static int get_hotControl() { }

	[RequiredByNativeCode]
	// RVA: 0x8DE2734 Offset: 0x8DE2734 VA: 0x8DE2734
	internal static void TakeCapture() { }

	[RequiredByNativeCode]
	// RVA: 0x8DE27C4 Offset: 0x8DE27C4 VA: 0x8DE27C4
	internal static void RemoveCapture() { }

	// RVA: 0x8DD85CC Offset: 0x8DD85CC VA: 0x8DD85CC
	internal static GUISkin GetDefaultSkin() { }

	[RequiredByNativeCode]
	// RVA: 0x8DE2854 Offset: 0x8DE2854 VA: 0x8DE2854
	internal static void ProcessEvent(int instanceID, IntPtr nativeEventPtr, out bool result) { }

	[RequiredByNativeCode]
	// RVA: 0x8DE2A68 Offset: 0x8DE2A68 VA: 0x8DE2A68
	internal static void BeginGUI(int skinMode, int instanceID, int useGUILayout) { }

	[RequiredByNativeCode]
	// RVA: 0x8DE2D94 Offset: 0x8DE2D94 VA: 0x8DE2D94
	internal static void DestroyGUI(int instanceID) { }

	[RequiredByNativeCode]
	// RVA: 0x8DE2E1C Offset: 0x8DE2E1C VA: 0x8DE2E1C
	internal static void EndGUI(int layoutType) { }

	[RequiredByNativeCode]
	// RVA: 0x8DE3104 Offset: 0x8DE3104 VA: 0x8DE3104
	internal static bool EndGUIFromException(Exception exception) { }

	[RequiredByNativeCode]
	// RVA: 0x8DE337C Offset: 0x8DE337C VA: 0x8DE337C
	internal static bool EndContainerGUIFromException(Exception exception) { }

	// RVA: 0x8DE2B58 Offset: 0x8DE2B58 VA: 0x8DE2B58
	internal static void ResetGlobalState() { }

	// RVA: 0x8DE3444 Offset: 0x8DE3444 VA: 0x8DE3444
	internal static bool IsExitGUIException(Exception exception) { }

	// RVA: 0x8DE327C Offset: 0x8DE327C VA: 0x8DE327C
	internal static bool ShouldRethrowException(Exception exception) { }

	// RVA: 0x8DD823C Offset: 0x8DD823C VA: 0x8DD823C
	internal static void CheckOnGUI() { }

	// RVA: 0x8DE34E0 Offset: 0x8DE34E0 VA: 0x8DE34E0
	private static void .cctor() { }
}
