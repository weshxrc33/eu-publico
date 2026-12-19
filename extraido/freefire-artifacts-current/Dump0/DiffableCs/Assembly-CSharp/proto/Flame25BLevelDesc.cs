// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Flame25BLevelDesc // TypeDefIndex: 11022
{

	// Fields
	[ProtoMember(1)]
	public uint flame_level; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string flame_res_name; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string flame_vfx; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string flame_title; // 0x28
	[ProtoMember(5)]
	public uint need_progress; // 0x30

	// Methods

	// RVA: 0x40B011C Offset: 0x40B011C VA: 0x40B011C
	public void .ctor() { }
}
