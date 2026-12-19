// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SASysLevelDesc // TypeDefIndex: 11143
{

	// Fields
	[ProtoMember(1)]
	public uint flame_level; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string flame_res_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string flame_vfx; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string flame_title; // 0x28
	[ProtoMember(5)]
	public uint need_progress; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string flame_desc; // 0x38

	// Methods

	// RVA: 0x41B33A8 Offset: 0x41B33A8 VA: 0x41B33A8
	public void .ctor() { }
}
