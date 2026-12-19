// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryExchangeController : UIBaseController // TypeDefIndex: 21536
{

	// Fields
	public static uint CurrentExchangeDataID; // 0x0
	private UIHudInventoryExchangeView m_View; // 0xB0
	private int m_ItemNum; // 0xB8
	private List<UIHudInventoryExchangeItem> m_ItemList; // 0xC0
	private List<LGDPEFPFOBK> m_AllItemTempList; // 0xC8
	private List<LGDPEFPFOBK> m_UselessItemList; // 0xD0
	private float m_ClickCD; // 0xD8
	private float m_AutoCloseCD; // 0xDC
	private UIClickMask m_ClickMask; // 0xE0
	private UIWidget m_MaskFullRegion; // 0xE8

	// Methods

	// RVA: 0x36261AC Offset: 0x36261AC VA: 0x36261AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3626258 Offset: 0x3626258 VA: 0x3626258 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36268F4 Offset: 0x36268F4 VA: 0x36268F4
	private void ClosePanel() { }

	// RVA: 0x3626994 Offset: 0x3626994 VA: 0x3626994 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x36269F8 Offset: 0x36269F8 VA: 0x36269F8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3626BCC Offset: 0x3626BCC VA: 0x3626BCC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3626A64 Offset: 0x3626A64 VA: 0x3626A64
	private void ClearPanelInfo() { }

	// RVA: 0x3626CE4 Offset: 0x3626CE4 VA: 0x3626CE4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3626EC0 Offset: 0x3626EC0 VA: 0x3626EC0
	private void AddMask() { }

	// RVA: 0x3626C58 Offset: 0x3626C58 VA: 0x3626C58
	private void RemoveMask() { }

	// RVA: 0x3627004 Offset: 0x3627004 VA: 0x3627004
	private void RefreshByPickUpSuccess(GEvent data) { }

	// RVA: 0x36272F0 Offset: 0x36272F0 VA: 0x36272F0
	public bool IsLimitedPickUp(BJIJPAFGAEG pickItem) { }

	// RVA: 0x3627444 Offset: 0x3627444 VA: 0x3627444
	public void SetViewData(BJIJPAFGAEG pickItem, bool checkClickCD, UIWidget maskFullRegion) { }

	// RVA: 0x362804C Offset: 0x362804C VA: 0x362804C
	private void RefreshExchangeItem(List<LGDPEFPFOBK> paramList, BJIJPAFGAEG pickItem, int pickCapacity, bool isUselessItem) { }

	// RVA: 0x36282BC Offset: 0x36282BC VA: 0x36282BC
	private int SortItemListByCapacity(LGDPEFPFOBK item1, LGDPEFPFOBK item2) { }

	// RVA: 0x3628378 Offset: 0x3628378 VA: 0x3628378
	private int SortItemListByCapacityEffectiveness(LGDPEFPFOBK x, LGDPEFPFOBK y) { }

	// RVA: 0x3628474 Offset: 0x3628474 VA: 0x3628474
	private void Update() { }

	// RVA: 0x362860C Offset: 0x362860C VA: 0x362860C
	public void .ctor() { }

	// RVA: 0x3628694 Offset: 0x3628694 VA: 0x3628694
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x362869C Offset: 0x362869C VA: 0x362869C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x36286A4 Offset: 0x36286A4 VA: 0x36286A4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x36286AC Offset: 0x36286AC VA: 0x36286AC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x36286B4 Offset: 0x36286B4 VA: 0x36286B4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
