// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PetSkillInfo : IMessage // TypeDefIndex: 2281
{

	// Fields
	[ProtoMember(1)]
	public uint skill_id; // 0x10
	[ProtoMember(2)]
	public uint skill_level; // 0x14

	// Methods

	// RVA: 0x220E80C Offset: 0x220E80C VA: 0x220E80C
	public void .ctor() { }

	// RVA: 0x220E814 Offset: 0x220E814 VA: 0x220E814 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
