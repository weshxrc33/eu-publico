// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2DiscountContainerController : UIBaseController // TypeDefIndex: 17689
{

	// Fields
	private UICountDownController m_DiscountCountDownCtrl; // 0xB0
	private UIMallV2DiscountContainerView m_View; // 0xB8
	private UIModelMall m_ModelMall; // 0xC0
	private UIEasyListItemController m_CurrentItem; // 0xC8
	private DiscountStoreDesc m_FreeStore; // 0xD0

	// Methods

	// RVA: 0x23D4AB8 Offset: 0x23D4AB8 VA: 0x23D4AB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x23D4B64 Offset: 0x23D4B64 VA: 0x23D4B64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23D4F44 Offset: 0x23D4F44 VA: 0x23D4F44
	private void OnGifBtnClick() { }

	// RVA: 0x23D4E10 Offset: 0x23D4E10 VA: 0x23D4E10
	private void InitShoppingMallItemTemplate() { }

	// RVA: 0x23D4FF4 Offset: 0x23D4FF4 VA: 0x23D4FF4
	internal void SelectItem(int index, bool force = false) { }

	// RVA: 0x23D5238 Offset: 0x23D5238 VA: 0x23D5238
	internal void HighLightItem(int index) { }

	// RVA: 0x23D544C Offset: 0x23D544C VA: 0x23D544C
	public void SetViewData(List<DiscountStoreDesc> storeDescs) { }

	// RVA: 0x23D5C7C Offset: 0x23D5C7C VA: 0x23D5C7C
	protected ulong CalculateDiscountRefreshTime() { }

	// RVA: 0x23D5EB8 Offset: 0x23D5EB8 VA: 0x23D5EB8 Slot: 40
	public override void Hide() { }

	// RVA: 0x23D5F2C Offset: 0x23D5F2C VA: 0x23D5F2C
	private UITable2.IUITable2Item OpenNormalMallItem() { }

	// RVA: 0x23D6020 Offset: 0x23D6020 VA: 0x23D6020
	private UITable2.IUITable2Item OpenWeaponMallItem() { }

	// RVA: 0x23D6114 Offset: 0x23D6114 VA: 0x23D6114
	public void RefreshTableView() { }

	// RVA: 0x23D6260 Offset: 0x23D6260 VA: 0x23D6260
	internal int GetDataListCount() { }

	// RVA: 0x23D62D0 Offset: 0x23D62D0 VA: 0x23D62D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x23D6358 Offset: 0x23D6358 VA: 0x23D6358
	private UITable2.IUITable2Item <InitShoppingMallItemTemplate>b__9_0() { }

	[CompilerGenerated]
	// RVA: 0x23D635C Offset: 0x23D635C VA: 0x23D635C
	private UITable2.IUITable2Item <InitShoppingMallItemTemplate>b__9_1() { }

	[CompilerGenerated]
	// RVA: 0x23D6360 Offset: 0x23D6360 VA: 0x23D6360
	private void <SetViewData>b__12_0() { }

	// RVA: 0x23D637C Offset: 0x23D637C VA: 0x23D637C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23D6384 Offset: 0x23D6384 VA: 0x23D6384
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UIMallV2DiscountItemType // TypeDefIndex: 17688
{

	// Fields
	public int value__; // 0x0
	public const UIMallV2DiscountContainerController.UIMallV2DiscountItemType Normal = 1;
	public const UIMallV2DiscountContainerController.UIMallV2DiscountItemType Weapon = 2;
}
