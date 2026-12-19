// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NinthSysSkillDesc // TypeDefIndex: 11118
{

	// Fields
	[ProtoMember(1)]
	public uint role_cdn_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string role_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string skill_icon1; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string skill_desc1; // 0x28
	[ProtoMember(5)]
	public uint skill_cdn_id1; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string skill_icon2; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string skill_desc2; // 0x40
	[ProtoMember(8)]
	public uint skill_cdn_id2; // 0x48

	// Methods

	// RVA: 0x41B1D68 Offset: 0x41B1D68 VA: 0x41B1D68
	public void .ctor() { }
}
