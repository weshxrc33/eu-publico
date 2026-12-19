// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class AudioConfigDataManager : SingletonModule<AudioConfigDataManager> // TypeDefIndex: 13545
{

	// Fields
	public const string DEFAULT_INGAME_CONFIGNAME = "default_ingame";
	private HashSet<ResourceID> m_AllKillSound; // 0x18
	private Dictionary<uint, List<AssistantAudioData>> m_AssistAudioConfigMap; // 0x20
	private Dictionary<uint, Dictionary<string, List<AssistantAudioData>>> m_multiLanguageAssistAudioConfigMap; // 0x28
	private Dictionary<ResourceID, ResourceID> m_HDAnimSoundMap; // 0x30
	private CSVAsyncDataMap<string, TimeLineAudio> m_CSVtimeLineAudiDic; // 0x38
	private Dictionary<string, TimeLineAudio> m_TimelineAudioData; // 0x40

	// Properties
	private Dictionary<string, TimeLineAudio> TimelineAudioData { get; }

	// Methods

	// RVA: 0x605546C Offset: 0x605546C VA: 0x605546C
	private Dictionary<string, TimeLineAudio> get_TimelineAudioData() { }

	// RVA: 0x60557DC Offset: 0x60557DC VA: 0x60557DC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x60558DC Offset: 0x60558DC VA: 0x60558DC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x60569E0 Offset: 0x60569E0 VA: 0x60569E0
	public bool IsKillSound(ResourceID resourceID) { }

	// RVA: 0x6056AD8 Offset: 0x6056AD8 VA: 0x6056AD8
	public List<AssistantAudioData> GetAssistantAudioDataByAvatarID(uint avatarID) { }

	// RVA: 0x6056B9C Offset: 0x6056B9C VA: 0x6056B9C
	public List<AssistantAudioData> GetAssistantAudioDataByAvatarIDAndLanguage(uint avatarID, string laguage, bool needCheck = false) { }

	// RVA: 0x6056EC4 Offset: 0x6056EC4 VA: 0x6056EC4
	public TimeLineAudio GetTimelineAudioDataByName(string name) { }

	// RVA: 0x6056F8C Offset: 0x6056F8C VA: 0x6056F8C
	public bool GetHDAnimSoundByAudioRes(ResourceID audio_res, out ResourceID hd_sound_res) { }

	// RVA: 0x6057094 Offset: 0x6057094 VA: 0x6057094
	public void SetHDAnimSoundMapping(ResourceID normal_sound, ResourceID hd_sound) { }

	// RVA: 0x60571F0 Offset: 0x60571F0 VA: 0x60571F0
	public static bool UseFFONewAnimSound() { }

	// RVA: 0x6057288 Offset: 0x6057288 VA: 0x6057288
	public ResourceID GetFFONewAnimSound(ResourceID normal_sound, ResourceID new_anim_sound) { }

	// RVA: 0x6057388 Offset: 0x6057388 VA: 0x6057388
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13544
{

	// Fields
	public static readonly AudioConfigDataManager.<>c <>9; // 0x0
	public static Func<TimeLineAudio, string> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x6057524 Offset: 0x6057524 VA: 0x6057524
	private static void .cctor() { }

	// RVA: 0x6057588 Offset: 0x6057588 VA: 0x6057588
	public void .ctor() { }

	// RVA: 0x6057590 Offset: 0x6057590 VA: 0x6057590
	internal string <OnInit>b__10_0(TimeLineAudio value) { }
}
