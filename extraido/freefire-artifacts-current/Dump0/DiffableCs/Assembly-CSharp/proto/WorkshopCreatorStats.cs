// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopCreatorStats // TypeDefIndex: 7144
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint follower_count; // 0x18
	[ProtoMember(3)]
	public uint exp; // 0x1C
	[ProtoMember(4)]
	public List<CreatorLevelInfo> level_infos; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] awarded_level; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string bio; // 0x30
	[ProtoMember(7)]
	public List<string> pinned_maps; // 0x38
	[ProtoMember(8)]
	public long latest_update_at; // 0x40
	[ProtoMember(9)]
	public uint map_count; // 0x48

	// Methods

	// RVA: 0x3A8D88C Offset: 0x3A8D88C VA: 0x3A8D88C
	public void .ctor() { }
}
