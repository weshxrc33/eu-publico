// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomGroupMatchStatsInfo // TypeDefIndex: 2415
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x18
	[ProtoMember(3)]
	public uint score; // 0x1C
	[ProtoMember(4)]
	[DefaultValue("")]
	public string name; // 0x20
	[ProtoMember(5)]
	public List<RoomPlayerMatchStatsInfo> member_match_stats_infos; // 0x28
	[ProtoMember(6)]
	public uint group_index; // 0x30

	// Methods

	// RVA: 0x231615C Offset: 0x231615C VA: 0x231615C
	public void .ctor() { }
}
