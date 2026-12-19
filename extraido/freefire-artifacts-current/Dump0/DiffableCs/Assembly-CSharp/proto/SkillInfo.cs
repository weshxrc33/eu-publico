// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SkillInfo // TypeDefIndex: 10356
{

	// Fields
	[ProtoMember(1)]
	public uint skill_id; // 0x10
	[ProtoMember(2)]
	public uint pre_skill_id; // 0x14
	[ProtoMember(3)]
	public uint avatar_id; // 0x18
	[ProtoMember(4)]
	public bool is_active_skill; // 0x1C
	[ProtoMember(5)]
	public uint skill_level; // 0x20

	// Methods

	// RVA: 0x3EBCC9C Offset: 0x3EBCC9C VA: 0x3EBCC9C
	public void .ctor() { }
}
