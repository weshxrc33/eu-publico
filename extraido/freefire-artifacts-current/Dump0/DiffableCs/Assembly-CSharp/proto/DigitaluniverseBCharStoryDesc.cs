// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DigitaluniverseBCharStoryDesc // TypeDefIndex: 10584
{

	// Fields
	[ProtoMember(1)]
	public uint story_id; // 0x10
	[ProtoMember(2)]
	public uint story_group_id; // 0x14
	[ProtoMember(3)]
	public List<DigitaluniverseBStoryBranchDesc> branches; // 0x18
	[ProtoMember(4)]
	public uint story_content_type; // 0x20
	[ProtoMember(5)]
	public uint character_pose; // 0x24
	[ProtoMember(6)]
	[DefaultValue("")]
	public string story_content_key; // 0x28
	[ProtoMember(7)]
	public uint character_left; // 0x30
	[ProtoMember(8)]
	public uint character_right; // 0x34

	// Methods

	// RVA: 0x3FB9D1C Offset: 0x3FB9D1C VA: 0x3FB9D1C
	public void .ctor() { }
}
