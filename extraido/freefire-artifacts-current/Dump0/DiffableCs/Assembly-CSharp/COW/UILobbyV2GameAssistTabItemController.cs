// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2GameAssistTabItemController : UIBaseController // TypeDefIndex: 22592
{

	// Fields
	private UILobbyV2GameAssistTabItemView m_View; // 0xB0
	private ELobbyAssistWndTab m_TabType; // 0xB8
	private UIModelGameAssistantIntroduction m_ModelGameAssist; // 0xC0
	private ELobbyAssistWndState m_WndState; // 0xC8
	private ulong m_AccountId; // 0xD0

	// Methods

	// RVA: 0x3B84228 Offset: 0x3B84228 VA: 0x3B84228
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B842D4 Offset: 0x3B842D4 VA: 0x3B842D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B84570 Offset: 0x3B84570 VA: 0x3B84570 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3B845D4 Offset: 0x3B845D4 VA: 0x3B845D4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B84638 Offset: 0x3B84638 VA: 0x3B84638 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B8469C Offset: 0x3B8469C VA: 0x3B8469C
	public void SetViewData(int tabType) { }

	// RVA: 0x3B84B10 Offset: 0x3B84B10 VA: 0x3B84B10
	public ELobbyAssistWndState GetWndState() { }

	// RVA: 0x3B84B68 Offset: 0x3B84B68 VA: 0x3B84B68
	public ELobbyAssistWndTab GetTabType() { }

	// RVA: 0x3B84BC0 Offset: 0x3B84BC0 VA: 0x3B84BC0
	private uint GetTabDataNum() { }

	// RVA: 0x3B85020 Offset: 0x3B85020 VA: 0x3B85020
	public void RefreshSocialTab(uint MsgNum) { }

	// RVA: 0x3B851D4 Offset: 0x3B851D4 VA: 0x3B851D4
	public void RefreshNormalTab() { }

	// RVA: 0x3B852AC Offset: 0x3B852AC VA: 0x3B852AC
	public void RefreshRuleTab(uint MsgNum) { }

	// RVA: 0x3B849A8 Offset: 0x3B849A8 VA: 0x3B849A8
	public void RefreshTabState() { }

	// RVA: 0x3B85400 Offset: 0x3B85400 VA: 0x3B85400
	private void BtnTabClick() { }

	// RVA: 0x3B85810 Offset: 0x3B85810 VA: 0x3B85810
	public void SetColorState(Color color) { }

	// RVA: 0x3B85904 Offset: 0x3B85904 VA: 0x3B85904
	public void SetRedPointState(bool show) { }

	// RVA: 0x3B85AAC Offset: 0x3B85AAC VA: 0x3B85AAC
	private void SetHighLightState(bool show) { }

	// RVA: 0x3B85B10 Offset: 0x3B85B10 VA: 0x3B85B10
	public void SetNormalState(bool show) { }

	// RVA: 0x3B85B74 Offset: 0x3B85B74 VA: 0x3B85B74
	public void SetGreyState(bool show) { }

	// RVA: 0x3B85BD8 Offset: 0x3B85BD8 VA: 0x3B85BD8
	public void SetTabType() { }

	// RVA: 0x3B84708 Offset: 0x3B84708 VA: 0x3B84708
	public void SetTabSprite() { }

	// RVA: 0x3B841A0 Offset: 0x3B841A0 VA: 0x3B841A0
	public void .ctor() { }

	// RVA: 0x3B85C34 Offset: 0x3B85C34 VA: 0x3B85C34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B85C3C Offset: 0x3B85C3C VA: 0x3B85C3C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3B85C44 Offset: 0x3B85C44 VA: 0x3B85C44
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3B85C4C Offset: 0x3B85C4C VA: 0x3B85C4C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
