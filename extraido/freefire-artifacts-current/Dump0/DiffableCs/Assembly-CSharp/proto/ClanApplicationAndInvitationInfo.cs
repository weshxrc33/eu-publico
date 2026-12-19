// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanApplicationAndInvitationInfo : IGameAssistItemData // TypeDefIndex: 7946
{

	// Fields
	[ProtoMember(1)]
	public ulong inviter_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string inviter_name; // 0x18
	[ProtoMember(3)]
	public AccountInfoBasic basic_info; // 0x20
	[ProtoMember(4)]
	public EClan.ApplicationType application_type; // 0x28
	[ProtoMember(5)]
	public bool friend_in_clan; // 0x2C
	private ELobbyAssistDataType m_SubType; // 0x30
	private ulong m_AssistId; // 0x38
	private bool m_HasRead; // 0x40
	public bool HasAddDataToRead; // 0x41
	private bool m_NeedHideLine; // 0x42

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }

	// Methods

	// RVA: 0x3BA1F24 Offset: 0x3BA1F24 VA: 0x3BA1F24
	public void .ctor() { }

	// RVA: 0x3BA1F88 Offset: 0x3BA1F88 VA: 0x3BA1F88 Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x3BA1F90 Offset: 0x3BA1F90 VA: 0x3BA1F90 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x3BA1F98 Offset: 0x3BA1F98 VA: 0x3BA1F98 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x3BA1FA0 Offset: 0x3BA1FA0 VA: 0x3BA1FA0 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x3BA1FA8 Offset: 0x3BA1FA8 VA: 0x3BA1FA8 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x3BA1FB0 Offset: 0x3BA1FB0 VA: 0x3BA1FB0 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x3BA1FB8 Offset: 0x3BA1FB8 VA: 0x3BA1FB8 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x3BA1FD4 Offset: 0x3BA1FD4 VA: 0x3BA1FD4 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x3BA1FDC Offset: 0x3BA1FDC VA: 0x3BA1FDC Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x3BA2004 Offset: 0x3BA2004 VA: 0x3BA2004 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x3BA2144 Offset: 0x3BA2144 VA: 0x3BA2144 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }
}
