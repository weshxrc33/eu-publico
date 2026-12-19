// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
internal class MultiplePlayerWereWolvesGame : DFJGMFPBCJG // TypeDefIndex: 32720
{

	// Fields
	public Dictionary<int, Color32> PlayerColorMap; // 0x468
	private KIHMFKNILIB m_TaskManager; // 0x470
	private WereWolvesBodyManager m_BodyManager; // 0x478
	private List<MultiplePlayerWereWolvesGame.WereWolvesChatEasyListInfo> m_ChatInfos; // 0x480
	private CADDCHONIDC m_VoteManager; // 0x488
	private Dictionary<string, WereWolvesRoleData> m_RoleMap; // 0x490
	private List<WereWolvesQuickChatData> m_QuickChatList; // 0x498
	private Dictionary<uint, WereWolvesQuickChatData> m_QuickChatDataDic; // 0x4A0
	private List<WereWolvesQuickChatData> m_QuickChatNoTargetList; // 0x4A8
	private List<WereWolvesQuickChatData> m_QuickChatTargetList; // 0x4B0
	private float m_LastChatTime; // 0x4B8
	private bool m_IsPlayerManualMute; // 0x4BC
	private bool m_IsInitedCameraPivot; // 0x4BD
	private GameObject m_LocalPlayerCircleEffect; // 0x4C0
	private int m_ClientChatRound; // 0x4C8
	private AudioResource m_loopAlertSound; // 0x4D0
	private List<PreparePhaseCameraPivot> m_PreparePhaseCameraPivotList; // 0x4D8
	private OIJEDHMLGEK m_CachedMatchEndInfo; // 0x4E0

	// Properties
	public List<MultiplePlayerWereWolvesGame.WereWolvesChatEasyListInfo> ChatInfos { get; }
	public WereWolvesBodyManager BodyManager { get; }
	public Dictionary<string, WereWolvesRoleData> RoleDatas { get; }
	public KDOGECPLLFM GameOverFlag { get; }
	public List<WereWolvesQuickChatData> QuickChatList { get; }
	public List<WereWolvesQuickChatData> QuickChatNoTargetList { get; }
	public List<WereWolvesQuickChatData> QuickChatTargetList { get; }
	public bool InChatCD { get; }
	public bool IsPlayerManualMute { set; }
	public OIJEDHMLGEK CachedMatchEndInfo { get; }

	// Methods

	// RVA: 0x56E2014 Offset: 0x56E2014 VA: 0x56E2014
	public List<MultiplePlayerWereWolvesGame.WereWolvesChatEasyListInfo> get_ChatInfos() { }

	// RVA: 0x56E2074 Offset: 0x56E2074 VA: 0x56E2074
	public WereWolvesBodyManager get_BodyManager() { }

	// RVA: 0x56E20CC Offset: 0x56E20CC VA: 0x56E20CC
	public KIHMFKNILIB GetTaskManager() { }

	// RVA: 0x56E2124 Offset: 0x56E2124 VA: 0x56E2124
	public CADDCHONIDC GetVoteManager() { }

	// RVA: 0x56E217C Offset: 0x56E217C VA: 0x56E217C
	public Dictionary<string, WereWolvesRoleData> get_RoleDatas() { }

	// RVA: 0x56E21D4 Offset: 0x56E21D4 VA: 0x56E21D4
	public KDOGECPLLFM get_GameOverFlag() { }

	// RVA: 0x56E22CC Offset: 0x56E22CC VA: 0x56E22CC Slot: 22
	public override Type GetUISceneType() { }

	// RVA: 0x56E2394 Offset: 0x56E2394 VA: 0x56E2394
	public List<WereWolvesQuickChatData> get_QuickChatList() { }

	// RVA: 0x56E23F4 Offset: 0x56E23F4 VA: 0x56E23F4
	public List<WereWolvesQuickChatData> get_QuickChatNoTargetList() { }

	// RVA: 0x56E2454 Offset: 0x56E2454 VA: 0x56E2454
	public List<WereWolvesQuickChatData> get_QuickChatTargetList() { }

	// RVA: 0x56E24B4 Offset: 0x56E24B4 VA: 0x56E24B4
	public bool get_InChatCD() { }

	// RVA: 0x56E25A4 Offset: 0x56E25A4 VA: 0x56E25A4
	public void set_IsPlayerManualMute(bool value) { }

	// RVA: 0x56E260C Offset: 0x56E260C VA: 0x56E260C Slot: 9
	protected override void OnAwake() { }

	// RVA: 0x56E2EF4 Offset: 0x56E2EF4 VA: 0x56E2EF4 Slot: 92
	public override void OnAddPlayer(Player p) { }

	// RVA: 0x56E3714 Offset: 0x56E3714 VA: 0x56E3714 Slot: 25
	public override ResourceID[] GetPreloadResourceIDSeq() { }

	// RVA: 0x56E3788 Offset: 0x56E3788 VA: 0x56E3788 Slot: 26
	public override ResourceID[] GetPreloadResourceID() { }

	// RVA: 0x56E37EC Offset: 0x56E37EC VA: 0x56E37EC Slot: 27
	public override ResourceID[] GetAudioPreloadResourceID() { }

	// RVA: 0x56E3850 Offset: 0x56E3850 VA: 0x56E3850 Slot: 29
	public override List<int> GetPreloadUmaResource() { }

	// RVA: 0x56E3054 Offset: 0x56E3054 VA: 0x56E3054
	private void ChooseLocalPlayerPrepareCameraPivot(Vector3 playerForward) { }

	// RVA: 0x56E34D4 Offset: 0x56E34D4 VA: 0x56E34D4
	private void SpawnLocalPlayerCircleEffect(Transform playerTrans) { }

	// RVA: 0x56E2CF8 Offset: 0x56E2CF8 VA: 0x56E2CF8
	private void InitRoleData() { }

	// RVA: 0x56E38F0 Offset: 0x56E38F0 VA: 0x56E38F0
	public uint GetCurrentWolfCount() { }

	// RVA: 0x56E39F0 Offset: 0x56E39F0 VA: 0x56E39F0
	public uint GetAllWolfCount() { }

	// RVA: 0x56E3AF0 Offset: 0x56E3AF0 VA: 0x56E3AF0
	public uint GetCurrentPoint() { }

	// RVA: 0x56E3BF0 Offset: 0x56E3BF0 VA: 0x56E3BF0
	public uint GetCivilWinPoint() { }

	// RVA: 0x56E3CF0 Offset: 0x56E3CF0 VA: 0x56E3CF0
	public int GetVoteCenterCDEndTimeMs() { }

	// RVA: 0x56E3DE8 Offset: 0x56E3DE8 VA: 0x56E3DE8
	public int GetGameEndTimeMs() { }

	// RVA: 0x56E3EE8 Offset: 0x56E3EE8 VA: 0x56E3EE8
	public uint GetCurrentPhase() { }

	// RVA: 0x56E3FF0 Offset: 0x56E3FF0 VA: 0x56E3FF0 Slot: 72
	protected override void InitGRIData() { }

	// RVA: 0x56E4B9C Offset: 0x56E4B9C VA: 0x56E4B9C
	private void OnPhaseChanged(uint oldValue, uint newValue) { }

	// RVA: 0x56E54A4 Offset: 0x56E54A4 VA: 0x56E54A4
	private void OnPointChanged(uint oldValue, uint newValue) { }

	// RVA: 0x56E5580 Offset: 0x56E5580 VA: 0x56E5580 Slot: 91
	public override Player CreatePlayer(Transform container, ulong userID, ulong serviceGroupID, HMGPJFPFGNN playerID, bool isAI = false, object syncInfo) { }

	// RVA: 0x56E575C Offset: 0x56E575C VA: 0x56E575C
	public void OnKillCDChange(int oldValue, int newValue) { }

	// RVA: 0x56E598C Offset: 0x56E598C VA: 0x56E598C
	private void OnAllWolfCountChange(uint oldValue, uint newValue) { }

	// RVA: 0x56E5A68 Offset: 0x56E5A68 VA: 0x56E5A68
	private void OnCurrentWolfCountChange(uint oldValue, uint newValue) { }

	// RVA: 0x56E5B44 Offset: 0x56E5B44 VA: 0x56E5B44
	public void OnSkillCDChange(int oldValue, int newValue) { }

	// RVA: 0x56E5D74 Offset: 0x56E5D74 VA: 0x56E5D74 Slot: 14
	protected override void OnDestroy() { }

	// RVA: 0x56E5FB0 Offset: 0x56E5FB0 VA: 0x56E5FB0
	private void OnDelPlayer(uint data) { }

	// RVA: 0x56E6238 Offset: 0x56E6238 VA: 0x56E6238
	public void OnAddVoteChat(HMGPJFPFGNN playerId, int votedTime, MultiplePlayerWereWolvesGame.EChatShowType showType, bool needRefresh) { }

	// RVA: 0x56E64BC Offset: 0x56E64BC VA: 0x56E64BC
	private void PlayAlertSound() { }

	// RVA: 0x56E65DC Offset: 0x56E65DC VA: 0x56E65DC
	private void StopPlayAlertSound() { }

	// RVA: 0x56E66B4 Offset: 0x56E66B4 VA: 0x56E66B4
	public void OnSyncTaskAlert(ENMIJEGJFOO msg) { }

	// RVA: 0x56E6A14 Offset: 0x56E6A14 VA: 0x56E6A14
	public void OnSyncQuickChat(HMNDOPHLCOG msg) { }

	// RVA: 0x56E6EA0 Offset: 0x56E6EA0 VA: 0x56E6EA0
	public void OnSyncChat(DANAHLPGGFH msg) { }

	// RVA: 0x56E729C Offset: 0x56E729C VA: 0x56E729C
	private int ChatCmp(MultiplePlayerWereWolvesGame.WereWolvesChatEasyListInfo a, MultiplePlayerWereWolvesGame.WereWolvesChatEasyListInfo b) { }

	// RVA: 0x56E746C Offset: 0x56E746C VA: 0x56E746C
	public void OnSyncVoice(FOHBNHIHKLL msg) { }

	// RVA: 0x56E7798 Offset: 0x56E7798 VA: 0x56E7798
	private void OnMicrophoneChanged(bool flag) { }

	// RVA: 0x56E78A4 Offset: 0x56E78A4 VA: 0x56E78A4
	public void RegistPreparePhaseCameraPivot(PreparePhaseCameraPivot pivot) { }

	// RVA: 0x56E79B4 Offset: 0x56E79B4 VA: 0x56E79B4
	private void OnGameOverFlagCome(uint oldValue, uint newValue) { }

	// RVA: 0x56E7A94 Offset: 0x56E7A94 VA: 0x56E7A94
	public OIJEDHMLGEK get_CachedMatchEndInfo() { }

	// RVA: 0x56E7AEC Offset: 0x56E7AEC VA: 0x56E7AEC
	public void CachMatchEndInfo(OIJEDHMLGEK msg) { }

	// RVA: 0x56E7B54 Offset: 0x56E7B54 VA: 0x56E7B54
	public void RefreshChatCD() { }

	// RVA: 0x56E5308 Offset: 0x56E5308 VA: 0x56E5308
	private void BeginTutorial() { }

	// RVA: 0x56E60C4 Offset: 0x56E60C4 VA: 0x56E60C4
	private void FilterInvalidChatInfo(HMGPJFPFGNN playerId) { }

	// RVA: 0x56E50D4 Offset: 0x56E50D4 VA: 0x56E50D4
	private void InsertRoundInfoToChatInfo() { }

	// RVA: 0x56E7BFC Offset: 0x56E7BFC VA: 0x56E7BFC
	public void .ctor() { }

	// RVA: 0x56E7F9C Offset: 0x56E7F9C VA: 0x56E7F9C
	public Type <>iFixBaseProxy_GetUISceneType() { }

	// RVA: 0x56E7FA4 Offset: 0x56E7FA4 VA: 0x56E7FA4
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x56E7FAC Offset: 0x56E7FAC VA: 0x56E7FAC
	public void <>iFixBaseProxy_OnAddPlayer(Player P0) { }

	// RVA: 0x56E7FB4 Offset: 0x56E7FB4 VA: 0x56E7FB4
	public ResourceID[] <>iFixBaseProxy_GetPreloadResourceIDSeq() { }

	// RVA: 0x56E7FBC Offset: 0x56E7FBC VA: 0x56E7FBC
	public ResourceID[] <>iFixBaseProxy_GetPreloadResourceID() { }

	// RVA: 0x56E7FC4 Offset: 0x56E7FC4 VA: 0x56E7FC4
	public ResourceID[] <>iFixBaseProxy_GetAudioPreloadResourceID() { }

	// RVA: 0x56E7FCC Offset: 0x56E7FCC VA: 0x56E7FCC
	public List<int> <>iFixBaseProxy_GetPreloadUmaResource() { }

	// RVA: 0x56E7FD4 Offset: 0x56E7FD4 VA: 0x56E7FD4
	public void <>iFixBaseProxy_InitGRIData() { }

	// RVA: 0x56E7FDC Offset: 0x56E7FDC VA: 0x56E7FDC
	public Player <>iFixBaseProxy_CreatePlayer(Transform P0, ulong P1, ulong P2, HMGPJFPFGNN P3, bool P4, object P5) { }

	// RVA: 0x56E8010 Offset: 0x56E8010 VA: 0x56E8010
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EChatShowType // TypeDefIndex: 32717
{

	// Fields
	public int value__; // 0x0
	public const MultiplePlayerWereWolvesGame.EChatShowType Normal = 0;
	public const MultiplePlayerWereWolvesGame.EChatShowType Vote = 1;
	public const MultiplePlayerWereWolvesGame.EChatShowType DeadInfo = 2;
	public const MultiplePlayerWereWolvesGame.EChatShowType RoundInfo = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class WereWolvesChatEasyListInfo // TypeDefIndex: 32718
{

	// Fields
	public HMGPJFPFGNN PlayerId; // 0x10
	public string ChatString; // 0x28
	public int SendTime; // 0x30
	public MultiplePlayerWereWolvesGame.EChatShowType ChatShowType; // 0x34

	// Methods

	// RVA: 0x56E8018 Offset: 0x56E8018 VA: 0x56E8018
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 32719
{

	// Fields
	public HMGPJFPFGNN playerId; // 0x10

	// Methods

	// RVA: 0x56E8020 Offset: 0x56E8020 VA: 0x56E8020
	public void .ctor() { }

	// RVA: 0x56E8028 Offset: 0x56E8028 VA: 0x56E8028
	internal bool <FilterInvalidChatInfo>b__0(MultiplePlayerWereWolvesGame.WereWolvesChatEasyListInfo chatInfo) { }
}
