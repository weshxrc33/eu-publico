// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LinkEquipSetTimeDesc // TypeDefIndex: 10494
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string start_time; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string end_time; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] build_ids; // 0x28
	[ProtoMember(5)]
	public long start_timestamp; // 0x30
	[ProtoMember(6)]
	public long end_timestamp; // 0x38

	// Methods

	// RVA: 0x3FB57F4 Offset: 0x3FB57F4 VA: 0x3FB57F4
	public void .ctor() { }
}
