// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistExpiredTournamentInfo : IGameAssistItemData // TypeDefIndex: 16743
{

	// Fields
	public string TournamentIconUrl; // 0x10
	public string MatchName; // 0x18
	public uint GameMode; // 0x20
	public uint GroupMode; // 0x24
	public uint Phase; // 0x28
	public uint Round; // 0x2C
	private ELobbyAssistDataType m_SubType; // 0x30
	private ulong m_AssistId; // 0x38
	private bool m_HasRead; // 0x40
	private bool m_NeedHideLine; // 0x41

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }

	// Methods

	// RVA: 0x1F1A8B0 Offset: 0x1F1A8B0 VA: 0x1F1A8B0 Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F1A910 Offset: 0x1F1A910 VA: 0x1F1A910 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1A978 Offset: 0x1F1A978 VA: 0x1F1A978 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F1A9D8 Offset: 0x1F1A9D8 VA: 0x1F1A9D8 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F1AA40 Offset: 0x1F1AA40 VA: 0x1F1AA40 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F1AAA0 Offset: 0x1F1AAA0 VA: 0x1F1AAA0 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F1AB00 Offset: 0x1F1AB00 VA: 0x1F1AB00 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F1AB60 Offset: 0x1F1AB60 VA: 0x1F1AB60 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F1ABC0 Offset: 0x1F1ABC0 VA: 0x1F1ABC0 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1AC88 Offset: 0x1F1AC88 VA: 0x1F1AC88 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1ACE8 Offset: 0x1F1ACE8 VA: 0x1F1ACE8 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1B004 Offset: 0x1F1B004 VA: 0x1F1B004
	public void .ctor() { }
}
