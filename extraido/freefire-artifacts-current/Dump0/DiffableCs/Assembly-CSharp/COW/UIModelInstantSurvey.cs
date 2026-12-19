// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelInstantSurvey : UIBaseModel // TypeDefIndex: 26226
{

	// Fields
	public const uint LowLevelLimit = 12;
	public const float MatchResultDelaySeconds = 0;
	private const string PopupStampKeyPrefix = "InstantSurvey_LastPopupTimestamp_";
	private const string VoiceQuestionStampKeyPrefix = "InstantSurvey_VoiceQuestStamp_";
	private const string IfOnlyQuestionStampKeyPrefix = "InstantSurvey_IfOnlyQuestStamp_";
	private const uint StageMatchmaking = 1;
	private const uint StageMatchResult = 2;
	private uint[] m_MatchAffixIds; // 0x20
	private ulong m_VoiceMatchId; // 0x28
	private bool m_TeammateMicEverOpenedThisMatch; // 0x30
	private bool m_LocalSpeakerEverOpenedThisMatch; // 0x31

	// Methods

	// RVA: 0x495FD94 Offset: 0x495FD94 VA: 0x495FD94 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x495FDF4 Offset: 0x495FDF4 VA: 0x495FDF4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x495FF24 Offset: 0x495FF24 VA: 0x495FF24 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x495FFE0 Offset: 0x495FFE0 VA: 0x495FFE0
	public bool TryEnsureSurveyDataReady() { }

	// RVA: 0x49600D0 Offset: 0x49600D0 VA: 0x49600D0
	public bool IsLevelAllowed() { }

	// RVA: 0x4960204 Offset: 0x4960204 VA: 0x4960204
	public bool IsCDValid() { }

	// RVA: 0x4960404 Offset: 0x4960404 VA: 0x4960404
	public void RecordPopupShown() { }

	// RVA: 0x4960580 Offset: 0x4960580 VA: 0x4960580
	public void SetMatchAffixIds(uint[] affixIds) { }

	// RVA: 0x49605E8 Offset: 0x49605E8 VA: 0x49605E8
	public UIModelInstantSurvey.QuickFeedbackQuestionGroup PickQuestionGroup(EQuickFeedbackTriggerScene scene, uint gameMode, uint matchMode) { }

	// RVA: 0x4961354 Offset: 0x4961354 VA: 0x4961354
	private bool IsVoiceGroup(UIModelInstantSurvey.QuickFeedbackQuestionGroup group) { }

	// RVA: 0x496160C Offset: 0x496160C VA: 0x496160C
	public QuickFeedbackQuestDesc PickNextQuestion(UIModelInstantSurvey.QuickFeedbackQuestionGroup questionGroup, EQuickFeedbackTriggerScene scene, uint gameMode, uint matchMode, HashSet<uint> askedQuestionIds, HashSet<uint> answeredQuestionIds) { }

	// RVA: 0x4960BC8 Offset: 0x4960BC8 VA: 0x4960BC8
	private List<UIModelInstantSurvey.QuickFeedbackQuestionGroup> BuildQuestionGroups(List<QuickFeedbackQuestDesc> allData) { }

	// RVA: 0x4961B78 Offset: 0x4961B78 VA: 0x4961B78
	private UIModelInstantSurvey.QuickFeedbackQuestionGroup BuildQuestionGroup(QuickFeedbackQuestDesc root, Dictionary<uint, List<QuickFeedbackQuestDesc>> childrenByPreId, HashSet<uint> groupedIds) { }

	// RVA: 0x4961D60 Offset: 0x4961D60 VA: 0x4961D60
	private void AddQuestionToGroup(QuickFeedbackQuestDesc question, Dictionary<uint, List<QuickFeedbackQuestDesc>> childrenByPreId, HashSet<uint> groupedIds, UIModelInstantSurvey.QuickFeedbackQuestionGroup group) { }

	// RVA: 0x49609FC Offset: 0x49609FC VA: 0x49609FC
	private List<QuickFeedbackQuestDesc> GetAllQuestions() { }

	// RVA: 0x496123C Offset: 0x496123C VA: 0x496123C
	private bool CanUseGroup(UIModelInstantSurvey.QuickFeedbackQuestionGroup group, EQuickFeedbackPlayerTag playerTag, EQuickFeedbackTriggerScene scene, uint gameMode, uint matchMode) { }

	// RVA: 0x49618BC Offset: 0x49618BC VA: 0x49618BC
	private bool CanUseQuestionInCurrentGroup(UIModelInstantSurvey.QuickFeedbackQuestionGroup questionGroup, QuickFeedbackQuestDesc data, EQuickFeedbackPlayerTag playerTag, EQuickFeedbackTriggerScene scene, uint gameMode, uint matchMode, HashSet<uint> askedQuestionIds, HashSet<uint> answeredQuestionIds) { }

	// RVA: 0x4961F8C Offset: 0x4961F8C VA: 0x4961F8C
	private bool CanUseQuestionBase(QuickFeedbackQuestDesc data, EQuickFeedbackPlayerTag playerTag, EQuickFeedbackTriggerScene scene, uint gameMode, uint matchMode, HashSet<uint> askedQuestionIds) { }

	// RVA: 0x496264C Offset: 0x496264C VA: 0x496264C
	private bool IsActiveAffix(uint affixId) { }

	// RVA: 0x49624F4 Offset: 0x49624F4 VA: 0x49624F4
	private bool IsQuestionTypeAllowed(QuickFeedbackQuestDesc data, EQuickFeedbackTriggerScene scene) { }

	// RVA: 0x49619F8 Offset: 0x49619F8 VA: 0x49619F8
	private QuickFeedbackQuestDesc PickWeightedQuestion(List<QuickFeedbackQuestDesc> candidates, uint totalWeight, HashSet<uint> askedQuestionIds) { }

	// RVA: 0x4961448 Offset: 0x4961448 VA: 0x4961448
	private UIModelInstantSurvey.QuickFeedbackQuestionGroup PickWeightedGroup(List<UIModelInstantSurvey.QuickFeedbackQuestionGroup> candidates, uint totalWeight) { }

	// RVA: 0x4962928 Offset: 0x4962928 VA: 0x4962928
	private QuickFeedbackQuestDesc MarkQuestionAsked(QuickFeedbackQuestDesc question, HashSet<uint> askedQuestionIds) { }

	// RVA: 0x4962184 Offset: 0x4962184 VA: 0x4962184
	private bool IsStageMatched(QuickFeedbackQuestDesc data, EQuickFeedbackTriggerScene scene) { }

	// RVA: 0x49629DC Offset: 0x49629DC VA: 0x49629DC
	private uint GetStageValue(EQuickFeedbackTriggerScene scene) { }

	// RVA: 0x49622C8 Offset: 0x49622C8 VA: 0x49622C8
	private bool IsIfOnlyQuestionValid(QuickFeedbackQuestDesc data) { }

	// RVA: 0x4962358 Offset: 0x4962358 VA: 0x4962358
	private bool IsModeMatched(QuickFeedbackQuestDesc data, EQuickFeedbackTriggerScene scene, uint gameMode, uint matchMode) { }

	// RVA: 0x4962420 Offset: 0x4962420 VA: 0x4962420
	private bool IsPlayerTagAllowed(QuickFeedbackQuestDesc data, EQuickFeedbackPlayerTag tag) { }

	// RVA: 0x4960AB4 Offset: 0x4960AB4 VA: 0x4960AB4
	public EQuickFeedbackPlayerTag GetCurrentPlayerTag() { }

	// RVA: 0x4962B48 Offset: 0x4962B48 VA: 0x4962B48
	private ulong GetCurrentMatchId() { }

	// RVA: 0x4962C58 Offset: 0x4962C58 VA: 0x4962C58
	public void NotifyTeammateVoiceOn(string voiceUserId) { }

	// RVA: 0x4962EC8 Offset: 0x4962EC8 VA: 0x4962EC8
	public void NotifyLocalSpeakerListenModeChanged(EGameVoiceListenMode mode) { }

	// RVA: 0x495FEC0 Offset: 0x495FEC0 VA: 0x495FEC0
	public void ClearVoiceMatchState() { }

	// RVA: 0x49626EC Offset: 0x49626EC VA: 0x49626EC
	public bool IsVoiceConditionsMet() { }

	// RVA: 0x4962F8C Offset: 0x4962F8C VA: 0x4962F8C
	private bool IsLocalSpeakerOnNowOrEver() { }

	// RVA: 0x4962E3C Offset: 0x4962E3C VA: 0x4962E3C
	private void EnsureVoiceMatchScope() { }

	// RVA: 0x4962D38 Offset: 0x4962D38 VA: 0x4962D38
	private bool IsLocalVoiceUserId(string voiceUserId) { }

	// RVA: 0x49627BC Offset: 0x49627BC VA: 0x49627BC
	public bool IsVoiceQuestionCDValid(uint questionId) { }

	// RVA: 0x496318C Offset: 0x496318C VA: 0x496318C
	public void RecordVoiceQuestionShown(uint questionId) { }

	// RVA: 0x4963340 Offset: 0x4963340 VA: 0x4963340
	public void RecordQuestionShown(QuickFeedbackQuestDesc question) { }

	// RVA: 0x4963520 Offset: 0x4963520 VA: 0x4963520
	private string GetVoiceQuestionStampKey(uint questionId) { }

	// RVA: 0x4963090 Offset: 0x4963090 VA: 0x4963090
	private ulong GetVoiceQuestionStamp(uint questionId) { }

	// RVA: 0x4963254 Offset: 0x4963254 VA: 0x4963254
	private void SaveVoiceQuestionStamp(uint questionId, ulong stamp) { }

	// RVA: 0x49636C0 Offset: 0x49636C0 VA: 0x49636C0
	private string GetIfOnlyQuestionStampKey(uint questionId) { }

	// RVA: 0x4962A4C Offset: 0x4962A4C VA: 0x4962A4C
	private ulong GetIfOnlyQuestionStamp(uint questionId) { }

	// RVA: 0x4963434 Offset: 0x4963434 VA: 0x4963434
	private void SaveIfOnlyQuestionStamp(uint questionId, ulong stamp) { }

	// RVA: 0x49637B4 Offset: 0x49637B4 VA: 0x49637B4
	private string GetCDStampKey() { }

	// RVA: 0x4963614 Offset: 0x4963614 VA: 0x4963614
	private ulong GetAccountId() { }

	// RVA: 0x4960314 Offset: 0x4960314 VA: 0x4960314
	private ulong GetLastPopupStamp() { }

	// RVA: 0x49604A0 Offset: 0x49604A0 VA: 0x49604A0
	private void SaveLastPopupStamp(ulong stamp) { }

	// RVA: 0x4963864 Offset: 0x4963864 VA: 0x4963864
	public void .ctor() { }

	// RVA: 0x496386C Offset: 0x496386C VA: 0x496386C
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4963874 Offset: 0x4963874 VA: 0x4963874
	public void <>iFixBaseProxy_OnCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class QuickFeedbackQuestionGroup // TypeDefIndex: 26225
{

	// Fields
	public QuickFeedbackQuestDesc Root; // 0x10
	public readonly List<QuickFeedbackQuestDesc> Questions; // 0x18

	// Properties
	public uint Weight { get; }
	public uint QuestionCount { get; }

	// Methods

	// RVA: 0x49613D8 Offset: 0x49613D8 VA: 0x49613D8
	public uint get_Weight() { }

	// RVA: 0x496387C Offset: 0x496387C VA: 0x496387C
	public uint get_QuestionCount() { }

	// RVA: 0x4961CD4 Offset: 0x4961CD4 VA: 0x4961CD4
	public void .ctor() { }
}
