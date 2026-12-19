// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAchievementAwardWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 14712
{

	// Fields
	private List<RuleMapping> m_TabDataList; // 0xF0
	private UIAchievementAwardWndView m_View; // 0xF8
	private UIModelAchievement m_ModelAchievement; // 0x100
	private int m_TabIndex; // 0x108
	private bool m_OnlyRefreshTabView; // 0x10C

	// Methods

	// RVA: 0x16E10E4 Offset: 0x16E10E4 VA: 0x16E10E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x16E1188 Offset: 0x16E1188 VA: 0x16E1188 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16E1470 Offset: 0x16E1470 VA: 0x16E1470
	private void InitTabViewData() { }

	// RVA: 0x16E1960 Offset: 0x16E1960 VA: 0x16E1960
	private int RefreshTabViewData() { }

	// RVA: 0x16E1D50 Offset: 0x16E1D50 VA: 0x16E1D50
	public void SetViewData(EAchievement.Type achType) { }

	// RVA: 0x16E1F6C Offset: 0x16E1F6C VA: 0x16E1F6C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x16E20B4 Offset: 0x16E20B4 VA: 0x16E20B4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x16E1C94 Offset: 0x16E1C94 VA: 0x16E1C94
	public void SelectItem(int index) { }

	// RVA: 0x16E211C Offset: 0x16E211C VA: 0x16E211C
	private void OnTabSelected(UiSelectRuleContext ctx) { }

	// RVA: 0x16E2290 Offset: 0x16E2290 VA: 0x16E2290 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x16E2314 Offset: 0x16E2314 VA: 0x16E2314 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x16E23EC Offset: 0x16E23EC VA: 0x16E23EC
	public void .ctor() { }

	// RVA: 0x16E2480 Offset: 0x16E2480 VA: 0x16E2480
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 14711
{

	// Fields
	public RuleMapping rule; // 0x10

	// Methods

	// RVA: 0x16E2288 Offset: 0x16E2288 VA: 0x16E2288
	public void .ctor() { }

	// RVA: 0x16E2488 Offset: 0x16E2488 VA: 0x16E2488
	internal bool <OnTabSelected>b__0(RuleMapping tabData) { }
}
