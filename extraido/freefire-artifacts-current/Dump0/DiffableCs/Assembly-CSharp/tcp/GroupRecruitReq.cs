// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRecruitReq // TypeDefIndex: 1858
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public uint min_rank; // 0x18
	[ProtoMember(3)]
	public uint max_rank; // 0x1C
	[ProtoMember(4)]
	public bool map_pool_bonus; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] tags; // 0x28
	[ProtoMember(6)]
	public uint special_mode_event_id; // 0x30
	[ProtoMember(7)]
	public bool send_world; // 0x34
	[ProtoMember(8)]
	public bool send_guild; // 0x35
	[ProtoMember(9, IsPacked = true)]
	public uint[] limit_occupations; // 0x38
	[ProtoMember(10)]
	public uint source; // 0x40
	[ProtoMember(11)]
	public bool send_newbie; // 0x44

	// Methods

	// RVA: 0x2208EC0 Offset: 0x2208EC0 VA: 0x2208EC0
	public void .ctor() { }
}
