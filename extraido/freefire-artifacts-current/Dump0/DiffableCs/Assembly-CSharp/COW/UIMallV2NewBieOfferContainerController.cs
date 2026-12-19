// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2NewBieOfferContainerController : UIBaseController, IEasyList // TypeDefIndex: 17717
{

	// Fields
	private UIMallV2NewBieOfferContainerView m_View; // 0xB0
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0xB8
	private UICountDownController m_CountDownCtrl; // 0xC0
	private uint m_CurrentTopTabID; // 0xC8

	// Properties
	public uint CurrentTopTabID { set; }

	// Methods

	// RVA: 0x23F9448 Offset: 0x23F9448 VA: 0x23F9448
	public void set_CurrentTopTabID(uint value) { }

	// RVA: 0x23F94B0 Offset: 0x23F94B0 VA: 0x23F94B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x23F955C Offset: 0x23F955C VA: 0x23F955C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23F983C Offset: 0x23F983C VA: 0x23F983C Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x23F991C Offset: 0x23F991C VA: 0x23F991C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x23F9A08 Offset: 0x23F9A08 VA: 0x23F9A08
	public void SetViewData(List<StarterStoreItemDesc> storeDescList) { }

	// RVA: 0x23FA028 Offset: 0x23FA028 VA: 0x23FA028
	public void RefreshTableView(List<StarterStoreItemDesc> storeDescList) { }

	// RVA: 0x23F9A7C Offset: 0x23F9A7C VA: 0x23F9A7C
	private void RefreshCountDown() { }

	// RVA: 0x23F9D9C Offset: 0x23F9D9C VA: 0x23F9D9C
	private void RefreshNewBieItem(List<StarterStoreItemDesc> itemList) { }

	// RVA: 0x23F975C Offset: 0x23F975C VA: 0x23F975C
	private void InitNewBieOfferItemTemplate() { }

	// RVA: 0x23FA408 Offset: 0x23FA408 VA: 0x23FA408
	private UITable2.IUITable2Item OpenNewBieItem() { }

	// RVA: 0x23FA094 Offset: 0x23FA094 VA: 0x23FA094
	private List<StarterStoreItemDesc> GetStarterStoreDescListNoExpired(List<StarterStoreItemDesc> itemList) { }

	// RVA: 0x23FA4FC Offset: 0x23FA4FC VA: 0x23FA4FC
	private bool CheckCanDisplayGoSystem(uint type) { }

	// RVA: 0x23FA75C Offset: 0x23FA75C VA: 0x23FA75C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x23FA7E4 Offset: 0x23FA7E4 VA: 0x23FA7E4
	private void <RefreshCountDown>b__13_0() { }

	// RVA: 0x23FA910 Offset: 0x23FA910 VA: 0x23FA910
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UIMallV2NewBieItemType // TypeDefIndex: 17716
{

	// Fields
	public int value__; // 0x0
	public const UIMallV2NewBieOfferContainerController.UIMallV2NewBieItemType Normal = 1;
}
