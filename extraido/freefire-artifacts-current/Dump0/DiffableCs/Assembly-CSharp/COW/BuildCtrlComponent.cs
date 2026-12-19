// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BuildCtrlComponent // TypeDefIndex: 19942
{

	// Fields
	[CompilerGenerated]
	private bool <HasOpenChooseSide>k__BackingField; // 0x10
	public UIBuildChooseAvatarSkillSideController m_ChooseSkillCtrl; // 0x18
	public UIBuildChooseLoadoutSideController m_ChooseLoadoutCtrl; // 0x20
	public UIBuildChoosePetSkillSideController m_ChoosePetSkillCtrl; // 0x28
	public UICSBPBuildChooseAvatarSkillSideController m_CSBPChooseSkillCtrl; // 0x30
	private bool IsCSBanPickMode; // 0x38

	// Properties
	public bool HasOpenChooseSide { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2E5C484 Offset: 0x2E5C484 VA: 0x2E5C484
	public bool get_HasOpenChooseSide() { }

	[CompilerGenerated]
	// RVA: 0x2E5C48C Offset: 0x2E5C48C VA: 0x2E5C48C
	private void set_HasOpenChooseSide(bool value) { }

	// RVA: 0x2E5C494 Offset: 0x2E5C494 VA: 0x2E5C494
	public void .ctor() { }

	// RVA: 0x2E5C4BC Offset: 0x2E5C4BC VA: 0x2E5C4BC
	public void .ctor(bool isCSBanPickMode) { }

	// RVA: 0x2E5C4E8 Offset: 0x2E5C4E8 VA: 0x2E5C4E8
	public void OnOpenChooseAvatarSkillSide(int slot) { }

	// RVA: 0x2E5CB8C Offset: 0x2E5CB8C VA: 0x2E5CB8C
	public void OnAvatarEquipSkill(int slotIndex) { }

	// RVA: 0x2E5CD1C Offset: 0x2E5CD1C VA: 0x2E5CD1C
	public void OnOpenChoosePetSkillSide() { }

	// RVA: 0x2E5D014 Offset: 0x2E5D014 VA: 0x2E5D014
	public void OnOpenChooseLoadoutSide() { }

	// RVA: 0x2E5C98C Offset: 0x2E5C98C VA: 0x2E5C98C
	public void CloseAllChooseSide() { }
}
