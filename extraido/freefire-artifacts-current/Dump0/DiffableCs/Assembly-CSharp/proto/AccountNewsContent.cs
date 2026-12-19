// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountNewsContent : IMessage // TypeDefIndex: 6652
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] item_ids; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x18
	[ProtoMember(3)]
	public uint match_mode; // 0x1C
	[ProtoMember(4)]
	public uint map_id; // 0x20
	[ProtoMember(5)]
	public uint game_mode; // 0x24
	[ProtoMember(6)]
	public uint group_mode; // 0x28
	[ProtoMember(7)]
	public uint treasurebox_id; // 0x2C
	[ProtoMember(8)]
	public uint commodity_id; // 0x30
	[ProtoMember(9)]
	public uint store_id; // 0x34

	// Methods

	// RVA: 0x3A836C0 Offset: 0x3A836C0 VA: 0x3A836C0
	public void .ctor() { }

	// RVA: 0x3A836C8 Offset: 0x3A836C8 VA: 0x3A836C8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
