// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomPopMenuController : UIPopupWindowController // TypeDefIndex: 23349
{

	// Fields
	private RoomPlayerInfo m_info; // 0xF0
	private int CellWidth; // 0xF8
	private int CellHeight; // 0xFC
	private int CellWidthPadding; // 0x100
	private int m_NewCellWidth; // 0x104
	private Vector2 m_showOffset; // 0x108
	private Vector2 m_clickPos; // 0x110
	private int m_offset; // 0x118
	private int m_activatedMenuWidth; // 0x11C
	private int m_activatedMenuHeight; // 0x120
	private float m_scale; // 0x124
	private UIRoomPopMenuView m_View; // 0x128
	private List<UICommonPopMenuItemController> m_ItemControllerList; // 0x130

	// Methods

	// RVA: 0x3F354B4 Offset: 0x3F354B4 VA: 0x3F354B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F35560 Offset: 0x3F35560 VA: 0x3F35560 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3F355C0 Offset: 0x3F355C0 VA: 0x3F355C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F3593C Offset: 0x3F3593C VA: 0x3F3593C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F35A5C Offset: 0x3F35A5C VA: 0x3F35A5C
	private void OnAddFriend() { }

	// RVA: 0x3F35BB0 Offset: 0x3F35BB0 VA: 0x3F35BB0
	private void OnMaskClick() { }

	// RVA: 0x3F35C14 Offset: 0x3F35C14 VA: 0x3F35C14
	private void OnClickeMenuItem() { }

	// RVA: 0x3F35C78 Offset: 0x3F35C78 VA: 0x3F35C78
	public void .ctor() { }

	// RVA: 0x3F35D20 Offset: 0x3F35D20 VA: 0x3F35D20
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x3F35D28 Offset: 0x3F35D28 VA: 0x3F35D28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F35D30 Offset: 0x3F35D30 VA: 0x3F35D30
	public void <>iFixBaseProxy_OnUIDestory() { }
}
