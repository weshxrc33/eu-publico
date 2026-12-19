// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRuleHTabsPanelController : UIRuleTabPanelBaseController, IEasyList // TypeDefIndex: 18572
{

	// Fields
	private UIRuleHTabsPanelView m_View; // 0xC0
	private UIModelUGCModeEdit m_Model; // 0xC8
	private List<UIRuleVScrollTableContainerController> m_Components; // 0xD0
	private int m_CurrentComponentIndex; // 0xD8
	private List<UIRuleHTabsPanelController.TabData> m_TabData; // 0xE0
	private float m_Width; // 0xE8
	public CHTabsPanelData Data; // 0xF0

	// Methods

	// RVA: 0x280544C Offset: 0x280544C VA: 0x280544C
	public static ResourceID GetResourceID() { }

	// RVA: 0x28054F8 Offset: 0x28054F8 VA: 0x28054F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28056F0 Offset: 0x28056F0 VA: 0x28056F0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2805754 Offset: 0x2805754 VA: 0x2805754 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x28057B8 Offset: 0x28057B8 VA: 0x28057B8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x28058B0 Offset: 0x28058B0 VA: 0x28058B0
	public void SetViewData(CHTabsPanelData data, float width) { }

	// RVA: 0x2805F48 Offset: 0x2805F48 VA: 0x2805F48
	private void BuildChildComponent(Transform container, IModeEditComponentData data, UIRuleHTabsPanelController.TabData tabData) { }

	// RVA: 0x2806210 Offset: 0x2806210 VA: 0x2806210 Slot: 56
	public override void ScrollToTargetUIRuleCtrl(int id) { }

	// RVA: 0x28062E4 Offset: 0x28062E4 VA: 0x28062E4 Slot: 57
	public override void ScrollToTargetShopCtrl(string shopID) { }

	// RVA: 0x28063B8 Offset: 0x28063B8 VA: 0x28063B8
	private void OnItemIndexChanged() { }

	// RVA: 0x28066D0 Offset: 0x28066D0 VA: 0x28066D0 Slot: 59
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x28067B0 Offset: 0x28067B0 VA: 0x28067B0 Slot: 60
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2806820 Offset: 0x2806820 VA: 0x2806820
	public void .ctor() { }

	// RVA: 0x2806900 Offset: 0x2806900 VA: 0x2806900
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2806908 Offset: 0x2806908 VA: 0x2806908
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2806910 Offset: 0x2806910 VA: 0x2806910
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2806918 Offset: 0x2806918 VA: 0x2806918
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2806920 Offset: 0x2806920 VA: 0x2806920
	public void <>iFixBaseProxy_ScrollToTargetUIRuleCtrl(int P0) { }

	// RVA: 0x2806928 Offset: 0x2806928 VA: 0x2806928
	public void <>iFixBaseProxy_ScrollToTargetShopCtrl(string P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TabData // TypeDefIndex: 18571
{

	// Fields
	public string Label; // 0x10
	public string SubLabel; // 0x18
	public int Index; // 0x20
	public int ComponentIndex; // 0x24

	// Methods

	// RVA: 0x2805F40 Offset: 0x2805F40 VA: 0x2805F40
	public void .ctor() { }
}
