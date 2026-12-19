// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WishItemOutputInfoNtf : IGameAssistItemData // TypeDefIndex: 1918
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public List<WishlistOutItemChannelInfo> channel; // 0x18
	[ProtoMember(3)]
	public bool is_takedown; // 0x20
	private ELobbyAssistDataType m_SubType; // 0x24
	private ulong m_AssistId; // 0x28
	private bool m_HasRead; // 0x30
	private bool m_NeedHideLine; // 0x31

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }

	// Methods

	// RVA: 0x2209D24 Offset: 0x2209D24 VA: 0x2209D24
	public void .ctor() { }

	// RVA: 0x2209DB0 Offset: 0x2209DB0 VA: 0x2209DB0 Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x2209DB8 Offset: 0x2209DB8 VA: 0x2209DB8 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x2209DC0 Offset: 0x2209DC0 VA: 0x2209DC0 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x2209DC8 Offset: 0x2209DC8 VA: 0x2209DC8 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x2209DD0 Offset: 0x2209DD0 VA: 0x2209DD0 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x2209DD8 Offset: 0x2209DD8 VA: 0x2209DD8 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x2209DE0 Offset: 0x2209DE0 VA: 0x2209DE0 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x2209DE8 Offset: 0x2209DE8 VA: 0x2209DE8 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x2209DF0 Offset: 0x2209DF0 VA: 0x2209DF0 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x2209E00 Offset: 0x2209E00 VA: 0x2209E00 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x2209E08 Offset: 0x2209E08 VA: 0x2209E08 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }
}
