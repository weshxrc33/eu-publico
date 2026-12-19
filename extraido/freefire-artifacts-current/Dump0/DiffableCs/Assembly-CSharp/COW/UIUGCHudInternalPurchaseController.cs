// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCHudInternalPurchaseController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19500
{

	// Fields
	private UIUGCHudInternalPurchaseView m_View; // 0xF0
	private UGCUIInternalPurchaseHudRepItem m_ViewData; // 0xF8
	private UIModelUGCCommerceIAP m_Model; // 0x100
	private List<UIUGCHudInternalPurchaseTabController> m_TabCtrlList; // 0x108
	private UITable2VirtualBoundsHelper m_Table2VirtualBoundsHelper; // 0x110
	private List<int> m_ViewDataIndices; // 0x118
	private List<UIUGCHudInternalPurchaseTokenController> m_TokenCtrlList; // 0x120
	private List<UGCInternalPurchaseShelfData> m_ShelfDataList; // 0x128
	private bool m_InGame; // 0x130

	// Methods

	// RVA: 0x2C00214 Offset: 0x2C00214 VA: 0x2C00214
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C002C8 Offset: 0x2C002C8 VA: 0x2C002C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C01620 Offset: 0x2C01620 VA: 0x2C01620 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2C0177C Offset: 0x2C0177C VA: 0x2C0177C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2C0184C Offset: 0x2C0184C VA: 0x2C0184C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C018B0 Offset: 0x2C018B0 VA: 0x2C018B0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2C00744 Offset: 0x2C00744 VA: 0x2C00744
	private void InitTable2Templates() { }

	// RVA: 0x2C00878 Offset: 0x2C00878 VA: 0x2C00878
	private void InitVirtualBoundsHelper() { }

	// RVA: 0x2C01C40 Offset: 0x2C01C40 VA: 0x2C01C40
	private void OnBgBtnClick() { }

	// RVA: 0x2C01CA4 Offset: 0x2C01CA4 VA: 0x2C01CA4
	private void OnCloseBtnClick() { }

	// RVA: 0x2C01D08 Offset: 0x2C01D08 VA: 0x2C01D08 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2C020F0 Offset: 0x2C020F0 VA: 0x2C020F0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2C0217C Offset: 0x2C0217C VA: 0x2C0217C
	private void UpdateTabsHighlightState() { }

	// RVA: 0x2C02204 Offset: 0x2C02204 VA: 0x2C02204
	private void SelectAndFocusTabWithIndex(int index) { }

	// RVA: 0x2C00900 Offset: 0x2C00900 VA: 0x2C00900
	private void GetStoreData(bool needRefresh = false) { }

	// RVA: 0x2C00C30 Offset: 0x2C00C30 VA: 0x2C00C30
	public void RefreshContentTable2Data(bool keepScrollPosition = false) { }

	// RVA: 0x2C013D0 Offset: 0x2C013D0 VA: 0x2C013D0
	private void InitToken() { }

	// RVA: 0x2C01ADC Offset: 0x2C01ADC VA: 0x2C01ADC
	private void RefreshToken() { }

	// RVA: 0x2C01E00 Offset: 0x2C01E00 VA: 0x2C01E00
	private void RefreshViewData() { }

	// RVA: 0x2C016F0 Offset: 0x2C016F0 VA: 0x2C016F0
	private void SendCommerceIAPState(bool state) { }

	// RVA: 0x2C028AC Offset: 0x2C028AC VA: 0x2C028AC
	public bool OnSelectItemByID(int id) { }

	// RVA: 0x2C02AA4 Offset: 0x2C02AA4 VA: 0x2C02AA4
	public void ShowTweenTips(string tips) { }

	// RVA: 0x2C02BD0 Offset: 0x2C02BD0 VA: 0x2C02BD0 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x2C02C80 Offset: 0x2C02C80 VA: 0x2C02C80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2C02E08 Offset: 0x2C02E08 VA: 0x2C02E08
	private UITable2.IUITable2Item <InitTable2Templates>b__16_0() { }

	[CompilerGenerated]
	// RVA: 0x2C02EBC Offset: 0x2C02EBC VA: 0x2C02EBC
	private UITable2.IUITable2Item <InitTable2Templates>b__16_1() { }

	// RVA: 0x2C02F70 Offset: 0x2C02F70 VA: 0x2C02F70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C02F78 Offset: 0x2C02F78 VA: 0x2C02F78
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2C02F80 Offset: 0x2C02F80 VA: 0x2C02F80
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2C02F88 Offset: 0x2C02F88 VA: 0x2C02F88
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C02F90 Offset: 0x2C02F90 VA: 0x2C02F90
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2C02F98 Offset: 0x2C02F98 VA: 0x2C02F98
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ContentTemplateType // TypeDefIndex: 19498
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudInternalPurchaseController.ContentTemplateType Item = 0;
	public const UIUGCHudInternalPurchaseController.ContentTemplateType Title = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 19499
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x2C02A9C Offset: 0x2C02A9C VA: 0x2C02A9C
	public void .ctor() { }

	// RVA: 0x2C02FA0 Offset: 0x2C02FA0 VA: 0x2C02FA0
	internal bool <OnSelectItemByID>b__0(UIUGCHudInternalPurchaseTabController e) { }
}
