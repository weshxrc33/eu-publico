// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2GiftWishListContainerController : UIBaseController, IEasyList // TypeDefIndex: 17710
{

	// Fields
	private UIMallV2GiftWishListContainerView m_View; // 0xB0
	private List<GiftItem> m_DataList; // 0xB8

	// Methods

	// RVA: 0x23F23F0 Offset: 0x23F23F0 VA: 0x23F23F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x23F24A4 Offset: 0x23F24A4 VA: 0x23F24A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23F273C Offset: 0x23F273C VA: 0x23F273C
	public void SetViewData(List<GiftItem> giftItemList) { }

	// RVA: 0x23F2838 Offset: 0x23F2838 VA: 0x23F2838 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x23F2918 Offset: 0x23F2918 VA: 0x23F2918 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x23F2988 Offset: 0x23F2988 VA: 0x23F2988
	public UIEasyList GetEasyList() { }

	// RVA: 0x23F29F0 Offset: 0x23F29F0 VA: 0x23F29F0
	public void .ctor() { }

	// RVA: 0x23F2A78 Offset: 0x23F2A78 VA: 0x23F2A78
	public void <>iFixBaseProxy_OnUIInit() { }
}
