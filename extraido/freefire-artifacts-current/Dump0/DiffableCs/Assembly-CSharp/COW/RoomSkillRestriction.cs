// Dll : Assembly-CSharp.dll
// Namespace: COW
[ProtoContract]
public class RoomSkillRestriction // TypeDefIndex: 25037
{

	// Fields
	[ProtoMember(1)]
	public ERoomCharacterSkillOption Option; // 0x10
	[ProtoMember(3)]
	public readonly List<uint> SkillIds; // 0x18

	// Properties
	public bool Enabled { get; }
	public bool HasEffectiveRestriction { get; }

	// Methods

	// RVA: 0x4589E7C Offset: 0x4589E7C VA: 0x4589E7C
	public bool get_Enabled() { }

	// RVA: 0x4589EDC Offset: 0x4589EDC VA: 0x4589EDC
	public bool get_HasEffectiveRestriction() { }

	// RVA: 0x4587E4C Offset: 0x4587E4C VA: 0x4587E4C
	public RoomSkillRestriction Clone() { }

	// RVA: 0x4588C90 Offset: 0x4588C90 VA: 0x4588C90
	public bool HasSameContent(RoomSkillRestriction other) { }

	// RVA: 0x458A240 Offset: 0x458A240 VA: 0x458A240
	public void Normalize() { }

	// RVA: 0x4589AF4 Offset: 0x4589AF4 VA: 0x4589AF4
	public void .ctor() { }
}
