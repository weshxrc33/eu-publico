// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SF50BCareerProficiencyDesc // TypeDefIndex: 11003
{

	// Fields
	[ProtoMember(1)]
	public uint career_id; // 0x10
	[ProtoMember(2)]
	public uint proficiency_level; // 0x14
	[ProtoMember(3)]
	public uint proficiency_need_point; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string career_title_name; // 0x20

	// Methods

	// RVA: 0x40AF354 Offset: 0x40AF354 VA: 0x40AF354
	public void .ctor() { }
}
