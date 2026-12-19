// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/IMGUI/GUIClip.h")]
[NativeHeader("Modules/IMGUI/GUIState.h")]
internal sealed class GUIClip // TypeDefIndex: 43985
{

	// Properties
	internal static Rect visibleRect { get; }

	// Methods

	[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.GetVisibleRect")]
	// RVA: 0x8DDA538 Offset: 0x8DDA538 VA: 0x8DDA538
	internal static Rect get_visibleRect() { }

	// RVA: 0x8DDB88C Offset: 0x8DDB88C VA: 0x8DDB88C
	private static void get_visibleRect_Injected(out Rect ret) { }
}
