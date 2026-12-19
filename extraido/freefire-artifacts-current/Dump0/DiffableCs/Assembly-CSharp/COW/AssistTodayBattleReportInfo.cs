// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistTodayBattleReportInfo : IGameAssistItemData // TypeDefIndex: 16755
{

	// Fields
	private ELobbyAssistDataType m_SubType; // 0x10
	private ulong m_AssistId; // 0x18
	private bool m_HasRead; // 0x20
	private bool m_NeedHideLine; // 0x21

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }

	// Methods

	// RVA: 0x1F21120 Offset: 0x1F21120 VA: 0x1F21120 Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F21180 Offset: 0x1F21180 VA: 0x1F21180 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F211E0 Offset: 0x1F211E0 VA: 0x1F211E0 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F21240 Offset: 0x1F21240 VA: 0x1F21240 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F212A8 Offset: 0x1F212A8 VA: 0x1F212A8 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F21300 Offset: 0x1F21300 VA: 0x1F21300 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F21360 Offset: 0x1F21360 VA: 0x1F21360 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F213C0 Offset: 0x1F213C0 VA: 0x1F213C0 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F21420 Offset: 0x1F21420 VA: 0x1F21420 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F21524 Offset: 0x1F21524 VA: 0x1F21524 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F2157C Offset: 0x1F2157C VA: 0x1F2157C Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F21850 Offset: 0x1F21850 VA: 0x1F21850
	public void .ctor() { }
}
