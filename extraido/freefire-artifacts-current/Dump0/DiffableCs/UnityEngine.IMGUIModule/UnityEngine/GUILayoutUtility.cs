// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/IMGUI/GUILayoutUtility.bindings.h")]
public class GUILayoutUtility // TypeDefIndex: 43992
{

	// Fields
	private static readonly Dictionary<int, GUILayoutUtility.LayoutCache> s_StoredLayouts; // 0x0
	private static readonly Dictionary<int, GUILayoutUtility.LayoutCache> s_StoredWindows; // 0x8
	internal static GUILayoutUtility.LayoutCache current; // 0x10
	internal static readonly Rect kDummyRect; // 0x18

	// Methods

	// RVA: 0x8DDBF60 Offset: 0x8DDBF60 VA: 0x8DDBF60
	private static Rect Internal_GetWindowRect(int windowID) { }

	// RVA: 0x8DDC080 Offset: 0x8DDC080 VA: 0x8DDC080
	private static void Internal_MoveWindow(int windowID, Rect r) { }

	// RVA: 0x8DDC198 Offset: 0x8DDC198 VA: 0x8DDC198
	internal static GUILayoutUtility.LayoutCache GetLayoutCache(int instanceID, bool isWindow) { }

	// RVA: 0x8DDAD10 Offset: 0x8DDAD10 VA: 0x8DDAD10
	internal static GUILayoutUtility.LayoutCache SelectIDList(int instanceID, bool isWindow) { }

	// RVA: 0x8DDC370 Offset: 0x8DDC370 VA: 0x8DDC370
	internal static void RemoveSelectedIdList(int instanceID, bool isWindow) { }

	// RVA: 0x8DDC458 Offset: 0x8DDC458 VA: 0x8DDC458
	internal static void Begin(int instanceID) { }

	// RVA: 0x8DDB020 Offset: 0x8DDB020 VA: 0x8DDB020
	internal static void BeginWindow(int windowID, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x8DDB4A8 Offset: 0x8DDB4A8 VA: 0x8DDB4A8
	internal static void Layout() { }

	// RVA: 0x8DDCD1C Offset: 0x8DDCD1C VA: 0x8DDCD1C
	internal static void LayoutFromEditorWindow() { }

	// RVA: 0x8DDC868 Offset: 0x8DDC868 VA: 0x8DDC868
	internal static void LayoutFreeGroup(GUILayoutGroup toplevel) { }

	// RVA: 0x8DDCA24 Offset: 0x8DDCA24 VA: 0x8DDCA24
	private static void LayoutSingleGroup(GUILayoutGroup i) { }

	// RVA: 0x8DDCFE0 Offset: 0x8DDCFE0 VA: 0x8DDCFE0
	private static void .cctor() { }

	// RVA: 0x8DDC01C Offset: 0x8DDC01C VA: 0x8DDC01C
	private static void Internal_GetWindowRect_Injected(int windowID, out Rect ret) { }

	// RVA: 0x8DDC134 Offset: 0x8DDC134 VA: 0x8DDC134
	private static void Internal_MoveWindow_Injected(int windowID, ref Rect r) { }
}

// Dll : UnityEngine.IMGUIModule.dll
// Namespace: 
[DebuggerDisplay("id={id}, groups={layoutGroups.Count}")]
internal sealed class LayoutCache // TypeDefIndex: 43991
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private int <id>k__BackingField; // 0x10
	internal GUILayoutGroup topLevel; // 0x18
	internal GenericStack layoutGroups; // 0x20
	internal GUILayoutGroup windows; // 0x28

	// Properties
	private int id { set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8DDD0F8 Offset: 0x8DDD0F8 VA: 0x8DDD0F8
	private void set_id(int value) { }

	// RVA: 0x8DDC25C Offset: 0x8DDC25C VA: 0x8DDC25C
	internal void .ctor(int instanceID = -1) { }
}
