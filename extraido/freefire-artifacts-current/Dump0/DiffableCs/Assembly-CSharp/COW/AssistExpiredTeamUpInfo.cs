// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistExpiredTeamUpInfo : IGameAssistItemData // TypeDefIndex: 16742
{

	// Fields
	private GroupInviteNtf m_TeamUpInfo; // 0x10
	private ELobbyAssistDataType m_SubType; // 0x18
	private ulong m_AssistId; // 0x20
	private bool m_HasRead; // 0x28
	private bool m_NeedHideLine; // 0x29

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }
	public GroupInviteNtf TeamUpInfo { get; set; }

	// Methods

	// RVA: 0x1F19EA4 Offset: 0x1F19EA4 VA: 0x1F19EA4 Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F19F04 Offset: 0x1F19F04 VA: 0x1F19F04 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F19F6C Offset: 0x1F19F6C VA: 0x1F19F6C Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F19FCC Offset: 0x1F19FCC VA: 0x1F19FCC Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F1A034 Offset: 0x1F1A034 VA: 0x1F1A034 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F1A094 Offset: 0x1F1A094 VA: 0x1F1A094 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F1A0F4 Offset: 0x1F1A0F4 VA: 0x1F1A0F4 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F1A154 Offset: 0x1F1A154 VA: 0x1F1A154 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F1A1B4 Offset: 0x1F1A1B4 VA: 0x1F1A1B4
	public GroupInviteNtf get_TeamUpInfo() { }

	// RVA: 0x1F1A20C Offset: 0x1F1A20C VA: 0x1F1A20C
	public void set_TeamUpInfo(GroupInviteNtf value) { }

	// RVA: 0x1F1A274 Offset: 0x1F1A274 VA: 0x1F1A274 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1A33C Offset: 0x1F1A33C VA: 0x1F1A33C Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1A39C Offset: 0x1F1A39C VA: 0x1F1A39C Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1A8A8 Offset: 0x1F1A8A8 VA: 0x1F1A8A8
	public void .ctor() { }
}
