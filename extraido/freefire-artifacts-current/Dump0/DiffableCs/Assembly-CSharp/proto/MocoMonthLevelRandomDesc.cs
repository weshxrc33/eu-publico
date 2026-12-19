// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MocoMonthLevelRandomDesc // TypeDefIndex: 10670
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint lower_bound; // 0x14
	[ProtoMember(3)]
	public uint upper_bound; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string level_id; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string weight; // 0x28

	// Methods

	// RVA: 0x3FBD5D4 Offset: 0x3FBD5D4 VA: 0x3FBD5D4
	public void .ctor() { }
}
