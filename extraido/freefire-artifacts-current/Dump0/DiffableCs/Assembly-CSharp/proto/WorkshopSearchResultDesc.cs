// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopSearchResultDesc // TypeDefIndex: 10721
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string segment_name; // 0x18
	[ProtoMember(3)]
	public uint start_pos; // 0x20
	[ProtoMember(4)]
	public uint end_pos; // 0x24
	[ProtoMember(5)]
	public uint exact_quota; // 0x28
	[ProtoMember(6)]
	public uint level10_quota; // 0x2C
	[ProtoMember(7)]
	public uint vector_quota; // 0x30
	[ProtoMember(8)]
	public bool enable; // 0x34

	// Methods

	// RVA: 0x3FBE73C Offset: 0x3FBE73C VA: 0x3FBE73C
	public void .ctor() { }
}
