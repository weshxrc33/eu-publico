// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PetConfigDataManager : SingletonModule<PetConfigDataManager> // TypeDefIndex: 24967
{

	// Fields
	private Dictionary<uint, List<PetSkillInfoData>> m_skillInfo_list; // 0x18
	private Dictionary<uint, PetSkillInfoData> m_skillMap; // 0x20

	// Methods

	// RVA: 0x4572314 Offset: 0x4572314 VA: 0x4572314 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x45723C8 Offset: 0x45723C8 VA: 0x45723C8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4571884 Offset: 0x4571884 VA: 0x4571884
	public List<PetSkillInfoData> GetPetSkillDataByPetID(uint pet_id) { }

	// RVA: 0x457248C Offset: 0x457248C VA: 0x457248C
	public PetOpenTimeData GetOpenTimeData(uint petID, string region) { }

	// RVA: 0x4572568 Offset: 0x4572568 VA: 0x4572568
	public List<PetSkillInfoData> GetSkillInfoDataList(uint pet_id) { }

	// RVA: 0x4571F40 Offset: 0x4571F40 VA: 0x4571F40
	public List<PetSkillLevelData> GetSkillLevelDataListBySkillID(uint skill_id) { }

	// RVA: 0x45725CC Offset: 0x45725CC VA: 0x45725CC
	public PetSkillLevelData GetSkillLevelData(uint skillID, uint skillLevel) { }

	// RVA: 0x4571154 Offset: 0x4571154 VA: 0x4571154
	public List<PetActionData> GetPetActionDataByPetID(uint pet_id) { }

	// RVA: 0x45714EC Offset: 0x45714EC VA: 0x45714EC
	public List<PetSkinData> GetPetSkinDataByPetID(uint pet_id) { }

	// RVA: 0x4572858 Offset: 0x4572858 VA: 0x4572858
	public List<PetActionData> GetNewUnlockPetActionDataByLvUp(uint pet_id, uint level_old, uint level_new) { }

	// RVA: 0x4572B24 Offset: 0x4572B24 VA: 0x4572B24
	public List<PetSkinData> GetNewUnlockPetSkinDataByLvUp(uint pet_id, uint level_old, uint level_new) { }

	// RVA: 0x4572E30 Offset: 0x4572E30 VA: 0x4572E30
	public List<PetSkillInfoData> GetNewUnlockPetSkillDataByLvUp(uint pet_id, uint level_old, uint level_new) { }

	// RVA: 0x4573224 Offset: 0x4573224 VA: 0x4573224
	public uint GetPetDefaultSkinID(uint pet_id) { }

	// RVA: 0x4573394 Offset: 0x4573394 VA: 0x4573394
	public ResourceID GetPetLobbyBasicActionResByID(uint pet_id) { }

	// RVA: 0x45734C0 Offset: 0x45734C0 VA: 0x45734C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24966
{

	// Fields
	public static readonly PetConfigDataManager.<>c <>9; // 0x0
	public static Predicate<PetSkinData> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x45735BC Offset: 0x45735BC VA: 0x45735BC
	private static void .cctor() { }

	// RVA: 0x4573620 Offset: 0x4573620 VA: 0x4573620
	public void .ctor() { }

	// RVA: 0x4573628 Offset: 0x4573628 VA: 0x4573628
	internal bool <GetPetDefaultSkinID>b__14_0(PetSkinData temp) { }
}
