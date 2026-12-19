// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventStoreItemBaseController : UIEasyListItemController // TypeDefIndex: 15470
{

	// Fields
	private UIBigEventStoreItemBaseView m_View; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private UIModelBigEvent m_ModelBigEvent; // 0xD8
	protected BigEventStoreCommodityDesc m_Data; // 0xE0
	private UIStandardItemMiniController m_ItemCtrl; // 0xE8
	private ELimitedEvent.EventID m_EventId; // 0xF0
	private ELimitedEvent.StoreType m_StoreType; // 0xF4
	private Vector3 m_LimitBtnPos; // 0xF8

	// Properties
	public UIBigEventStoreItemBaseView BaseView { get; set; }

	// Methods

	// RVA: 0x19E3074 Offset: 0x19E3074 VA: 0x19E3074 Slot: 64
	public virtual uint GetTokenEnoughColor() { }

	// RVA: 0x19E30CC Offset: 0x19E30CC VA: 0x19E30CC Slot: 65
	public virtual uint GetTokenNotEnoughColor() { }

	// RVA: 0x19E3128 Offset: 0x19E3128 VA: 0x19E3128 Slot: 66
	public virtual uint GetTokenEnoughBgColor() { }

	// RVA: 0x19E3180 Offset: 0x19E3180 VA: 0x19E3180 Slot: 67
	public virtual uint GetTokenNotEnoughBgColor() { }

	// RVA: 0x19E31DC Offset: 0x19E31DC VA: 0x19E31DC
	public uint GetStoreId() { }

	// RVA: 0x19E323C Offset: 0x19E323C VA: 0x19E323C Slot: 68
	public virtual UIStandardItemMiniController GetItemController() { }

	// RVA: 0x19E2F90 Offset: 0x19E2F90 VA: 0x19E2F90
	public void SetStoreData(ELimitedEvent.EventID eventID, ELimitedEvent.StoreType storeType) { }

	// RVA: 0x19E3318 Offset: 0x19E3318 VA: 0x19E3318
	public UIBigEventStoreItemBaseView get_BaseView() { }

	// RVA: 0x19E3428 Offset: 0x19E3428 VA: 0x19E3428
	public void set_BaseView(UIBigEventStoreItemBaseView value) { }

	// RVA: 0x19E3490 Offset: 0x19E3490 VA: 0x19E3490 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19E3844 Offset: 0x19E3844 VA: 0x19E3844 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x19E39BC Offset: 0x19E39BC VA: 0x19E39BC
	private void SetAwardView() { }

	// RVA: 0x19E3B38 Offset: 0x19E3B38 VA: 0x19E3B38
	private void SetTokenView() { }

	// RVA: 0x19E3C74 Offset: 0x19E3C74 VA: 0x19E3C74
	private void SetLimitView() { }

	// RVA: 0x19E43C4 Offset: 0x19E43C4 VA: 0x19E43C4 Slot: 69
	protected virtual void OnBtnCanBuyClick() { }

	// RVA: 0x19E4434 Offset: 0x19E4434 VA: 0x19E4434 Slot: 70
	protected virtual void OnBtnSoldOutClick() { }

	// RVA: 0x19E45A0 Offset: 0x19E45A0 VA: 0x19E45A0 Slot: 71
	protected virtual void OnBtnOwndClick() { }

	// RVA: 0x19E470C Offset: 0x19E470C VA: 0x19E470C Slot: 72
	public virtual bool IsStoreLock() { }

	// RVA: 0x19E4760 Offset: 0x19E4760 VA: 0x19E4760
	public void .ctor() { }

	// RVA: 0x19E4768 Offset: 0x19E4768 VA: 0x19E4768
	public void <>iFixBaseProxy_OnUIInit() { }
}
