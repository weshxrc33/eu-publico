// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCPremiumRewardWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 23753
{

	// Fields
	private UIUGCPremiumRewardWndView m_View; // 0xF0
	private UIUGCPremiumRewardWndController.SourceFrom m_SourceFrom; // 0xF8

	// Methods

	// RVA: 0x40ECFB0 Offset: 0x40ECFB0 VA: 0x40ECFB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x40ED05C Offset: 0x40ED05C VA: 0x40ED05C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40ED2F8 Offset: 0x40ED2F8 VA: 0x40ED2F8 Slot: 31
	protected override void OnUIClose() { }

	[IDTag(1)]
	// RVA: 0x40ED3CC Offset: 0x40ED3CC VA: 0x40ED3CC
	public void SetData(string title, string desc, List<UGCPremiumBenefitData> benefitDatas) { }

	[IDTag(0)]
	// RVA: 0x40ED708 Offset: 0x40ED708 VA: 0x40ED708
	public void SetData(List<WorkShopCollaborationResources> datas) { }

	// RVA: 0x40EDB18 Offset: 0x40EDB18 VA: 0x40EDB18
	private void OnClickMask() { }

	// RVA: 0x40EDB7C Offset: 0x40EDB7C VA: 0x40EDB7C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x40EDC5C Offset: 0x40EDC5C VA: 0x40EDC5C Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x40EDCCC Offset: 0x40EDCCC VA: 0x40EDCCC
	public void .ctor() { }

	// RVA: 0x40EDCD4 Offset: 0x40EDCD4 VA: 0x40EDCD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40EDCDC Offset: 0x40EDCDC VA: 0x40EDCDC
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SourceFrom // TypeDefIndex: 23752
{

	// Fields
	public int value__; // 0x0
	public const UIUGCPremiumRewardWndController.SourceFrom UGC_Premium = 0;
	public const UIUGCPremiumRewardWndController.SourceFrom Collaboration = 1;
}
