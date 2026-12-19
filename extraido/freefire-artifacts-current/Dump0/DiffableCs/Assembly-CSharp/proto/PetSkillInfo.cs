// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PetSkillInfo : IMessage // TypeDefIndex: 6666
{

	// Fields
	[ProtoMember(1)]
	public uint pet_id; // 0x10
	[ProtoMember(2)]
	public uint skill_id; // 0x14
	[ProtoMember(3)]
	public uint skill_level; // 0x18

	// Methods

	// RVA: 0x3A8560C Offset: 0x3A8560C VA: 0x3A8560C
	public void .ctor() { }

	// RVA: 0x3A85614 Offset: 0x3A85614 VA: 0x3A85614 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
