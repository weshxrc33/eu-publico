// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NColor25BCollectionGoposDesc // TypeDefIndex: 10959
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public uint go_pos; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x20
	[ProtoMember(5)]
	public long start_time; // 0x28
	[ProtoMember(6)]
	public long end_time; // 0x30
	[ProtoMember(7)]
	public uint challenge_id; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string local_ntf_content; // 0x40

	// Methods

	// RVA: 0x40AD398 Offset: 0x40AD398 VA: 0x40AD398
	public void .ctor() { }
}
