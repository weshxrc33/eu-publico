// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIRuleHTabsContentController : UIBaseController, IEasyList // TypeDefIndex: 18570
{

	// Fields
	public CHTabsPanelData Data; // 0xB0
	private UIRuleHTabsContentView m_View; // 0xB8
	private UIModelUGCModeEdit m_Model; // 0xC0
	private List<UIBaseController> m_Components; // 0xC8
	private List<UIRuleHTabsContentController.TabData> m_TabData; // 0xD0
	protected UIModeEditGeneralComponentHelper m_GeneralHelper; // 0xD8
	private Action m_DimensionsChanged; // 0xE0
	private int m_CurrentComponentIndex; // 0xE8
	private float m_Width; // 0xEC

	// Methods

	// RVA: 0x2803BA0 Offset: 0x2803BA0 VA: 0x2803BA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2803C4C Offset: 0x2803C4C VA: 0x2803C4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2803EDC Offset: 0x2803EDC VA: 0x2803EDC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2803FD4 Offset: 0x2803FD4 VA: 0x2803FD4 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x28041D4 Offset: 0x28041D4 VA: 0x28041D4 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2804244 Offset: 0x2804244 VA: 0x2804244
	public void SetViewData(CHTabsPanelData data, float width) { }

	// RVA: 0x2804A74 Offset: 0x2804A74 VA: 0x2804A74
	private void BuildChildComponent(Transform container, IModeEditComponentData data, UIRuleHTabsContentController.TabData tabData) { }

	// RVA: 0x2804D98 Offset: 0x2804D98 VA: 0x2804D98
	private void OnItemIndexChanged() { }

	// RVA: 0x28050B0 Offset: 0x28050B0 VA: 0x28050B0
	private void Reposition() { }

	// RVA: 0x2805130 Offset: 0x2805130 VA: 0x2805130
	public void AddDimensionsChanged(Action callback) { }

	// RVA: 0x28051A0 Offset: 0x28051A0 VA: 0x28051A0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28052AC Offset: 0x28052AC VA: 0x28052AC
	private void <OnUIInit>b__11_0() { }

	// RVA: 0x28052C8 Offset: 0x28052C8 VA: 0x28052C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28052D0 Offset: 0x28052D0 VA: 0x28052D0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TabData // TypeDefIndex: 18568
{

	// Fields
	public string Label; // 0x10
	public string SubLabel; // 0x18
	public int Index; // 0x20
	public int ComponentIndex; // 0x24

	// Methods

	// RVA: 0x2804A6C Offset: 0x2804A6C VA: 0x2804A6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 18569
{

	// Fields
	public UIRuleHTabsContentController <>4__this; // 0x10
	public UIRuleHTabItemStyle2Controller item; // 0x18

	// Methods

	// RVA: 0x28041CC Offset: 0x28041CC VA: 0x28041CC
	public void .ctor() { }

	// RVA: 0x28052D8 Offset: 0x28052D8 VA: 0x28052D8
	internal void <OpenItemController>b__0(bool selected) { }
}
