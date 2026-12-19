// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRoomPresetTabItemController : UIBaseController // TypeDefIndex: 23359
{

	// Fields
	private UIRoomPresetTabItemView m_View; // 0xB0
	private RoomPresetRecord m_Record; // 0xB8
	private DropListConfigInfo m_DropInfo; // 0xC0
	private bool m_IsSelected; // 0xC8
	private bool m_IsCustom; // 0xC9
	private bool m_IsOwn; // 0xCA
	private bool m_MenuOpen; // 0xCB
	private Transform m_MenuParent; // 0xD0
	private Transform m_MenuRoot; // 0xD8
	private Vector3 m_MenuRightLocalPosition; // 0xE0
	private UIWidget[] m_MenuWidgets; // 0xF0
	private Action<UIRoomPresetTabItemController> m_OnSelect; // 0xF8
	private Action<UIRoomPresetTabItemController> m_OnRename; // 0x100
	private Action<UIRoomPresetTabItemController> m_OnDelete; // 0x108

	// Properties
	public RoomPresetRecord Record { get; }
	public DropListConfigInfo DropInfo { get; }
	public bool IsCustom { get; }

	// Methods

	// RVA: 0x3F3BEF4 Offset: 0x3F3BEF4 VA: 0x3F3BEF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F3BFA8 Offset: 0x3F3BFA8 VA: 0x3F3BFA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F3C4E4 Offset: 0x3F3C4E4 VA: 0x3F3C4E4
	public void SetCustomPreset(RoomPresetRecord record, bool selected, bool isOwn, Action<UIRoomPresetTabItemController> onSelect, Action<UIRoomPresetTabItemController> onRename, Action<UIRoomPresetTabItemController> onDelete) { }

	// RVA: 0x3F3C7E0 Offset: 0x3F3C7E0 VA: 0x3F3C7E0
	public RoomPresetRecord get_Record() { }

	// RVA: 0x3F3C838 Offset: 0x3F3C838 VA: 0x3F3C838
	public DropListConfigInfo get_DropInfo() { }

	// RVA: 0x3F3C890 Offset: 0x3F3C890 VA: 0x3F3C890
	public bool get_IsCustom() { }

	// RVA: 0x3F3C8E8 Offset: 0x3F3C8E8 VA: 0x3F3C8E8
	public void SetMenuRoot(Transform root) { }

	// RVA: 0x3F3C950 Offset: 0x3F3C950 VA: 0x3F3C950
	private void OnDisable() { }

	// RVA: 0x3F3C600 Offset: 0x3F3C600 VA: 0x3F3C600
	private void Refresh() { }

	// RVA: 0x3F3C9C8 Offset: 0x3F3C9C8 VA: 0x3F3C9C8
	private void CloseMenu() { }

	// RVA: 0x3F3CA90 Offset: 0x3F3CA90 VA: 0x3F3CA90
	private void OnBtnSelect() { }

	// RVA: 0x3F3CB10 Offset: 0x3F3CB10 VA: 0x3F3CB10
	private void OnBtnManage() { }

	// RVA: 0x3F3CE60 Offset: 0x3F3CE60 VA: 0x3F3CE60
	private void OnBtnRename() { }

	// RVA: 0x3F3CEE8 Offset: 0x3F3CEE8 VA: 0x3F3CEE8
	private void OnBtnDelete() { }

	// RVA: 0x3F3CF70 Offset: 0x3F3CF70 VA: 0x3F3CF70
	private void OnBtnMenuMask() { }

	// RVA: 0x3F3CFD0 Offset: 0x3F3CFD0 VA: 0x3F3CFD0
	public void .ctor() { }

	// RVA: 0x3F3D058 Offset: 0x3F3D058 VA: 0x3F3D058
	public void <>iFixBaseProxy_OnUIInit() { }
}
