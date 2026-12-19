// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfileReportController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23152
{

	// Fields
	private UIProfileReportView m_View; // 0xB0
	private UIModelCredit m_CreditModel; // 0xB8
	private List<CreditReportInfo> m_CreditReportList; // 0xC0
	private List<CreditPenaltyInfo> m_CreditPenzaltyList; // 0xC8
	private bool m_SelectFlag; // 0xD0
	private string m_ReportHistoryName; // 0xD8
	private string m_ReportHistoryTime; // 0xE0
	private string m_ReportHistoryType; // 0xE8
	private string m_ReportHistorySchedule; // 0xF0
	private string m_ReportHistoryDesc; // 0xF8
	private string m_PenzaltyHistoryType; // 0x100
	private string m_PenzaltyHistoryTime; // 0x108
	private string m_PenzaltyHistoryDay; // 0x110
	private string m_PenzaltyHistoryDesc; // 0x118

	// Methods

	// RVA: 0x3E576F4 Offset: 0x3E576F4 VA: 0x3E576F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E577A0 Offset: 0x3E577A0 VA: 0x3E577A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E57CDC Offset: 0x3E57CDC VA: 0x3E57CDC
	private void OnReportHistoryButtonClick(UIToggleButton button) { }

	// RVA: 0x3E58130 Offset: 0x3E58130 VA: 0x3E58130
	private void OnPenzaltyHistoryButtonClick(UIToggleButton button) { }

	// RVA: 0x3E57C78 Offset: 0x3E57C78 VA: 0x3E57C78
	private void InitState() { }

	// RVA: 0x3E57E7C Offset: 0x3E57E7C VA: 0x3E57E7C
	private void ChangeEasyListDesc(bool IsReportHistory) { }

	// RVA: 0x3E582CC Offset: 0x3E582CC VA: 0x3E582CC
	private void OnClickBtnGameSecurity() { }

	// RVA: 0x3E5838C Offset: 0x3E5838C VA: 0x3E5838C Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E58490 Offset: 0x3E58490 VA: 0x3E58490 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3E58500 Offset: 0x3E58500 VA: 0x3E58500 Slot: 58
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E587BC Offset: 0x3E587BC VA: 0x3E587BC Slot: 59
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E58848 Offset: 0x3E58848 VA: 0x3E58848
	public void .ctor() { }

	// RVA: 0x3E58A14 Offset: 0x3E58A14 VA: 0x3E58A14
	public void <>iFixBaseProxy_OnUIInit() { }
}
