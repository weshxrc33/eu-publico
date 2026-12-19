// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IngameQuickChatV2Manager : SingletonModule<IngameQuickChatV2Manager> // TypeDefIndex: 13673
{

	// Fields
	private const uint LocalRevivedConfigId = 41;
	private const uint LocalParachuteLeaderTransferredConfigId = 42;
	private int m_MatchToken; // 0x14
	private List<InGameQuickChatV2> m_ConfigList; // 0x18
	private Dictionary<uint, InGameQuickChatV2> m_ConfigIdMap; // 0x20
	private Dictionary<uint, InGameQuickChatV2> m_ChatIdMap; // 0x28
	private Dictionary<uint, float> m_LastTriggerTimeMap; // 0x30
	private float m_LastQuickChatV2VoiceTime; // 0x38
	private const uint LastMatchStatsConfigIdKills = 1;
	private const uint LastMatchStatsConfigIdRank = 2;
	private const uint LastMatchStatsConfigIdReviveTeammate = 3;
	private const uint HitEnemyConfigId = 19;
	private const uint CaptainParachuteFrequentPOIConfigId = 29;
	private const uint CaptainParachuteLastPOIConfigId = 30;
	private const uint ExcellentBehaviorCabinConfigId = 35;
	private const uint ExcellentBehaviorCSFirstRoundPrepareConfigId = 36;
	private Dictionary<uint, IngameQuickChatV2Manager.PendingMarkVoiceData> m_PendingMarkVoicePosition; // 0x40
	private string m_CaptainParachutePendingPOI; // 0x48
	private bool m_HasRecordedLandingPOI; // 0x50
	private Dictionary<uint, IngameQuickChatV2Manager.OccupyingMarkCache> m_PendingOccupyingMarkData; // 0x58

	// Properties
	public bool IsEnabled { get; }

	// Methods

	// RVA: 0x65D8F4C Offset: 0x65D8F4C VA: 0x65D8F4C
	public bool get_IsEnabled() { }

	// RVA: 0x65D9058 Offset: 0x65D9058 VA: 0x65D9058
	private bool HasTeammates() { }

	// RVA: 0x65D921C Offset: 0x65D921C VA: 0x65D921C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x65D9760 Offset: 0x65D9760 VA: 0x65D9760
	public void PreloadResources() { }

	// RVA: 0x65D988C Offset: 0x65D988C VA: 0x65D988C
	private void PreloadLocalVoice(uint configID, uint localPlayerID) { }

	// RVA: 0x65D99B0 Offset: 0x65D99B0 VA: 0x65D99B0
	private void PreloadTeamVoice(uint configID) { }

	// RVA: 0x65D9E98 Offset: 0x65D9E98 VA: 0x65D9E98
	private static void CacheVoice(ResourceID voiceID) { }

	// RVA: 0x65DA27C Offset: 0x65DA27C VA: 0x65DA27C
	public void ResetMatchState() { }

	// RVA: 0x65DA750 Offset: 0x65DA750 VA: 0x65DA750 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x65DAADC Offset: 0x65DAADC VA: 0x65DAADC
	public void OnReceiveQuickChatV2Trigger(InGameQuickChatV2Message message) { }

	// RVA: 0x65DB610 Offset: 0x65DB610 VA: 0x65DB610
	private void CachePendingMarkDataForBroadcast(uint configID, Vector3 targetPosition, uint targetPlayerID) { }

	// RVA: 0x65DB898 Offset: 0x65DB898 VA: 0x65DB898
	private static bool IsAutoPlayConfig(InGameQuickChatV2 config) { }

	// RVA: 0x65DC43C Offset: 0x65DC43C VA: 0x65DC43C
	public void OnUserConfirmBubbleClick(uint configID, Vector3 targetPosition) { }

	// RVA: 0x65DC0B8 Offset: 0x65DC0B8 VA: 0x65DC0B8
	private bool TryGetOccupyingMarkTriggerType(uint configID, out OFCLFHPGNIB triggerType) { }

	// RVA: 0x65DC1B0 Offset: 0x65DC1B0 VA: 0x65DC1B0
	private bool TryGetOccupyingTarget(OFCLFHPGNIB triggerType, Player localPlayer, out Vector3 position, out uint levelObjectId, out DJPPHMNBDGN levelObjectType) { }

	// RVA: 0x65DC57C Offset: 0x65DC57C VA: 0x65DC57C
	private bool TryGetNearestOccupyingAirDrop(LPLGGKDIGIF levelObjectManager, Vector3 playerPosition, out Vector3 position, out uint levelObjectId) { }

	// RVA: 0x65DC784 Offset: 0x65DC784 VA: 0x65DC784
	private bool TryGetNearestOccupyingTreasury(LPLGGKDIGIF levelObjectManager, Vector3 playerPosition, out Vector3 position, out uint levelObjectId) { }

	// RVA: 0x65DC98C Offset: 0x65DC98C VA: 0x65DC98C
	private bool TryGetNearestOccupyingRevivePoint(LPLGGKDIGIF levelObjectManager, Vector3 playerPosition, out Vector3 position, out uint levelObjectId) { }

	// RVA: 0x65DCB94 Offset: 0x65DCB94 VA: 0x65DCB94
	private bool TryGetNearestOccupyingObject(Dictionary<uint, BaseLevelObject> objects, Vector3 playerPosition, out Vector3 position, out uint levelObjectId, Func<BaseLevelObject, bool> predicate) { }

	// RVA: 0x65DB584 Offset: 0x65DB584 VA: 0x65DB584
	public bool IsAutoMarkTrigger(uint configId) { }

	// RVA: 0x65D9FA8 Offset: 0x65D9FA8 VA: 0x65D9FA8
	public InGameQuickChatV2 GetConfigById(uint configId) { }

	// RVA: 0x65DCEB0 Offset: 0x65DCEB0 VA: 0x65DCEB0
	public bool IsExcellentBehaviorConfigId(uint configId) { }

	// RVA: 0x65DBEB4 Offset: 0x65DBEB4 VA: 0x65DBEB4
	public void CachePendingMarkVoicePosition(uint configId, Vector3 position, uint targetPlayerID = 0) { }

	// RVA: 0x65DCF18 Offset: 0x65DCF18 VA: 0x65DCF18
	private static bool IsBRRankingOrCasual() { }

	// RVA: 0x65DCFF4 Offset: 0x65DCFF4 VA: 0x65DCFF4
	public void TryTriggerLastMatchStatsQuickChatOnMaskClosed() { }

	// RVA: 0x65DD184 Offset: 0x65DD184 VA: 0x65DD184
	private void TryTriggerLastMatchStatsQuickChat() { }

	// RVA: 0x65DD74C Offset: 0x65DD74C VA: 0x65DD74C
	public void TryTriggerExcellentBehaviorQuickChatOnMaskClosed() { }

	// RVA: 0x65DD8E0 Offset: 0x65DD8E0 VA: 0x65DD8E0
	public void TryTriggerExcellentBehaviorQuickChatOnCSFirstRoundPrepare() { }

	// RVA: 0x65DD93C Offset: 0x65DD93C VA: 0x65DD93C
	private void TryTriggerExcellentBehaviorQuickChat(uint configId) { }

	// RVA: 0x65DDB54 Offset: 0x65DDB54 VA: 0x65DDB54
	private bool IsLocalPlayerExcellentBehavior() { }

	// RVA: 0x65D9B9C Offset: 0x65D9B9C VA: 0x65D9B9C
	public ResourceID GetResponseVoiceIDByConfigId(uint configId, Nullable<uint> sourcePlayerID) { }

	// RVA: 0x65DB23C Offset: 0x65DB23C VA: 0x65DB23C
	private bool ShouldProcessTrigger(byte teamID, uint sourcePlayerID, uint configID) { }

	// RVA: 0x65D930C Offset: 0x65D930C VA: 0x65D930C
	private void InitQuickChatV2Config() { }

	[IDTag(1)]
	// RVA: 0x65DC514 Offset: 0x65DC514 VA: 0x65DC514
	public void SendQuickChatV2Request(uint configID) { }

	[IDTag(0)]
	// RVA: 0x65DB90C Offset: 0x65DB90C VA: 0x65DB90C
	public void SendQuickChatV2Request(uint configID, uint targetPlayerID) { }

	// RVA: 0x65DBD2C Offset: 0x65DBD2C VA: 0x65DBD2C
	private void DispatchTriggerEvent(InGameQuickChatV2Message message) { }

	// RVA: 0x65DDC54 Offset: 0x65DDC54 VA: 0x65DDC54
	private bool CheckIsInCD(uint configID) { }

	// RVA: 0x65DDD6C Offset: 0x65DDD6C VA: 0x65DDD6C
	private void RecordTriggerTime(uint configID) { }

	// RVA: 0x65DDE78 Offset: 0x65DDE78 VA: 0x65DDE78
	private bool IsNoVoiceConfig(InGameQuickChatV2 config) { }

	// RVA: 0x65DDEF4 Offset: 0x65DDEF4 VA: 0x65DDEF4
	private bool IsNoTextConfig(InGameQuickChatV2 config) { }

	// RVA: 0x65DDF6C Offset: 0x65DDF6C VA: 0x65DDF6C
	public void OnReceiveQuickChatV2BroadcastTeam(byte teamID, uint sourcePlayerID, uint configID, bool playVoice, uint targetPlayerID) { }

	// RVA: 0x65DE698 Offset: 0x65DE698 VA: 0x65DE698
	private static Player GetLocalDeadGhostOwnerPlayerIfOpen() { }

	// RVA: 0x65DE424 Offset: 0x65DE424 VA: 0x65DE424
	private static bool TryGetLocalViewPosition(out Vector3 position) { }

	// RVA: 0x65DE54C Offset: 0x65DE54C VA: 0x65DE54C
	private static bool TryGetPawnPosition(Player pawn, out Vector3 position) { }

	// RVA: 0x65DE768 Offset: 0x65DE768 VA: 0x65DE768
	private static bool IsAutoHitEnemyTargetDead(uint targetID, int deathVersion) { }

	// RVA: 0x65DE9E8 Offset: 0x65DE9E8 VA: 0x65DE9E8
	internal static Player GetSenderMarkLocalPlayer() { }

	// RVA: 0x65DEAEC Offset: 0x65DEAEC VA: 0x65DEAEC
	private void TriggerSenderMarksOnReceiveBroadcast(uint configID, bool playVoice) { }

	// RVA: 0x65DAFB4 Offset: 0x65DAFB4 VA: 0x65DAFB4
	private void TryPlayResponseVoice(uint configID, Nullable<uint> sourcePlayerID) { }

	// RVA: 0x65DF020 Offset: 0x65DF020 VA: 0x65DF020
	private bool IsCaptainParachutePOIModeMatched() { }

	// RVA: 0x65D9B2C Offset: 0x65D9B2C VA: 0x65D9B2C
	private bool IsConfigModeMatchedByID(uint configID) { }

	// RVA: 0x65DA088 Offset: 0x65DA088 VA: 0x65DA088
	private bool IsConfigModeMatched(InGameQuickChatV2 config) { }

	// RVA: 0x65DF120 Offset: 0x65DF120 VA: 0x65DF120
	private static bool IsModeListMatched(uint[] modeList, uint currentMode) { }

	// RVA: 0x65DF1CC Offset: 0x65DF1CC VA: 0x65DF1CC
	public void TryTriggerCaptainParachutePOIQuickChatOnMaskClosed() { }

	// RVA: 0x65DF3E4 Offset: 0x65DF3E4 VA: 0x65DF3E4
	private void TryTriggerCaptainParachutePOIQuickChat() { }

	// RVA: 0x65E051C Offset: 0x65E051C VA: 0x65E051C
	private void OnTeamParachuteModeChangeForQuickChat(UiTeamParachuteModeChangeContext ctx) { }

	// RVA: 0x65E0818 Offset: 0x65E0818 VA: 0x65E0818
	private void OnLocalTeammateAddedForCaptainParachute() { }

	// RVA: 0x65E0870 Offset: 0x65E0870 VA: 0x65E0870
	private void TrySendCaptainParachutePOIMark(uint configID) { }

	// RVA: 0x65E0714 Offset: 0x65E0714 VA: 0x65E0714
	private void DismissCaptainParachuteBubble() { }

	// RVA: 0x65E11F4 Offset: 0x65E11F4 VA: 0x65E11F4
	private void OnPlayerLandingRecordPOI() { }

	// RVA: 0x65E17AC Offset: 0x65E17AC VA: 0x65E17AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x65E1804 Offset: 0x65E1804 VA: 0x65E1804
	private void <TryTriggerLastMatchStatsQuickChatOnMaskClosed>b__48_0() { }

	[CompilerGenerated]
	// RVA: 0x65E1808 Offset: 0x65E1808 VA: 0x65E1808
	private void <TryTriggerExcellentBehaviorQuickChatOnMaskClosed>b__50_0() { }

	[CompilerGenerated]
	// RVA: 0x65E1810 Offset: 0x65E1810 VA: 0x65E1810
	private void <TryTriggerCaptainParachutePOIQuickChatOnMaskClosed>b__76_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct PendingMarkVoiceData // TypeDefIndex: 13667
{

	// Fields
	public Vector3 Position; // 0x0
	public uint TargetPlayerID; // 0xC
	public int TargetDeathVersion; // 0x10
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class OccupyingMarkCache // TypeDefIndex: 13668
{

	// Fields
	public Vector3 Position; // 0x10
	public uint LevelObjectId; // 0x1C
	public DJPPHMNBDGN LevelObjectType; // 0x20

	// Methods

	// RVA: 0x65DC434 Offset: 0x65DC434 VA: 0x65DC434
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EQuickChatV2Type // TypeDefIndex: 13669
{

	// Fields
	public int value__; // 0x0
	public const IngameQuickChatV2Manager.EQuickChatV2Type Normal = 1;
	public const IngameQuickChatV2Manager.EQuickChatV2Type Enemy = 2;
	public const IngameQuickChatV2Manager.EQuickChatV2Type Weapon = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13670
{

	// Fields
	public static readonly IngameQuickChatV2Manager.<>c <>9; // 0x0
	public static Func<BaseLevelObject, bool> <>9__39_0; // 0x8
	public static Func<BaseLevelObject, bool> <>9__40_0; // 0x10
	public static Func<BaseLevelObject, bool> <>9__41_0; // 0x18

	// Methods

	// RVA: 0x65E1814 Offset: 0x65E1814 VA: 0x65E1814
	private static void .cctor() { }

	// RVA: 0x65E1878 Offset: 0x65E1878 VA: 0x65E1878
	public void .ctor() { }

	// RVA: 0x65E1880 Offset: 0x65E1880 VA: 0x65E1880
	internal bool <TryGetNearestOccupyingAirDrop>b__39_0(BaseLevelObject obj) { }

	// RVA: 0x65E196C Offset: 0x65E196C VA: 0x65E196C
	internal bool <TryGetNearestOccupyingTreasury>b__40_0(BaseLevelObject obj) { }

	// RVA: 0x65E1A58 Offset: 0x65E1A58 VA: 0x65E1A58
	internal bool <TryGetNearestOccupyingRevivePoint>b__41_0(BaseLevelObject obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 13671
{

	// Fields
	public int tokenAtEnqueue; // 0x10
	public IngameQuickChatV2Manager <>4__this; // 0x18
	public uint sourcePlayerID; // 0x20
	public uint configID; // 0x24
	public bool playVoice; // 0x28

	// Methods

	// RVA: 0x65DE41C Offset: 0x65DE41C VA: 0x65DE41C
	public void .ctor() { }

	// RVA: 0x65E1B44 Offset: 0x65E1B44 VA: 0x65E1B44
	internal void <OnReceiveQuickChatV2BroadcastTeam>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 13672
{

	// Fields
	public IngameQuickChatV2Manager <>4__this; // 0x10
	public uint configID; // 0x18
	public int tokenAtEnqueue; // 0x1C
	public IngameQuickChatV2Manager.PendingMarkVoiceData markData; // 0x20
	public Vector3 position; // 0x34
	public uint markPointType; // 0x40
	public bool playQuickChatSound; // 0x44

	// Methods

	// RVA: 0x65DF018 Offset: 0x65DF018 VA: 0x65DF018
	public void .ctor() { }

	// RVA: 0x65E1D18 Offset: 0x65E1D18 VA: 0x65E1D18
	internal void <TriggerSenderMarksOnReceiveBroadcast>b__0() { }
}
