// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2VeteranDiscountStoreContainerController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17743
{

	// Fields
	private UIMallV2VeteranDiscountStoreView m_View; // 0xB0
	private UICountDownController m_VeteranCountDownStoreCtrl; // 0xB8
	private UICountDownController m_VeteranCountDownCtrl; // 0xC0
	private UIModelVeteran m_ModelVeteran; // 0xC8
	private UIModelMall m_ModelMall; // 0xD0
	private UIEasyListItemController m_CurrentItem; // 0xD8
	private UIMallV2VeteranDiscountStoreContainerController.VeteranStoreState m_CurrentState; // 0xE0
	private AudioResource m_LoopAudioSource; // 0xE8
	private string VeteranStoreUnrewardedDiscount; // 0xF0
	private string VeteranStoreUnrewardedTips; // 0xF8
	private string VeteranStoreUnrewardedButtonTips; // 0x100
	private string VeteranStoreRewardingTips; // 0x108
	private string VeteranStoreRewardingButtonTips; // 0x110
	private string VeteranStoreRewardedTips; // 0x118
	private string VeteranStoreRewardedButtonTips; // 0x120
	private string VeteranStoreDiscountLabel; // 0x128

	// Methods

	// RVA: 0x24290FC Offset: 0x24290FC VA: 0x24290FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x24291A8 Offset: 0x24291A8 VA: 0x24291A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x242A134 Offset: 0x242A134 VA: 0x242A134
	private void OnContinueButtonClick() { }

	// RVA: 0x24294D4 Offset: 0x24294D4 VA: 0x24294D4
	private void InitState() { }

	// RVA: 0x2429B00 Offset: 0x2429B00 VA: 0x2429B00
	private void RefreshStateShow() { }

	// RVA: 0x242A4C4 Offset: 0x242A4C4 VA: 0x242A4C4
	internal int GetDataListCount() { }

	// RVA: 0x242A534 Offset: 0x242A534 VA: 0x242A534
	internal void SelectItem(int index, bool force = false) { }

	// RVA: 0x242A1F8 Offset: 0x242A1F8 VA: 0x242A1F8
	private void SetPreviewState() { }

	// RVA: 0x242A76C Offset: 0x242A76C VA: 0x242A76C
	public bool SetPreviewStateNavigation() { }

	// RVA: 0x242A808 Offset: 0x242A808 VA: 0x242A808 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x242A958 Offset: 0x242A958 VA: 0x242A958 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x242A390 Offset: 0x242A390 VA: 0x242A390
	private void InitShoppingMallItemTemplate() { }

	// RVA: 0x242A9E4 Offset: 0x242A9E4 VA: 0x242A9E4
	private UITable2.IUITable2Item OpenNormalMallItem() { }

	// RVA: 0x242AAD8 Offset: 0x242AAD8 VA: 0x242AAD8
	private UITable2.IUITable2Item OpenWeaponMallItem() { }

	// RVA: 0x242ABCC Offset: 0x242ABCC VA: 0x242ABCC
	internal void HighLightItem(int index) { }

	// RVA: 0x242ADE0 Offset: 0x242ADE0 VA: 0x242ADE0
	public void SetViewData(List<VeteranStoreDesc> veteranStoreDescs) { }

	// RVA: 0x242B3F8 Offset: 0x242B3F8 VA: 0x242B3F8
	public void RefreshTableAndButtonView() { }

	// RVA: 0x242B468 Offset: 0x242B468 VA: 0x242B468 Slot: 40
	public override void Hide() { }

	// RVA: 0x242B4DC Offset: 0x242B4DC VA: 0x242B4DC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x242B6DC Offset: 0x242B6DC VA: 0x242B6DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x242B7E8 Offset: 0x242B7E8 VA: 0x242B7E8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x242B988 Offset: 0x242B988 VA: 0x242B988
	private UITable2.IUITable2Item <InitShoppingMallItemTemplate>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x242B98C Offset: 0x242B98C VA: 0x242B98C
	private UITable2.IUITable2Item <InitShoppingMallItemTemplate>b__29_1() { }

	// RVA: 0x242B990 Offset: 0x242B990 VA: 0x242B990
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x242B998 Offset: 0x242B998 VA: 0x242B998
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x242B9A0 Offset: 0x242B9A0 VA: 0x242B9A0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x242B9A8 Offset: 0x242B9A8 VA: 0x242B9A8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UIMallV2DiscountItemType // TypeDefIndex: 17740
{

	// Fields
	public int value__; // 0x0
	public const UIMallV2VeteranDiscountStoreContainerController.UIMallV2DiscountItemType Normal = 1;
	public const UIMallV2VeteranDiscountStoreContainerController.UIMallV2DiscountItemType Weapon = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum VeteranStoreState // TypeDefIndex: 17741
{

	// Fields
	public int value__; // 0x0
	public const UIMallV2VeteranDiscountStoreContainerController.VeteranStoreState None = 0;
	public const UIMallV2VeteranDiscountStoreContainerController.VeteranStoreState Unrewarded = 1;
	public const UIMallV2VeteranDiscountStoreContainerController.VeteranStoreState Rewarding = 2;
	public const UIMallV2VeteranDiscountStoreContainerController.VeteranStoreState Rewarded = 3;
	public const UIMallV2VeteranDiscountStoreContainerController.VeteranStoreState InStore = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17742
{

	// Fields
	public static readonly UIMallV2VeteranDiscountStoreContainerController.<>c <>9; // 0x0
	public static OnFinished <>9__21_0; // 0x8
	public static OnFinished <>9__21_1; // 0x10
	public static OnFinished <>9__33_0; // 0x18

	// Methods

	// RVA: 0x242B9B0 Offset: 0x242B9B0 VA: 0x242B9B0
	private static void .cctor() { }

	// RVA: 0x242BA14 Offset: 0x242BA14 VA: 0x242BA14
	public void .ctor() { }

	// RVA: 0x242BA1C Offset: 0x242BA1C VA: 0x242BA1C
	internal void <InitState>b__21_0() { }

	// RVA: 0x242BAF4 Offset: 0x242BAF4 VA: 0x242BAF4
	internal void <InitState>b__21_1() { }

	// RVA: 0x242BBCC Offset: 0x242BBCC VA: 0x242BBCC
	internal void <SetViewData>b__33_0() { }
}
