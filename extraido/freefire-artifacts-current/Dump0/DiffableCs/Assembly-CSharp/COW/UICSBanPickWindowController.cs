// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSBanPickWindowController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 16324
{

	// Fields
	private ECSBPPhase m_BPStatus; // 0x124
	private UICSBanPickWindowView m_View; // 0x128
	private Coroutine m_CreatePlayerItemCoroutine; // 0x130
	private List<UICSBanPickPlayerItemController> m_LeftPlayerItemList; // 0x138
	private List<UICSBanPickPlayerItemRightController> m_RightPlayerItemList; // 0x140
	private UICSBanPickSkillItemController m_LeftBanSkillItem; // 0x148
	private UICSBanPickSkillItemController m_RightBanSkillItem; // 0x150
	private int m_PerTeamPlayerCount; // 0x158
	private bool m_IsObserver; // 0x15C
	private Dictionary<ulong, UICSBanPickPlayerItemController> m_PlayerItemMap; // 0x160
	private float STAGE_CHANGE_TIME; // 0x168
	protected uint m_DelaySwitchID; // 0x16C
	protected uint m_StageCoolDownID; // 0x170
	protected uint m_PhaseChangeAnimationID; // 0x174
	private ulong m_StageEndTime; // 0x178
	private List<UICSBanPickSkillItemData> m_MiddleSkillItemList; // 0x180
	private List<uint> m_MiddleSkillItemSkillIDs; // 0x188
	private uint m_CurrentTag; // 0x190
	private UIModelLoadout m_ModelLoadout; // 0x198
	private UIModelBanPick m_ModelBanPick; // 0x1A0
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x1A8
	private UIModelAvatar m_ModelAvatar; // 0x1B0
	private CSBPContext m_Context; // 0x1B8
	private UIModelCustomRoom m_ModelCustomRoom; // 0x1C0
	private EGameVoiceListenMode m_VoiceBeforeEnterMicMode; // 0x1C8
	private EGameVoiceListenMode m_VoiceBeforeEnterSpeakerMode; // 0x1CC
	private EGameVoiceListenMode m_RoomMicModeBeforeEnter; // 0x1D0
	private EGameVoiceListenMode m_RoomSpeakerModeBeforeEnter; // 0x1D4
	private List<string> m_VoiceMuteBeforeEnter; // 0x1D8
	private bool m_IsBPVoiceEnabled; // 0x1E0
	private uint m_BanSkillID; // 0x1E4
	private uint m_PrePickSkillID; // 0x1E8
	private uint m_LockedSkillID; // 0x1EC
	private bool m_IsLocked; // 0x1F0
	private float m_HelpPickAnswerTimeEnd; // 0x1F4
	protected uint m_DelayHelpPickAnswerID; // 0x1F8
	private bool m_IsRequestHelpPick; // 0x1FC
	private bool m_IsRequestChangeSkill; // 0x1FD
	private ulong m_RequestChangeSkillTargetPlayerId; // 0x200
	private uint m_RequestChangeSkillSkillID; // 0x208
	private uint m_CurrentSkillID; // 0x20C
	private bool m_IsReconnected; // 0x210
	private List<ulong> m_InExchangeTeammate; // 0x218
	private RoomBPPhaseInfo m_ReconnectPhaseInfo; // 0x220
	protected UICSBanPickCountDownController m_CountDownController; // 0x228
	private UICSBanPickPresetSideController m_PresetSideController; // 0x230
	private GameObject m_GoMixCamera; // 0x238
	private UIMaleAvatar m_Avatar; // 0x240
	private const float MiddlePixel = 0.15;
	private Vector3 m_AvatarMidPos; // 0x248
	private UICSBanPickPlayerItemController m_ChangeBubblePlayerItem; // 0x258
	private bool m_IsPlayedPickVoice; // 0x260
	private const string ANIMATION_OUT_NAME = "UIFX_UICSBanPickWindow_PhaseChange_Close";
	private const string ANIMATION_TOP_IN_NAME = "UIFX_UICSBanPickWindow_Top_Saoguang";
	private float m_AnimationOutTime; // 0x264

	// Methods

	// RVA: 0x1D27E74 Offset: 0x1D27E74 VA: 0x1D27E74
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D27F20 Offset: 0x1D27F20 VA: 0x1D27F20 Slot: 75
	public override bool IgnoreEsc() { }

	// RVA: 0x1D27F78 Offset: 0x1D27F78 VA: 0x1D27F78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D29F68 Offset: 0x1D29F68 VA: 0x1D29F68 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1D2A278 Offset: 0x1D2A278 VA: 0x1D2A278 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1D2A4A8 Offset: 0x1D2A4A8 VA: 0x1D2A4A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D2AA30 Offset: 0x1D2AA30 VA: 0x1D2AA30 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x1D2AA88 Offset: 0x1D2AA88 VA: 0x1D2AA88 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D2AB10 Offset: 0x1D2AB10 VA: 0x1D2AB10 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D30740 Offset: 0x1D30740 VA: 0x1D30740 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1D30818 Offset: 0x1D30818 VA: 0x1D30818 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1D296EC Offset: 0x1D296EC VA: 0x1D296EC
	public void SetPerTeamPlayerCount() { }

	// RVA: 0x1D2A200 Offset: 0x1D2A200 VA: 0x1D2A200
	private void CreatePlayerItem() { }

	[IteratorStateMachine]
	// RVA: 0x1D30880 Offset: 0x1D30880 VA: 0x1D30880
	private IEnumerator CreatePlayerItemCoroutine() { }

	// RVA: 0x1D278D0 Offset: 0x1D278D0 VA: 0x1D278D0
	public void OnSkillItemSelect(uint skillID) { }

	// RVA: 0x1D2B56C Offset: 0x1D2B56C VA: 0x1D2B56C
	private void RefreshPlayerSelectSkill(ulong playerId, uint skillID) { }

	// RVA: 0x1D28D84 Offset: 0x1D28D84 VA: 0x1D28D84
	public void SetBPStatus(ECSBPPhase status) { }

	// RVA: 0x1D3118C Offset: 0x1D3118C VA: 0x1D3118C
	private void PlayPhaseChangeAnimation() { }

	// RVA: 0x1D309AC Offset: 0x1D309AC VA: 0x1D309AC
	private void PlayStageChangeAnimation() { }

	// RVA: 0x1D312EC Offset: 0x1D312EC VA: 0x1D312EC
	private void StageCoolDown() { }

	// RVA: 0x1D2DC94 Offset: 0x1D2DC94 VA: 0x1D2DC94
	private void RefreshMiddleSkillList() { }

	// RVA: 0x1D30ACC Offset: 0x1D30ACC VA: 0x1D30ACC
	private void HideMiddleSkillList() { }

	// RVA: 0x1D31B6C Offset: 0x1D31B6C VA: 0x1D31B6C
	private void OnTypeSelected(uint popMenuType) { }

	// RVA: 0x1D31920 Offset: 0x1D31920 VA: 0x1D31920
	private void RefreshMiddleSkillItem() { }

	// RVA: 0x1D3252C Offset: 0x1D3252C VA: 0x1D3252C
	private void AppendAvailableSkills() { }

	// RVA: 0x1D33224 Offset: 0x1D33224 VA: 0x1D33224
	private bool IsOtherPick(uint skillId) { }

	// RVA: 0x1D32B50 Offset: 0x1D32B50 VA: 0x1D32B50
	private void AppendCloseFriendSkills() { }

	// RVA: 0x1D31BE8 Offset: 0x1D31BE8 VA: 0x1D31BE8
	private void AppendAllSkills() { }

	// RVA: 0x1D2D624 Offset: 0x1D2D624 VA: 0x1D2D624
	private void AfterStageRefreshPreSelectInfos() { }

	// RVA: 0x1D2D978 Offset: 0x1D2D978 VA: 0x1D2D978
	private void AfterStageRefreshPickedSkills() { }

	// RVA: 0x1D30B6C Offset: 0x1D30B6C VA: 0x1D30B6C
	private void ShowTopBanItem() { }

	// RVA: 0x1D30E00 Offset: 0x1D30E00 VA: 0x1D30E00
	private void ShowRightPlayerItem() { }

	// RVA: 0x1D2B6D8 Offset: 0x1D2B6D8 VA: 0x1D2B6D8
	private void OnBanPlayerChange() { }

	// RVA: 0x1D336F4 Offset: 0x1D336F4 VA: 0x1D336F4
	private void RefreshBottomBanButton() { }

	// RVA: 0x1D2BC4C Offset: 0x1D2BC4C VA: 0x1D2BC4C
	private void OnPreBanSkillChange(ulong playerId, uint skillID) { }

	// RVA: 0x1D33C50 Offset: 0x1D33C50 VA: 0x1D33C50
	private void RefreshReconnectTopBanItem() { }

	// RVA: 0x1D2BCF4 Offset: 0x1D2BCF4 VA: 0x1D2BCF4
	private void OnBanResultChange(ulong playerId) { }

	// RVA: 0x1D33FEC Offset: 0x1D33FEC VA: 0x1D33FEC
	private void OnBtnBanClick() { }

	// RVA: 0x1D338F4 Offset: 0x1D338F4 VA: 0x1D338F4
	private void RefreshTopBanItem() { }

	// RVA: 0x1D3051C Offset: 0x1D3051C VA: 0x1D3051C
	private void OnReceiveAskBan(ulong askerId, uint skillID) { }

	// RVA: 0x1D34298 Offset: 0x1D34298 VA: 0x1D34298
	private void OnBtnRequestBanClick() { }

	// RVA: 0x1D346C8 Offset: 0x1D346C8 VA: 0x1D346C8
	public void OnAgreeHelpBan(uint skillID) { }

	// RVA: 0x1D2C638 Offset: 0x1D2C638 VA: 0x1D2C638
	private void RefreshBanResult() { }

	// RVA: 0x1D34924 Offset: 0x1D34924 VA: 0x1D34924
	private void OnBtnLockClick() { }

	// RVA: 0x1D33480 Offset: 0x1D33480 VA: 0x1D33480
	private void OnLockSkill() { }

	// RVA: 0x1D28B58 Offset: 0x1D28B58 VA: 0x1D28B58
	private void InitAvatarAndCamera() { }

	// RVA: 0x1D349F8 Offset: 0x1D349F8 VA: 0x1D349F8
	private void RefreshLockSkillModel() { }

	// RVA: 0x1D2CCE0 Offset: 0x1D2CCE0 VA: 0x1D2CCE0
	private void OnPickPlayerChange() { }

	// RVA: 0x1D2E3D4 Offset: 0x1D2E3D4 VA: 0x1D2E3D4
	private void OnPickPlayerSelectChange(ulong playerId, uint skillID) { }

	// RVA: 0x1D2D200 Offset: 0x1D2D200 VA: 0x1D2D200
	private void OnNextPickPlayerChange() { }

	// RVA: 0x1D2E540 Offset: 0x1D2E540 VA: 0x1D2E540
	private void OnPlayerLockSkillChange(ulong playerId, uint skillID) { }

	// RVA: 0x1D35310 Offset: 0x1D35310 VA: 0x1D35310
	private void OnBtnRequestClick() { }

	// RVA: 0x1D2DE08 Offset: 0x1D2DE08 VA: 0x1D2DE08
	private void RefreshHelpPickBtnStatus() { }

	// RVA: 0x1D2EC0C Offset: 0x1D2EC0C VA: 0x1D2EC0C
	private void OnReciveHelpPick(ulong requestPlayerId, uint skillID, ulong answerPlayerId) { }

	// RVA: 0x1D2EE18 Offset: 0x1D2EE18 VA: 0x1D2EE18
	private void OnHelpPickAnswer(ulong requestPlayerId, bool isAccept, ulong answerPlayerId) { }

	// RVA: 0x1D2F270 Offset: 0x1D2F270 VA: 0x1D2F270
	private void OnHelpPickResult(ulong requestPlayerId, ulong answerPlayerId, List<RoomBPPlayerPickedSkill> picked_skill) { }

	// RVA: 0x1D2F7AC Offset: 0x1D2F7AC VA: 0x1D2F7AC
	private void OnPlayerPassiveSkillChange(ulong playerId, List<uint> skillIDList, uint petID, uint loadoutID) { }

	// RVA: 0x1D35760 Offset: 0x1D35760 VA: 0x1D35760
	public void OnRequestChangeSkill(ulong targetPlayerId, uint skillID) { }

	// RVA: 0x1D2F940 Offset: 0x1D2F940 VA: 0x1D2F940
	private void OnPlayerRequestChangeSkill(ulong requestPlayerId, ulong answerPlayerId, ulong answerCd) { }

	// RVA: 0x1D2FE2C Offset: 0x1D2FE2C VA: 0x1D2FE2C
	private void OnPlayerChangeSkillAnswer(ulong requestPlayerId, bool isAccept, ulong answerPlayerId) { }

	// RVA: 0x1D30114 Offset: 0x1D30114 VA: 0x1D30114
	private void OnExchangeSkillComplete(List<RoomBPPlayerPickedSkill> picked_skills, ulong requesterId, ulong receiverId) { }

	// RVA: 0x1D35D48 Offset: 0x1D35D48 VA: 0x1D35D48
	private void OnReplyExchangeSkill() { }

	// RVA: 0x1D35B34 Offset: 0x1D35B34 VA: 0x1D35B34
	private void OnAnswerExchangeSkill(ulong requesterId, ulong answerId) { }

	// RVA: 0x1D30F9C Offset: 0x1D30F9C VA: 0x1D30F9C
	private void RefreshTeammateLeftStatus() { }

	// RVA: 0x1D35F10 Offset: 0x1D35F10 VA: 0x1D35F10
	public void OnObserverClickQuitRoom() { }

	// RVA: 0x1D362C0 Offset: 0x1D362C0 VA: 0x1D362C0
	private void OnTestQuitRoom() { }

	// RVA: 0x1D359C8 Offset: 0x1D359C8 VA: 0x1D359C8
	private void RefreshChangeBubblePlayerItem(uint skillID, ulong RequestplayerID, ulong AnswerplayerID, ulong answerCd, uint targetSkillID) { }

	// RVA: 0x1D303F8 Offset: 0x1D303F8 VA: 0x1D303F8
	private void OnBPErrorCodeChange(uint errorCode) { }

	// RVA: 0x1D2A0A8 Offset: 0x1D2A0A8 VA: 0x1D2A0A8
	public void OnReconnectBPRoom(RoomBPPhaseInfo phaseInfo) { }

	// RVA: 0x1D3645C Offset: 0x1D3645C VA: 0x1D3645C
	private void RefreshReconnectPlayerUI() { }

	// RVA: 0x1D37758 Offset: 0x1D37758 VA: 0x1D37758
	private void OnLoadoutBtnClick() { }

	// RVA: 0x1D37958 Offset: 0x1D37958 VA: 0x1D37958
	private void OnPresetSideClosed() { }

	// RVA: 0x1D2A6E8 Offset: 0x1D2A6E8 VA: 0x1D2A6E8
	public bool IsPresetSideOpen() { }

	// RVA: 0x1D36378 Offset: 0x1D36378 VA: 0x1D36378
	public bool IsPresetLeftSideOpen() { }

	// RVA: 0x1D379B8 Offset: 0x1D379B8 VA: 0x1D379B8
	private bool EnableBPVoice() { }

	// RVA: 0x1D29B44 Offset: 0x1D29B44 VA: 0x1D29B44
	private void InitBPVoice() { }

	// RVA: 0x1D37C6C Offset: 0x1D37C6C VA: 0x1D37C6C
	private void ApplyBPVoiceMuteState() { }

	// RVA: 0x1D37B18 Offset: 0x1D37B18 VA: 0x1D37B18
	private void JoinBPVoiceRoom() { }

	// RVA: 0x1D37F2C Offset: 0x1D37F2C VA: 0x1D37F2C
	private void JoinBPTeamVoiceRoom() { }

	// RVA: 0x1D2A79C Offset: 0x1D2A79C VA: 0x1D2A79C
	private void CleanupBPVoice() { }

	// RVA: 0x1D37A54 Offset: 0x1D37A54 VA: 0x1D37A54
	private void SetBPVoiceBtnVisible(bool visible) { }

	// RVA: 0x1D37D74 Offset: 0x1D37D74 VA: 0x1D37D74
	private void RefreshBPVoiceBtnView() { }

	// RVA: 0x1D380F8 Offset: 0x1D380F8 VA: 0x1D380F8
	private void OnBPSpeakerBtnClick() { }

	// RVA: 0x1D383F4 Offset: 0x1D383F4 VA: 0x1D383F4
	private void OnBPMicBtnClick() { }

	// RVA: 0x1D38674 Offset: 0x1D38674 VA: 0x1D38674
	private void OnBPMicrophoneChanged(bool flag) { }

	// RVA: 0x1D382B8 Offset: 0x1D382B8 VA: 0x1D382B8
	private EGameVoiceListenMode GetBPEnabledSpeakerMode() { }

	// RVA: 0x1D38354 Offset: 0x1D38354 VA: 0x1D38354
	private EGameVoiceListenMode GetBPEnabledMicMode() { }

	// RVA: 0x1D38758 Offset: 0x1D38758 VA: 0x1D38758
	private void OnBPVoiceJoinRoom() { }

	// RVA: 0x1D387C4 Offset: 0x1D387C4 VA: 0x1D387C4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D38A68 Offset: 0x1D38A68 VA: 0x1D38A68
	private void <OnUIInit>b__57_0() { }

	[CompilerGenerated]
	// RVA: 0x1D38ADC Offset: 0x1D38ADC VA: 0x1D38ADC
	private void <OnUIInit>b__57_1() { }

	[CompilerGenerated]
	// RVA: 0x1D38B58 Offset: 0x1D38B58 VA: 0x1D38B58
	private void <OnUIInit>b__57_2() { }

	[CompilerGenerated]
	// RVA: 0x1D38BD4 Offset: 0x1D38BD4 VA: 0x1D38BD4
	private void <OnUIInit>b__57_3() { }

	[CompilerGenerated]
	// RVA: 0x1D38C50 Offset: 0x1D38C50 VA: 0x1D38C50
	private void <OnUIInit>b__57_4() { }

	[CompilerGenerated]
	// RVA: 0x1D38CCC Offset: 0x1D38CCC VA: 0x1D38CCC
	private void <SetBPStatus>b__71_0() { }

	[CompilerGenerated]
	// RVA: 0x1D38CD0 Offset: 0x1D38CD0 VA: 0x1D38CD0
	private void <PlayPhaseChangeAnimation>b__72_0() { }

	[CompilerGenerated]
	// RVA: 0x1D38E40 Offset: 0x1D38E40 VA: 0x1D38E40
	private void <PlayPhaseChangeAnimation>b__72_1() { }

	[CompilerGenerated]
	// RVA: 0x1D38E80 Offset: 0x1D38E80 VA: 0x1D38E80
	private void <PlayStageChangeAnimation>b__73_0() { }

	[CompilerGenerated]
	// RVA: 0x1D39038 Offset: 0x1D39038 VA: 0x1D39038
	private void <PlayStageChangeAnimation>b__73_1() { }

	[CompilerGenerated]
	// RVA: 0x1D39240 Offset: 0x1D39240 VA: 0x1D39240
	private void <PlayStageChangeAnimation>b__73_2() { }

	[CompilerGenerated]
	// RVA: 0x1D392E4 Offset: 0x1D392E4 VA: 0x1D392E4
	private void <OnBtnRequestBanClick>b__95_0() { }

	[CompilerGenerated]
	// RVA: 0x1D393F8 Offset: 0x1D393F8 VA: 0x1D393F8
	private void <OnBtnRequestClick>b__106_0() { }

	// RVA: 0x1D395F4 Offset: 0x1D395F4 VA: 0x1D395F4
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x1D395FC Offset: 0x1D395FC VA: 0x1D395FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D39604 Offset: 0x1D39604 VA: 0x1D39604
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1D3960C Offset: 0x1D3960C VA: 0x1D3960C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1D39614 Offset: 0x1D39614 VA: 0x1D39614
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D3961C Offset: 0x1D3961C VA: 0x1D3961C
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16320
{

	// Fields
	public static readonly UICSBanPickWindowController.<>c <>9; // 0x0
	public static Predicate<AvatarSuit> <>9__101_0; // 0x8
	public static Action <>9__119_0; // 0x10

	// Methods

	// RVA: 0x1D39624 Offset: 0x1D39624 VA: 0x1D39624
	private static void .cctor() { }

	// RVA: 0x1D39688 Offset: 0x1D39688 VA: 0x1D39688
	public void .ctor() { }

	// RVA: 0x1D39690 Offset: 0x1D39690 VA: 0x1D39690
	internal bool <RefreshLockSkillModel>b__101_0(AvatarSuit x) { }

	// RVA: 0x1D396A8 Offset: 0x1D396A8 VA: 0x1D396A8
	internal void <OnObserverClickQuitRoom>b__119_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass119_0 // TypeDefIndex: 16321
{

	// Fields
	public UIPopupMessageBoxController quitDialog; // 0x10

	// Methods

	// RVA: 0x1D39740 Offset: 0x1D39740 VA: 0x1D39740
	public void .ctor() { }

	// RVA: 0x1D39748 Offset: 0x1D39748 VA: 0x1D39748
	internal void <OnObserverClickQuitRoom>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 16322
{

	// Fields
	public UIModelAvatarProfile model; // 0x10

	// Methods

	// RVA: 0x1D39754 Offset: 0x1D39754 VA: 0x1D39754
	public void .ctor() { }

	// RVA: 0x1D3975C Offset: 0x1D3975C VA: 0x1D3975C
	internal bool <AppendAllSkills>b__0(AvatarProfile a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreatePlayerItemCoroutine>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16323
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICSBanPickWindowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1D3978C Offset: 0x1D3978C VA: 0x1D3978C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1D397B8 Offset: 0x1D397B8 VA: 0x1D397B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1D397BC Offset: 0x1D397BC VA: 0x1D397BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1D3ABD0 Offset: 0x1D3ABD0 VA: 0x1D3ABD0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1D3ABD8 Offset: 0x1D3ABD8 VA: 0x1D3ABD8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1D3AC18 Offset: 0x1D3AC18 VA: 0x1D3AC18 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
