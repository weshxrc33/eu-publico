// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModeEditManager : SingletonModule<UIModeEditManager> // TypeDefIndex: 25209
{

	// Fields
	private ModeVariables m_CustomModeSettingVariables; // 0x18
	private UIModeEditData m_CustomModeSetting; // 0x20
	private Dictionary<uint, ModeVariables> m_CustomModeSettingVariablesCache; // 0x28
	private Dictionary<uint, UIModeEditData> m_CustomModeSettingCache; // 0x30
	private HashSet<uint> m_AttemptedCustomIndices; // 0x38
	private bool m_ClassicLoaded; // 0x40
	private ModeVariables m_ClassicModeSettingVariables; // 0x48
	private UIModeEditData m_ClassicModeSetting; // 0x50
	private bool m_InfectionLoaded; // 0x58
	private ModeVariables m_InfectionCustomSettingVariables; // 0x60
	private UIModeEditData m_InfectionCustomModeSetting; // 0x68
	public List<WorkShopSkillEditListData> SkillCDRule; // 0x70
	private Dictionary<uint, UIModeEditData> m_SettingDataMap; // 0x78

	// Properties
	public ModeVariables CustomModeSettingVariables { get; set; }
	public UIModeEditData CustomModeSetting { get; set; }
	public ModeVariables ClassicModeSettingVariables { get; }
	public UIModeEditData ClassicModeSetting { get; }
	public ModeVariables InfectionCustomSettingVariables { get; }
	public UIModeEditData InfectionCustomModeSetting { get; }

	// Methods

	// RVA: 0x45DFF50 Offset: 0x45DFF50 VA: 0x45DFF50
	public ModeVariables get_CustomModeSettingVariables() { }

	// RVA: 0x45E0150 Offset: 0x45E0150 VA: 0x45E0150
	public void set_CustomModeSettingVariables(ModeVariables value) { }

	// RVA: 0x45E0218 Offset: 0x45E0218 VA: 0x45E0218
	public UIModeEditData get_CustomModeSetting() { }

	// RVA: 0x45E0398 Offset: 0x45E0398 VA: 0x45E0398
	public void set_CustomModeSetting(UIModeEditData value) { }

	// RVA: 0x45E0408 Offset: 0x45E0408 VA: 0x45E0408
	public ModeVariables get_ClassicModeSettingVariables() { }

	// RVA: 0x45E0900 Offset: 0x45E0900 VA: 0x45E0900
	public UIModeEditData get_ClassicModeSetting() { }

	// RVA: 0x45E0968 Offset: 0x45E0968 VA: 0x45E0968
	public ModeVariables get_InfectionCustomSettingVariables() { }

	// RVA: 0x45E0E20 Offset: 0x45E0E20 VA: 0x45E0E20
	public UIModeEditData get_InfectionCustomModeSetting() { }

	// RVA: 0x45E0E88 Offset: 0x45E0E88 VA: 0x45E0E88 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x45E1378 Offset: 0x45E1378 VA: 0x45E1378
	private void EnsureCustomLoaded(uint index) { }

	// RVA: 0x45E006C Offset: 0x45E006C VA: 0x45E006C
	public ModeVariables GetCustomModeSettingVariables(uint index) { }

	// RVA: 0x45E02AC Offset: 0x45E02AC VA: 0x45E02AC
	public UIModeEditData GetCustomModeSetting(uint index) { }

	// RVA: 0x45E0468 Offset: 0x45E0468 VA: 0x45E0468
	private void EnsureClassicLoaded() { }

	// RVA: 0x45E09C8 Offset: 0x45E09C8 VA: 0x45E09C8
	private void EnsureInfectionLoaded() { }

	// RVA: 0x45E19DC Offset: 0x45E19DC VA: 0x45E19DC
	public UIModeEditData GetModeEditData(uint gameMode, uint templateID) { }

	// RVA: 0x45E1F60 Offset: 0x45E1F60 VA: 0x45E1F60 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x45E20EC Offset: 0x45E20EC VA: 0x45E20EC
	public List<uint> GenerateModeTags(UIModeEditData modeEditData, NDBAPALGBFN gameMode, MHDHIJFMCHE groupMode, uint teamCnt, bool limitedAmmo, bool autoHealing, float safeZoneStartTime, float safeZoneStartTimeDefault, float safeZoneSize, float safeZoneSizeDefault, bool zeroCD, bool emptyMap, bool unlimitedBullet, bool unlimitedGloowall, bool unlimitedThrowables, int minNumOfMatchStart, bool usehoudini, bool useraceHoudini, bool useAIGen) { }

	// RVA: 0x45E2D94 Offset: 0x45E2D94 VA: 0x45E2D94
	public void .ctor() { }
}
