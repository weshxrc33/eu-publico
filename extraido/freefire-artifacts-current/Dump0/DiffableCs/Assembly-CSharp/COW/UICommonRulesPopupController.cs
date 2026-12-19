// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonRulesPopupController : UIPopupWindowController, IEasyList // TypeDefIndex: 20228
{

	// Fields
	protected UICommonRulesPopupView m_View; // 0xF0
	private RuleType m_Type; // 0xF8
	private string m_InitSelectRule; // 0x100
	private object m_ExtralData; // 0x108
	private GameObject m_CurrentScrollViewObj; // 0x110
	private List<RuleMapping> m_RuleDataList; // 0x118
	protected Transform m_TabItemParent; // 0x120
	public Action CloseCallBack; // 0x128

	// Properties
	public string InitSelectRule { set; }
	public RuleType Type { set; }
	public object ExtralData { set; }

	// Methods

	// RVA: 0x2FBD6A4 Offset: 0x2FBD6A4 VA: 0x2FBD6A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FBD750 Offset: 0x2FBD750 VA: 0x2FBD750 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FBDA30 Offset: 0x2FBDA30 VA: 0x2FBDA30 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2FBDBE0 Offset: 0x2FBDBE0 VA: 0x2FBDBE0
	public void set_InitSelectRule(string value) { }

	// RVA: 0x2FBDC50 Offset: 0x2FBDC50 VA: 0x2FBDC50
	public void set_Type(RuleType value) { }

	// RVA: 0x2FBDF6C Offset: 0x2FBDF6C VA: 0x2FBDF6C
	public void set_ExtralData(object value) { }

	// RVA: 0x2FBDFDC Offset: 0x2FBDFDC VA: 0x2FBDFDC
	public void SetViewDataBySelfRules(int mappingIndex = 0, int ruleIndex = 0) { }

	// RVA: 0x2FBDD24 Offset: 0x2FBDD24 VA: 0x2FBDD24
	private void SetViewData() { }

	// RVA: 0x2FBE110 Offset: 0x2FBE110 VA: 0x2FBE110
	private void SetTitleKey(RuleType type) { }

	// RVA: 0x2FBE1C4 Offset: 0x2FBE1C4 VA: 0x2FBE1C4 Slot: 80
	public virtual List<RuleMapping>[] GetSelfRules() { }

	// RVA: 0x2FBE21C Offset: 0x2FBE21C VA: 0x2FBE21C Slot: 81
	public virtual UICommonRulesTabItemController GetTabItemContrller() { }

	// RVA: 0x2FBE2F8 Offset: 0x2FBE2F8 VA: 0x2FBE2F8
	private void OnSelectRule(UiSelectRuleContext ctx) { }

	// RVA: 0x2FBE7F0 Offset: 0x2FBE7F0 VA: 0x2FBE7F0 Slot: 82
	protected virtual void RuleSelectedCallback(RuleMapping rule) { }

	// RVA: 0x2FBE84C Offset: 0x2FBE84C VA: 0x2FBE84C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2FBE8C8 Offset: 0x2FBE8C8 VA: 0x2FBE8C8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2FBE938 Offset: 0x2FBE938 VA: 0x2FBE938
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2FBE99C Offset: 0x2FBE99C VA: 0x2FBE99C
	private bool <SetViewData>b__18_0(RuleMapping e) { }

	// RVA: 0x2FBE9C0 Offset: 0x2FBE9C0 VA: 0x2FBE9C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FBE9C8 Offset: 0x2FBE9C8 VA: 0x2FBE9C8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
