// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventRulesWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 15468
{

	// Fields
	protected UIBigEventRulesWndView m_View; // 0xF0
	protected bool m_IsOpenWebView; // 0xF8
	public ulong m_StartShowTime; // 0x100
	public int m_ShowTime; // 0x108
	public ulong m_StartPauseTime; // 0x110
	public int m_PauseTime; // 0x118
	private RuleType m_Type; // 0x11C
	private string m_InitSelectRule; // 0x120
	private object m_ExtralData; // 0x128
	private UIBigEventRulesItemController m_RulesItemCtrl; // 0x130
	private List<RuleMapping> m_RuleDataList; // 0x138
	protected Transform m_TabItemParent; // 0x140
	protected Transform m_ItemParent; // 0x148

	// Properties
	public string InitSelectRule { set; }
	public RuleType Type { set; }
	public object ExtralData { set; }

	// Methods

	// RVA: 0x19E14B4 Offset: 0x19E14B4 VA: 0x19E14B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x19E1558 Offset: 0x19E1558 VA: 0x19E1558 Slot: 80
	public virtual List<RuleMapping>[] GetSelfRules() { }

	// RVA: 0x19E15B0 Offset: 0x19E15B0 VA: 0x19E15B0 Slot: 81
	public virtual ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x19E1604 Offset: 0x19E1604 VA: 0x19E1604
	private string GetWebViewPageName() { }

	// RVA: 0x19E16F0 Offset: 0x19E16F0 VA: 0x19E16F0
	private string GetRulesWndPageName() { }

	// RVA: 0x19E17DC Offset: 0x19E17DC VA: 0x19E17DC Slot: 82
	public virtual UIBigEventRulesTabItemController GetTabItemContrller() { }

	// RVA: 0x19E18B0 Offset: 0x19E18B0 VA: 0x19E18B0 Slot: 83
	public virtual UIBigEventRulesItemController OpenChildItemContrller() { }

	// RVA: 0x19E06DC Offset: 0x19E06DC VA: 0x19E06DC
	public void OnWebViewOpen() { }

	// RVA: 0x19E198C Offset: 0x19E198C VA: 0x19E198C Slot: 84
	protected virtual void OnWebViewClose(int iShowTime) { }

	// RVA: 0x19E1AA0 Offset: 0x19E1AA0 VA: 0x19E1AA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19E1EF4 Offset: 0x19E1EF4 VA: 0x19E1EF4
	private void OnApplicationPauseEvent(bool pause) { }

	// RVA: 0x19E203C Offset: 0x19E203C VA: 0x19E203C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x19E218C Offset: 0x19E218C VA: 0x19E218C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19E22D8 Offset: 0x19E22D8 VA: 0x19E22D8
	public void set_InitSelectRule(string value) { }

	// RVA: 0x19E2340 Offset: 0x19E2340 VA: 0x19E2340
	public void set_Type(RuleType value) { }

	// RVA: 0x19E25D8 Offset: 0x19E25D8 VA: 0x19E25D8
	public void set_ExtralData(object value) { }

	// RVA: 0x19E2640 Offset: 0x19E2640 VA: 0x19E2640
	public void SetViewDataBySelfRules(int mappingIndex = 0, int ruleIndex = 0) { }

	// RVA: 0x19E240C Offset: 0x19E240C VA: 0x19E240C
	private void SetViewData() { }

	// RVA: 0x19E2774 Offset: 0x19E2774 VA: 0x19E2774
	private void OnSelectRule(UiSelectRuleContext ctx) { }

	// RVA: 0x19E29B0 Offset: 0x19E29B0 VA: 0x19E29B0 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x19E2A24 Offset: 0x19E2A24 VA: 0x19E2A24 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x19E2A8C Offset: 0x19E2A8C VA: 0x19E2A8C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19E2AF0 Offset: 0x19E2AF0 VA: 0x19E2AF0
	private bool <SetViewData>b__33_0(RuleMapping e) { }

	// RVA: 0x19E2B14 Offset: 0x19E2B14 VA: 0x19E2B14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19E2B1C Offset: 0x19E2B1C VA: 0x19E2B1C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x19E2B24 Offset: 0x19E2B24 VA: 0x19E2B24
	public void <>iFixBaseProxy_OnUIDestory() { }
}
