// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class AvatarSkillDataManager : SingletonModule<AvatarSkillDataManager> // TypeDefIndex: 24685
{

	// Fields
	private Dictionary<uint, AvatarSkillData> m_SkillDict; // 0x18
	private Dictionary<uint, AvatarSkillData> m_SkillDictPure; // 0x20
	private Dictionary<uint, AvatarSkillData> m_SkillDictOriginal; // 0x28
	private Dictionary<uint, AvatarSkillData> m_AvatarSkillDict; // 0x30
	private CSVAsyncDataMap<uint, AvatarSkillVoiceData> m_AvatarSkillVoiceDict; // 0x38
	public Dictionary<uint, List<uint>> Lv6SkillToLowLvSkills; // 0x40
	public Dictionary<uint, uint> LowLvSkillToLv6Skill; // 0x48
	public string[] AvatarSkillTableHeader; // 0x50
	public string[] ActiveSkillTableHeader; // 0x58
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x60
	private bool m_HasCleanOverwriteAvatarSkillDataFromGS; // 0x68
	private List<CSChooseSkillCustomData> m_ChooseSkillList; // 0x70
	private AvatarSkillData m_ASData; // 0x78

	// Methods

	// RVA: 0x44A8214 Offset: 0x44A8214 VA: 0x44A8214
	public void MultiThreadInit() { }

	// RVA: 0x44A86E8 Offset: 0x44A86E8 VA: 0x44A86E8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44A826C Offset: 0x44A826C VA: 0x44A826C
	private void LoadCSVData() { }

	// RVA: 0x44A8744 Offset: 0x44A8744 VA: 0x44A8744
	private void LoadLv6SkillToLowLevelSkillIds() { }

	// RVA: 0x44A8B64 Offset: 0x44A8B64 VA: 0x44A8B64 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44A8C94 Offset: 0x44A8C94 VA: 0x44A8C94
	public void OverwriteAvatarSkillData(AvatarSkillData data) { }

	// RVA: 0x44A94B4 Offset: 0x44A94B4 VA: 0x44A94B4
	public void ResetCleanOverwriteAvatarSkillDataFromGSFlag() { }

	// RVA: 0x44A950C Offset: 0x44A950C VA: 0x44A950C
	public void CleanOverwriteAvatarSkillDataFromGSOnce() { }

	// RVA: 0x44A9578 Offset: 0x44A9578 VA: 0x44A9578
	public void CleanOverwriteAvatarSkillData() { }

	// RVA: 0x44A92A0 Offset: 0x44A92A0 VA: 0x44A92A0
	public void UpdateAvatarSkillData(AvatarSkillData data) { }

	// RVA: 0x44A60E8 Offset: 0x44A60E8 VA: 0x44A60E8
	public AvatarSkillData GetAvatarSkillDataByAvatarID(uint avatarID) { }

	// RVA: 0x44A904C Offset: 0x44A904C VA: 0x44A904C
	public List<uint> GetAllSkillLevelIDsBySkillID(uint skillID) { }

	// RVA: 0x44A5E04 Offset: 0x44A5E04 VA: 0x44A5E04
	public AvatarSkillData GetAvatarSkillDataBySkillID(uint skillID) { }

	// RVA: 0x44A9854 Offset: 0x44A9854 VA: 0x44A9854
	public Dictionary<uint, AvatarSkillData> GetSkillDict() { }

	// RVA: 0x44A98B4 Offset: 0x44A98B4 VA: 0x44A98B4
	public List<CSChooseSkillCustomData> GetChooseSkillList() { }

	// RVA: 0x44A9B94 Offset: 0x44A9B94 VA: 0x44A9B94
	public bool IsSkillSameOrigin(uint SkillId1, uint SkillId2) { }

	// RVA: 0x44A9C88 Offset: 0x44A9C88 VA: 0x44A9C88
	public bool IsSameSkill(uint SkillId1, uint SkillId2) { }

	// RVA: 0x44A9F94 Offset: 0x44A9F94 VA: 0x44A9F94
	public AvatarSkillVoiceData GetAvatarSkillVoiceDataByID(uint skillID) { }

	// RVA: 0x44AA050 Offset: 0x44AA050 VA: 0x44AA050
	public uint ForceMap2206To22016(uint skillId) { }

	// RVA: 0x44AA14C Offset: 0x44AA14C VA: 0x44AA14C
	public void .ctor() { }
}
