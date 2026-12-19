// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIProfileRecentVisitorPopWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23151
{

	// Fields
	private UIProfileRecentVisitorPopWndController.EVisitorTabType m_CurTabType; // 0xF0
	private UIProfileRecentVisitorPopWndView m_View; // 0xF8
	private UIModelProfile m_ModelProfile; // 0x100
	private CSGetInteractionRecordRes m_InteractionInfo; // 0x108
	private const uint MAX_SHOWVISITOR = 9999;
	private List<CSGetVisitorsRes.VisitorRecord> m_RecentVisitorRecord; // 0x110
	private UIPopWndStandardDrawerTabRemakeController m_TabCtrl; // 0x118

	// Methods

	// RVA: 0x3E561EC Offset: 0x3E561EC VA: 0x3E561EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E56298 Offset: 0x3E56298 VA: 0x3E56298 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E56844 Offset: 0x3E56844 VA: 0x3E56844 Slot: 56
	public override string Rule() { }

	// RVA: 0x3E564FC Offset: 0x3E564FC VA: 0x3E564FC
	private void InitToggles() { }

	// RVA: 0x3E569EC Offset: 0x3E569EC VA: 0x3E569EC
	private void RefreshVisitorNumView() { }

	// RVA: 0x3E568CC Offset: 0x3E568CC VA: 0x3E568CC
	private void OnSelectProfileVisit() { }

	// RVA: 0x3E56E9C Offset: 0x3E56E9C VA: 0x3E56E9C
	private void OnSelectSpectatVisit() { }

	// RVA: 0x3E56CF4 Offset: 0x3E56CF4 VA: 0x3E56CF4
	private void RefreshPorfileView() { }

	// RVA: 0x3E56FBC Offset: 0x3E56FBC VA: 0x3E56FBC
	private void RefreshSpectatView() { }

	// RVA: 0x3E572B8 Offset: 0x3E572B8 VA: 0x3E572B8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3E5731C Offset: 0x3E5731C VA: 0x3E5731C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E57484 Offset: 0x3E57484 VA: 0x3E57484 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3E56164 Offset: 0x3E56164 VA: 0x3E56164
	public Transform GetBriefboxPosition() { }

	// RVA: 0x3E574F4 Offset: 0x3E574F4 VA: 0x3E574F4 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E57600 Offset: 0x3E57600 VA: 0x3E57600 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E57690 Offset: 0x3E57690 VA: 0x3E57690
	public void .ctor() { }

	// RVA: 0x3E57698 Offset: 0x3E57698 VA: 0x3E57698
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E576A0 Offset: 0x3E576A0 VA: 0x3E576A0
	public string <>iFixBaseProxy_Rule() { }

	// RVA: 0x3E576EC Offset: 0x3E576EC VA: 0x3E576EC
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EVisitorTabType // TypeDefIndex: 23150
{

	// Fields
	public int value__; // 0x0
	public const UIProfileRecentVisitorPopWndController.EVisitorTabType None = 0;
	public const UIProfileRecentVisitorPopWndController.EVisitorTabType eProfileVisit = 1;
	public const UIProfileRecentVisitorPopWndController.EVisitorTabType eSpectatVisit = 2;
}
