// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistAntiHackInfo : IGameAssistItemData // TypeDefIndex: 16750
{

	// Fields
	public EAntiHackType FeedbackType; // 0x10
	public CreditReportInfo ReportInfo; // 0x18
	public CreditCompensationInfo CompensationInfo; // 0x20
	private ELobbyAssistDataType m_SubType; // 0x28
	private ulong m_AssistId; // 0x30
	private bool m_HasRead; // 0x38
	private bool m_NeedHideLine; // 0x39

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }

	// Methods

	// RVA: 0x1F1E0DC Offset: 0x1F1E0DC VA: 0x1F1E0DC Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F1E13C Offset: 0x1F1E13C VA: 0x1F1E13C Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1E1A4 Offset: 0x1F1E1A4 VA: 0x1F1E1A4 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F1E204 Offset: 0x1F1E204 VA: 0x1F1E204 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F1E26C Offset: 0x1F1E26C VA: 0x1F1E26C Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F1E2CC Offset: 0x1F1E2CC VA: 0x1F1E2CC Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F1E334 Offset: 0x1F1E334 VA: 0x1F1E334 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F1E394 Offset: 0x1F1E394 VA: 0x1F1E394 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F1E3FC Offset: 0x1F1E3FC VA: 0x1F1E3FC Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1E508 Offset: 0x1F1E508 VA: 0x1F1E508 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1E568 Offset: 0x1F1E568 VA: 0x1F1E568 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1E884 Offset: 0x1F1E884 VA: 0x1F1E884
	public void .ctor() { }
}
