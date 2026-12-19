// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingLevelLimitDesc // TypeDefIndex: 10291
{

	// Fields
	[ProtoMember(1)]
	public uint match_mode; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint guest_level; // 0x18
	[ProtoMember(4)]
	public uint normal_level; // 0x1C
	[ProtoMember(5)]
	public uint guest_register_need_time; // 0x20
	[ProtoMember(6)]
	public uint normal_register_need_time; // 0x24

	// Methods

	// RVA: 0x3DC112C Offset: 0x3DC112C VA: 0x3DC112C
	public void .ctor() { }
}
