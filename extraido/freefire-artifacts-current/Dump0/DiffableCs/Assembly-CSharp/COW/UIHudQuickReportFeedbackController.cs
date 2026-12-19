// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudQuickReportFeedbackController : UIPopupWindowController // TypeDefIndex: 16995
{

	// Fields
	private UIHudQuickReportFeedbackView m_View; // 0xF0
	private ReportFeedbackData m_Data; // 0xF8
	private UIBaseProfileInfoController m_Profile; // 0x100
	private List<UIHudQuickReportFeedbackTagController> m_TagControllers; // 0x108

	// Methods

	// RVA: 0x2043468 Offset: 0x2043468 VA: 0x2043468
	public static ResourceID GetResourceID() { }

	// RVA: 0x204351C Offset: 0x204351C VA: 0x204351C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20437E8 Offset: 0x20437E8 VA: 0x20437E8
	public void SetViewData(ReportFeedbackData data) { }

	// RVA: 0x2043DC8 Offset: 0x2043DC8 VA: 0x2043DC8
	private void SetSuccessView() { }

	// RVA: 0x2043F28 Offset: 0x2043F28 VA: 0x2043F28
	private void SetFailedView() { }

	// RVA: 0x20444BC Offset: 0x20444BC VA: 0x20444BC
	private void DisplayBehaviorTag(UITable table) { }

	// RVA: 0x2043918 Offset: 0x2043918 VA: 0x2043918
	private void ShowProfile() { }

	// RVA: 0x2044CA0 Offset: 0x2044CA0 VA: 0x2044CA0
	private void OnConfirmClick() { }

	// RVA: 0x2044D04 Offset: 0x2044D04 VA: 0x2044D04
	private void OnMoreClick() { }

	// RVA: 0x204401C Offset: 0x204401C VA: 0x204401C
	private void SendEventLogReport() { }

	// RVA: 0x2044E94 Offset: 0x2044E94 VA: 0x2044E94
	public void .ctor() { }

	// RVA: 0x2044F20 Offset: 0x2044F20 VA: 0x2044F20
	public void <>iFixBaseProxy_OnUIInit() { }
}
