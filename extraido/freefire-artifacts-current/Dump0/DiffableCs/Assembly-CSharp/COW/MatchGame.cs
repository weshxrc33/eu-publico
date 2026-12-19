// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class MatchGame : COWGameBase // TypeDefIndex: 13538
{

	// Fields
	protected HGLGCJPLLHH m_Match; // 0x90
	protected GameModeSetting m_GameModeSetting; // 0x98
	protected uint m_ReturnToLobbyRequest; // 0xA0
	protected HHINIDMHHNH m_CameraModeManager; // 0xA8
	protected LPLGGKDIGIF m_LevelObjectManager; // 0xB0
	protected FPPHJPPDHAJ m_ZoneObjectManager; // 0xB8
	protected BJCCBEEOHEO m_MetaManager; // 0xC0
	protected Dictionary<uint, ReplicationEntity> m_ReplicationEntitis; // 0xC8
	protected Dictionary<uint, LReplicationEntity> m_LReplicationEntitis; // 0xD0
	protected IGRIDataPool m_GRIDataPool; // 0xD8
	protected CameraControllerManager m_CameraControllerManager; // 0xE0
	protected uint m_QuitMatchRequest; // 0xE8
	protected bool m_HasSentQuitRequest; // 0xEC
	protected bool mUseAB; // 0xED
	protected bool m_isSendMsg; // 0xEE
	protected InGameCutsceneManager m_InGameCutsceneManager; // 0xF0
	protected string mSceneABPath; // 0xF8
	protected string mStreamSceneAbPath; // 0x100
	protected AssetBundle m_streamSceneAB; // 0x108
	protected Dictionary<int, List<KFIECICGKAP>> m_streamScenePatchAB; // 0x110
	protected GameObject m_UmaDcs; // 0x118
	protected WolfTrapManager m_WolfTrapManager; // 0x120
	protected AAHEHMCDAOP m_PoteniallyVisibleSetManager; // 0x128
	protected HashSet<ResourceID> m_UnUsedItemResourceList; // 0x130
	protected Dictionary<ResourceID, ResourceManager.PreloadResourceInfo> m_PreloadResourcePoolInitDic; // 0x138
	protected HPGPBGHBKAH m_Amb2DAudioManager; // 0x140
	private bool m_SceneLoaded; // 0x148
	private bool m_UGCClientPlayerCanMove; // 0x149
	private List<FNDMIONOLJH> m_PendingBrokenBehaviorMsgList; // 0x150
	private bool m_IsLocalPlayerHasToxicBehavior; // 0x158
	private IBCOBHADIHK m_LowGravityAreaManager; // 0x160
	private GLDEJHDFNOK m_InGameShopManager; // 0x168
	private LEIHIHJGLLC m_HealRobotXRayManager; // 0x170
	private MMJHBGCMEFI m_SpeedScaleGroupInfo; // 0x178
	protected JOEBAHDFFLK mCurrDragonTaskPhase; // 0x180
	protected bool mIsDragonTaskWin; // 0x184
	protected bool m_IsShowPlayerOutLine; // 0x185
	protected bool m_IsShowTeamOutLine; // 0x186
	public List<uint> m_OutlineSpecialCloths; // 0x188
	private SortedList<int, SortedList<int, ArcGenerator>> m_AllArcGenerator; // 0x190
	private Dictionary<int, BezierSlide> m_AllBezierSlides; // 0x198
	public Dictionary<uint, SlidePrefabConfig> SlidePrefabConfigs; // 0x1A0
	public Dictionary<uint, List<SlideDoorManager>> m_AllSlideDoorManager; // 0x1A8
	public SlideColorManager SlideColorManager; // 0x1B0
	private Dictionary<uint, List<SlideStation>> m_SlideStations; // 0x1B8
	public Dictionary<uint, bool> m_SlideEnemyInfoMap; // 0x1C0
	public Dictionary<uint, bool> m_SlideScanAreaInfoMap; // 0x1C8
	public bool HasEnterSlideScanArea; // 0x1D0
	protected SortedDictionary<uint, bool> m_SquareDancingEmoteIDs; // 0x1D8
	public Dictionary<uint, float> ElecttricGirlSfxGlobalTs; // 0x1E0
	public uint PickupSkillPerksCardFullScreenVfxId; // 0x1E8
	protected NMHIEAHICLI m_RevivePointReplaceRes; // 0x1F0
	private readonly Dictionary<byte, uint> m_SafeZoneShrinkStartTimes; // 0x1F8
	private List<HMGPJFPFGNN> m_SquareDancingPlayerList; // 0x200
	protected SortedDictionary<uint, ClientSquareDancingTrigger> m_SquareDancingTriggerList; // 0x208
	protected SortedDictionary<uint, LevelMusicBox> m_MusicBoxList; // 0x210
	private HMGPJFPFGNN m_PendingSuperEmotePlayerId; // 0x218
	private HMGPJFPFGNN m_PlayingSuperEmotePlayerId; // 0x230
	private List<HMGPJFPFGNN> m_SuperEmotePlayerIDs; // 0x248
	private ALLDCEGMMDK m_RMDManager; // 0x250
	public JNIAJLKONLL m_AIECAManager; // 0x258
	protected Font m_font; // 0x260
	private int m_fontTextureRebuildCount; // 0x268
	private bool m_isStopFontTextureRebuild; // 0x26C
	private int m_resizePushCharSize; // 0x270
	private const int s_fontTextureRebuildMaxCount = 15;
	private const int s_fontTextureSize = 1024;
	private const int s_halfFontTextureSize = 512;
	private const int s_asciiVisiableCharStart = 33;
	private const int s_asciiVisiableCharEnd = 126;
	private const int s_resizePushCharStartSize = 16;
	private const int s_resizePushCharMaxSize = 128;
	private const int s_clearePushCharStartSize = 16;
	private const int s_clearPushCharMaxSize = 128;

	// Properties
	public HPGPBGHBKAH Amb2DAudioManager { get; }
	public bool IsGameHaveSlidePath { get; }
	public SortedList<int, SortedList<int, ArcGenerator>> AllArcGenerator { get; }
	public Dictionary<int, BezierSlide> AllBezierSlides { get; }
	public Dictionary<uint, List<SlideDoorManager>> AllSlideDoorManager { get; }
	public Dictionary<uint, List<SlideStation>> SlideStations { get; }
	public Dictionary<uint, bool> SlideEnemyInfoMap { get; }
	public Dictionary<uint, bool> SlideScanAreaInfoMap { get; }
	public HMGPJFPFGNN PendingSuperEmotePlayerId { get; set; }
	public HMGPJFPFGNN PlayingSuperEmotePlayerId { get; set; }
	public List<HMGPJFPFGNN> SuperEmotePlayerIDs { get; }
	public ALLDCEGMMDK RMDManager { get; }

	// Methods

	// RVA: 0x5F056A4 Offset: 0x5F056A4 VA: 0x5F056A4
	public HPGPBGHBKAH get_Amb2DAudioManager() { }

	// RVA: 0x5F0575C Offset: 0x5F0575C VA: 0x5F0575C
	public bool get_IsGameHaveSlidePath() { }

	// RVA: 0x5F057F4 Offset: 0x5F057F4 VA: 0x5F057F4
	public SortedList<int, SortedList<int, ArcGenerator>> get_AllArcGenerator() { }

	// RVA: 0x5F058C0 Offset: 0x5F058C0 VA: 0x5F058C0
	public Dictionary<int, BezierSlide> get_AllBezierSlides() { }

	// RVA: 0x5F0598C Offset: 0x5F0598C VA: 0x5F0598C
	public void AddBezierSlide(BezierSlide slide) { }

	// RVA: 0x5F05A38 Offset: 0x5F05A38 VA: 0x5F05A38
	public BezierSlide FindBezierSlide(int groupID) { }

	// RVA: 0x5F05AF8 Offset: 0x5F05AF8 VA: 0x5F05AF8
	public Dictionary<uint, List<SlideDoorManager>> get_AllSlideDoorManager() { }

	// RVA: 0x5F05BC4 Offset: 0x5F05BC4 VA: 0x5F05BC4
	public Dictionary<uint, List<SlideStation>> get_SlideStations() { }

	// RVA: 0x5F05C90 Offset: 0x5F05C90 VA: 0x5F05C90
	public void AddSlideStation(SlideStation station) { }

	// RVA: 0x5F05E84 Offset: 0x5F05E84 VA: 0x5F05E84
	public List<SlideStation> GetSlideStationsById(uint groupid) { }

	// RVA: 0x5F05F6C Offset: 0x5F05F6C VA: 0x5F05F6C
	public Dictionary<uint, bool> get_SlideEnemyInfoMap() { }

	// RVA: 0x5F06038 Offset: 0x5F06038 VA: 0x5F06038
	public Dictionary<uint, bool> get_SlideScanAreaInfoMap() { }

	// RVA: 0x5F06104 Offset: 0x5F06104 VA: 0x5F06104 Slot: 17
	protected override void OnFixedUpdate() { }

	// RVA: 0x5F0617C Offset: 0x5F0617C VA: 0x5F0617C
	public HGLGCJPLLHH GetMatch() { }

	// RVA: 0x5F061D4 Offset: 0x5F061D4 VA: 0x5F061D4 Slot: 68
	public virtual bool AllowPlayerMoving() { }

	// RVA: 0x5F06410 Offset: 0x5F06410 VA: 0x5F06410 Slot: 69
	public virtual void SetUGCClientPlayerCanMove(bool canMove) { }

	// RVA: 0x5F064C4 Offset: 0x5F064C4 VA: 0x5F064C4 Slot: 70
	public virtual void OnUGCAllowPlayerMovingChanged(bool canMove) { }

	// RVA: 0x5F065F0 Offset: 0x5F065F0 VA: 0x5F065F0 Slot: 71
	public virtual bool IsOnlineGame() { }

	// RVA: 0x5F06644 Offset: 0x5F06644 VA: 0x5F06644 Slot: 36
	public override bool NotUsingAB() { }

	// RVA: 0x5F066A4 Offset: 0x5F066A4 VA: 0x5F066A4 Slot: 37
	public override void SetSceneABInfo(AssetBundle ab, bool useAB, string abPath, string streamABPath) { }

	// RVA: 0x5F06760 Offset: 0x5F06760 VA: 0x5F06760 Slot: 38
	public override void SetScenePatchABInfo(Dictionary<int, List<KFIECICGKAP>> patchAB) { }

	// RVA: 0x5F067C8 Offset: 0x5F067C8 VA: 0x5F067C8 Slot: 42
	public override string GetSceneStreamABPath() { }

	// RVA: 0x5F06820 Offset: 0x5F06820 VA: 0x5F06820 Slot: 43
	public override string GetSceneABPath() { }

	// RVA: 0x5F06878 Offset: 0x5F06878 VA: 0x5F06878 Slot: 39
	public override AssetBundle GetStreamSceneAB() { }

	// RVA: 0x5F068D0 Offset: 0x5F068D0 VA: 0x5F068D0 Slot: 40
	public override Dictionary<int, List<KFIECICGKAP>> GetStreamScenePatchAB() { }

	// RVA: 0x5F06928 Offset: 0x5F06928 VA: 0x5F06928 Slot: 41
	public override byte[] GetStreamSceneABTexRefInfo() { }

	// RVA: 0x5F06C70 Offset: 0x5F06C70 VA: 0x5F06C70 Slot: 22
	public override Type GetUISceneType() { }

	// RVA: 0x5F06D30 Offset: 0x5F06D30 VA: 0x5F06D30 Slot: 9
	protected override void OnAwake() { }

	// RVA: 0x5F07200 Offset: 0x5F07200 VA: 0x5F07200
	private void UIRootOnAwake(UIRoot uiroot) { }

	// RVA: 0x5F072E4 Offset: 0x5F072E4 VA: 0x5F072E4 Slot: 72
	protected virtual void InitGRIData() { }

	// RVA: 0x5F07680 Offset: 0x5F07680 VA: 0x5F07680 Slot: 10
	protected override void OnSceneLoaded() { }

	// RVA: 0x5F09468 Offset: 0x5F09468 VA: 0x5F09468 Slot: 73
	protected virtual void PlayDefaultAmbienceAudioOnSceneLoaded() { }

	// RVA: 0x5F094C0 Offset: 0x5F094C0 VA: 0x5F094C0
	protected void PlayDefaultAmbienceAudio() { }

	// RVA: 0x5F087B8 Offset: 0x5F087B8 VA: 0x5F087B8
	private void InitPotentiallyVisibleSetManager() { }

	// RVA: 0x5F09664 Offset: 0x5F09664 VA: 0x5F09664 Slot: 13
	protected override void OnUnInit() { }

	// RVA: 0x5F097D0 Offset: 0x5F097D0 VA: 0x5F097D0 Slot: 18
	protected override void OnLateUpdate() { }

	// RVA: 0x5F09848 Offset: 0x5F09848 VA: 0x5F09848 Slot: 14
	protected override void OnDestroy() { }

	// RVA: 0x5F09E84 Offset: 0x5F09E84 VA: 0x5F09E84 Slot: 66
	protected override void OnInitWithInGameReload() { }

	// RVA: 0x5F09F5C Offset: 0x5F09F5C VA: 0x5F09F5C Slot: 67
	protected override void OnUnInitWithInGameReload() { }

	// RVA: 0x5F0AD40 Offset: 0x5F0AD40 VA: 0x5F0AD40 Slot: 15
	protected override void OnUpdate() { }

	// RVA: 0x5F0B10C Offset: 0x5F0B10C VA: 0x5F0B10C
	public bool ShowFlightOpeningAnimation() { }

	// RVA: 0x5F0B2F8 Offset: 0x5F0B2F8 VA: 0x5F0B2F8
	public bool FlightOpeningAnimationEnable() { }

	// RVA: 0x5F0B5F0 Offset: 0x5F0B5F0 VA: 0x5F0B5F0
	public bool ShowGameOpeingAnimation() { }

	// RVA: 0x5F0B758 Offset: 0x5F0B758 VA: 0x5F0B758
	public bool GameOpeningMovieAnimationEnable() { }

	// RVA: 0x5F0B8FC Offset: 0x5F0B8FC VA: 0x5F0B8FC Slot: 74
	protected virtual bool BlockReturnToLobby() { }

	// RVA: 0x5F08AE4 Offset: 0x5F08AE4 VA: 0x5F08AE4
	private void OnReturnToLobby(ReturnToLobbyContext ctx) { }

	// RVA: 0x5F0B958 Offset: 0x5F0B958 VA: 0x5F0B958
	private void OnDisconnectByServer(int param) { }

	// RVA: 0x5F08908 Offset: 0x5F08908 VA: 0x5F08908
	private void ReturnToLobbyByMultiLogin() { }

	// RVA: 0x5F0B9D8 Offset: 0x5F0B9D8 VA: 0x5F0B9D8 Slot: 75
	protected virtual void OnLeaveMatchGame() { }

	// RVA: 0x5F0BA2C Offset: 0x5F0BA2C VA: 0x5F0BA2C
	public HHINIDMHHNH GetCameraModeManager() { }

	// RVA: 0x5F0BAF4 Offset: 0x5F0BAF4 VA: 0x5F0BAF4
	public LPLGGKDIGIF GetLevelObjectManager() { }

	// RVA: 0x5F0BB4C Offset: 0x5F0BB4C VA: 0x5F0BB4C
	public FPPHJPPDHAJ GetZoneObjectManager() { }

	// RVA: 0x5F0BBA4 Offset: 0x5F0BBA4 VA: 0x5F0BBA4
	public BJCCBEEOHEO GetMetaManager() { }

	// RVA: 0x5F0BBFC Offset: 0x5F0BBFC VA: 0x5F0BBFC
	public GLDEJHDFNOK GetInGameShopManager() { }

	// RVA: 0x5F0BC54 Offset: 0x5F0BC54 VA: 0x5F0BC54
	public WolfTrapManager GetWolfTrapManager() { }

	// RVA: 0x5F0BD0C Offset: 0x5F0BD0C VA: 0x5F0BD0C
	public AAHEHMCDAOP GetPoteniallyVisibleSetManager() { }

	// RVA: 0x5F0BD64 Offset: 0x5F0BD64 VA: 0x5F0BD64 Slot: 76
	public virtual GameModeSetting GetGameModeSetting() { }

	// RVA: 0x5F0BE74 Offset: 0x5F0BE74 VA: 0x5F0BE74
	public NMHIEAHICLI GetRevivePointReplaceRes() { }

	// RVA: 0x5F0BECC Offset: 0x5F0BECC VA: 0x5F0BECC
	public void InitRevivePointReplaceRes() { }

	// RVA: 0x5F0C2F0 Offset: 0x5F0C2F0 VA: 0x5F0C2F0
	public CameraControllerManager GetCameraControllerManager() { }

	// RVA: 0x5F0C348 Offset: 0x5F0C348 VA: 0x5F0C348
	public void RegisterRepEntity(ReplicationEntity entity) { }

	// RVA: 0x5F0C464 Offset: 0x5F0C464 VA: 0x5F0C464
	public void UnRegisterRepEntity(ReplicationEntity entity) { }

	// RVA: 0x5F0C5F4 Offset: 0x5F0C5F4 VA: 0x5F0C5F4
	public ReplicationEntity GetRepEntity(uint id) { }

	// RVA: 0x5F0C6B8 Offset: 0x5F0C6B8 VA: 0x5F0C6B8
	public void RegisterLRepEntity(LReplicationEntity entity) { }

	// RVA: 0x5F0C7D4 Offset: 0x5F0C7D4 VA: 0x5F0C7D4
	public void UnRegisterLRepEntity(LReplicationEntity entity) { }

	// RVA: 0x5F0C8D8 Offset: 0x5F0C8D8 VA: 0x5F0C8D8
	public LReplicationEntity GetLRepEntity(uint id) { }

	// RVA: 0x5F0C99C Offset: 0x5F0C99C VA: 0x5F0C99C
	public void OnSyncReplicationData(FastBinaryReader reader) { }

	// RVA: 0x5F0CA9C Offset: 0x5F0CA9C VA: 0x5F0CA9C
	public bool IsDragonTaskWin() { }

	// RVA: 0x5F0CAF4 Offset: 0x5F0CAF4 VA: 0x5F0CAF4
	public JOEBAHDFFLK GetCurDragonTaskPhase() { }

	// RVA: 0x5F0CB4C Offset: 0x5F0CB4C VA: 0x5F0CB4C
	public bool IsInDragonTaskPhase() { }

	// RVA: 0x5F0CBAC Offset: 0x5F0CBAC VA: 0x5F0CBAC
	public bool IsInDragonTaskFight() { }

	// RVA: 0x5F0CC0C Offset: 0x5F0CC0C VA: 0x5F0CC0C Slot: 77
	protected virtual void OnAlivePlayerCountChanged(byte oldValue, byte newValue) { }

	// RVA: 0x5F0CCC8 Offset: 0x5F0CCC8 VA: 0x5F0CCC8 Slot: 78
	public virtual byte GetReviveZoneRemainCount() { }

	// RVA: 0x5F0CD1C Offset: 0x5F0CD1C VA: 0x5F0CD1C Slot: 79
	public virtual uint GetNormalAirdropDropTime() { }

	[IteratorStateMachine]
	// RVA: 0x5F0CD70 Offset: 0x5F0CD70 VA: 0x5F0CD70
	public IEnumerable<KeyValuePair<byte, uint>> GetSafeZoneShrinkTimes() { }

	// RVA: 0x5F0CE60 Offset: 0x5F0CE60 VA: 0x5F0CE60
	public void UpdateSafeZoneShrinkTimes(List<DKDAPHLDONC> times) { }

	// RVA: 0x5F0D0C8 Offset: 0x5F0D0C8 VA: 0x5F0D0C8 Slot: 80
	public virtual uint GetTreasuryOpenTime() { }

	// RVA: 0x5F0D1C4 Offset: 0x5F0D1C4 VA: 0x5F0D1C4 Slot: 81
	public virtual uint GetMultiLockAirdropDropTime() { }

	// RVA: 0x5F0D218 Offset: 0x5F0D218 VA: 0x5F0D218 Slot: 82
	public virtual uint GetEnergyDeviceShowTime() { }

	// RVA: 0x5F0D26C Offset: 0x5F0D26C VA: 0x5F0D26C Slot: 83
	public virtual uint GetPlayerMeteoriteAirdropDropTime() { }

	// RVA: 0x5F0D2C0 Offset: 0x5F0D2C0 VA: 0x5F0D2C0 Slot: 84
	public virtual uint GetBigEventOpenTime() { }

	// RVA: 0x5F0D3BC Offset: 0x5F0D3BC VA: 0x5F0D3BC Slot: 85
	public virtual bool IsCache3pIcewallEnabled(Player Owner) { }

	// RVA: 0x5F0D418 Offset: 0x5F0D418 VA: 0x5F0D418
	protected void TryInitPlayerOutlineRes(bool EnableShowPlayerOutline, bool EnableShowTeamOutline) { }

	// RVA: 0x5F0DA18 Offset: 0x5F0DA18 VA: 0x5F0DA18
	public bool ShowPlayerOutline() { }

	// RVA: 0x5F0DB60 Offset: 0x5F0DB60 VA: 0x5F0DB60
	public bool ShowTeamOutline() { }

	// RVA: 0x5F0DCA8 Offset: 0x5F0DCA8 VA: 0x5F0DCA8
	protected void AddUmaDC() { }

	// RVA: 0x5F0E034 Offset: 0x5F0E034 VA: 0x5F0E034
	public void ReleaseUmaDc() { }

	// RVA: 0x5F0E134 Offset: 0x5F0E134 VA: 0x5F0E134
	public void EnsureUmaDc() { }

	// RVA: 0x5F0E1FC Offset: 0x5F0E1FC VA: 0x5F0E1FC
	public void OnRequestQuitMatchRes(MIPMPNIHOFF msg) { }

	// RVA: 0x5F0E2DC Offset: 0x5F0E2DC VA: 0x5F0E2DC
	public bool IsLocalPlayerAlive() { }

	// RVA: 0x5F0E3F8 Offset: 0x5F0E3F8 VA: 0x5F0E3F8
	public bool IsLocalPlayerPendingRevive() { }

	// RVA: 0x5F0E538 Offset: 0x5F0E538 VA: 0x5F0E538
	public bool IsLocalObserverFinishedMatch() { }

	// RVA: 0x5F0E814 Offset: 0x5F0E814 VA: 0x5F0E814
	public bool IsLocalPlayerFinishedMatch() { }

	// RVA: 0x5F0E984 Offset: 0x5F0E984 VA: 0x5F0E984
	public void EndObserver(bool needLog = true) { }

	// RVA: 0x5F0EAA0 Offset: 0x5F0EAA0 VA: 0x5F0EAA0
	public void SendQuitRequest(EQuitGameReason reason = 0) { }

	// RVA: 0x5F0ECC4 Offset: 0x5F0ECC4 VA: 0x5F0ECC4 Slot: 86
	public virtual void SendQuitFakeBotRequest() { }

	// RVA: 0x5F0ED18 Offset: 0x5F0ED18 VA: 0x5F0ED18
	public void RequestShowMatchResult() { }

	// RVA: 0x5F0EDFC Offset: 0x5F0EDFC VA: 0x5F0EDFC
	public void RoomSpectatorRequestQuitMatch() { }

	// RVA: 0x5F0F004 Offset: 0x5F0F004 VA: 0x5F0F004
	public void FriendObserverRequestQuitMatch() { }

	// RVA: 0x5F0F088 Offset: 0x5F0F088 VA: 0x5F0F088
	public void RequestQuitMatch(EQuitGameReason reason = 0) { }

	// RVA: 0x5F0F5F8 Offset: 0x5F0F5F8 VA: 0x5F0F5F8 Slot: 87
	protected virtual bool IsQuitMatchReturnToLobby() { }

	// RVA: 0x5F0F650 Offset: 0x5F0F650 VA: 0x5F0F650 Slot: 88
	public virtual void OnQuitMatchToLobby() { }

	// RVA: 0x5F0F854 Offset: 0x5F0F854 VA: 0x5F0F854 Slot: 45
	public override bool ShouldClearPreloadAssets(Type nextGameType) { }

	// RVA: 0x5F0F990 Offset: 0x5F0F990 VA: 0x5F0F990
	protected ResourceID[] GetPreloadResourceIDByGameMode() { }

	// RVA: 0x5F0FBA4 Offset: 0x5F0FBA4 VA: 0x5F0FBA4
	protected ResourceID[] GetPreloadPlayerAnimatorsResourceID() { }

	// RVA: 0x5F0FD2C Offset: 0x5F0FD2C VA: 0x5F0FD2C
	protected void FilterUnUsedItemRes(ResourceID[] res, ref List<ResourceID> ret) { }

	// RVA: 0x5F0FF1C Offset: 0x5F0FF1C VA: 0x5F0FF1C
	private void AddSafeZoneDisplayPreloadResources(List<ResourceID> resources) { }

	// RVA: 0x5F10300 Offset: 0x5F10300 VA: 0x5F10300 Slot: 89
	protected virtual uint GetPreloadResourceGameMode() { }

	// RVA: 0x5F0FAC0 Offset: 0x5F0FAC0 VA: 0x5F0FAC0
	protected static int GetMemLevelForPreload() { }

	// RVA: 0x5F103A0 Offset: 0x5F103A0 VA: 0x5F103A0 Slot: 25
	public override ResourceID[] GetPreloadResourceIDSeq() { }

	// RVA: 0x5F10650 Offset: 0x5F10650 VA: 0x5F10650 Slot: 26
	public override ResourceID[] GetPreloadResourceID() { }

	// RVA: 0x5F108D4 Offset: 0x5F108D4 VA: 0x5F108D4
	protected void UnloadUnUsedItemResource() { }

	// RVA: 0x5F10A98 Offset: 0x5F10A98 VA: 0x5F10A98 Slot: 90
	public virtual bool NeedPoolInstantRes() { }

	// RVA: 0x5F08460 Offset: 0x5F08460 VA: 0x5F08460
	protected void PrePoolInstantRes() { }

	// RVA: 0x5F10B30 Offset: 0x5F10B30 VA: 0x5F10B30
	public InGameCutsceneManager GetInGameCutsceneManager() { }

	// RVA: 0x5F10B88 Offset: 0x5F10B88 VA: 0x5F10B88
	public void RegisterInGameCutsceneManager(InGameCutsceneManager manager) { }

	// RVA: 0x5F10BF0 Offset: 0x5F10BF0 VA: 0x5F10BF0 Slot: 16
	protected override void OnInputUpdate() { }

	// RVA: 0x5F10C80 Offset: 0x5F10C80 VA: 0x5F10C80 Slot: 91
	public virtual Player CreatePlayer(Transform container, ulong userID, ulong serviceGroupID, HMGPJFPFGNN playerID, bool isAI = false, object syncInfo) { }

	// RVA: 0x5F10DC0 Offset: 0x5F10DC0 VA: 0x5F10DC0 Slot: 92
	public virtual void OnAddPlayer(Player p) { }

	// RVA: 0x5F10E1C Offset: 0x5F10E1C VA: 0x5F10E1C Slot: 93
	public virtual void OnDelPlayer(Player p) { }

	// RVA: 0x5F10E78 Offset: 0x5F10E78 VA: 0x5F10E78 Slot: 94
	public virtual bool IsAimingEnemyInGameMode(bool isAimingEnemy, ONIFEDDFOOH player, FDAJGPHKDCE aimTarget) { }

	// RVA: 0x5F10EF4 Offset: 0x5F10EF4 VA: 0x5F10EF4 Slot: 95
	public virtual bool IsGameAllowFlight() { }

	// RVA: 0x5F10F48 Offset: 0x5F10F48 VA: 0x5F10F48 Slot: 96
	public virtual bool IsGameShowAllFlight() { }

	// RVA: 0x5F10F9C Offset: 0x5F10F9C VA: 0x5F10F9C Slot: 97
	public virtual bool IsFriendFire(Player attacker, FDAJGPHKDCE victim, bool friendDmgEnable, JLKLCBKGBAO weaponData) { }

	// RVA: 0x5F11350 Offset: 0x5F11350 VA: 0x5F11350 Slot: 98
	public virtual bool CanTakeDamage(Player attacker, FDAJGPHKDCE victim, JLKLCBKGBAO weaponData) { }

	// RVA: 0x5F113CC Offset: 0x5F113CC VA: 0x5F113CC
	protected void OnSoundEffectChanged() { }

	// RVA: 0x5F114A4 Offset: 0x5F114A4 VA: 0x5F114A4
	public void AddBrokenBehaviorMsg(FNDMIONOLJH msg) { }

	// RVA: 0x5F116A0 Offset: 0x5F116A0 VA: 0x5F116A0
	private void SetPendingBrokenBehaviorMsgList(FNDMIONOLJH msg) { }

	// RVA: 0x5F118C4 Offset: 0x5F118C4 VA: 0x5F118C4
	public bool HasPendingBrokenBehaviorMsg() { }

	// RVA: 0x5F1194C Offset: 0x5F1194C VA: 0x5F1194C
	public bool HasPendingBrokenBehaviorMsgDirectShow() { }

	// RVA: 0x5F11A80 Offset: 0x5F11A80 VA: 0x5F11A80
	public FNDMIONOLJH GetBrokenBehaviorMsg() { }

	// RVA: 0x5F11B34 Offset: 0x5F11B34 VA: 0x5F11B34
	public void RemoveOneBrokenBehaviorMsg() { }

	// RVA: 0x5F1181C Offset: 0x5F1181C VA: 0x5F1181C
	public void ClearPendingBrokenBehaviorMsg() { }

	// RVA: 0x5F11BE4 Offset: 0x5F11BE4 VA: 0x5F11BE4
	protected void ClearRuntimeStateForNewMatch() { }

	[IDTag(1)]
	// RVA: 0x5F11D50 Offset: 0x5F11D50 VA: 0x5F11D50 Slot: 99
	public virtual bool IsSameTeam(Player p1, Player p2) { }

	[IDTag(0)]
	// RVA: 0x5F11EF4 Offset: 0x5F11EF4 VA: 0x5F11EF4 Slot: 100
	public virtual bool IsSameTeam(HMGPJFPFGNN p1, HMGPJFPFGNN p2) { }

	// RVA: 0x5F11FF0 Offset: 0x5F11FF0 VA: 0x5F11FF0 Slot: 101
	public virtual bool CanSwitchWeapon(Player player) { }

	// RVA: 0x5F12050 Offset: 0x5F12050 VA: 0x5F12050 Slot: 102
	public virtual bool CanFire(Player player) { }

	// RVA: 0x5F120B0 Offset: 0x5F120B0 VA: 0x5F120B0 Slot: 103
	public virtual bool NeedUGCUpdateMiniMap() { }

	// RVA: 0x5F12108 Offset: 0x5F12108 VA: 0x5F12108 Slot: 104
	public virtual bool NeedSaveUGCDataToLocal() { }

	// RVA: 0x5F1215C Offset: 0x5F1215C VA: 0x5F1215C Slot: 105
	public virtual bool OnUGCHandleCanWeaponHitEntity(string ugcEntityID) { }

	// RVA: 0x5F121BC Offset: 0x5F121BC VA: 0x5F121BC Slot: 106
	public virtual bool CanFreeQuit() { }

	// RVA: 0x5F122F0 Offset: 0x5F122F0 VA: 0x5F122F0 Slot: 107
	public virtual bool QuitWithoutRequest() { }

	// RVA: 0x5F12344 Offset: 0x5F12344 VA: 0x5F12344 Slot: 108
	public virtual bool NeedClientSetOnBoard() { }

	// RVA: 0x5F12398 Offset: 0x5F12398 VA: 0x5F12398 Slot: 109
	public virtual bool GetOverrideUnlimitedAmmoSetting() { }

	// RVA: 0x5F123EC Offset: 0x5F123EC VA: 0x5F123EC Slot: 110
	public virtual bool EnableUGCVehicleProperty() { }

	// RVA: 0x5F12444 Offset: 0x5F12444 VA: 0x5F12444 Slot: 111
	public virtual bool CanPlayerGetOnVehicle() { }

	// RVA: 0x5F1249C Offset: 0x5F1249C VA: 0x5F1249C Slot: 112
	public virtual bool IsTeamAceKillNotificationOpen() { }

	// RVA: 0x5F124F0 Offset: 0x5F124F0 VA: 0x5F124F0 Slot: 113
	public virtual KEDKIJEOFDE CurrentLvlAbilityModule() { }

	// RVA: 0x5F12548 Offset: 0x5F12548 VA: 0x5F12548
	public IBCOBHADIHK GetLowGravityAreaManager() { }

	// RVA: 0x5F12600 Offset: 0x5F12600 VA: 0x5F12600
	public LEIHIHJGLLC GetHealRobotXRayManager() { }

	// RVA: 0x5F126B8 Offset: 0x5F126B8 VA: 0x5F126B8
	public MMJHBGCMEFI GetSpeedScaleGroupInfo() { }

	// RVA: 0x5F12770 Offset: 0x5F12770 VA: 0x5F12770 Slot: 114
	public virtual bool CanActiveSkillTakeEffect(HMGPJFPFGNN playerID, OOADMBAGAPO activeSkill, out string errKey) { }

	// RVA: 0x5F0F4C4 Offset: 0x5F0F4C4 VA: 0x5F0F4C4
	private bool IsUGCDebugGame() { }

	// RVA: 0x5F12850 Offset: 0x5F12850 VA: 0x5F12850
	public void TryAddSquareDancingPlayerList(HMGPJFPFGNN playerId) { }

	// RVA: 0x5F12A64 Offset: 0x5F12A64 VA: 0x5F12A64
	public void TryRemoveSquareDancingPlayerInList(HMGPJFPFGNN playerId) { }

	// RVA: 0x5F12B38 Offset: 0x5F12B38 VA: 0x5F12B38
	public Player GetNearestSqaureDancingPlayer(uint emoteID, Vector3 pos) { }

	// RVA: 0x5F12EE4 Offset: 0x5F12EE4 VA: 0x5F12EE4
	public void RegisterSquareDancingEmote(uint emoteID) { }

	// RVA: 0x5F13018 Offset: 0x5F13018 VA: 0x5F13018
	public bool IsSquareDancingEmote(uint emoteID) { }

	// RVA: 0x5F130C8 Offset: 0x5F130C8 VA: 0x5F130C8
	public void RegisterSquareDancingTrigger(ClientSquareDancingTrigger dancingTrigger) { }

	// RVA: 0x5F13254 Offset: 0x5F13254 VA: 0x5F13254
	public ClientSquareDancingTrigger TryGetSquareDancingTrigger(uint uid) { }

	// RVA: 0x5F13318 Offset: 0x5F13318 VA: 0x5F13318
	public void RegisterMusicBox(LevelMusicBox musicBox) { }

	// RVA: 0x5F134A4 Offset: 0x5F134A4 VA: 0x5F134A4
	public LevelMusicBox TryGetLevelMusicBox(uint uid) { }

	// RVA: 0x5F13568 Offset: 0x5F13568 VA: 0x5F13568
	public void LoadSlideCsvConfig() { }

	// RVA: 0x5F1378C Offset: 0x5F1378C VA: 0x5F1378C
	public void AddArcGenerator(ArcGenerator arc) { }

	// RVA: 0x5F13924 Offset: 0x5F13924 VA: 0x5F13924
	public ArcGenerator FindArcGenerator(int groupID, int number) { }

	// RVA: 0x5F13A3C Offset: 0x5F13A3C VA: 0x5F13A3C
	public void AddSlideDoorManager(SlideDoorManager door) { }

	// RVA: 0x5F13C94 Offset: 0x5F13C94 VA: 0x5F13C94
	public List<SlideDoorManager> FindSlideDoorManager(uint groupID) { }

	// RVA: 0x5F13D54 Offset: 0x5F13D54 VA: 0x5F13D54
	public bool HasEnemyNearby(uint groupID) { }

	// RVA: 0x5F13E14 Offset: 0x5F13E14 VA: 0x5F13E14
	public void UpdateSlideEnemyInfo(uint groupID, bool hasEnemy) { }

	// RVA: 0x5F13EC4 Offset: 0x5F13EC4 VA: 0x5F13EC4
	public bool IsEnterSlideScanArea(uint groupID) { }

	// RVA: 0x5F13F84 Offset: 0x5F13F84 VA: 0x5F13F84
	public void UpdateSlideScanAreaInfo(uint groupID, bool isEnter) { }

	// RVA: 0x5F14034 Offset: 0x5F14034 VA: 0x5F14034
	public void ClearSlideScanAreaInfo() { }

	// RVA: 0x5F140C0 Offset: 0x5F140C0 VA: 0x5F140C0
	public bool CheckCanCallVehicle(Vector3 position, Quaternion rotation, int vehicleID, uint traceFlag) { }

	// RVA: 0x5F142D0 Offset: 0x5F142D0 VA: 0x5F142D0 Slot: 115
	public virtual float ReconnectTime() { }

	// RVA: 0x5F14328 Offset: 0x5F14328 VA: 0x5F14328
	public HMGPJFPFGNN get_PendingSuperEmotePlayerId() { }

	// RVA: 0x5F14398 Offset: 0x5F14398 VA: 0x5F14398
	public void set_PendingSuperEmotePlayerId(HMGPJFPFGNN value) { }

	// RVA: 0x5F14428 Offset: 0x5F14428 VA: 0x5F14428
	public HMGPJFPFGNN get_PlayingSuperEmotePlayerId() { }

	// RVA: 0x5F14494 Offset: 0x5F14494 VA: 0x5F14494
	public void set_PlayingSuperEmotePlayerId(HMGPJFPFGNN value) { }

	// RVA: 0x5F14520 Offset: 0x5F14520 VA: 0x5F14520
	public List<HMGPJFPFGNN> get_SuperEmotePlayerIDs() { }

	// RVA: 0x5F14578 Offset: 0x5F14578 VA: 0x5F14578
	public void TryAddSuperEmotePlayer(HMGPJFPFGNN playerId) { }

	// RVA: 0x5F1478C Offset: 0x5F1478C VA: 0x5F1478C
	public void TryRemoveSuperEmotePlayer(HMGPJFPFGNN playerId) { }

	// RVA: 0x5F14860 Offset: 0x5F14860 VA: 0x5F14860
	public ALLDCEGMMDK get_RMDManager() { }

	// RVA: 0x5F1492C Offset: 0x5F1492C VA: 0x5F1492C
	public void HandleRMDClock(int playBellTime, int checkDistance) { }

	// RVA: 0x5F149B4 Offset: 0x5F149B4 VA: 0x5F149B4
	public void HandleCreateSnackBars(bool eventOpen, bool isDestroy, bool syncMapIcons, List<MDINLCCGIBB> snackbars) { }

	// RVA: 0x5F14F68 Offset: 0x5F14F68 VA: 0x5F14F68
	protected void TryInitAIECAManager(string personaID) { }

	// RVA: 0x5F15038 Offset: 0x5F15038 VA: 0x5F15038 Slot: 116
	public virtual void AfterJoinMatchFinish() { }

	// RVA: 0x5F15310 Offset: 0x5F15310 VA: 0x5F15310
	private static FFGNJPAAOII LoadGameTickModuleWithType(KIILNPPEBHG moduleType) { }

	// RVA: 0x5F1582C Offset: 0x5F1582C VA: 0x5F1582C
	protected void PrepareLoadedTickModules(List<KIILNPPEBHG> loadedModules) { }

	// RVA: 0x5F150E8 Offset: 0x5F150E8 VA: 0x5F150E8
	private void NotifyTickModulesPreloadAfterJoinRoomFinished() { }

	// RVA: 0x5F0AAD8 Offset: 0x5F0AAD8 VA: 0x5F0AAD8
	private void NotifyTickModulesCleanupForInGameReload() { }

	// RVA: 0x5F0AEC0 Offset: 0x5F0AEC0 VA: 0x5F0AEC0
	private void TickGameModules(float gameTime, float deltaTime) { }

	// RVA: 0x5F15D64 Offset: 0x5F15D64 VA: 0x5F15D64
	public void RequestForceSyncMotionPlatform() { }

	// RVA: 0x5F15E2C Offset: 0x5F15E2C VA: 0x5F15E2C
	public void SyncMotionPlatformState(MKLCEPODAAG msg) { }

	// RVA: 0x5F1621C Offset: 0x5F1621C VA: 0x5F1621C
	protected void PreLoadFontTextute() { }

	// RVA: 0x5F1705C Offset: 0x5F1705C VA: 0x5F1705C
	private void OnFontTextureResize(Font font) { }

	// RVA: 0x5F17364 Offset: 0x5F17364 VA: 0x5F17364
	private void OnFontTextureClear(Font font) { }

	// RVA: 0x5F16800 Offset: 0x5F16800 VA: 0x5F16800
	private void ResizePushCharactorsToFont() { }

	// RVA: 0x5F16AEC Offset: 0x5F16AEC VA: 0x5F16AEC
	private void ClearPushCharactorsToFont() { }

	// RVA: 0x5F17500 Offset: 0x5F17500 VA: 0x5F17500
	public static void SetAllowJankOptFrameDelay(bool allow) { }

	// RVA: 0x5F175EC Offset: 0x5F175EC VA: 0x5F175EC
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x5F17988 Offset: 0x5F17988 VA: 0x5F17988
	private void <RoomSpectatorRequestQuitMatch>b__158_0() { }

	[CompilerGenerated]
	// RVA: 0x5F179BC Offset: 0x5F179BC VA: 0x5F179BC
	private void <RequestQuitMatch>b__160_0() { }

	// RVA: 0x5F179F0 Offset: 0x5F179F0 VA: 0x5F179F0
	public void <>iFixBaseProxy_OnFixedUpdate() { }

	// RVA: 0x5F179F8 Offset: 0x5F179F8 VA: 0x5F179F8
	public bool <>iFixBaseProxy_NotUsingAB() { }

	// RVA: 0x5F17A00 Offset: 0x5F17A00 VA: 0x5F17A00
	public void <>iFixBaseProxy_SetSceneABInfo(AssetBundle P0, bool P1, string P2, string P3) { }

	// RVA: 0x5F17A08 Offset: 0x5F17A08 VA: 0x5F17A08
	public void <>iFixBaseProxy_SetScenePatchABInfo(Dictionary<int, List<KFIECICGKAP>> P0) { }

	// RVA: 0x5F17A10 Offset: 0x5F17A10 VA: 0x5F17A10
	public string <>iFixBaseProxy_GetSceneStreamABPath() { }

	// RVA: 0x5F17A18 Offset: 0x5F17A18 VA: 0x5F17A18
	public string <>iFixBaseProxy_GetSceneABPath() { }

	// RVA: 0x5F17A64 Offset: 0x5F17A64 VA: 0x5F17A64
	public AssetBundle <>iFixBaseProxy_GetStreamSceneAB() { }

	// RVA: 0x5F17A6C Offset: 0x5F17A6C VA: 0x5F17A6C
	public Dictionary<int, List<KFIECICGKAP>> <>iFixBaseProxy_GetStreamScenePatchAB() { }

	// RVA: 0x5F17A74 Offset: 0x5F17A74 VA: 0x5F17A74
	public byte[] <>iFixBaseProxy_GetStreamSceneABTexRefInfo() { }

	// RVA: 0x5F17A7C Offset: 0x5F17A7C VA: 0x5F17A7C
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x5F17A84 Offset: 0x5F17A84 VA: 0x5F17A84
	public void <>iFixBaseProxy_OnSceneLoaded() { }

	// RVA: 0x5F17A8C Offset: 0x5F17A8C VA: 0x5F17A8C
	public void <>iFixBaseProxy_OnUnInit() { }

	// RVA: 0x5F17A94 Offset: 0x5F17A94 VA: 0x5F17A94
	public void <>iFixBaseProxy_OnLateUpdate() { }

	// RVA: 0x5F17A9C Offset: 0x5F17A9C VA: 0x5F17A9C
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x5F17AA4 Offset: 0x5F17AA4 VA: 0x5F17AA4
	public void <>iFixBaseProxy_OnInitWithInGameReload() { }

	// RVA: 0x5F17AAC Offset: 0x5F17AAC VA: 0x5F17AAC
	public void <>iFixBaseProxy_OnUnInitWithInGameReload() { }

	// RVA: 0x5F17AB4 Offset: 0x5F17AB4 VA: 0x5F17AB4
	public void <>iFixBaseProxy_OnUpdate() { }

	// RVA: 0x5F17ABC Offset: 0x5F17ABC VA: 0x5F17ABC
	public bool <>iFixBaseProxy_ShouldClearPreloadAssets(Type P0) { }

	// RVA: 0x5F17AC4 Offset: 0x5F17AC4 VA: 0x5F17AC4
	public ResourceID[] <>iFixBaseProxy_GetPreloadResourceIDSeq() { }

	// RVA: 0x5F17ACC Offset: 0x5F17ACC VA: 0x5F17ACC
	public ResourceID[] <>iFixBaseProxy_GetPreloadResourceID() { }

	// RVA: 0x5F17AD4 Offset: 0x5F17AD4 VA: 0x5F17AD4
	public void <>iFixBaseProxy_OnInputUpdate() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13535
{

	// Fields
	public static readonly MatchGame.<>c <>9; // 0x0
	public static Action <>9__104_1; // 0x8

	// Methods

	// RVA: 0x5F17ADC Offset: 0x5F17ADC VA: 0x5F17ADC
	private static void .cctor() { }

	// RVA: 0x5F17B40 Offset: 0x5F17B40 VA: 0x5F17B40
	public void .ctor() { }

	// RVA: 0x5F17B48 Offset: 0x5F17B48 VA: 0x5F17B48
	internal void <OnReturnToLobby>b__104_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_0 // TypeDefIndex: 13536
{

	// Fields
	public bool needGoto3DLobby; // 0x10
	public bool beforeRetunrIsInSocialAreaGameRoom; // 0x11
	public MatchGame <>4__this; // 0x18

	// Methods

	// RVA: 0x5F0B950 Offset: 0x5F0B950 VA: 0x5F0B950
	public void .ctor() { }

	// RVA: 0x5F17BEC Offset: 0x5F17BEC VA: 0x5F17BEC
	internal void <OnReturnToLobby>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetSafeZoneShrinkTimes>d__135 : IEnumerable<KeyValuePair<byte, uint>>, IEnumerable, IEnumerator<KeyValuePair<byte, uint>>, IEnumerator, IDisposable // TypeDefIndex: 13537
{

	// Fields
	private int <>1__state; // 0x10
	private KeyValuePair<byte, uint> <>2__current; // 0x14
	private int <>l__initialThreadId; // 0x1C
	public MatchGame <>4__this; // 0x20
	private Dictionary.Enumerator<byte, uint> <>7__wrap1; // 0x28

	// Properties
	private KeyValuePair<byte, uint> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.Byte,System.UInt32>>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5F0CE28 Offset: 0x5F0CE28 VA: 0x5F0CE28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5F181B4 Offset: 0x5F181B4 VA: 0x5F181B4 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5F1822C Offset: 0x5F1822C VA: 0x5F1822C Slot: 8
	private bool MoveNext() { }

	// RVA: 0x5F183FC Offset: 0x5F183FC VA: 0x5F183FC
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x5F1848C Offset: 0x5F1848C VA: 0x5F1848C Slot: 6
	private KeyValuePair<byte, uint> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.Byte,System.UInt32>>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5F18494 Offset: 0x5F18494 VA: 0x5F18494 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5F184D4 Offset: 0x5F184D4 VA: 0x5F184D4 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5F1853C Offset: 0x5F1853C VA: 0x5F1853C Slot: 4
	private IEnumerator<KeyValuePair<byte, uint>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.Byte,System.UInt32>>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x5F185F0 Offset: 0x5F185F0 VA: 0x5F185F0 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
