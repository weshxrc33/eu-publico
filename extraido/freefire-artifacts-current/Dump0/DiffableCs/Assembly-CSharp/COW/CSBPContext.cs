// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSBPContext : IDisposable // TypeDefIndex: 16303
{

	// Fields
	private CSBPStateMachine m_StateMachine; // 0x10
	private List<RoomPlayerInfo> m_LeftRoomPlayerInfos; // 0x18
	private Dictionary<ulong, RoomPlayerInfo> m_LeftRoomPlayerInfosMap; // 0x20
	private List<RoomPlayerInfo> m_RightRoomPlayerInfos; // 0x28
	private Dictionary<ulong, RoomPlayerInfo> m_RightRoomPlayerInfosMap; // 0x30
	private HashSet<uint> m_UnavailableSkills; // 0x38
	private uint m_LeftTeamBannedSkill; // 0x40
	private uint m_RightTeamBannedSkill; // 0x44
	private uint m_LeftTeamSelectedBanSkill; // 0x48
	private uint m_RightTeamSelectedBanSkill; // 0x4C
	private List<ulong> m_NextPickPlayerIds; // 0x50
	private List<ulong> m_CurrentChoosingPlayerIds; // 0x58
	private ulong m_PhaseEndServerTime; // 0x60
	private ulong m_LocalPlayerId; // 0x68
	private ulong m_LocalTeamId; // 0x70
	private bool m_IsObserver; // 0x78
	private int m_PerTeamPlayerCount; // 0x7C
	private bool m_LockedSkill; // 0x80
	private uint m_LockedSkillID; // 0x84
	private List<uint> m_PickedSkillIDs; // 0x88
	private ulong m_OrderTime; // 0x90
	private int m_CurrentRound; // 0x98
	private List<RoomBPPlayerPreSelectInfo> m_PreSelectInfos; // 0xA0
	private List<RoomBPPlayerPickedSkill> m_PickedSkills; // 0xA8

	// Properties
	public List<RoomPlayerInfo> LeftRoomPlayerInfos { get; }
	public Dictionary<ulong, RoomPlayerInfo> LeftRoomPlayerInfosMap { get; }
	public List<RoomPlayerInfo> RightRoomPlayerInfos { get; }
	public Dictionary<ulong, RoomPlayerInfo> RightRoomPlayerInfosMap { get; }
	public ulong LocalPlayerId { get; }
	public ulong LocalTeamId { get; }
	public bool IsObserver { get; }
	public int PerTeamPlayerCount { get; }
	public ECSBPPhase CurrentPhase { get; }
	public uint LeftTeamBannedSkill { get; }
	public uint RightTeamBannedSkill { get; }
	public uint LeftTeamSelectedBanSkill { get; }
	public uint RightTeamSelectedBanSkill { get; }
	public List<ulong> NextPickPlayerIds { get; }
	public List<ulong> CurrentChoosingPlayerIds { get; }
	public List<uint> PickedSkillIDs { get; }
	public ulong OrderTime { get; }
	public List<RoomBPPlayerPreSelectInfo> PreSelectInfos { get; }
	public List<RoomBPPlayerPickedSkill> PickedSkills { get; }

	// Methods

	// RVA: 0x1D18E94 Offset: 0x1D18E94 VA: 0x1D18E94
	public List<RoomPlayerInfo> get_LeftRoomPlayerInfos() { }

	// RVA: 0x1D18EEC Offset: 0x1D18EEC VA: 0x1D18EEC
	public Dictionary<ulong, RoomPlayerInfo> get_LeftRoomPlayerInfosMap() { }

	// RVA: 0x1D18F44 Offset: 0x1D18F44 VA: 0x1D18F44
	public List<RoomPlayerInfo> get_RightRoomPlayerInfos() { }

	// RVA: 0x1D18F9C Offset: 0x1D18F9C VA: 0x1D18F9C
	public Dictionary<ulong, RoomPlayerInfo> get_RightRoomPlayerInfosMap() { }

	// RVA: 0x1D18FF4 Offset: 0x1D18FF4 VA: 0x1D18FF4
	public ulong get_LocalPlayerId() { }

	// RVA: 0x1D1904C Offset: 0x1D1904C VA: 0x1D1904C
	public ulong get_LocalTeamId() { }

	// RVA: 0x1D190A4 Offset: 0x1D190A4 VA: 0x1D190A4
	public bool get_IsObserver() { }

	// RVA: 0x1D190FC Offset: 0x1D190FC VA: 0x1D190FC
	public int get_PerTeamPlayerCount() { }

	// RVA: 0x1D19154 Offset: 0x1D19154 VA: 0x1D19154
	public ECSBPPhase get_CurrentPhase() { }

	// RVA: 0x1D1927C Offset: 0x1D1927C VA: 0x1D1927C
	public uint get_LeftTeamBannedSkill() { }

	// RVA: 0x1D192D4 Offset: 0x1D192D4 VA: 0x1D192D4
	public uint get_RightTeamBannedSkill() { }

	// RVA: 0x1D1932C Offset: 0x1D1932C VA: 0x1D1932C
	public uint get_LeftTeamSelectedBanSkill() { }

	// RVA: 0x1D19384 Offset: 0x1D19384 VA: 0x1D19384
	public uint get_RightTeamSelectedBanSkill() { }

	// RVA: 0x1D193DC Offset: 0x1D193DC VA: 0x1D193DC
	public List<ulong> get_NextPickPlayerIds() { }

	// RVA: 0x1D19434 Offset: 0x1D19434 VA: 0x1D19434
	public List<ulong> get_CurrentChoosingPlayerIds() { }

	// RVA: 0x1D1948C Offset: 0x1D1948C VA: 0x1D1948C
	public List<uint> get_PickedSkillIDs() { }

	// RVA: 0x1D194E4 Offset: 0x1D194E4 VA: 0x1D194E4
	public ulong get_OrderTime() { }

	// RVA: 0x1D1953C Offset: 0x1D1953C VA: 0x1D1953C
	public List<RoomBPPlayerPreSelectInfo> get_PreSelectInfos() { }

	// RVA: 0x1D19594 Offset: 0x1D19594 VA: 0x1D19594
	public List<RoomBPPlayerPickedSkill> get_PickedSkills() { }

	// RVA: 0x1D195EC Offset: 0x1D195EC VA: 0x1D195EC
	public void Init(ulong localPlayerId, ulong localTeamId, bool isObserver, int perTeamPlayerCount) { }

	// RVA: 0x1D1977C Offset: 0x1D1977C VA: 0x1D1977C Slot: 4
	public void Dispose() { }

	// RVA: 0x1D19A28 Offset: 0x1D19A28 VA: 0x1D19A28
	public void SetPhaseEndTime(ulong serverTime) { }

	// RVA: 0x1D19A88 Offset: 0x1D19A88 VA: 0x1D19A88
	public void InitPlayerData() { }

	// RVA: 0x1D1A378 Offset: 0x1D1A378 VA: 0x1D1A378
	public float GetRemainingSeconds() { }

	// RVA: 0x1D1A41C Offset: 0x1D1A41C VA: 0x1D1A41C
	public ulong GetPhaseEndServerTime() { }

	// RVA: 0x1D1A474 Offset: 0x1D1A474 VA: 0x1D1A474
	public bool IsLocalPlayer(ulong playerId) { }

	// RVA: 0x1D1A4F0 Offset: 0x1D1A4F0 VA: 0x1D1A4F0
	public RoomPlayerInfo GetPlayerData(ulong playerId) { }

	// RVA: 0x1D1A5F4 Offset: 0x1D1A5F4 VA: 0x1D1A5F4
	public bool IsTeammate(ulong playerId) { }

	// RVA: 0x1D1A670 Offset: 0x1D1A670 VA: 0x1D1A670
	public void RefreshPlayerOrder(RoomBPPhaseInfo phaseInfo) { }

	// RVA: 0x1D1ABB8 Offset: 0x1D1ABB8 VA: 0x1D1ABB8
	public void HelpPickChangeOrder(List<RoomBPOrderInfo> pickOrder) { }

	// RVA: 0x1D1AE68 Offset: 0x1D1AE68 VA: 0x1D1AE68
	public bool IsCurrentChoosingPlayer(ulong playerId) { }

	// RVA: 0x1D1AF08 Offset: 0x1D1AF08 VA: 0x1D1AF08
	public bool IsTeammmateCurrentBan() { }

	// RVA: 0x1D1B12C Offset: 0x1D1B12C VA: 0x1D1B12C
	public void RefreshBanPreResult(RoomBPSkillOperateNtf resData) { }

	// RVA: 0x1D1B210 Offset: 0x1D1B210 VA: 0x1D1B210
	public void RefreshBanResult(RoomBPSkillOperateNtf resData) { }

	// RVA: 0x1D1B2FC Offset: 0x1D1B2FC VA: 0x1D1B2FC
	public void ReconnectSyncBanResult(List<RoomBPBannedSkillInfo> bannedSkills) { }

	// RVA: 0x1D1B540 Offset: 0x1D1B540 VA: 0x1D1B540
	public void RefreshPickResult(RoomBPSkillOperateNtf resData) { }

	// RVA: 0x1D1B694 Offset: 0x1D1B694 VA: 0x1D1B694
	public void ReconnectSyncPickResult(List<RoomBPPlayerPickedSkill> pickedSkills) { }

	// RVA: 0x1D1B960 Offset: 0x1D1B960 VA: 0x1D1B960
	public void RefreshShowBanResult(RoomBPPhaseInfo phaseInfo) { }

	// RVA: 0x1D1BB68 Offset: 0x1D1BB68 VA: 0x1D1BB68
	public void RefreshOrderTime(ulong serverTime) { }

	// RVA: 0x1D1BBC8 Offset: 0x1D1BBC8 VA: 0x1D1BBC8
	public void RefreshPreSelectInfos(List<RoomBPPlayerPreSelectInfo> preSelectInfos) { }

	// RVA: 0x1D1BC30 Offset: 0x1D1BC30 VA: 0x1D1BC30
	public void RefreshPickedSkills(List<RoomBPPlayerPickedSkill> pickedSkills) { }

	// RVA: 0x1D1BEA4 Offset: 0x1D1BEA4 VA: 0x1D1BEA4
	public bool IsTeammatePickingSkill() { }

	// RVA: 0x1D1C094 Offset: 0x1D1C094 VA: 0x1D1C094
	public bool NeedShowPhaseChangeUI() { }

	// RVA: 0x1D1C1BC Offset: 0x1D1C1BC VA: 0x1D1C1BC
	public string GetPhaseNameLabel() { }

	// RVA: 0x1D1C308 Offset: 0x1D1C308 VA: 0x1D1C308
	public bool NeedShowMiddleSkillList() { }

	// RVA: 0x1D1C430 Offset: 0x1D1C430 VA: 0x1D1C430
	public void TransitionToPhase(ECSBPPhase phase, ulong phaseEndServerTime) { }

	// RVA: 0x1D1C79C Offset: 0x1D1C79C VA: 0x1D1C79C
	public bool CanPerformAction() { }

	// RVA: 0x1D1C8C4 Offset: 0x1D1C8C4 VA: 0x1D1C8C4
	public void .ctor() { }
}
