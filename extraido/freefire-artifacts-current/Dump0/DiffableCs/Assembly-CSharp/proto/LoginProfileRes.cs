// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LoginProfileRes : IMessage // TypeDefIndex: 8068
{

	// Fields
	[ProtoMember(1)]
	public CSGetProfileListRes profile_res; // 0x10
	[ProtoMember(2)]
	public CSGetSkillListRes skill_res; // 0x18
	[ProtoMember(3)]
	public PetInfo pet_info; // 0x20

	// Methods

	// RVA: 0x3BA5F68 Offset: 0x3BA5F68 VA: 0x3BA5F68
	public void .ctor() { }

	// RVA: 0x3BA5F70 Offset: 0x3BA5F70 VA: 0x3BA5F70 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
