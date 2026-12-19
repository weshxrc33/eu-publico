// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EighthBDecorationsDesc // TypeDefIndex: 10975
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string name; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string resource_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string thumbnail; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] placement_id; // 0x30
	[ProtoMember(7)]
	public uint draw_pool_id; // 0x38
	[ProtoMember(8)]
	public bool is_default; // 0x3C
	[ProtoMember(9)]
	public uint sort_id; // 0x40

	// Methods

	// RVA: 0x40AD930 Offset: 0x40AD930 VA: 0x40AD930
	public void .ctor() { }
}
