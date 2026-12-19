// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomListReq // TypeDefIndex: 2108
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ERoom.Type room_type; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public List<EMatch.GameMode> game_modes; // 0x20
	[ProtoMember(4)]
	public ERoom.TabType room_tab_type; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string workshop_code; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string language; // 0x38
	[ProtoMember(7)]
	public ulong clan_id; // 0x40
	[ProtoMember(8)]
	public ulong esports_id; // 0x48
	[ProtoMember(9)]
	public uint preset_id; // 0x50

	// Methods

	// RVA: 0x220C060 Offset: 0x220C060 VA: 0x220C060
	public void .ctor() { }
}
