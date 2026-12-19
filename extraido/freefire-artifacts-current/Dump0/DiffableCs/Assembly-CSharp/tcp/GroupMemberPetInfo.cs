// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupMemberPetInfo : IMessage // TypeDefIndex: 1828
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(3)]
	public uint level; // 0x20
	[ProtoMember(4)]
	public uint skin_id; // 0x24
	[ProtoMember(5)]
	public List<PetSkillInfo> skills; // 0x28

	// Methods

	// RVA: 0x22081F4 Offset: 0x22081F4 VA: 0x22081F4
	public void .ctor() { }

	// RVA: 0x22082AC Offset: 0x22082AC VA: 0x22082AC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
