// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChangeClothesReq // TypeDefIndex: 8059
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] clothes; // 0x18
	[ProtoMember(3)]
	public uint skin_color; // 0x20
	[ProtoMember(4)]
	public ulong room_id; // 0x28
	[ProtoMember(5)]
	public ulong group_id; // 0x30
	[ProtoMember(6)]
	public ulong shard_key; // 0x38
	[ProtoMember(7)]
	public uint game_mode; // 0x40

	// Methods

	// RVA: 0x3BA55A4 Offset: 0x3BA55A4 VA: 0x3BA55A4
	public void .ctor() { }
}
