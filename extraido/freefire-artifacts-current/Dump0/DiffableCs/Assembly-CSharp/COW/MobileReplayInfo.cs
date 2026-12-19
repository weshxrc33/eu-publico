// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MobileReplayInfo // TypeDefIndex: 13761
{

	// Fields
	[SerializeField]
	private BaseHighlightInfo m_HighlightInfo; // 0x10
	public string Version; // 0x18
	public ulong AccountID; // 0x20
	public ulong MatchID; // 0x28
	public string MatchDateTime; // 0x30
	public string MatchDateShowTime; // 0x38
	public float GameTotalTime; // 0x40
	public uint MapID; // 0x44
	public uint MatchMode; // 0x48
	public uint GroupMode; // 0x4C
	public uint LayerID; // 0x50
	public string FileName; // 0x58
	public uint PlayerCount; // 0x60
	public byte Rank; // 0x64
	public int RankingPointsAfter; // 0x68
	public int RankingPointsDelta; // 0x6C
	public string WorkshopBytes; // 0x70
	public bool IsSaved; // 0x78
	public bool SavedHighLight; // 0x79
	public bool GameAssistHighlightRead; // 0x7A
	public bool IsTemporary; // 0x7B
	public bool IsGenerated; // 0x7C
	public bool HasKillCam; // 0x7D
	public bool Is1POptimized; // 0x7E
	public bool IsEmulatorPool; // 0x7F
	public bool IsHonorChallenge; // 0x80
	public bool IsGameAdmin; // 0x81
	public List<MobileReplayEvent> Events; // 0x88
	public List<ReplayAchievementData> AchievementList; // 0x90
	public List<ReplayAchievementArgs> AchievementArgsList; // 0x98
	public List<MobileReplayEvent> RoundEvents; // 0xA0
	public ReplayAvatarData AvatarData; // 0xA8
	public bool HasInitAvatarData; // 0xB0
	public List<ReplayMedalsData> PersonMedals; // 0xB8
	public float StartSkipTime; // 0xC0
	public List<MobileReplayPingSample> PingSamples; // 0xC8

	// Properties
	public BaseHighlightInfo HighlightInfo { get; }
	public uint GameMode { get; set; }
	public uint Kill { get; set; }
	public uint HighlightScore { get; set; }
	public List<ReplayHighlightEvent> HighlightEvents { get; set; }
	public List<ReplayHighlightEvent> HeadShotHighlightEvents { get; set; }
	public List<ReplayHighlightEvent> MultiKillHighlightEvents { get; set; }
	public List<ReplayHighlightEvent> CSAceHighlightEvents { get; set; }
	public List<ReplayHighlightEvent> EpicHighlightEvents { get; set; }
	public List<ReplayHighlightEvent> GuaranteedEvents { get; set; }
	public List<ReplayKillEvent> KillEvents { get; set; }
	public List<ReplayDeadEvent> DeadEvents { get; set; }
	public HashSet<uint> CSAceRound { get; set; }
	public bool isValid { get; }

	// Methods

	// RVA: 0x68F83A0 Offset: 0x68F83A0 VA: 0x68F83A0
	public BaseHighlightInfo get_HighlightInfo() { }

	// RVA: 0x68F83F8 Offset: 0x68F83F8 VA: 0x68F83F8
	public uint get_GameMode() { }

	// RVA: 0x68F8458 Offset: 0x68F8458 VA: 0x68F8458
	public void set_GameMode(uint value) { }

	// RVA: 0x68F84C0 Offset: 0x68F84C0 VA: 0x68F84C0
	public uint get_Kill() { }

	// RVA: 0x68F8520 Offset: 0x68F8520 VA: 0x68F8520
	public void set_Kill(uint value) { }

	// RVA: 0x68F8588 Offset: 0x68F8588 VA: 0x68F8588
	public uint get_HighlightScore() { }

	// RVA: 0x68F85E8 Offset: 0x68F85E8 VA: 0x68F85E8
	public void set_HighlightScore(uint value) { }

	// RVA: 0x68F8650 Offset: 0x68F8650 VA: 0x68F8650
	public List<ReplayHighlightEvent> get_HighlightEvents() { }

	// RVA: 0x68F86B0 Offset: 0x68F86B0 VA: 0x68F86B0
	public void set_HighlightEvents(List<ReplayHighlightEvent> value) { }

	// RVA: 0x68F871C Offset: 0x68F871C VA: 0x68F871C
	public List<ReplayHighlightEvent> get_HeadShotHighlightEvents() { }

	// RVA: 0x68F877C Offset: 0x68F877C VA: 0x68F877C
	public void set_HeadShotHighlightEvents(List<ReplayHighlightEvent> value) { }

	// RVA: 0x68F87E8 Offset: 0x68F87E8 VA: 0x68F87E8
	public List<ReplayHighlightEvent> get_MultiKillHighlightEvents() { }

	// RVA: 0x68F8848 Offset: 0x68F8848 VA: 0x68F8848
	public void set_MultiKillHighlightEvents(List<ReplayHighlightEvent> value) { }

	// RVA: 0x68F88B4 Offset: 0x68F88B4 VA: 0x68F88B4
	public List<ReplayHighlightEvent> get_CSAceHighlightEvents() { }

	// RVA: 0x68F8914 Offset: 0x68F8914 VA: 0x68F8914
	public void set_CSAceHighlightEvents(List<ReplayHighlightEvent> value) { }

	// RVA: 0x68F8980 Offset: 0x68F8980 VA: 0x68F8980
	public List<ReplayHighlightEvent> get_EpicHighlightEvents() { }

	// RVA: 0x68F89E0 Offset: 0x68F89E0 VA: 0x68F89E0
	public void set_EpicHighlightEvents(List<ReplayHighlightEvent> value) { }

	// RVA: 0x68F8A4C Offset: 0x68F8A4C VA: 0x68F8A4C
	public List<ReplayHighlightEvent> get_GuaranteedEvents() { }

	// RVA: 0x68F8AAC Offset: 0x68F8AAC VA: 0x68F8AAC
	public void set_GuaranteedEvents(List<ReplayHighlightEvent> value) { }

	// RVA: 0x68F8B18 Offset: 0x68F8B18 VA: 0x68F8B18
	public List<ReplayKillEvent> get_KillEvents() { }

	// RVA: 0x68F8B78 Offset: 0x68F8B78 VA: 0x68F8B78
	public void set_KillEvents(List<ReplayKillEvent> value) { }

	// RVA: 0x68F8BE4 Offset: 0x68F8BE4 VA: 0x68F8BE4
	public List<ReplayDeadEvent> get_DeadEvents() { }

	// RVA: 0x68F8C44 Offset: 0x68F8C44 VA: 0x68F8C44
	public void set_DeadEvents(List<ReplayDeadEvent> value) { }

	// RVA: 0x68F8CB0 Offset: 0x68F8CB0 VA: 0x68F8CB0
	public HashSet<uint> get_CSAceRound() { }

	// RVA: 0x68F8D10 Offset: 0x68F8D10 VA: 0x68F8D10
	public void set_CSAceRound(HashSet<uint> value) { }

	// RVA: 0x68F8D7C Offset: 0x68F8D7C VA: 0x68F8D7C
	public bool CorrectionKillEvent(uint serial, float point, int weapon_id) { }

	// RVA: 0x68F72F8 Offset: 0x68F72F8 VA: 0x68F72F8
	public bool get_isValid() { }

	// RVA: 0x68F8E18 Offset: 0x68F8E18 VA: 0x68F8E18
	public bool HasAchievement(uint group) { }

	// RVA: 0x68F9084 Offset: 0x68F9084 VA: 0x68F9084
	public void AddFeedbackEvent(byte id) { }

	// RVA: 0x68F9358 Offset: 0x68F9358 VA: 0x68F9358
	public void AddAchievement(uint id, uint serial, List<string> args) { }

	// RVA: 0x68F957C Offset: 0x68F957C VA: 0x68F957C
	public bool RemoveAchievement(uint serial) { }

	// RVA: 0x68F9694 Offset: 0x68F9694 VA: 0x68F9694
	public string[] GetAchievementArgs(uint serial) { }

	// RVA: 0x68F9788 Offset: 0x68F9788 VA: 0x68F9788
	public bool AddKillEvent(ReplayMatchEventData match_event, float point, uint serial, uint group, int weapon, Vector3 pos, uint curRound, Vector3 beKilledPlayerPos) { }

	// RVA: 0x68F99C0 Offset: 0x68F99C0 VA: 0x68F99C0
	public bool AddDeadEvent(ReplayMatchEventData match_event, float point, uint group, Vector3 pos, uint curRound) { }

	// RVA: 0x68F9BA4 Offset: 0x68F9BA4 VA: 0x68F9BA4
	public void AddSafeZoneEvent(byte StageID, float point) { }

	// RVA: 0x68F9D28 Offset: 0x68F9D28 VA: 0x68F9D28
	private MobileReplayEvent GetRoundEvent(byte index) { }

	// RVA: 0x68F9EE0 Offset: 0x68F9EE0 VA: 0x68F9EE0
	public void AddRoundEvent(float point) { }

	// RVA: 0x68FA020 Offset: 0x68FA020 VA: 0x68FA020
	public void .ctor() { }
}
