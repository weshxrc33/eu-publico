// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class AvatarSkillDataManagerZombieMode : SingletonModule<AvatarSkillDataManagerZombieMode> // TypeDefIndex: 24687
{

	// Fields
	private Dictionary<uint, AvatarSkillData> m_SkillDict; // 0x18
	private Dictionary<uint, List<AvatarSkillData>> m_AvatarSkillDict; // 0x20
	private Dictionary<int, string> m_Level2SkillBgName; // 0x28
	private Dictionary<int, uint> m_Level2SkillLabelColor; // 0x30
	public const uint DynamicOrEnhancedSkillInitialLevel = 7;

	// Methods

	// RVA: 0x44AA308 Offset: 0x44AA308 VA: 0x44AA308
	public string GetSkillBgName(int level) { }

	// RVA: 0x44AA40C Offset: 0x44AA40C VA: 0x44AA40C
	public Color GetSkillLabelColor(int level) { }

	// RVA: 0x44AA500 Offset: 0x44AA500 VA: 0x44AA500 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44AA924 Offset: 0x44AA924 VA: 0x44AA924 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44AA9D8 Offset: 0x44AA9D8 VA: 0x44AA9D8
	public AvatarSkillData GetAvatarSkillDataByLevel(uint avatarID, uint level = 1) { }

	// RVA: 0x44A9798 Offset: 0x44A9798 VA: 0x44A9798
	public AvatarSkillData GetAvatarSkillDataBySkillID(uint skillID) { }

	// RVA: 0x44AAB74 Offset: 0x44AAB74 VA: 0x44AAB74
	public void .ctor() { }
}
