// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomSkillRestrictionEditSession // TypeDefIndex: 25042
{

	// Fields
	private RoomSkillRestriction m_Saved; // 0x10
	private RoomSkillRestriction m_Draft; // 0x18

	// Properties
	public RoomSkillRestriction Draft { get; }
	public bool IsDirty { get; }

	// Methods

	// RVA: 0x458AA04 Offset: 0x458AA04 VA: 0x458AA04
	public RoomSkillRestriction get_Draft() { }

	// RVA: 0x458AA64 Offset: 0x458AA64 VA: 0x458AA64
	public bool get_IsDirty() { }

	// RVA: 0x458AAD4 Offset: 0x458AAD4 VA: 0x458AAD4
	public void Reset(RoomSkillRestriction source) { }

	// RVA: 0x458AC44 Offset: 0x458AC44 VA: 0x458AC44
	public void ToggleSkill(uint skillId) { }

	// RVA: 0x458AE48 Offset: 0x458AE48 VA: 0x458AE48
	public void ToggleAll(IList<uint> allCandidates) { }

	// RVA: 0x458B2B0 Offset: 0x458B2B0 VA: 0x458B2B0
	public RoomSkillRestriction Commit() { }

	// RVA: 0x458B33C Offset: 0x458B33C VA: 0x458B33C
	public void Revert() { }

	// RVA: 0x458B3B0 Offset: 0x458B3B0 VA: 0x458B3B0
	public void .ctor() { }
}
