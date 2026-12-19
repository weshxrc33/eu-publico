// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MMCertainMapDesc // TypeDefIndex: 10873
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x14
	[ProtoMember(3)]
	public uint rank_low; // 0x18
	[ProtoMember(4)]
	public uint rank_high; // 0x1C
	[ProtoMember(5)]
	public uint level_low; // 0x20
	[ProtoMember(6)]
	public uint level_high; // 0x24
	[ProtoMember(7, IsPacked = true)]
	public uint[] map_ids; // 0x28

	// Methods

	// RVA: 0x40A8DE0 Offset: 0x40A8DE0 VA: 0x40A8DE0
	public void .ctor() { }
}
