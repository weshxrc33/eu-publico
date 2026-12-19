// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPetListRes // TypeDefIndex: 7673
{

	// Fields
	[ProtoMember(1)]
	public List<PetInfo> pets; // 0x10
	[ProtoMember(2)]
	public List<PetSkinInfo> skins; // 0x18
	[ProtoMember(3)]
	public List<PetActionInfo> actions; // 0x20
	[ProtoMember(4)]
	public List<PetSkillInfo> skills; // 0x28

	// Methods

	// RVA: 0x3A98A40 Offset: 0x3A98A40 VA: 0x3A98A40
	public void .ctor() { }
}
