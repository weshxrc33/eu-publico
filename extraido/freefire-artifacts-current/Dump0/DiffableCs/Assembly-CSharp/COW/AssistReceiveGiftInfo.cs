// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistReceiveGiftInfo : IGameAssistItemData // TypeDefIndex: 16746
{

	// Fields
	public ulong SenderAccountID; // 0x10
	public uint ItemID; // 0x18
	public uint ItemCnt; // 0x1C
	public ulong MailID; // 0x20
	private ELobbyAssistDataType m_SubType; // 0x28
	private ulong m_AssistId; // 0x30
	private bool m_HasRead; // 0x38
	private bool m_NeedHideLine; // 0x39
	private bool m_IsInteracted; // 0x3A

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public bool IsInteracted { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }

	// Methods

	// RVA: 0x1F1CC98 Offset: 0x1F1CC98 VA: 0x1F1CC98 Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F1CCF0 Offset: 0x1F1CCF0 VA: 0x1F1CCF0 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1CD58 Offset: 0x1F1CD58 VA: 0x1F1CD58 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F1CDB8 Offset: 0x1F1CDB8 VA: 0x1F1CDB8 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F1CE20 Offset: 0x1F1CE20 VA: 0x1F1CE20
	public bool get_IsInteracted() { }

	// RVA: 0x1F1CE80 Offset: 0x1F1CE80 VA: 0x1F1CE80
	public void set_IsInteracted(bool value) { }

	// RVA: 0x1F1CEE0 Offset: 0x1F1CEE0 VA: 0x1F1CEE0 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F1CF40 Offset: 0x1F1CF40 VA: 0x1F1CF40 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F1CFA8 Offset: 0x1F1CFA8 VA: 0x1F1CFA8 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F1D008 Offset: 0x1F1D008 VA: 0x1F1D008 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F1D070 Offset: 0x1F1D070 VA: 0x1F1D070 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1D18C Offset: 0x1F1D18C VA: 0x1F1D18C Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1D1F4 Offset: 0x1F1D1F4 VA: 0x1F1D1F4 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1D518 Offset: 0x1F1D518 VA: 0x1F1D518
	public void SetData(ulong senderAccountID, uint itemID, uint itemCnt, ulong mailID) { }

	// RVA: 0x1F1D604 Offset: 0x1F1D604 VA: 0x1F1D604
	public void .ctor() { }
}
