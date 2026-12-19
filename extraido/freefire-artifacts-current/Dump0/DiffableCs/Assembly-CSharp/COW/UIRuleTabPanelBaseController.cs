// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRuleTabPanelBaseController : UIBaseController // TypeDefIndex: 18585
{

	// Fields
	protected Dictionary<int, IUIRuleBindVar> m_ID2VarBindCtrl; // 0xB0
	protected List<UIEcoSettingShopPanelController> m_UIEcoSettingCtrls; // 0xB8

	// Properties
	public Dictionary<int, IUIRuleBindVar> ID2VarBindCtrl { get; }
	public List<UIEcoSettingShopPanelController> UIEcoSettingCtrls { get; }

	// Methods

	// RVA: 0x2819B8C Offset: 0x2819B8C VA: 0x2819B8C
	public Dictionary<int, IUIRuleBindVar> get_ID2VarBindCtrl() { }

	// RVA: 0x281A130 Offset: 0x281A130 VA: 0x281A130
	public List<UIEcoSettingShopPanelController> get_UIEcoSettingCtrls() { }

	// RVA: 0x2819CCC Offset: 0x2819CCC VA: 0x2819CCC
	private void CacheTargetBindCtrl(List<UIBaseController> ctrls) { }

	// RVA: 0x281A270 Offset: 0x281A270 VA: 0x281A270
	public bool ContainsTargetModeVariable(int id) { }

	// RVA: 0x281A31C Offset: 0x281A31C VA: 0x281A31C Slot: 56
	public virtual void ScrollToTargetUIRuleCtrl(int id) { }

	// RVA: 0x281A380 Offset: 0x281A380 VA: 0x281A380 Slot: 57
	public virtual void ScrollToTargetShopCtrl(string shopID) { }

	// RVA: 0x281A3E4 Offset: 0x281A3E4 VA: 0x281A3E4 Slot: 58
	public virtual int GetTabIndex() { }

	// RVA: 0x281A444 Offset: 0x281A444 VA: 0x281A444
	public void .ctor() { }
}
