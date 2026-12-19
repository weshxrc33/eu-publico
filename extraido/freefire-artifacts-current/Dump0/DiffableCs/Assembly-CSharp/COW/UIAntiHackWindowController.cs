// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAntiHackWindowController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19746
{

	// Fields
	private UIAntiHackWindowView m_View; // 0x128
	private WebView m_WebViewAntiHack; // 0x130
	private WebView m_WebViewBanList; // 0x138
	private WebView.Rect m_WebViewRect; // 0x140
	private UIModelCredit m_CreditModel; // 0x148
	private List<CreditReportInfo> m_CreditReportList; // 0x150
	private List<CreditPenaltyInfo> m_CreditPenzaltyList; // 0x158
	private List<CreditCompensationInfo> m_CreditCompensationList; // 0x160
	private UIModelAntiHackWindow m_AntiHackWindowModel; // 0x168
	private UIStandardTopTabController m_topTabController; // 0x170
	private List<StandardTopTabItemViewData> m_TabDataList; // 0x178
	private int m_CurrentTabIndex; // 0x180
	private UINavigationData m_TabAppliedNavigationData; // 0x188
	private string m_ReportHistoryName; // 0x190
	private string m_ReportHistoryTime; // 0x198
	private string m_ReportHistoryType; // 0x1A0
	private string m_ReportHistorySchedule; // 0x1A8
	private string m_ReportHistoryDesc; // 0x1B0
	private string m_ReportHistoryReason; // 0x1B8
	private string m_PenzaltyHistoryType; // 0x1C0
	private string m_PenzaltyHistoryTime; // 0x1C8
	private string m_PenzaltyHistoryDay; // 0x1D0
	private string m_PenzaltyHistoryDesc; // 0x1D8
	private string m_ReportHistoryTimeStamp; // 0x1E0
	private string m_PenzaltyHistoryTimeStamp; // 0x1E8

	// Methods

	// RVA: 0x2D20EB8 Offset: 0x2D20EB8 VA: 0x2D20EB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D20F64 Offset: 0x2D20F64 VA: 0x2D20F64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D21D10 Offset: 0x2D21D10 VA: 0x2D21D10
	private void InitTips() { }

	// RVA: 0x2D21E9C Offset: 0x2D21E9C VA: 0x2D21E9C
	private void ClearReportTips() { }

	// RVA: 0x2D21F34 Offset: 0x2D21F34 VA: 0x2D21F34
	private void ClearPenzaltyTips() { }

	// RVA: 0x2D21FCC Offset: 0x2D21FCC VA: 0x2D21FCC
	private void ClearCompensationTips() { }

	// RVA: 0x2D21E3C Offset: 0x2D21E3C VA: 0x2D21E3C
	private void InitState() { }

	// RVA: 0x2D22334 Offset: 0x2D22334 VA: 0x2D22334
	private void OnTopTabItemClick(int index) { }

	// RVA: 0x2D22064 Offset: 0x2D22064 VA: 0x2D22064
	private void RefreshItemName() { }

	// RVA: 0x2D223C0 Offset: 0x2D223C0 VA: 0x2D223C0
	private void HideCurrentContent() { }

	// RVA: 0x2D22570 Offset: 0x2D22570 VA: 0x2D22570
	private void RefreshContent() { }

	// RVA: 0x2D22864 Offset: 0x2D22864 VA: 0x2D22864
	private void RefreshReportList() { }

	// RVA: 0x2D22AB0 Offset: 0x2D22AB0 VA: 0x2D22AB0
	private void RefreshPenzaltyList() { }

	// RVA: 0x2D22C94 Offset: 0x2D22C94 VA: 0x2D22C94
	private void RefreshCompensationList() { }

	// RVA: 0x2D227E0 Offset: 0x2D227E0 VA: 0x2D227E0
	private void ClearAllWebViews() { }

	// RVA: 0x2D230E0 Offset: 0x2D230E0 VA: 0x2D230E0
	private WebView GetCurrentWebView() { }

	// RVA: 0x2D23174 Offset: 0x2D23174 VA: 0x2D23174 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2D23370 Offset: 0x2D23370 VA: 0x2D23370 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2D23428 Offset: 0x2D23428 VA: 0x2D23428 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2D22E40 Offset: 0x2D22E40 VA: 0x2D22E40
	private void ShowAntiHackWeb() { }

	// RVA: 0x2D22F90 Offset: 0x2D22F90 VA: 0x2D22F90
	private void ShowBanListWeb() { }

	// RVA: 0x2D21B18 Offset: 0x2D21B18 VA: 0x2D21B18
	private WebView.Rect WebViewRect() { }

	// RVA: 0x2D234AC Offset: 0x2D234AC VA: 0x2D234AC
	private void RefreshWebView() { }

	// RVA: 0x2D23578 Offset: 0x2D23578 VA: 0x2D23578 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x2D236BC Offset: 0x2D236BC VA: 0x2D236BC Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D23A14 Offset: 0x2D23A14 VA: 0x2D23A14 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D23A84 Offset: 0x2D23A84 VA: 0x2D23A84 Slot: 77
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D23ED4 Offset: 0x2D23ED4 VA: 0x2D23ED4 Slot: 78
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D23F60 Offset: 0x2D23F60 VA: 0x2D23F60
	public void .ctor() { }

	// RVA: 0x2D241E0 Offset: 0x2D241E0 VA: 0x2D241E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D241E8 Offset: 0x2D241E8 VA: 0x2D241E8
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2D241F0 Offset: 0x2D241F0 VA: 0x2D241F0
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2D241F8 Offset: 0x2D241F8 VA: 0x2D241F8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2D24200 Offset: 0x2D24200 VA: 0x2D24200
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EAntiHackTabType // TypeDefIndex: 19745
{

	// Fields
	public int value__; // 0x0
	public const UIAntiHackWindowController.EAntiHackTabType ProfileCredit = 0;
	public const UIAntiHackWindowController.EAntiHackTabType ProfileReport = 1;
	public const UIAntiHackWindowController.EAntiHackTabType ProfileCompensation = 2;
	public const UIAntiHackWindowController.EAntiHackTabType ProxyWebView = 3;
	public const UIAntiHackWindowController.EAntiHackTabType BanList = 4;
}
