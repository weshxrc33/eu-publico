// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/IMGUI/Event.bindings.h")]
[StaticAccessor("GUIEvent")]
public sealed class Event // TypeDefIndex: 43980
{

	// Fields
	internal IntPtr m_Ptr; // 0x10
	private static Event s_Current; // 0x0
	private static Event s_MasterEvent; // 0x8

	// Properties
	[NativeProperty("mousePosition", false)]
	public Vector2 mousePosition { get; }
	[NativeProperty("modifiers", false)]
	public EventModifiers modifiers { get; }
	[NativeProperty("character", false)]
	public char character { get; }
	[NativeProperty("keycode", false)]
	public KeyCode keyCode { get; }
	[NativeProperty("displayIndex", false)]
	public int displayIndex { set; }
	public EventType type { get; }
	public string commandName { get; }
	public static Event current { get; }
	public bool isKey { get; }
	public bool isMouse { get; }

	// Methods

	// RVA: 0x8DD6260 Offset: 0x8DD6260 VA: 0x8DD6260
	public Vector2 get_mousePosition() { }

	// RVA: 0x8DD6320 Offset: 0x8DD6320 VA: 0x8DD6320
	public EventModifiers get_modifiers() { }

	// RVA: 0x8DD6370 Offset: 0x8DD6370 VA: 0x8DD6370
	public char get_character() { }

	// RVA: 0x8DD63C0 Offset: 0x8DD63C0 VA: 0x8DD63C0
	public KeyCode get_keyCode() { }

	// RVA: 0x8DD6410 Offset: 0x8DD6410 VA: 0x8DD6410
	public void set_displayIndex(int value) { }

	[FreeFunction("GUIEvent::GetType", HasExplicitThis = true)]
	// RVA: 0x8DD6474 Offset: 0x8DD6474 VA: 0x8DD6474
	public EventType get_type() { }

	[FreeFunction("GUIEvent::GetCommandName", HasExplicitThis = true)]
	// RVA: 0x8DD64C4 Offset: 0x8DD64C4 VA: 0x8DD64C4
	public string get_commandName() { }

	[FreeFunction("GUIEvent::Internal_Create", IsThreadSafe = true)]
	// RVA: 0x8DD6514 Offset: 0x8DD6514 VA: 0x8DD6514
	private static IntPtr Internal_Create(int displayIndex) { }

	[FreeFunction("GUIEvent::Internal_Destroy", IsThreadSafe = true)]
	// RVA: 0x8DD6564 Offset: 0x8DD6564 VA: 0x8DD6564
	private static void Internal_Destroy(IntPtr ptr) { }

	[VisibleToOtherModules]
	[FreeFunction(m_StartTime = , SphereRegions = , m_CurFinishCallBack = , OwnerNameLabel = , mAreaOccupied = , , value__ = , , , , true, TotemPositions = , , , , CheckHelicopter = , TotemPositions = , Snowman = , , , <IsThreadSafe>k__BackingField = , <HasExplicitThis>k__BackingField = true)]
	// RVA: 0x8DD65B4 Offset: 0x8DD65B4 VA: 0x8DD65B4
	internal void CopyFromPtr(IntPtr ptr) { }

	// RVA: 0x8DD6618 Offset: 0x8DD6618 VA: 0x8DD6618
	private static void Internal_SetNativeEvent(IntPtr ptr) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD6668 Offset: 0x8DD6668 VA: 0x8DD6668
	internal static void Internal_MakeMasterEventCurrent(int displayIndex) { }

	// RVA: 0x8DD6810 Offset: 0x8DD6810 VA: 0x8DD6810
	public void .ctor() { }

	// RVA: 0x8DD67B4 Offset: 0x8DD67B4 VA: 0x8DD67B4
	public void .ctor(int displayIndex) { }

	// RVA: 0x8DD6878 Offset: 0x8DD6878 VA: 0x8DD6878 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8DD6954 Offset: 0x8DD6954 VA: 0x8DD6954
	public static Event get_current() { }

	// RVA: 0x8DD69A0 Offset: 0x8DD69A0 VA: 0x8DD69A0
	public bool get_isKey() { }

	// RVA: 0x8DD69F4 Offset: 0x8DD69F4 VA: 0x8DD69F4
	public bool get_isMouse() { }

	// RVA: 0x8DD6A80 Offset: 0x8DD6A80 VA: 0x8DD6A80 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8DD6BFC Offset: 0x8DD6BFC VA: 0x8DD6BFC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8DD6F50 Offset: 0x8DD6F50 VA: 0x8DD6F50 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DD62BC Offset: 0x8DD62BC VA: 0x8DD62BC
	private void get_mousePosition_Injected(out Vector2 ret) { }
}
