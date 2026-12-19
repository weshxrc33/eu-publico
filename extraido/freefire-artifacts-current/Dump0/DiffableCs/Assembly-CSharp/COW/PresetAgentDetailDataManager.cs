// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PresetAgentDetailDataManager : SingletonModule<PresetAgentDetailDataManager> // TypeDefIndex: 24973
{

	// Fields
	private CSVAsyncDataMap<uint, PresetAgentDetail> m_Dict; // 0x18
	private List<PresetAgentDetail> m_LocLangDetailDataList; // 0x20
	private Dictionary<uint, List<PresetAgentDetail>> m_DictAvatarIdToDetailDataList; // 0x28
	public const string DefaultLanguage = "default";

	// Methods

	// RVA: 0x4573984 Offset: 0x4573984 VA: 0x4573984 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4574310 Offset: 0x4574310 VA: 0x4574310 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x45743FC Offset: 0x45743FC VA: 0x45743FC Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x457445C Offset: 0x457445C VA: 0x457445C
	public PresetAgentDetail GetPresetAgentDetailByAvatarIdAndQuestionType(uint avatarId, uint questionType) { }

	// RVA: 0x4573F10 Offset: 0x4573F10 VA: 0x4573F10
	private void ProrcessDictAvatarIdToDetailDataList() { }

	// RVA: 0x45745F4 Offset: 0x45745F4 VA: 0x45745F4
	private static string LocalizeCDN(string cdn, string localLang) { }

	// RVA: 0x4574770 Offset: 0x4574770 VA: 0x4574770
	public void .ctor() { }

	// RVA: 0x45748C0 Offset: 0x45748C0 VA: 0x45748C0
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24971
{

	// Fields
	public static readonly PresetAgentDetailDataManager.<>c <>9; // 0x0
	public static Func<PresetAgentDetail, uint> <>9__4_0; // 0x8

	// Methods

	// RVA: 0x4574920 Offset: 0x4574920 VA: 0x4574920
	private static void .cctor() { }

	// RVA: 0x4574984 Offset: 0x4574984 VA: 0x4574984
	public void .ctor() { }

	// RVA: 0x457498C Offset: 0x457498C VA: 0x457498C
	internal uint <OnInit>b__4_0(PresetAgentDetail value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 24972
{

	// Fields
	public uint questionType; // 0x10

	// Methods

	// RVA: 0x45745EC Offset: 0x45745EC VA: 0x45745EC
	public void .ctor() { }

	// RVA: 0x45749A8 Offset: 0x45749A8 VA: 0x45749A8
	internal bool <GetPresetAgentDetailByAvatarIdAndQuestionType>b__0(PresetAgentDetail x) { }
}
