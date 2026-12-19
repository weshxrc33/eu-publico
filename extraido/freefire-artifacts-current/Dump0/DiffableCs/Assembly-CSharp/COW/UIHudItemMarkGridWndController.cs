// Dll : Assembly-CSharp.dll
// Namespace: COW
[RequireComponent]
[AddComponentMenu("")]
internal class UIHudItemMarkGridWndController : UIBaseController // TypeDefIndex: 21561
{

	// Fields
	private UIHudMarkItemShowGridWndView m_View; // 0xB0
	private List<UIHudItemMarkShowItemController> m_ItemControllers; // 0xB8
	private LevelContainerBase m_CurrentContainer; // 0xC0
	private DOJDPGHIIII m_CurrentLContainer; // 0xC8
	private int m_CurrentLen; // 0xD0
	private Vector3 m_CurrentMarkPosition; // 0xD4
	private int m_initItemCount; // 0xE0
	private float m_NextAutoHideTime; // 0xE4
	private string BUTTON_MARK_NAME; // 0xE8
	private string UIROOT_NAME; // 0xF0
	private string BTNITEM_NAME; // 0xF8

	// Methods

	// RVA: 0x3686718 Offset: 0x3686718 VA: 0x3686718
	public static ResourceID GetResourceID() { }

	// RVA: 0x36867C4 Offset: 0x36867C4 VA: 0x36867C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3686EF4 Offset: 0x3686EF4 VA: 0x3686EF4 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(0)]
	// RVA: 0x3687440 Offset: 0x3687440 VA: 0x3687440
	private void RefreshShowList() { }

	[IDTag(1)]
	// RVA: 0x368795C Offset: 0x368795C VA: 0x368795C
	private void RefreshShowList(GEvent param) { }

	// RVA: 0x3687A48 Offset: 0x3687A48 VA: 0x3687A48
	private void RefreshShowLList(GEvent param) { }

	// RVA: 0x3687F1C Offset: 0x3687F1C VA: 0x3687F1C
	private void OnEnterLPickupArea(GEvent param) { }

	// RVA: 0x3687F80 Offset: 0x3687F80 VA: 0x3687F80
	private void OnEnterPickupArea(GEvent param) { }

	// RVA: 0x3687FE4 Offset: 0x3687FE4 VA: 0x3687FE4
	private void OnLocalPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x368816C Offset: 0x368816C VA: 0x368816C
	private void FixedUpdate() { }

	// RVA: 0x368806C Offset: 0x368806C VA: 0x368806C
	private void ExitChooseWndState() { }

	// RVA: 0x36882FC Offset: 0x36882FC VA: 0x36882FC
	private void OnExitPickupArea() { }

	// RVA: 0x3688358 Offset: 0x3688358 VA: 0x3688358
	private void OnChooseOneItemMark(UiItemmarkChooseItemContext param) { }

	// RVA: 0x3688734 Offset: 0x3688734 VA: 0x3688734
	private void OnClickEndShow(List<GameObject> hits) { }

	// RVA: 0x368879C Offset: 0x368879C VA: 0x368879C
	private void OnDragScreenEvent(GameObject obj, Vector2 dragStartPos) { }

	// RVA: 0x368891C Offset: 0x368891C VA: 0x368891C Slot: 28
	protected override void OnUIOpen() { }

	[IDTag(0)]
	// RVA: 0x3687514 Offset: 0x3687514 VA: 0x3687514
	public void RefreshPickUpDataList(LevelContainerBase container) { }

	[IDTag(1)]
	// RVA: 0x3687AC4 Offset: 0x3687AC4 VA: 0x3687AC4
	public void RefreshPickUpDataList(DOJDPGHIIII container) { }

	// RVA: 0x36881EC Offset: 0x36881EC VA: 0x36881EC
	private void ClearMarkItemControllers() { }

	// RVA: 0x3688A34 Offset: 0x3688A34 VA: 0x3688A34
	private void ShowMarkItemUI(uint dataID, uint Count, Vector3 Position, bool isLocalOnlyVisible) { }

	// RVA: 0x3688FD4 Offset: 0x3688FD4 VA: 0x3688FD4
	public void .ctor() { }

	// RVA: 0x36890B4 Offset: 0x36890B4 VA: 0x36890B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36890BC Offset: 0x36890BC VA: 0x36890BC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x36890C4 Offset: 0x36890C4 VA: 0x36890C4
	public void <>iFixBaseProxy_OnUIOpen() { }
}
