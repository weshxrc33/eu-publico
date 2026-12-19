// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BasicLoadoutPlanItem // TypeDefIndex: 26384
{

	// Fields
	public uint TabID; // 0x10
	public uint PlanID; // 0x14
	public uint LoadoutID; // 0x18
	public uint LoadoutV2ID; // 0x1C
	public uint AvatarID; // 0x20
	public uint PetSkill; // 0x24
	public string PlanName; // 0x28
	private uint[] m_EquippedSkills; // 0x30

	// Properties
	public uint[] EquippedSkills { get; }

	// Methods

	// RVA: 0x49FFF88 Offset: 0x49FFF88 VA: 0x49FFF88
	public uint[] get_EquippedSkills() { }

	// RVA: 0x49FFFE0 Offset: 0x49FFFE0 VA: 0x49FFFE0
	public void .ctor() { }
}
