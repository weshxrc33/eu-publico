// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBigEventStoreBaseController : UIBigEventNaviPopBaseController, IEasyList // TypeDefIndex: 15469
{

	// Fields
	private UIEasyList m_EasyList; // 0x130
	private bool m_IsInit; // 0x138
	private LimitedEventStore m_StoreData; // 0x140

	// Properties
	public UIEasyList StoreEasyList { get; set; }

	// Methods

	// RVA: 0x19E2B2C Offset: 0x19E2B2C VA: 0x19E2B2C
	public UIEasyList get_StoreEasyList() { }

	// RVA: 0x19E2C28 Offset: 0x19E2C28 VA: 0x19E2C28
	public void set_StoreEasyList(UIEasyList value) { }

	// RVA: 0x19E2C90 Offset: 0x19E2C90 VA: 0x19E2C90
	public void SetViewData(LimitedEventStore storeData) { }

	// RVA: 0x19E2DBC Offset: 0x19E2DBC VA: 0x19E2DBC Slot: 83
	public virtual UIBigEventStoreItemBaseController GetStoreItemController() { }

	// RVA: 0x19E2EA0 Offset: 0x19E2EA0 VA: 0x19E2EA0 Slot: 81
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x19E3004 Offset: 0x19E3004 VA: 0x19E3004 Slot: 82
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x19E306C Offset: 0x19E306C VA: 0x19E306C
	public void .ctor() { }
}
