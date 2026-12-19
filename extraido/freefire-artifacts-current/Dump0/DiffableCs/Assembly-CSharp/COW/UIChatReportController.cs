// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatReportController : UIPopupWindowController // TypeDefIndex: 19994
{

	// Fields
	private UIChatReportView m_View; // 0xF0
	private uint m_SelectedReason; // 0xF8
	private MessageInfo m_MessageData; // 0x100
	private List<MessageInfo> m_MessagesList; // 0x108
	private string m_DisplayMessageContent; // 0x110

	// Methods

	// RVA: 0x2EA3C1C Offset: 0x2EA3C1C VA: 0x2EA3C1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EA3FE0 Offset: 0x2EA3FE0 VA: 0x2EA3FE0
	public static ResourceID GetResourceID() { }

	[IDTag(1)]
	// RVA: 0x2EA408C Offset: 0x2EA408C VA: 0x2EA408C
	public void SetUIData(MessageInfo message, List<MessageInfo> messageInfos) { }

	[IDTag(0)]
	// RVA: 0x2EA4114 Offset: 0x2EA4114 VA: 0x2EA4114
	public void SetUIData(MessageInfo message, List<MessageInfo> messageInfos, string displayMessageContent) { }

	// RVA: 0x2EA4540 Offset: 0x2EA4540 VA: 0x2EA4540
	private void OnReportReasonSelect(UIToggleButton button) { }

	// RVA: 0x2EA47C0 Offset: 0x2EA47C0 VA: 0x2EA47C0
	private List<string> GetReportMessageList() { }

	// RVA: 0x2EA4A84 Offset: 0x2EA4A84 VA: 0x2EA4A84
	private void OnReportButtonClick() { }

	// RVA: 0x2EA4C64 Offset: 0x2EA4C64 VA: 0x2EA4C64
	public void .ctor() { }

	// RVA: 0x2EA4C6C Offset: 0x2EA4C6C VA: 0x2EA4C6C
	public void <>iFixBaseProxy_OnUIInit() { }
}
