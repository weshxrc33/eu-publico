// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PresetAgentPromptDataManager : SingletonModule<PresetAgentPromptDataManager> // TypeDefIndex: 24978
{

	// Fields
	private CSVAsyncDataMap<uint, PresetAgentPrompt> m_Dict; // 0x18
	private List<PresetAgentPrompt> m_LocLangDataList; // 0x20
	private Dictionary<uint, List<PresetAgentPrompt>> m_DictDefaultQuestionIdToPromptDataList; // 0x28
	private Dictionary<uint, PresetAgentPrompt> m_DictAvatarIdToPromptData; // 0x30
	public const uint DefaultAutoPromptQuestionId = 1;
	public const string DefaultLanguage = "default";

	// Methods

	// RVA: 0x4575214 Offset: 0x4575214 VA: 0x4575214 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4575C64 Offset: 0x4575C64 VA: 0x4575C64 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4575D74 Offset: 0x4575D74 VA: 0x4575D74 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x4575DD4 Offset: 0x4575DD4 VA: 0x4575DD4
	public PresetAgentPrompt GetPresetAgentPromptDataById(uint id) { }

	// RVA: 0x4575E98 Offset: 0x4575E98 VA: 0x4575E98
	public PresetAgentPrompt GetPresetAgentPromptDataByAvatarId(uint id) { }

	// RVA: 0x4575F5C Offset: 0x4575F5C VA: 0x4575F5C
	public PresetAgentPrompt GetPresetAgentPromptDataByKey(uint subType, uint recType) { }

	// RVA: 0x45761AC Offset: 0x45761AC VA: 0x45761AC
	public PresetAgentPrompt GetPresetAgentDefaultPromptDataBySubType(uint subType) { }

	// RVA: 0x45757A0 Offset: 0x45757A0 VA: 0x45757A0
	private void ProcessData() { }

	// RVA: 0x45762C4 Offset: 0x45762C4 VA: 0x45762C4
	private static string LocalizeCDN(string cdn, string localLang) { }

	// RVA: 0x4576400 Offset: 0x4576400 VA: 0x4576400
	public void .ctor() { }

	// RVA: 0x457659C Offset: 0x457659C VA: 0x457659C
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPresetAgentPromptType // TypeDefIndex: 24976
{

	// Fields
	public int value__; // 0x0
	public const PresetAgentPromptDataManager.EPresetAgentPromptType None = 0;
	public const PresetAgentPromptDataManager.EPresetAgentPromptType Skill = 1;
	public const PresetAgentPromptDataManager.EPresetAgentPromptType DefaultQuestion = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24977
{

	// Fields
	public static readonly PresetAgentPromptDataManager.<>c <>9; // 0x0
	public static Func<PresetAgentPrompt, uint> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x45765FC Offset: 0x45765FC VA: 0x45765FC
	private static void .cctor() { }

	// RVA: 0x4576660 Offset: 0x4576660 VA: 0x4576660
	public void .ctor() { }

	// RVA: 0x4576668 Offset: 0x4576668 VA: 0x4576668
	internal uint <OnInit>b__7_0(PresetAgentPrompt value) { }
}
