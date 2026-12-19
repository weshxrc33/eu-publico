// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class ReplayManager : SingletonModule<ReplayManager> // TypeDefIndex: 13840
{

	// Fields
	private const int MS_TO_TICK = 10000;
	private const float S_TO_MS = 1000;
	private FileStream m_ReplayFileStream; // 0x18
	private BinaryWriter m_ReplayBinaryWriter; // 0x20
	private BinaryReader m_ReplayBinaryReader; // 0x28
	private ReplayData m_ReplayData; // 0x30
	private ReplayInfo m_CurReplayInfo; // 0x38
	private long m_GameTotalTimeMS; // 0x40
	private EReplayState m_CurState; // 0x48
	private bool m_IsPlayingPlayerHighlight; // 0x4C
	private HMGPJFPFGNN m_CurrentHighlightPlayerID; // 0x50
	private ulong m_CurrentHighlightUserID; // 0x68
	private int m_CurrentHighlightIndex; // 0x70
	private List<ReplayHighlightEvent> m_CurrentPlayingHighlights; // 0x78
	private int m_CurrentHighlightTypeIndex; // 0x80
	private List<int> m_HighlightTypeOrder; // 0x88
	private PlayerHighlightInfo m_CurrentPlayerHighlight; // 0x90
	private bool m_IsSwitchingHighlight; // 0x98
	private uint m_SwitchingHighlightDelayCall; // 0x9C
	private bool m_IsSingleTypeMode; // 0xA0
	private long m_StartTimeMS; // 0xA8
	private string m_MatchDateTime; // 0xB0
	private Action m_ReplayJumpCallBack; // 0xB8
	private long m_ReplayTimeMS; // 0xC0
	private bool m_Started; // 0xC8
	private Queue<ReplayData> m_ReplayDataQueue; // 0xD0
	private ReplayCamState m_ReplayCamState; // 0xD8
	private bool m_HasMatchEnd; // 0x118
	private bool m_WaitWriting; // 0x119
	private List<ReplayInfo> m_CachedReplayInfo; // 0x120
	private bool m_Changed; // 0x128
	private bool m_ReplayPaused; // 0x129
	private int m_CurSpeed; // 0x12C
	private bool m_IsJumping; // 0x130
	private long m_DestTimeMS; // 0x138
	private Dictionary<int, float> m_LevelSpeedDic; // 0x140

	// Properties
	public bool IsJumping { get; }

	// Methods

	// RVA: 0x6B4962C Offset: 0x6B4962C VA: 0x6B4962C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x6B49720 Offset: 0x6B49720 VA: 0x6B49720 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x6B49838 Offset: 0x6B49838 VA: 0x6B49838
	public ReplayInfo GetCurrentReplayInfo() { }

	// RVA: 0x6B49890 Offset: 0x6B49890 VA: 0x6B49890
	public void OnStarted() { }

	// RVA: 0x6B4A4BC Offset: 0x6B4A4BC VA: 0x6B4A4BC
	public void OnEnded() { }

	// RVA: 0x6B49BC4 Offset: 0x6B49BC4 VA: 0x6B49BC4
	private void OnRecordStarted() { }

	// RVA: 0x6B4AE34 Offset: 0x6B4AE34 VA: 0x6B4AE34
	public void OnMatchEnd() { }

	// RVA: 0x6B4A5C4 Offset: 0x6B4A5C4 VA: 0x6B4A5C4
	public void OnRecordEnded() { }

	// RVA: 0x6B4B428 Offset: 0x6B4B428 VA: 0x6B4B428
	public void RecordPacket(UDPMsgPacket packet) { }

	// RVA: 0x6B4B610 Offset: 0x6B4B610 VA: 0x6B4B610
	public void LogPlayerReplayEvent(uint playerID, uint iEventID, uint serial, uint group, uint time, int weaponDataID, List<string> args, List<uint> del_serial, List<HIHAIMCOJBO> correctionInfos, uint curRound, Vector3 beKilledPlayerPos) { }

	// RVA: 0x6B4B59C Offset: 0x6B4B59C VA: 0x6B4B59C
	public float CurTimeSec() { }

	// RVA: 0x6B4AD28 Offset: 0x6B4AD28 VA: 0x6B4AD28
	private long GetNowTimeMS() { }

	// RVA: 0x6B49A80 Offset: 0x6B49A80 VA: 0x6B49A80
	private void OnReplayStarted() { }

	// RVA: 0x6B4ABA8 Offset: 0x6B4ABA8 VA: 0x6B4ABA8
	private void OnReplayEnded() { }

	// RVA: 0x6B4C178 Offset: 0x6B4C178 VA: 0x6B4C178
	public void GetReplayPackets(List<UDPMsgPacket> outPackets) { }

	// RVA: 0x6B4C624 Offset: 0x6B4C624 VA: 0x6B4C624
	public ulong GetReplayMatchID() { }

	// RVA: 0x6B4C694 Offset: 0x6B4C694 VA: 0x6B4C694
	public List<ReplayInfo> GetReplayList() { }

	// RVA: 0x6B4C750 Offset: 0x6B4C750 VA: 0x6B4C750
	private void ReadReplayList() { }

	// RVA: 0x6B4CA28 Offset: 0x6B4CA28 VA: 0x6B4CA28
	public ReplayInfo ReadReplayInfoByFilePath(string filePath) { }

	// RVA: 0x6B4CAEC Offset: 0x6B4CAEC VA: 0x6B4CAEC
	public void DelReplay(ReplayInfo info) { }

	// RVA: 0x6B4CC3C Offset: 0x6B4CC3C VA: 0x6B4CC3C
	public void ResetReplay() { }

	// RVA: 0x6B4CC94 Offset: 0x6B4CC94 VA: 0x6B4CC94
	public void StartReplay(ReplayInfo info) { }

	// RVA: 0x6B4D120 Offset: 0x6B4D120 VA: 0x6B4D120
	public bool get_IsJumping() { }

	// RVA: 0x6B4D178 Offset: 0x6B4D178 VA: 0x6B4D178
	public void PauseReplay(bool pause) { }

	// RVA: 0x6B4D248 Offset: 0x6B4D248 VA: 0x6B4D248
	public void SetPlaySpeed(bool fast) { }

	// RVA: 0x6B4D490 Offset: 0x6B4D490 VA: 0x6B4D490
	public void GoToTimePoint(float value, Action callback) { }

	// RVA: 0x6B4D75C Offset: 0x6B4D75C VA: 0x6B4D75C
	public long CurrentGameTime() { }

	// RVA: 0x6B4D7B4 Offset: 0x6B4D7B4 VA: 0x6B4D7B4
	public float CurrentGameTimeSec() { }

	// RVA: 0x6B4D81C Offset: 0x6B4D81C VA: 0x6B4D81C
	public float CurrentProgress() { }

	// RVA: 0x6B4D6D0 Offset: 0x6B4D6D0 VA: 0x6B4D6D0
	public long GetGameTimeMS(float value) { }

	// RVA: 0x6B4D884 Offset: 0x6B4D884 VA: 0x6B4D884
	public float GetTimeRatio(float time) { }

	// RVA: 0x6B4AE9C Offset: 0x6B4AE9C VA: 0x6B4AE9C
	private void GenerateAllPlayerHighlights() { }

	// RVA: 0x6B4D904 Offset: 0x6B4D904 VA: 0x6B4D904
	private void GeneratePlayerHighlightEvents(PlayerHighlightInfo playerHighlight) { }

	// RVA: 0x6B4DE64 Offset: 0x6B4DE64 VA: 0x6B4DE64
	private void SelectFinalPlayerHighlightType(PlayerHighlightInfo playerHighlight) { }

	// RVA: 0x6B4DFB8 Offset: 0x6B4DFB8 VA: 0x6B4DFB8
	public PlayerHighlightInfo GetPlayerHighlight(ulong userID) { }

	// RVA: 0x6B4E02C Offset: 0x6B4E02C VA: 0x6B4E02C
	public void StartPlayerHighlight(ulong userId) { }

	// RVA: 0x6B4EAD0 Offset: 0x6B4EAD0 VA: 0x6B4EAD0
	public void StartPlayerHighlightByType(ulong userId, EHighLightPlayType highlightType) { }

	// RVA: 0x6B4E444 Offset: 0x6B4E444 VA: 0x6B4E444
	private void InitHighlightTypeOrder(PlayerHighlightInfo playerHighlight) { }

	// RVA: 0x6B4F0BC Offset: 0x6B4F0BC VA: 0x6B4F0BC
	private List<ReplayHighlightEvent> GetHighlightEventsByType(EHighLightPlayType type) { }

	// RVA: 0x6B4E738 Offset: 0x6B4E738 VA: 0x6B4E738
	private void SwitchToHighlightType(EHighLightPlayType type) { }

	// RVA: 0x6B4F1B0 Offset: 0x6B4F1B0 VA: 0x6B4F1B0
	private bool TrySwitchToNextHighlightType() { }

	// RVA: 0x6B4F280 Offset: 0x6B4F280 VA: 0x6B4F280
	public void NextPlayerHighlight() { }

	// RVA: 0x6B4F450 Offset: 0x6B4F450 VA: 0x6B4F450
	public bool IsPlayingPlayerHighlight() { }

	// RVA: 0x6B4F4A8 Offset: 0x6B4F4A8 VA: 0x6B4F4A8
	public ulong GetCurrentHighlightPlayerID() { }

	// RVA: 0x6B4F5B0 Offset: 0x6B4F5B0 VA: 0x6B4F5B0
	public ulong GetCurrentHighlightUserID() { }

	// RVA: 0x6B4F624 Offset: 0x6B4F624 VA: 0x6B4F624
	public EHighLightPlayType GetCurrentHighlightType() { }

	// RVA: 0x6B4BF80 Offset: 0x6B4BF80 VA: 0x6B4BF80
	public void StopPlayerHighlight() { }

	// RVA: 0x6B4C514 Offset: 0x6B4C514 VA: 0x6B4C514
	private void CheckAndSwitchPlayerHighlight() { }

	// RVA: 0x6B49B64 Offset: 0x6B49B64 VA: 0x6B49B64
	public bool IsRecordState() { }

	// RVA: 0x6B49A20 Offset: 0x6B49A20 VA: 0x6B49A20
	public bool IsReplayState() { }

	// RVA: 0x6B4F6E8 Offset: 0x6B4F6E8 VA: 0x6B4F6E8
	public List<ReplayEvent> GetReplayEventList() { }

	// RVA: 0x6B4F748 Offset: 0x6B4F748 VA: 0x6B4F748
	public List<ReplayEvent> GetReplayEvents() { }

	// RVA: 0x6B4F7A8 Offset: 0x6B4F7A8 VA: 0x6B4F7A8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6B4F9F4 Offset: 0x6B4F9F4 VA: 0x6B4F9F4
	private void <GoToTimePoint>b__62_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13838
{

	// Fields
	public static readonly ReplayManager.<>c <>9; // 0x0
	public static Comparison<ReplayKillEvent> <>9__69_0; // 0x8

	// Methods

	// RVA: 0x6B4FB78 Offset: 0x6B4FB78 VA: 0x6B4FB78
	private static void .cctor() { }

	// RVA: 0x6B4FBDC Offset: 0x6B4FBDC VA: 0x6B4FBDC
	public void .ctor() { }

	// RVA: 0x6B4FBE4 Offset: 0x6B4FBE4 VA: 0x6B4FBE4
	internal int <GeneratePlayerHighlightEvents>b__69_0(ReplayKillEvent x, ReplayKillEvent y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 13839
{

	// Fields
	public ReplayManager <>4__this; // 0x10
	public ReplayHighlightEvent firstHighlight; // 0x18

	// Methods

	// RVA: 0x6B4F1A8 Offset: 0x6B4F1A8 VA: 0x6B4F1A8
	public void .ctor() { }

	// RVA: 0x6B4FC0C Offset: 0x6B4FC0C VA: 0x6B4FC0C
	internal void <SwitchToHighlightType>b__0() { }
}
