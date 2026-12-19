// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAvatarWindowController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19811
{

	// Fields
	private bool m_ShowHidePetInTakePhoto; // 0xAA
	private bool m_ShowHidePetInPortrait; // 0xAB
	private UIAvatarWindowView m_View; // 0xB0
	private UIMaleAvatar m_Avatar; // 0xB8
	[CompilerGenerated]
	private Vector3 <OriginalAvatarPos>k__BackingField; // 0xC0
	private uint m_LocalPlayerShowHCWeaponID; // 0xCC
	private GameObject m_LocalPlayerShowHCWeaponObj; // 0xD0
	private GameObject m_LocalPlayerShowHCBoxObj; // 0xD8
	private GameObject m_Teammate1ShowHCBoxObj; // 0xE0
	private UIPetAvatar m_PetAvatar; // 0xE8
	private bool m_SelfPetAvatarReadyState; // 0xF0
	private List<uint> m_AsyncLoadPetTickets; // 0xF8
	private uint m_SelfPetAsyncLoadTicket; // 0x100
	private GameObject m_PetAvatarReplacer; // 0x108
	private PetInfo m_CurrentShowPetInfo; // 0x110
	private GameObject m_ReplacerMock; // 0x118
	private UIPetAvatarReplacer m_UIPetAvatarReplacer; // 0x120
	private bool m_IsPetReplacerHiddenForScreenshot; // 0x128
	private bool m_PetReplacerVisibleBeforeScreenshot; // 0x129
	private float m_PetLobbyScale; // 0x12C
	private GameObject m_AvatarCamera; // 0x130
	private PostEffectManager m_PostEffect; // 0x138
	private Camera m_Camera; // 0x140
	private UIAvatarInputHandler m_AvatarInput; // 0x148
	private List<UIAvatarWindowController.TeamAvatar> m_teamAvatars; // 0x150
	private List<UIBaseGroupMemberInfoController> m_NamePanels; // 0x158
	private List<GameObject> m_AvatarParticleList; // 0x160
	private UIModelGroup m_ModelGroup; // 0x168
	private UIModelTeamReserve m_ModelTeamReserve; // 0x170
	private UIModelPresence m_ModelPresence; // 0x178
	private UIModelAvatar m_ModelAvatar; // 0x180
	private UIModelCSLadderMatch m_ModelLadderCS; // 0x188
	private UIModelLadderMatch m_ModelLadderBR; // 0x190
	private UIModelRankingTips m_ModelRankingTips; // 0x198
	private UIModelUser m_ModelUser; // 0x1A0
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x1A8
	private bool m_AvatarShowCached; // 0x1B0
	private EFrontendUIType m_CurrentCameraUIType; // 0x1B4
	private GameObject avatarLight; // 0x1B8
	private GameObject m_guidePetAcion; // 0x1C0
	private GameObject m_AvatarGuideEffect; // 0x1C8
	private List<int> m_AvailableTeamNums; // 0x1D0
	private Dictionary<ulong, int> m_ReservePosIdDict; // 0x1D8
	private bool m_HaveReserveFakeMember; // 0x1E0
	private Dictionary<ulong, int> m_RematchPosIdDict; // 0x1E8
	private bool m_HaveRematchFakeMember; // 0x1F0
	private bool m_NeedMoveCameraGradual; // 0x1F1
	private Vector3 m_TargetCameraPos; // 0x1F4
	public float CameraMoveMaxDistance; // 0x200
	private uint m_StreakScrollDelayCall; // 0x204
	private int m_StreakScrollStep; // 0x208
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x210
	public Vector3 OriginalPos; // 0x218
	private Dictionary<int, UIAvatarWindowController.TeamAvatarPos> m_DictPosition; // 0x228
	private Dictionary<int, UIAvatarWindowController.TeamAvatarPos> m_DictPentaPosition; // 0x230
	private Dictionary<int, UIAvatarWindowController.TeamAvatarPos> m_DictHCAvatarPosition; // 0x238
	private static readonly float[] m_AvatarYOffSet; // 0x0
	private static readonly float[] m_PentaAvatarYOffSet; // 0x8
	private Vector3 m_V2PetReplacerPos; // 0x240
	private Vector3 m_V2PentaPetReplacerPos; // 0x24C
	private float m_RankEffectOffsetToNamePanelPos; // 0x258
	private float m_GameAssistantPosOffsetY; // 0x25C
	private Vector3[] m_NamePanelPosArray; // 0x260
	private Vector3[] m_NamePanelHCPosArray; // 0x268
	private Vector3[] m_PentaNamePanelPosArray; // 0x270
	private Vector3[] chatBubblePosition; // 0x278
	private Vector3[] HCChatBubblePosition; // 0x280
	private Vector3[] chatBubblePositionNotFive; // 0x288
	private Vector3[] chatBubblePositionFive; // 0x290
	private const float LobbyDefaultAvatarScale = 380;
	private Dictionary<int, UIAvatarWindowController.AvatarSetting> AVATAR_SETTING; // 0x298
	private Dictionary<int, UIAvatarWindowController.AvatarPetSetting> AVATAR_PET_SETTING; // 0x2A0
	private Dictionary<int, UIAvatarWindowController.AvatarPetSetting> AVATAR_PET_REPLACE_SETTING; // 0x2A8
	private Dictionary<int, ResourceID> MALE_AVATAR_HC_STANDIDLE_RES; // 0x2B0
	private Dictionary<int, ResourceID> FEMALE_AVATAR_HC_STANDIDLE_RES; // 0x2B8
	private Vector3[] m_LaunchTagPosAray_Normal; // 0x2C0
	private Vector3[] m_LaunchTagPosAray_Penta; // 0x2C8
	private float[] m_LaunchTagScaleArray; // 0x2D0
	private Dictionary<int, uint> m_HCAvatarWeaponDict; // 0x2D8
	private UIModelPet m_ModelPet; // 0x2E0
	private UIModelFriends m_ModelFriends; // 0x2E8
	private UIModelCollection m_ModelCollection; // 0x2F0
	private UIModelPVE m_ModelPVE; // 0x2F8
	private UIModelTailor m_ModelTailor; // 0x300
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x308
	[CompilerGenerated]
	private ulong <TargetShowPopMenuAccountID>k__BackingField; // 0x310
	private bool m_isInLobby; // 0x318
	private bool m_isInHippoCrisisLobby; // 0x319
	private bool m_isInOneLobby; // 0x31A
	private Dictionary<int, IEnumerator> m_OnGroupJoinIEnumerators; // 0x320
	private Queue<GroupMemberInfo> m_WaitingJoinMembers; // 0x328
	private static bool s_AsyncCreateAvatarOnceDone; // 0x10
	private bool m_IsHideTeammatePet; // 0x330
	private UIHDStandLobbyInputHandler m_HDStandLobbyInputHandler; // 0x338
	private UIHDPetInputHandler m_HDPetInputHandler; // 0x340
	private Animator m_CameraAnim; // 0x348
	private UIModelGameAssistantIntroduction m_UIModelGameAssistantIntroduction; // 0x350
	private UIModelLoadout m_ModelLoadout; // 0x358
	private UIGameAssistantLobbyBubbleController m_GameAssistantLobbyBubbleController; // 0x360
	private UIGameAssistantLobbyRankingTipsBubbleController m_GameAssistantLobbyRankingTipsBubbleController; // 0x368
	private bool m_CurrentGroupShowPrimeSetShareGuide; // 0x370
	private Coroutine m_RefreshLobbyCameraCoroutine; // 0x378
	private int m_PendingNamePanelRefreshCount; // 0x380
	private bool m_isAvatarInGroup; // 0x384
	private bool m_isPetInEmote; // 0x385
	private bool m_isEnterYard; // 0x386
	private GameObject m_InCaptainLobbyVFX; // 0x388
	private Animator m_InCaptainLobbyVFXAni; // 0x390
	private List<ResourceID> m_PrimeSetShareAnimationResourceIDs; // 0x398
	private Dictionary<int, BitArrayBoolean> m_AvatarVisibleDict; // 0x3A0
	private const uint ISVISIBLE_NORMAL = 1;
	private const uint ISVISIBLE_FAKEMEMBER = 2;
	private const uint ISVISIBLE_TAKEPHOTO = 4;
	public bool TakePhoto_TeammateShow; // 0x3A8
	public bool TakePhoto_NameShow; // 0x3A9
	private float CacheCamFovForFixAvatarPositionV2; // 0x3AC
	private ulong m_CooperateEmoteLeaderAccountId; // 0x3B0

	// Properties
	public UIMaleAvatar Avatar { get; }
	public Vector3 OriginalAvatarPos { get; set; }
	public List<UIAvatarWindowController.TeamAvatar> TeamAvatars { get; }
	private List<UIBaseGroupMemberInfoController> NamePanels { get; }
	public ulong TargetShowPopMenuAccountID { get; set; }

	// Methods

	// RVA: 0x2D3DB30 Offset: 0x2D3DB30 VA: 0x2D3DB30
	public UIMaleAvatar get_Avatar() { }

	[CompilerGenerated]
	// RVA: 0x2D3DB90 Offset: 0x2D3DB90 VA: 0x2D3DB90
	public Vector3 get_OriginalAvatarPos() { }

	[CompilerGenerated]
	// RVA: 0x2D3DB9C Offset: 0x2D3DB9C VA: 0x2D3DB9C
	private void set_OriginalAvatarPos(Vector3 value) { }

	// RVA: 0x2D3DBA8 Offset: 0x2D3DBA8 VA: 0x2D3DBA8
	public List<UIAvatarWindowController.TeamAvatar> get_TeamAvatars() { }

	// RVA: 0x2D3DC08 Offset: 0x2D3DC08 VA: 0x2D3DC08
	private List<UIBaseGroupMemberInfoController> get_NamePanels() { }

	// RVA: 0x2D3DE20 Offset: 0x2D3DE20 VA: 0x2D3DE20
	public static ResourceID GetResourceID() { }

	[CompilerGenerated]
	// RVA: 0x2D3DECC Offset: 0x2D3DECC VA: 0x2D3DECC
	public void set_TargetShowPopMenuAccountID(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x2D3DED4 Offset: 0x2D3DED4 VA: 0x2D3DED4
	public ulong get_TargetShowPopMenuAccountID() { }

	// RVA: 0x2D3DEDC Offset: 0x2D3DEDC VA: 0x2D3DEDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D43A1C Offset: 0x2D43A1C VA: 0x2D43A1C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2D44CBC Offset: 0x2D44CBC VA: 0x2D44CBC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2D44E70 Offset: 0x2D44E70 VA: 0x2D44E70
	private void OnScreenResizeRefreshLobbyCamera() { }

	[IteratorStateMachine]
	// RVA: 0x2D44FC8 Offset: 0x2D44FC8 VA: 0x2D44FC8
	private IEnumerator RefreshLobbyCameraAfterResize() { }

	// RVA: 0x2D4507C Offset: 0x2D4507C VA: 0x2D4507C
	private void OnAvatarClothUpdate(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x2D454AC Offset: 0x2D454AC VA: 0x2D454AC
	private void OnAvatarUpdate(UiAvatarUpdateContext ctx) { }

	// RVA: 0x2D4551C Offset: 0x2D4551C VA: 0x2D4551C
	private void OnTransformerShowUpdate() { }

	// RVA: 0x2D450EC Offset: 0x2D450EC VA: 0x2D450EC
	private void CheckClothPrivilege() { }

	// RVA: 0x2D453E4 Offset: 0x2D453E4 VA: 0x2D453E4
	private void QuitAvatarTransform() { }

	// RVA: 0x2D455BC Offset: 0x2D455BC VA: 0x2D455BC Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x2D41DC0 Offset: 0x2D41DC0 VA: 0x2D41DC0
	private void CreatePetAvatar() { }

	[IDTag(0)]
	// RVA: 0x2D45BC0 Offset: 0x2D45BC0 VA: 0x2D45BC0
	private void CreatePetAvatar(object[] data) { }

	// RVA: 0x2D463C0 Offset: 0x2D463C0 VA: 0x2D463C0
	private void OnSelfOwnedPetCreated(uint ticket, UIPetAvatar petAvatar) { }

	// RVA: 0x2D472A0 Offset: 0x2D472A0 VA: 0x2D472A0
	private void OnTeammatePetCreated(uint ticket, UIPetAvatar petAvatar, UIAvatarWindowController.TeamAvatar ta, int posId) { }

	// RVA: 0x2D4766C Offset: 0x2D4766C VA: 0x2D4766C
	private bool IsInGroupPhotoInterface() { }

	// RVA: 0x2D47838 Offset: 0x2D47838 VA: 0x2D47838
	public void CreateAvatarLight(EFrontendUIType uitype) { }

	// RVA: 0x2D47F48 Offset: 0x2D47F48 VA: 0x2D47F48
	public void CreateTeammateLight() { }

	// RVA: 0x2D484BC Offset: 0x2D484BC VA: 0x2D484BC
	private void OnShowPetActionGuide() { }

	// RVA: 0x2D4884C Offset: 0x2D4884C VA: 0x2D4884C
	private void OnHidePetActionGuide(bool isClick) { }

	// RVA: 0x2D48B2C Offset: 0x2D48B2C VA: 0x2D48B2C
	private void OnShowAvatarGuideEffect() { }

	// RVA: 0x2D48B88 Offset: 0x2D48B88 VA: 0x2D48B88
	private void OnHideAvatarGuideEffect(bool isClick) { }

	// RVA: 0x2D48958 Offset: 0x2D48958 VA: 0x2D48958
	private void OnClickPet() { }

	// RVA: 0x2D459CC Offset: 0x2D459CC VA: 0x2D459CC
	private void OnDestoryAvatarParticle() { }

	// RVA: 0x2D48DB4 Offset: 0x2D48DB4 VA: 0x2D48DB4
	private void OnCreateAvatarParticle(int particleid) { }

	// RVA: 0x2D490BC Offset: 0x2D490BC VA: 0x2D490BC
	private void OnAvatarInitReady(bool isLocal) { }

	// RVA: 0x2D495C8 Offset: 0x2D495C8 VA: 0x2D495C8
	private void OnWardrobeEnter() { }

	// RVA: 0x2D4962C Offset: 0x2D4962C VA: 0x2D4962C
	private void OnProfileEnter() { }

	// RVA: 0x2D49690 Offset: 0x2D49690 VA: 0x2D49690
	private void OnPetWindowEnter() { }

	// RVA: 0x2D496F4 Offset: 0x2D496F4 VA: 0x2D496F4
	private void OnPVEPrepareEnter() { }

	// RVA: 0x2D498D4 Offset: 0x2D498D4 VA: 0x2D498D4
	private void ChangeAvatarCamera(float fov) { }

	// RVA: 0x2D423A4 Offset: 0x2D423A4 VA: 0x2D423A4
	private void OnAvatarCameraStateChange(bool isVisible) { }

	// RVA: 0x2D49964 Offset: 0x2D49964 VA: 0x2D49964
	private void SetAvatarAnimatorState(bool state) { }

	// RVA: 0x2D49AA0 Offset: 0x2D49AA0 VA: 0x2D49AA0
	private void OnAvatarInputEnableState(bool isVisible) { }

	// RVA: 0x2D49B94 Offset: 0x2D49B94 VA: 0x2D49B94
	private void OnAvatarStateChange(bool isVisible) { }

	// RVA: 0x2D49D68 Offset: 0x2D49D68 VA: 0x2D49D68
	private UIAvatarWindowController.TeamAvatar GetTeamAvatarByAccount(ulong accountId) { }

	// RVA: 0x2D49F18 Offset: 0x2D49F18 VA: 0x2D49F18
	private UIAvatarWindowController.TeamAvatar GetTeamAvatarByPosId(int posId) { }

	[IteratorStateMachine]
	// RVA: 0x2D4A0C8 Offset: 0x2D4A0C8 VA: 0x2D4A0C8
	private IEnumerator ChatBubbleCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x2D4A17C Offset: 0x2D4A17C VA: 0x2D4A17C
	private IEnumerator TeammateChatBubbleCoroutine(UIAvatarWindowController.TeamAvatar ta) { }

	// RVA: 0x2D4A254 Offset: 0x2D4A254 VA: 0x2D4A254
	private void OnGroupChangeNtf() { }

	// RVA: 0x2D4DE70 Offset: 0x2D4DE70 VA: 0x2D4DE70
	public void OnNamePanelRefreshComplete() { }

	// RVA: 0x2D4DEF4 Offset: 0x2D4DEF4 VA: 0x2D4DEF4
	private void ResetAllAvatarsPosAndRot() { }

	// RVA: 0x2D4FA80 Offset: 0x2D4FA80 VA: 0x2D4FA80
	public void SetUIPosByGyro(Vector3 pos) { }

	// RVA: 0x2D4FBAC Offset: 0x2D4FBAC VA: 0x2D4FBAC
	public void SetAvatarPosByGyro(Vector3 pos) { }

	// RVA: 0x2D4FCD4 Offset: 0x2D4FCD4 VA: 0x2D4FCD4
	public void SetTeamAvatarPosByGyro(UIAvatarWindowController.TeamAvatar ta, Vector3 pos) { }

	[IDTag(1)]
	// RVA: 0x2D4F868 Offset: 0x2D4F868 VA: 0x2D4F868
	private void RecordOriginalPosAndApplyGyroPos() { }

	[IDTag(0)]
	// RVA: 0x2D4F99C Offset: 0x2D4F99C VA: 0x2D4F99C
	private void RecordOriginalPosAndApplyGyroPos(UIAvatarWindowController.TeamAvatar ta) { }

	// RVA: 0x2D4FE18 Offset: 0x2D4FE18 VA: 0x2D4FE18
	private Vector3 TryGetAvatarPosByMappingGyroOffset(Vector3 originPos) { }

	// RVA: 0x2D4FF64 Offset: 0x2D4FF64 VA: 0x2D4FF64
	public void OnNamePanelScrollItemsChanged() { }

	// RVA: 0x2D4DC14 Offset: 0x2D4DC14 VA: 0x2D4DC14
	private void CheckStreakScroll() { }

	// RVA: 0x2D4FFC4 Offset: 0x2D4FFC4 VA: 0x2D4FFC4
	private void DoStreakScroll(bool needScrollStreakIcon) { }

	// RVA: 0x2D50190 Offset: 0x2D50190 VA: 0x2D50190
	private void StreakScroll() { }

	// RVA: 0x2D4A850 Offset: 0x2D4A850 VA: 0x2D4A850
	private void FixTeammatePosID(UIAvatarWindowController.TeamAvatar teammate) { }

	// RVA: 0x2D508A8 Offset: 0x2D508A8 VA: 0x2D508A8
	private void OnPetHdMoveChanged(bool flag) { }

	// RVA: 0x2D42538 Offset: 0x2D42538 VA: 0x2D42538
	private void OnHCLobbyGroupEnter(UiHippoCrisisLobbygroupEnterContext ctx) { }

	// RVA: 0x2D433A8 Offset: 0x2D433A8 VA: 0x2D433A8
	private void OnLobbyGroupEnter(bool flag) { }

	// RVA: 0x2D4AB74 Offset: 0x2D4AB74 VA: 0x2D4AB74
	private Vector3 GetNamePanelsPositionByPosId(int posId) { }

	// RVA: 0x2D4AD10 Offset: 0x2D4AD10 VA: 0x2D4AD10
	private Vector3 GetLaunchTagPositionByPosId(int posId) { }

	// RVA: 0x2D4AF1C Offset: 0x2D4AF1C VA: 0x2D4AF1C
	private float GetLaunchTagScalenByPosId(int posId) { }

	// RVA: 0x2D54530 Offset: 0x2D54530 VA: 0x2D54530
	private void OnGroupInfoClear() { }

	// RVA: 0x2D545D8 Offset: 0x2D545D8 VA: 0x2D545D8
	private void PrepareTodayBattleReportDataOnLobbyEnter() { }

	// RVA: 0x2D41E58 Offset: 0x2D41E58 VA: 0x2D41E58
	private void OnHCLobbyEnter(UiHippoCrisisLobbyEnterContext ctx) { }

	// RVA: 0x2D42130 Offset: 0x2D42130 VA: 0x2D42130
	private void OnLobbyEnter(UiLobbyEnterContext ctx) { }

	// RVA: 0x2D54778 Offset: 0x2D54778 VA: 0x2D54778
	private void OnEnterPortraitCloseup() { }

	// RVA: 0x2D547D8 Offset: 0x2D547D8 VA: 0x2D547D8
	private void OnEnterAvatarProfile() { }

	// RVA: 0x2D5483C Offset: 0x2D5483C VA: 0x2D5483C
	private void OnEnterLeaderBoard() { }

	// RVA: 0x2D548A0 Offset: 0x2D548A0 VA: 0x2D548A0
	private void OnEnterWeaponSkinUpgrader() { }

	// RVA: 0x2D54910 Offset: 0x2D54910 VA: 0x2D54910
	private void OnEnterLegendClothVault() { }

	// RVA: 0x2D54974 Offset: 0x2D54974 VA: 0x2D54974
	private void OnExitLegendClothVault() { }

	// RVA: 0x2D549F4 Offset: 0x2D549F4 VA: 0x2D549F4
	private void OnDisableTeamAvatar(bool isShow) { }

	// RVA: 0x2D55460 Offset: 0x2D55460 VA: 0x2D55460
	private void OnMallEnter() { }

	// RVA: 0x2D55548 Offset: 0x2D55548 VA: 0x2D55548
	private void OnForgeEnter() { }

	// RVA: 0x2D55614 Offset: 0x2D55614 VA: 0x2D55614
	private void OnGachaEnter() { }

	// RVA: 0x2D55708 Offset: 0x2D55708 VA: 0x2D55708
	private void OnCollectionEnter() { }

	// RVA: 0x2D557D4 Offset: 0x2D557D4 VA: 0x2D557D4
	private void OnIAPBundleEnter() { }

	// RVA: 0x2D55914 Offset: 0x2D55914 VA: 0x2D55914
	private void OnProfileShareEnter(bool flag) { }

	// RVA: 0x2D56418 Offset: 0x2D56418 VA: 0x2D56418
	private void OnGainItemEnter() { }

	// RVA: 0x2D5647C Offset: 0x2D5647C VA: 0x2D5647C
	private void OnElitePassEnter() { }

	// RVA: 0x2D49764 Offset: 0x2D49764 VA: 0x2D49764
	private void AutoModifyCamera() { }

	// RVA: 0x2D564E8 Offset: 0x2D564E8 VA: 0x2D564E8
	private void OnGroupQuitClearAvatar() { }

	[IteratorStateMachine]
	[IDTag]
	// RVA: 0x2D56C9C Offset: 0x2D56C9C VA: 0x2D56C9C
	private IEnumerator EnterGroupPlayIdleEffectCoroutine() { }

	[IDTag(1)]
	[IteratorStateMachine]
	// RVA: 0x2D56D50 Offset: 0x2D56D50 VA: 0x2D56D50
	private IEnumerator EnterGroupPlayIdleEffectCoroutine(UIAvatarWindowController.TeamAvatar p) { }

	// RVA: 0x2D56E18 Offset: 0x2D56E18 VA: 0x2D56E18
	private void OnGroupCreate() { }

	// RVA: 0x2D56E78 Offset: 0x2D56E78 VA: 0x2D56E78
	private void EnterGroupEffectSelf() { }

	// RVA: 0x2D57224 Offset: 0x2D57224 VA: 0x2D57224
	private bool CanPlayGroupAnimSelf() { }

	// RVA: 0x2D5794C Offset: 0x2D5794C VA: 0x2D5794C
	private UIAvatarWindowController.EnterGroupEffectType GetOtherEnterGroupEffectType(UIAvatarWindowController.TeamAvatar p) { }

	// RVA: 0x2D57D3C Offset: 0x2D57D3C VA: 0x2D57D3C
	private void EnterGroupEffectOthers(UIAvatarWindowController.TeamAvatar p) { }

	[IDTag(0)]
	// RVA: 0x2D57760 Offset: 0x2D57760 VA: 0x2D57760
	private void OnEnterGroupPlayRankEffect(int rank, bool isBRRank, int anotherRank, uint peakRankPos = 0) { }

	[IDTag(1)]
	// RVA: 0x2D57FB4 Offset: 0x2D57FB4 VA: 0x2D57FB4
	private void OnEnterGroupPlayRankEffect(UIAvatarWindowController.TeamAvatar p, int rank, bool isBRRank, int anotherRank, uint peakRankPos = 0) { }

	[IteratorStateMachine]
	// RVA: 0x2D58210 Offset: 0x2D58210 VA: 0x2D58210
	private IEnumerator GroupJoinCoroutine(int coroutineKey, UiLobbygroupJoinContext ctx) { }

	// RVA: 0x2D42A00 Offset: 0x2D42A00 VA: 0x2D42A00
	private void OnGroupJoin(UiLobbygroupJoinContext ctx) { }

	// RVA: 0x2D582F4 Offset: 0x2D582F4 VA: 0x2D582F4
	private void OnGroupPetShowAction(GroupPetShowEmoteContext ctx) { }

	// RVA: 0x2D4EEE0 Offset: 0x2D4EEE0 VA: 0x2D4EEE0
	private UIAvatarWindowController.TeamAvatarPos GetHCLobbyAvatarPositionByPosId(int posId) { }

	// RVA: 0x2D47524 Offset: 0x2D47524 VA: 0x2D47524
	public UIAvatarWindowController.TeamAvatarPos GetAvatarPositionByPosId(int posId) { }

	// RVA: 0x2D585E8 Offset: 0x2D585E8 VA: 0x2D585E8
	public static float GetAvatarYOffset(int idx) { }

	// RVA: 0x2D4EFD0 Offset: 0x2D4EFD0 VA: 0x2D4EFD0
	public Vector3 GetAvatarPositionV2ByPosId(int posId) { }

	// RVA: 0x2D58770 Offset: 0x2D58770 VA: 0x2D58770
	private void LocalPositionToScreenPosition(UIRoot root, ref Vector3 local) { }

	// RVA: 0x2D50618 Offset: 0x2D50618 VA: 0x2D50618
	private Dictionary<int, UIAvatarWindowController.TeamAvatarPos> GetAvatarPosDictByGroupMode(MHDHIJFMCHE groupMode) { }

	// RVA: 0x2D462E0 Offset: 0x2D462E0 VA: 0x2D462E0
	private void CancelAsyncCreatePet(ref uint ticket) { }

	// RVA: 0x2D58AA4 Offset: 0x2D58AA4 VA: 0x2D58AA4
	private void UpdateAvatarPetShow() { }

	// RVA: 0x2D5945C Offset: 0x2D5945C VA: 0x2D5945C
	private void UpdateGroupAvatarsClothesAndBackpack(bool updateOptionalAvatarRes = false, bool lockAvatarState = false, bool releaseAvatarState = false, bool stopDuoEmoteWhenDirty = false) { }

	// RVA: 0x2D5A334 Offset: 0x2D5A334 VA: 0x2D5A334
	private void RefreshPinData() { }

	// RVA: 0x2D5A79C Offset: 0x2D5A79C VA: 0x2D5A79C
	private void RefreshRebuildAvatar() { }

	// RVA: 0x2D5AAF4 Offset: 0x2D5AAF4 VA: 0x2D5AAF4
	private void RecreateTeamAvatar(GroupMemberInfo member, UIAvatarWindowController.TeamAvatar ta) { }

	// RVA: 0x2D5B968 Offset: 0x2D5B968 VA: 0x2D5B968
	private void UpdateWaitingJoinMembers() { }

	[IteratorStateMachine]
	// RVA: 0x2D5BBDC Offset: 0x2D5BBDC VA: 0x2D5BBDC
	private IEnumerator ShowAvatarsCoroutine(List<ulong> joinedMemberIds) { }

	// RVA: 0x2D4B0BC Offset: 0x2D4B0BC VA: 0x2D4B0BC
	private Vector3 GetTeamAvatarChatBubblePos(UIAvatarWindowController.TeamAvatar ta) { }

	// RVA: 0x2D5BCB4 Offset: 0x2D5BCB4 VA: 0x2D5BCB4
	private Vector3 CalcAvatarChatBubblePos(UIMaleAvatar avatar) { }

	// RVA: 0x2D50998 Offset: 0x2D50998 VA: 0x2D50998
	private void ShowAvatars() { }

	// RVA: 0x2D5C7B0 Offset: 0x2D5C7B0 VA: 0x2D5C7B0
	private void OnGroupLeaveNtf(GroupLeaveNtfContext ctx) { }

	// RVA: 0x2D5CF30 Offset: 0x2D5CF30 VA: 0x2D5CF30
	public bool IsAvatarTeammate(UIAvatar avatar) { }

	// RVA: 0x2D5D074 Offset: 0x2D5D074 VA: 0x2D5D074
	private void ClearLocalPlayerShowHCWeapon() { }

	// RVA: 0x2D5D178 Offset: 0x2D5D178 VA: 0x2D5D178
	private void ClearPlayerShowHCBox() { }

	// RVA: 0x2D53308 Offset: 0x2D53308 VA: 0x2D53308
	private void PlayAvatarShowHCPose() { }

	// RVA: 0x2D5D5B8 Offset: 0x2D5D5B8 VA: 0x2D5D5B8
	private void RefreshLocalPlayerShowHCWeapon() { }

	// RVA: 0x2D5D304 Offset: 0x2D5D304 VA: 0x2D5D304
	private void ShowLocalPlayerHCBox() { }

	// RVA: 0x2D5C500 Offset: 0x2D5C500 VA: 0x2D5C500
	private void ShowTeammate1PlayerHCBox() { }

	// RVA: 0x2D5C3DC Offset: 0x2D5C3DC VA: 0x2D5C3DC
	private ResourceID GetHCAvatarStandIdleRes(bool isFemale, int index) { }

	[IDTag(1)]
	// RVA: 0x2D53AE8 Offset: 0x2D53AE8 VA: 0x2D53AE8
	private void PlayAvatarShowPose(bool takeWeapon = false, bool force = false) { }

	// RVA: 0x2D55E50 Offset: 0x2D55E50 VA: 0x2D55E50
	private bool ShowPVEWeapon() { }

	// RVA: 0x2D5DB4C Offset: 0x2D5DB4C VA: 0x2D5DB4C
	private void OnRefreshWeapon() { }

	// RVA: 0x2D5DF48 Offset: 0x2D5DF48 VA: 0x2D5DF48
	private void OnRefreshWeaponOnHand() { }

	// RVA: 0x2D5E0C4 Offset: 0x2D5E0C4 VA: 0x2D5E0C4
	private void OnPlayerBackpackUpdate() { }

	// RVA: 0x2D5E32C Offset: 0x2D5E32C VA: 0x2D5E32C
	private void TryShowPrimeSetShareGuide() { }

	// RVA: 0x2D5E9B0 Offset: 0x2D5E9B0 VA: 0x2D5E9B0
	private void RefreshLocalPlayerBySetShare(bool lockAvatarState = false, bool releaseAvatarState = false, bool stopDuoEmoteWhenDirty = false) { }

	// RVA: 0x2D5E024 Offset: 0x2D5E024 VA: 0x2D5E024
	private void RefreshSelfWeaponOnHand(bool force = false) { }

	// RVA: 0x2D5412C Offset: 0x2D5412C VA: 0x2D5412C
	private void RefreshTeamateWeaponOnHand() { }

	// RVA: 0x2D5F200 Offset: 0x2D5F200 VA: 0x2D5F200
	public uint GetTeamTargetWeaponSkinId(uint skinId, ulong accountId) { }

	// RVA: 0x2D5EFC0 Offset: 0x2D5EFC0 VA: 0x2D5EFC0
	private uint GetTargetWeaponSkinId(uint skinId, UIAvatarWindowController.TeamAvatar ta) { }

	// RVA: 0x2D5F3A0 Offset: 0x2D5F3A0 VA: 0x2D5F3A0
	private void UpdataGroupReadyState() { }

	// RVA: 0x2D5F400 Offset: 0x2D5F400 VA: 0x2D5F400
	private void UpdataMemberNamePanels() { }

	// RVA: 0x2D5ECE8 Offset: 0x2D5ECE8 VA: 0x2D5ECE8
	private void RefreshTeamatePVEWeapon() { }

	[IteratorStateMachine]
	[IDTag]
	// RVA: 0x2D5DA5C Offset: 0x2D5DA5C VA: 0x2D5DA5C
	private IEnumerator PlayAvatarShowPose(UIMaleAvatar avatar, float seconds) { }

	// RVA: 0x2D5D968 Offset: 0x2D5D968 VA: 0x2D5D968
	private void OnStopAvatarShowPose() { }

	// RVA: 0x2D5F9BC Offset: 0x2D5F9BC VA: 0x2D5F9BC
	private void OnInviteBtnClick(int member_idx, ulong friendid, string lockRegion) { }

	// RVA: 0x2D5FB10 Offset: 0x2D5FB10 VA: 0x2D5FB10
	private void OnGroupQuit() { }

	// RVA: 0x2D60428 Offset: 0x2D60428 VA: 0x2D60428
	private void OnGroupDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x2D60670 Offset: 0x2D60670 VA: 0x2D60670
	private void OnGroupReadyNtf(object[] data) { }

	// RVA: 0x2D60890 Offset: 0x2D60890 VA: 0x2D60890
	private void UpdateMemberReadyState(ulong accountId) { }

	// RVA: 0x2D60C04 Offset: 0x2D60C04 VA: 0x2D60C04
	private void OnSyncOptionalMapResNtf(GroupSyncOptionalMapResStateNtfContext ctx) { }

	// RVA: 0x2D4B504 Offset: 0x2D4B504 VA: 0x2D4B504
	private void OnTeammateMuteStateChange() { }

	// RVA: 0x2D60E30 Offset: 0x2D60E30 VA: 0x2D60E30
	private void OnTeammateProfileSpeakerStateChange() { }

	// RVA: 0x2D610E4 Offset: 0x2D610E4 VA: 0x2D610E4
	private void OnPlayerJoin(string userid) { }

	// RVA: 0x2D61604 Offset: 0x2D61604 VA: 0x2D61604
	private void onGroupStopNtf(GroupStopNtfContext ctx) { }

	// RVA: 0x2D48760 Offset: 0x2D48760 VA: 0x2D48760
	private Vector3 ScreenToLocalPosition(Vector3 pos) { }

	// RVA: 0x2D61920 Offset: 0x2D61920 VA: 0x2D61920
	private void Update() { }

	// RVA: 0x2D41208 Offset: 0x2D41208 VA: 0x2D41208
	private void SetAvatarRelatedPos(EFrontendUIType uiType) { }

	// RVA: 0x2D62120 Offset: 0x2D62120 VA: 0x2D62120
	public UIAvatarWindowController.AvatarSetting GetCurrentAvatarSetting(EFrontendUIType type) { }

	// RVA: 0x2D43AC8 Offset: 0x2D43AC8 VA: 0x2D43AC8
	private void UpdatePetAvataReplacer() { }

	// RVA: 0x2D46BC4 Offset: 0x2D46BC4 VA: 0x2D46BC4
	private void SetAvatarPet() { }

	// RVA: 0x2D622AC Offset: 0x2D622AC VA: 0x2D622AC
	private void PetTransformFit(UIAvatarWindowController.AvatarPetSetting setting) { }

	// RVA: 0x2D623A4 Offset: 0x2D623A4 VA: 0x2D623A4
	private void ShowPetLobbyAction(PetLobbyActionShowContext ctx) { }

	// RVA: 0x2D5DE64 Offset: 0x2D5DE64 VA: 0x2D5DE64
	private bool ShowWeaponInCurrentUI() { }

	// RVA: 0x2D54A6C Offset: 0x2D54A6C VA: 0x2D54A6C
	private void ShowTeamAvatars(bool isVisible, uint visibleBit, Nullable<bool> isChangeAvatarPos, Nullable<bool> isChangeAvatarRot) { }

	// RVA: 0x2D625B0 Offset: 0x2D625B0 VA: 0x2D625B0
	private void OnResetGachaAvatar() { }

	// RVA: 0x2D55EA4 Offset: 0x2D55EA4 VA: 0x2D55EA4
	private void ShowWeaponAnim(uint skinId, UIMaleAvatar avatar, WeaponSkinStat stat, bool force = false) { }

	// RVA: 0x2D62658 Offset: 0x2D62658 VA: 0x2D62658
	private void ShowWeaponAnimInternal(UIMaleAvatar avatar, LEIDHOPHNBO cData, WeaponSkinData lData, bool force = false) { }

	// RVA: 0x2D5C214 Offset: 0x2D5C214 VA: 0x2D5C214
	private void ShowHCWeaponAnim(UIAvatarWindowController.TeamAvatar ta) { }

	// RVA: 0x2D5DECC Offset: 0x2D5DECC VA: 0x2D5DECC
	public bool CheckIsDualWield(WeaponSkinData data) { }

	// RVA: 0x2D627E4 Offset: 0x2D627E4 VA: 0x2D627E4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D63E88 Offset: 0x2D63E88 VA: 0x2D63E88
	private void RefreshTeamAvatars(bool updateOptionalAvatarRes = false, bool lockAvatarState = false, bool releaseAvatarState = false) { }

	// RVA: 0x2D63F5C Offset: 0x2D63F5C VA: 0x2D63F5C
	private bool DoTeamAvatarsNeedRefresh() { }

	// RVA: 0x2D64A64 Offset: 0x2D64A64 VA: 0x2D64A64
	private bool GetHasUnlockEffectItem(List<InventoryTailorChangeNtf.ChangeUnlockInfo> unlocks) { }

	// RVA: 0x2D65FE8 Offset: 0x2D65FE8 VA: 0x2D65FE8
	public float GetAllNeedDownloadSize() { }

	// RVA: 0x2D662DC Offset: 0x2D662DC VA: 0x2D662DC
	public void DownLoadAllTeamateEquipment() { }

	// RVA: 0x2D59198 Offset: 0x2D59198 VA: 0x2D59198
	private bool CheckPetAbStateChanged(UIPetAvatar pet, GroupMemberPetInfo info) { }

	// RVA: 0x2D65450 Offset: 0x2D65450 VA: 0x2D65450
	private void TryRefreshTransform() { }

	// RVA: 0x2D65A74 Offset: 0x2D65A74 VA: 0x2D65A74
	private void UpdateTeamWeaponInfo() { }

	// RVA: 0x2D66480 Offset: 0x2D66480 VA: 0x2D66480 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D4585C Offset: 0x2D4585C VA: 0x2D4585C
	private void DestroyAvatar(UIMaleAvatar a) { }

	// RVA: 0x2D666EC Offset: 0x2D666EC VA: 0x2D666EC
	private void OnPlayerUpdateShadowPos() { }

	// RVA: 0x2D6674C Offset: 0x2D6674C VA: 0x2D6674C
	public void SetCameraEnable(bool enable) { }

	// RVA: 0x2D560C4 Offset: 0x2D560C4 VA: 0x2D560C4
	private void UpdateLocalPlayerShadowPos() { }

	// RVA: 0x2D537A8 Offset: 0x2D537A8 VA: 0x2D537A8
	private void ShowLocalPlayerShadow(bool show) { }

	// RVA: 0x2D47D2C Offset: 0x2D47D2C VA: 0x2D47D2C
	private void LightShadowStateChanged(GameObject lightObj, bool castShadow) { }

	// RVA: 0x2D668B0 Offset: 0x2D668B0 VA: 0x2D668B0
	private void OnLobbyVisibleChange(bool flag) { }

	// RVA: 0x2D66DE0 Offset: 0x2D66DE0 VA: 0x2D66DE0
	private void OnHippoCrisisLobbyShowChange(bool isHCLobbyShow) { }

	// RVA: 0x2D66940 Offset: 0x2D66940 VA: 0x2D66940
	private void ShowTeamInfoOnLobbyVisibleChange() { }

	// RVA: 0x2D54704 Offset: 0x2D54704 VA: 0x2D54704
	private void OnPetEmoteChanged(bool isInEmote) { }

	// RVA: 0x2D66EE4 Offset: 0x2D66EE4 VA: 0x2D66EE4
	private void OnAvatarEnterGroup(object[] data) { }

	// RVA: 0x2D6703C Offset: 0x2D6703C VA: 0x2D6703C
	private void OnEnterGroupChangeToCaptainLobby() { }

	// RVA: 0x2D67150 Offset: 0x2D67150 VA: 0x2D67150
	private void InCaptainLobbyVFXInstant(bool isEnter) { }

	// RVA: 0x2D67444 Offset: 0x2D67444 VA: 0x2D67444
	private void HideCaptainLobbyVFXInstant() { }

	// RVA: 0x2D67520 Offset: 0x2D67520 VA: 0x2D67520
	private void LeaveCaptainLobby() { }

	// RVA: 0x2D6761C Offset: 0x2D6761C VA: 0x2D6761C
	private void OnLobbyYardEnter() { }

	// RVA: 0x2D67AF4 Offset: 0x2D67AF4 VA: 0x2D67AF4
	private void OnHDLobbySceneItemViewEnter() { }

	// RVA: 0x2D67820 Offset: 0x2D67820 VA: 0x2D67820
	private void HDResetAvatar() { }

	// RVA: 0x2D67BE8 Offset: 0x2D67BE8 VA: 0x2D67BE8
	private void OnLobbyYardVisibilityChanged(bool isVisible) { }

	// RVA: 0x2D4B9A8 Offset: 0x2D4B9A8 VA: 0x2D4B9A8
	private void OnShowAvatarRefreshReserveFakeMember() { }

	// RVA: 0x2D4CC38 Offset: 0x2D4CC38 VA: 0x2D4CC38
	private void OnShowAvatarRefreshRematchFakeMember() { }

	// RVA: 0x2D60144 Offset: 0x2D60144 VA: 0x2D60144
	private void OnClearRematchPosId() { }

	// RVA: 0x2D573D0 Offset: 0x2D573D0 VA: 0x2D573D0
	private void OnGroupModeAvatarEmoteEnd(UiEmoteAnimEndContext ctx) { }

	// RVA: 0x2D50698 Offset: 0x2D50698 VA: 0x2D50698
	private int GetPosId(ulong accountId) { }

	// RVA: 0x2D5FE60 Offset: 0x2D5FE60 VA: 0x2D5FE60
	private void OnClearReservePosId() { }

	// RVA: 0x2D63604 Offset: 0x2D63604 VA: 0x2D63604
	private void RemoveReserve() { }

	// RVA: 0x2D67F90 Offset: 0x2D67F90 VA: 0x2D67F90
	private void OnPrimeSetShareNtf(GEvent _data) { }

	// RVA: 0x2D68744 Offset: 0x2D68744 VA: 0x2D68744
	private List<ResourceID> GetNeedDownloadPrimeSetShareResources() { }

	// RVA: 0x2D68640 Offset: 0x2D68640 VA: 0x2D68640
	private bool CheckAndDownloadPrimeSetShareAnimations() { }

	// RVA: 0x2D67EE8 Offset: 0x2D67EE8 VA: 0x2D67EE8
	private bool CheckBeReserverStatus(FriendAccountInfo info) { }

	// RVA: 0x2D6791C Offset: 0x2D6791C VA: 0x2D6791C
	private void HideGameAssistantBubble() { }

	// RVA: 0x2D4703C Offset: 0x2D4703C VA: 0x2D4703C
	public void ShowHidePetInTakePhoto(bool show) { }

	// RVA: 0x2D47194 Offset: 0x2D47194 VA: 0x2D47194
	public void ShowHidePetInPortrait(bool show) { }

	// RVA: 0x2D67A08 Offset: 0x2D67A08 VA: 0x2D67A08
	private void HideGameAssistantRankingTipsBubble() { }

	// RVA: 0x2D68A14 Offset: 0x2D68A14 VA: 0x2D68A14
	private void OnScreenshot(UiScreenshotContext ctx) { }

	// RVA: 0x2D68A90 Offset: 0x2D68A90 VA: 0x2D68A90
	private void SetPetReplacerHiddenForScreenshot(bool hidden) { }

	// RVA: 0x2D68C28 Offset: 0x2D68C28 VA: 0x2D68C28
	private void HidePetReplacerVisuals() { }

	// RVA: 0x2D68D04 Offset: 0x2D68D04 VA: 0x2D68D04
	private void RestorePetReplacerVisuals() { }

	// RVA: 0x2D44ADC Offset: 0x2D44ADC VA: 0x2D44ADC
	private void ShowPetAvatarReplcaer() { }

	// RVA: 0x2D68D78 Offset: 0x2D68D78 VA: 0x2D68D78
	private void RefreshPetAndAssist() { }

	[IDTag(1)]
	// RVA: 0x2D68DE0 Offset: 0x2D68DE0 VA: 0x2D68DE0
	private void OnStartMatchMakingRefreshGameAssistantBubble(RestartMatchmakingContext data) { }

	[IDTag(0)]
	// RVA: 0x2D68E48 Offset: 0x2D68E48 VA: 0x2D68E48
	private void OnStartMatchMakingRefreshGameAssistantBubble(StartMatchmakingContext data) { }

	// RVA: 0x2D43E88 Offset: 0x2D43E88 VA: 0x2D43E88
	private void RefreshGameAssistantBubble() { }

	// RVA: 0x2D445D0 Offset: 0x2D445D0 VA: 0x2D445D0
	public void RefreshRankingTipsBubble(bool isNeedRefresh = true) { }

	// RVA: 0x2D68EB0 Offset: 0x2D68EB0 VA: 0x2D68EB0
	public Vector3 GetPetAvatarPos() { }

	// RVA: 0x2D69108 Offset: 0x2D69108 VA: 0x2D69108
	public Vector3 GetGameAssistantBubblePos() { }

	// RVA: 0x2D692A4 Offset: 0x2D692A4 VA: 0x2D692A4
	private Vector3 GetGameAssistantBubblePosByNoPet() { }

	// RVA: 0x2D6957C Offset: 0x2D6957C VA: 0x2D6957C
	public void RefreshTeamAvatarsVisible(bool isVisible, int idx) { }

	// RVA: 0x2D69CD4 Offset: 0x2D69CD4 VA: 0x2D69CD4
	public void ResetAvatarRoation(int pos_id) { }

	// RVA: 0x2D69DE4 Offset: 0x2D69DE4 VA: 0x2D69DE4
	public void TakePhotoShowTeammate(bool show) { }

	// RVA: 0x2D6A160 Offset: 0x2D6A160 VA: 0x2D6A160
	public void TakePhotoShowPlayerName(bool isshow) { }

	// RVA: 0x2D6A1CC Offset: 0x2D6A1CC VA: 0x2D6A1CC
	private void OnTakePhotoClose() { }

	// RVA: 0x2D6A3B8 Offset: 0x2D6A3B8 VA: 0x2D6A3B8
	private void OnTakePhotoShow() { }

	// RVA: 0x2D6A2B8 Offset: 0x2D6A2B8 VA: 0x2D6A2B8
	public void ShowHideGameAssistant(bool isShow) { }

	// RVA: 0x2D6A41C Offset: 0x2D6A41C VA: 0x2D6A41C
	public void ForceHideGameAssistantBubble() { }

	// RVA: 0x2D6A520 Offset: 0x2D6A520 VA: 0x2D6A520
	public void RestoreGameAssistantBubble() { }

	// RVA: 0x2D650C0 Offset: 0x2D650C0 VA: 0x2D650C0
	private void ForceCreateAndShowPetGuideBubbleForDebug() { }

	// RVA: 0x2D69ED4 Offset: 0x2D69ED4 VA: 0x2D69ED4
	public void RefreshNamePanelsTakePhoto() { }

	// RVA: 0x2D6A630 Offset: 0x2D6A630 VA: 0x2D6A630
	public void OnShowHideHCLobby(bool isShowHCLobby) { }

	// RVA: 0x2D6A724 Offset: 0x2D6A724 VA: 0x2D6A724
	public void SetAvatarInputHandle(UIAvatarInputHandler uiAvatarInputHandler) { }

	// RVA: 0x2D6A78C Offset: 0x2D6A78C VA: 0x2D6A78C
	public void RecordCurCameraFov() { }

	// RVA: 0x2D6A864 Offset: 0x2D6A864 VA: 0x2D6A864
	private void ShowEmotes(GEvent _data) { }

	// RVA: 0x2D6AF8C Offset: 0x2D6AF8C VA: 0x2D6AF8C
	private static bool AreFollowMoveEmoteResourcesReady(GEventShowEmote data) { }

	// RVA: 0x2D6B744 Offset: 0x2D6B744 VA: 0x2D6B744
	private void BatchPlayEmote(GEventShowEmote data) { }

	// RVA: 0x2D6BC10 Offset: 0x2D6BC10 VA: 0x2D6BC10
	private List<TeammateEmoteInfo> ResolveDanceGroupSidesByLocalLayout(EmoteData leadData, List<TeammateEmoteInfo> teammateEmoteInfo) { }

	// RVA: 0x2D6C500 Offset: 0x2D6C500 VA: 0x2D6C500
	public bool TryResolveDanceGroupSide(ulong leaderAccountId, ulong memberAccountId, out EDanceGroupSide side) { }

	// RVA: 0x2D6C614 Offset: 0x2D6C614 VA: 0x2D6C614
	public bool TryGetPosIdByAccount(ulong accountId, out int posId) { }

	// RVA: 0x2D6AA38 Offset: 0x2D6AA38 VA: 0x2D6AA38
	private void BatchStopEmote(GEventShowEmote data) { }

	// RVA: 0x2D6C138 Offset: 0x2D6C138 VA: 0x2D6C138
	private void PlayEmote(UIMaleAvatar avatar, ulong accountId, uint emoteId, List<TeammateEmoteInfo> teammateEmoteInfoList, EDuoEmoteStage eDuoEmoteStage, EmoteExtralInfo extralInfo) { }

	// RVA: 0x2D6CB70 Offset: 0x2D6CB70 VA: 0x2D6CB70
	private bool SetAvatarPosition(UIMaleAvatar avatar, uint emoteID, EDuoEmoteStage eDuoEmoteStage) { }

	// RVA: 0x2D6B664 Offset: 0x2D6B664 VA: 0x2D6B664
	private void BeforeBatchPlayEmote(uint emoteID) { }

	// RVA: 0x2D6D310 Offset: 0x2D6D310 VA: 0x2D6D310
	private void AfterAvatarPlayEmote(uint emoteID, ulong accountID) { }

	// RVA: 0x2D6D4DC Offset: 0x2D6D4DC VA: 0x2D6D4DC
	private void PlayDuoEmote(GEvent _data) { }

	// RVA: 0x2D6D93C Offset: 0x2D6D93C VA: 0x2D6D93C
	private void StopEmote(ulong accountId) { }

	// RVA: 0x2D6DBF4 Offset: 0x2D6DBF4 VA: 0x2D6DBF4
	private void StopEmoteWithInfo(GEvent emoteInfoObj) { }

	// RVA: 0x2D6DEE4 Offset: 0x2D6DEE4 VA: 0x2D6DEE4
	private void StopEmoteWhenEmoteFinish(GEvent _data) { }

	// RVA: 0x2D4ED30 Offset: 0x2D4ED30 VA: 0x2D4ED30
	private void TryStopCurrentDanceGroupEmote(ulong accountId) { }

	// RVA: 0x2D4EB10 Offset: 0x2D4EB10 VA: 0x2D4EB10
	private void TryStopCurrentDuoEmote(ulong accountId) { }

	// RVA: 0x2D4EC20 Offset: 0x2D4EC20 VA: 0x2D4EC20
	private void TryStopCurrentCooperateEmote(ulong accountId) { }

	// RVA: 0x2D6C708 Offset: 0x2D6C708 VA: 0x2D6C708
	private void StopCooperateEmote(ulong accountId, uint emoteId, UIMaleAvatar currentAvatar) { }

	// RVA: 0x2D5A084 Offset: 0x2D5A084 VA: 0x2D5A084
	private void StopDuoEmote(ulong accountId, uint emoteId) { }

	// RVA: 0x2D6E03C Offset: 0x2D6E03C VA: 0x2D6E03C
	private void EmoteFinishEventEmitter(GroupMemberShowEmoteFinishInternalContext ctx) { }

	// RVA: 0x2D6E414 Offset: 0x2D6E414 VA: 0x2D6E414
	private void ReceiveDuoEmoteInviteBehavior(GEvent _data) { }

	// RVA: 0x2D6E5C4 Offset: 0x2D6E5C4 VA: 0x2D6E5C4
	private void ShowAvatarTransform(GEvent _data) { }

	// RVA: 0x2D6E9B0 Offset: 0x2D6E9B0 VA: 0x2D6E9B0
	private void PlayAvatarTransformInTeammates(UIMaleAvatar avatar, ulong accountId, uint transformID, uint transformLevel, uint transformState, uint transformExtraInfo) { }

	// RVA: 0x2D6ED60 Offset: 0x2D6ED60 VA: 0x2D6ED60
	private void ShowLocalAvatarTransformer(GEvent _data) { }

	// RVA: 0x2D6EF30 Offset: 0x2D6EF30 VA: 0x2D6EF30
	public void .ctor() { }

	// RVA: 0x2D71308 Offset: 0x2D71308 VA: 0x2D71308
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2D71400 Offset: 0x2D71400 VA: 0x2D71400
	private void <OnEnterGroupPlayRankEffect>b__208_0(bool isInterrupt) { }

	// RVA: 0x2D715A8 Offset: 0x2D715A8 VA: 0x2D715A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D715B0 Offset: 0x2D715B0 VA: 0x2D715B0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2D715B8 Offset: 0x2D715B8 VA: 0x2D715B8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2D715C0 Offset: 0x2D715C0 VA: 0x2D715C0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EnterGroupEffectType // TypeDefIndex: 19772
{

	// Fields
	public int value__; // 0x0
	public const UIAvatarWindowController.EnterGroupEffectType None = 0;
	public const UIAvatarWindowController.EnterGroupEffectType Rank = 1;
	public const UIAvatarWindowController.EnterGroupEffectType EnterGroupAnim = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TeamAvatar // TypeDefIndex: 19773
{

	// Fields
	public ulong account_id; // 0x10
	public UIMaleAvatar avatar; // 0x18
	public UIPetAvatar pet_avatar; // 0x20
	public uint AsyncCreatePetTicket; // 0x28
	public int pos_id_internal; // 0x2C
	public uint avatar_id; // 0x30
	public uint show_weapon_id; // 0x34
	public WeaponSkinStat show_weapon_skin_stat; // 0x38
	public uint pve_weapon_id; // 0x40
	public uint hand_weapon_id; // 0x44
	public uint group_anim_id; // 0x48
	public uint show_bag_id; // 0x4C
	public bool has_changeavatarid; // 0x50
	public bool forcerefreshbag; // 0x51
	public bool has_leaveteam; // 0x52
	public ulong DuoPlayerAccountId; // 0x58
	public uint TransformerLevel; // 0x60
	public Vector3 OriginalPos; // 0x64

	// Properties
	public int pos_id { get; set; }

	// Methods

	// RVA: 0x2D79AA0 Offset: 0x2D79AA0 VA: 0x2D79AA0
	public int get_pos_id() { }

	// RVA: 0x2D79AF8 Offset: 0x2D79AF8 VA: 0x2D79AF8
	public void set_pos_id(int value) { }

	// RVA: 0x2D79BF0 Offset: 0x2D79BF0 VA: 0x2D79BF0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TeamAvatarPos // TypeDefIndex: 19774
{

	// Fields
	public Vector3 pos; // 0x10
	public Quaternion rotation; // 0x1C
	public Vector3 pos_pet; // 0x2C

	// Methods

	// RVA: 0x2D79BF8 Offset: 0x2D79BF8 VA: 0x2D79BF8
	public void .ctor(Vector3 p, Quaternion r, Vector3 pet_p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarSetting // TypeDefIndex: 19775
{

	// Fields
	public Vector3 avatar_pos; // 0x10
	public Vector3 avatar_rotation; // 0x1C
	public Vector3 avatar_scale; // 0x28
	public Vector3 camera_pos; // 0x34
	public Vector3 camera_rotaion; // 0x40
	public float avatar_input_angle; // 0x4C
	public bool avatar_input; // 0x50

	// Methods

	// RVA: 0x2D79C78 Offset: 0x2D79C78 VA: 0x2D79C78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarPetSetting // TypeDefIndex: 19776
{

	// Fields
	public Vector3 avatar_pos; // 0x10
	public bool showState; // 0x1C
	public float avatar_input_angle; // 0x20

	// Methods

	// RVA: 0x2D79D4C Offset: 0x2D79D4C VA: 0x2D79D4C
	public void .ctor(Vector3 pet_pos) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19777
{

	// Fields
	public static readonly UIAvatarWindowController.<>c <>9; // 0x0
	public static Predicate<int> <>9__173_0; // 0x8
	public static Predicate<int> <>9__226_0; // 0x10
	public static Predicate<int> <>9__229_2; // 0x18
	public static Predicate<int> <>9__229_1; // 0x20
	public static Func<GroupMemberInfo, ulong> <>9__263_0; // 0x28
	public static Predicate<int> <>9__314_0; // 0x30

	// Methods

	// RVA: 0x2D79DA8 Offset: 0x2D79DA8 VA: 0x2D79DA8
	private static void .cctor() { }

	// RVA: 0x2D79E0C Offset: 0x2D79E0C VA: 0x2D79E0C
	public void .ctor() { }

	// RVA: 0x2D79E14 Offset: 0x2D79E14 VA: 0x2D79E14
	internal bool <FixTeammatePosID>b__173_0(int s) { }

	// RVA: 0x2D79E20 Offset: 0x2D79E20 VA: 0x2D79E20
	internal bool <ShowAvatarsCoroutine>b__226_0(int s) { }

	// RVA: 0x2D79E2C Offset: 0x2D79E2C VA: 0x2D79E2C
	internal bool <ShowAvatars>b__229_2(int s) { }

	// RVA: 0x2D79E38 Offset: 0x2D79E38 VA: 0x2D79E38
	internal bool <ShowAvatars>b__229_1(int s) { }

	// RVA: 0x2D79E44 Offset: 0x2D79E44 VA: 0x2D79E44
	internal ulong <OnPlayerJoin>b__263_0(GroupMemberInfo member) { }

	// RVA: 0x2D79E5C Offset: 0x2D79E5C VA: 0x2D79E5C
	internal bool <OnShowAvatarRefreshReserveFakeMember>b__314_0(int s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass206_0 // TypeDefIndex: 19778
{

	// Fields
	public UIAvatarWindowController.TeamAvatar p; // 0x10

	// Methods

	// RVA: 0x2D79E68 Offset: 0x2D79E68 VA: 0x2D79E68
	public void .ctor() { }

	// RVA: 0x2D79E70 Offset: 0x2D79E70 VA: 0x2D79E70
	internal bool <GetOtherEnterGroupEffectType>b__0(GroupMemberInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass207_0 // TypeDefIndex: 19779
{

	// Fields
	public UIAvatarWindowController.TeamAvatar p; // 0x10

	// Methods

	// RVA: 0x2D79EA0 Offset: 0x2D79EA0 VA: 0x2D79EA0
	public void .ctor() { }

	// RVA: 0x2D79EA8 Offset: 0x2D79EA8 VA: 0x2D79EA8
	internal bool <EnterGroupEffectOthers>b__0(GroupMemberInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass209_0 // TypeDefIndex: 19780
{

	// Fields
	public UIAvatarWindowController.TeamAvatar p; // 0x10
	public UIAvatarWindowController <>4__this; // 0x18

	// Methods

	// RVA: 0x2D79ED8 Offset: 0x2D79ED8 VA: 0x2D79ED8
	public void .ctor() { }

	// RVA: 0x2D79EE0 Offset: 0x2D79EE0 VA: 0x2D79EE0
	internal void <OnEnterGroupPlayRankEffect>b__0(bool isInterrupt) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_0 // TypeDefIndex: 19781
{

	// Fields
	public UIAvatarWindowController.TeamAvatar ta; // 0x10
	public UIAvatarWindowController <>4__this; // 0x18

	// Methods

	// RVA: 0x2D7A124 Offset: 0x2D7A124 VA: 0x2D7A124
	public void .ctor() { }

	// RVA: 0x2D7A12C Offset: 0x2D7A12C VA: 0x2D7A12C
	internal void <UpdateAvatarPetShow>b__0(uint ticket, UIPetAvatar petAvatar) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass221_0 // TypeDefIndex: 19782
{

	// Fields
	public uint cloth; // 0x10

	// Methods

	// RVA: 0x2D7A1B4 Offset: 0x2D7A1B4 VA: 0x2D7A1B4
	public void .ctor() { }

	// RVA: 0x2D7A1BC Offset: 0x2D7A1BC VA: 0x2D7A1BC
	internal bool <UpdateGroupAvatarsClothesAndBackpack>b__0(AccountCollectionCustomItemInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass224_0 // TypeDefIndex: 19783
{

	// Fields
	public UIAvatarWindowController <>4__this; // 0x10
	public UIAvatarWindowController.TeamAvatar ta; // 0x18

	// Methods

	// RVA: 0x2D7A1E0 Offset: 0x2D7A1E0 VA: 0x2D7A1E0
	public void .ctor() { }

	// RVA: 0x2D7A1E8 Offset: 0x2D7A1E8 VA: 0x2D7A1E8
	internal void <RecreateTeamAvatar>b__0(uint ticket, UIPetAvatar petAvatar) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass226_0 // TypeDefIndex: 19784
{

	// Fields
	public UIAvatarWindowController.TeamAvatar ta; // 0x10
	public int emptyId; // 0x18
	public UIAvatarWindowController <>4__this; // 0x20

	// Methods

	// RVA: 0x2D7A270 Offset: 0x2D7A270 VA: 0x2D7A270
	public void .ctor() { }

	// RVA: 0x2D7A278 Offset: 0x2D7A278 VA: 0x2D7A278
	internal void <ShowAvatarsCoroutine>b__1(uint ticket, UIPetAvatar petAvatar) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass229_0 // TypeDefIndex: 19785
{

	// Fields
	public UIAvatarWindowController.TeamAvatar ta; // 0x10
	public UIAvatarWindowController <>4__this; // 0x18

	// Methods

	// RVA: 0x2D7A2A0 Offset: 0x2D7A2A0 VA: 0x2D7A2A0
	public void .ctor() { }

	// RVA: 0x2D7A2A8 Offset: 0x2D7A2A8 VA: 0x2D7A2A8
	internal void <ShowAvatars>b__0(uint ticket, UIPetAvatar petAvatar) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass230_0 // TypeDefIndex: 19786
{

	// Fields
	public ulong leaver_id; // 0x10

	// Methods

	// RVA: 0x2D7A400 Offset: 0x2D7A400 VA: 0x2D7A400
	public void .ctor() { }

	// RVA: 0x2D7A408 Offset: 0x2D7A408 VA: 0x2D7A408
	internal bool <OnGroupLeaveNtf>b__0(UIAvatarWindowController.TeamAvatar s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass231_0 // TypeDefIndex: 19787
{

	// Fields
	public UIAvatar avatar; // 0x10

	// Methods

	// RVA: 0x2D7A42C Offset: 0x2D7A42C VA: 0x2D7A42C
	public void .ctor() { }

	// RVA: 0x2D7A434 Offset: 0x2D7A434 VA: 0x2D7A434
	internal bool <IsAvatarTeammate>b__0(UIAvatarWindowController.TeamAvatar s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass248_0 // TypeDefIndex: 19788
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x2D7A458 Offset: 0x2D7A458 VA: 0x2D7A458
	public void .ctor() { }

	// RVA: 0x2D7A460 Offset: 0x2D7A460 VA: 0x2D7A460
	internal bool <GetTeamTargetWeaponSkinId>b__0(UIAvatarWindowController.TeamAvatar o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass252_0 // TypeDefIndex: 19789
{

	// Fields
	public UIAvatarWindowController.TeamAvatar ta; // 0x10

	// Methods

	// RVA: 0x2D7A484 Offset: 0x2D7A484 VA: 0x2D7A484
	public void .ctor() { }

	// RVA: 0x2D7A48C Offset: 0x2D7A48C VA: 0x2D7A48C
	internal bool <RefreshTeamatePVEWeapon>b__0(GroupMemberInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass259_0 // TypeDefIndex: 19790
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x2D7A4BC Offset: 0x2D7A4BC VA: 0x2D7A4BC
	public void .ctor() { }

	// RVA: 0x2D7A4C4 Offset: 0x2D7A4C4 VA: 0x2D7A4C4
	internal bool <UpdateMemberReadyState>b__0(GroupMemberInfo mem) { }

	// RVA: 0x2D7A4E8 Offset: 0x2D7A4E8 VA: 0x2D7A4E8
	internal bool <UpdateMemberReadyState>b__1(UIAvatarWindowController.TeamAvatar avatar) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass260_0 // TypeDefIndex: 19791
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x2D7A50C Offset: 0x2D7A50C VA: 0x2D7A50C
	public void .ctor() { }

	// RVA: 0x2D7A514 Offset: 0x2D7A514 VA: 0x2D7A514
	internal bool <OnSyncOptionalMapResNtf>b__0(UIAvatarWindowController.TeamAvatar s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass264_0 // TypeDefIndex: 19792
{

	// Fields
	public GroupMemberInfo stopper; // 0x10

	// Methods

	// RVA: 0x2D7A538 Offset: 0x2D7A538 VA: 0x2D7A538
	public void .ctor() { }

	// RVA: 0x2D7A540 Offset: 0x2D7A540 VA: 0x2D7A540
	internal bool <onGroupStopNtf>b__0(UIAvatarWindowController.TeamAvatar s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass282_0 // TypeDefIndex: 19793
{

	// Fields
	public UIAvatarWindowController.TeamAvatar teamInfo; // 0x10

	// Methods

	// RVA: 0x2D7A570 Offset: 0x2D7A570 VA: 0x2D7A570
	public void .ctor() { }

	// RVA: 0x2D7A578 Offset: 0x2D7A578 VA: 0x2D7A578
	internal bool <DoTeamAvatarsNeedRefresh>b__0(GroupMemberInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass282_1 // TypeDefIndex: 19794
{

	// Fields
	public uint clothId; // 0x10

	// Methods

	// RVA: 0x2D7A5A8 Offset: 0x2D7A5A8 VA: 0x2D7A5A8
	public void .ctor() { }

	// RVA: 0x2D7A5B0 Offset: 0x2D7A5B0 VA: 0x2D7A5B0
	internal bool <DoTeamAvatarsNeedRefresh>b__1(AccountCollectionCustomItemInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass314_0 // TypeDefIndex: 19795
{

	// Fields
	public KeyValuePair<ulong, int> posKV; // 0x10

	// Methods

	// RVA: 0x2D7A5D4 Offset: 0x2D7A5D4 VA: 0x2D7A5D4
	public void .ctor() { }

	// RVA: 0x2D7A5DC Offset: 0x2D7A5DC VA: 0x2D7A5DC
	internal bool <OnShowAvatarRefreshReserveFakeMember>b__1(GroupReservationShowInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass315_0 // TypeDefIndex: 19796
{

	// Fields
	public KeyValuePair<ulong, int> posKV; // 0x10

	// Methods

	// RVA: 0x2D7A63C Offset: 0x2D7A63C VA: 0x2D7A63C
	public void .ctor() { }

	// RVA: 0x2D7A644 Offset: 0x2D7A644 VA: 0x2D7A644
	internal bool <OnShowAvatarRefreshRematchFakeMember>b__0(RematchPlayer x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass320_0 // TypeDefIndex: 19797
{

	// Fields
	public GroupReservationShowInfo info; // 0x10

	// Methods

	// RVA: 0x2D7A6A4 Offset: 0x2D7A6A4 VA: 0x2D7A6A4
	public void .ctor() { }

	// RVA: 0x2D7A6AC Offset: 0x2D7A6AC VA: 0x2D7A6AC
	internal bool <RemoveReserve>b__0(GroupMemberInfo x) { }

	// RVA: 0x2D7A6DC Offset: 0x2D7A6DC VA: 0x2D7A6DC
	internal bool <RemoveReserve>b__1(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass367_0 // TypeDefIndex: 19798
{

	// Fields
	public UIAvatarWindowController.TeamAvatar p; // 0x10

	// Methods

	// RVA: 0x2D7A70C Offset: 0x2D7A70C VA: 0x2D7A70C
	public void .ctor() { }

	// RVA: 0x2D7A714 Offset: 0x2D7A714 VA: 0x2D7A714
	internal bool <BatchPlayEmote>b__0(TeammateEmoteInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass368_0 // TypeDefIndex: 19799
{

	// Fields
	public EmoteData leadData; // 0x10

	// Methods

	// RVA: 0x2D7A744 Offset: 0x2D7A744 VA: 0x2D7A744
	public void .ctor() { }

	// RVA: 0x2D7A74C Offset: 0x2D7A74C VA: 0x2D7A74C
	internal bool <ResolveDanceGroupSidesByLocalLayout>b__0(TeammateEmoteInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass371_0 // TypeDefIndex: 19800
{

	// Fields
	public UIAvatarWindowController.TeamAvatar p; // 0x10

	// Methods

	// RVA: 0x2D7A77C Offset: 0x2D7A77C VA: 0x2D7A77C
	public void .ctor() { }

	// RVA: 0x2D7A784 Offset: 0x2D7A784 VA: 0x2D7A784
	internal bool <BatchStopEmote>b__0(TeammateEmoteInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass372_0 // TypeDefIndex: 19801
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x2D7A7B4 Offset: 0x2D7A7B4 VA: 0x2D7A7B4
	public void .ctor() { }

	// RVA: 0x2D7A7BC Offset: 0x2D7A7BC VA: 0x2D7A7BC
	internal bool <PlayEmote>b__0(TeammateEmoteInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass387_0 // TypeDefIndex: 19802
{

	// Fields
	public UIAvatarWindowController.TeamAvatar p; // 0x10

	// Methods

	// RVA: 0x2D7A7E0 Offset: 0x2D7A7E0 VA: 0x2D7A7E0
	public void .ctor() { }

	// RVA: 0x2D7A7E8 Offset: 0x2D7A7E8 VA: 0x2D7A7E8
	internal bool <ShowAvatarTransform>b__0(GroupMemberInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ChatBubbleCoroutine>d__157 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19803
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarWindowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D7A818 Offset: 0x2D7A818 VA: 0x2D7A818
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D7A844 Offset: 0x2D7A844 VA: 0x2D7A844 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D7A848 Offset: 0x2D7A848 VA: 0x2D7A848 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D7AA68 Offset: 0x2D7AA68 VA: 0x2D7AA68 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D7AA70 Offset: 0x2D7AA70 VA: 0x2D7AA70 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D7AAB0 Offset: 0x2D7AAB0 VA: 0x2D7AAB0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <EnterGroupPlayIdleEffectCoroutine>d__201 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19804
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarWindowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D7AAB8 Offset: 0x2D7AAB8 VA: 0x2D7AAB8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D7AAE4 Offset: 0x2D7AAE4 VA: 0x2D7AAE4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D7AAE8 Offset: 0x2D7AAE8 VA: 0x2D7AAE8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D7AC44 Offset: 0x2D7AC44 VA: 0x2D7AC44 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D7AC4C Offset: 0x2D7AC4C VA: 0x2D7AC4C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D7AC8C Offset: 0x2D7AC8C VA: 0x2D7AC8C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <EnterGroupPlayIdleEffectCoroutine>d__202 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19805
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarWindowController.TeamAvatar p; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D7AC94 Offset: 0x2D7AC94 VA: 0x2D7AC94
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D7ACC0 Offset: 0x2D7ACC0 VA: 0x2D7ACC0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D7ACC4 Offset: 0x2D7ACC4 VA: 0x2D7ACC4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D7AE2C Offset: 0x2D7AE2C VA: 0x2D7AE2C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D7AE34 Offset: 0x2D7AE34 VA: 0x2D7AE34 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D7AE74 Offset: 0x2D7AE74 VA: 0x2D7AE74 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GroupJoinCoroutine>d__210 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19806
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarWindowController <>4__this; // 0x20
	public UiLobbygroupJoinContext ctx; // 0x28
	public int coroutineKey; // 0x30
	private List<ulong> <joinedMemberIds>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D7AE7C Offset: 0x2D7AE7C VA: 0x2D7AE7C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D7AEA8 Offset: 0x2D7AEA8 VA: 0x2D7AEA8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D7AEAC Offset: 0x2D7AEAC VA: 0x2D7AEAC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D7B7D8 Offset: 0x2D7B7D8 VA: 0x2D7B7D8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D7B7E0 Offset: 0x2D7B7E0 VA: 0x2D7B7E0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D7B820 Offset: 0x2D7B820 VA: 0x2D7B820 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAvatarShowPose>d__253 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19807
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarWindowController <>4__this; // 0x20
	public UIMaleAvatar avatar; // 0x28
	public float seconds; // 0x30
	private EFrontendUIType <preCamera>5__2; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D7B828 Offset: 0x2D7B828 VA: 0x2D7B828
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D7B854 Offset: 0x2D7B854 VA: 0x2D7B854 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D7B858 Offset: 0x2D7B858 VA: 0x2D7B858 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D7BA94 Offset: 0x2D7BA94 VA: 0x2D7BA94 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D7BA9C Offset: 0x2D7BA9C VA: 0x2D7BA9C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D7BADC Offset: 0x2D7BADC VA: 0x2D7BADC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshLobbyCameraAfterResize>d__124 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19808
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarWindowController <>4__this; // 0x20
	private int <waitFrames>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D7BAE4 Offset: 0x2D7BAE4 VA: 0x2D7BAE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D7BB10 Offset: 0x2D7BB10 VA: 0x2D7BB10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D7BB14 Offset: 0x2D7BB14 VA: 0x2D7BB14 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D7BDE8 Offset: 0x2D7BDE8 VA: 0x2D7BDE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D7BDF0 Offset: 0x2D7BDF0 VA: 0x2D7BDF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D7BE30 Offset: 0x2D7BE30 VA: 0x2D7BE30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowAvatarsCoroutine>d__226 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19809
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarWindowController <>4__this; // 0x20
	private UIAvatarWindowController.<>c__DisplayClass226_0 <>8__1; // 0x28
	public List<ulong> joinedMemberIds; // 0x30
	private Dictionary<int, UIAvatarWindowController.TeamAvatar> <teammatePositionMapping>5__2; // 0x38
	private GroupMemberInfo <member>5__3; // 0x40
	private UIMaleAvatar <teammate>5__4; // 0x48
	private UIFrontEndScene <current_scene>5__5; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D7BE38 Offset: 0x2D7BE38 VA: 0x2D7BE38
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D7BE64 Offset: 0x2D7BE64 VA: 0x2D7BE64 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D7BE68 Offset: 0x2D7BE68 VA: 0x2D7BE68 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D7EB98 Offset: 0x2D7EB98 VA: 0x2D7EB98 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D7EBA0 Offset: 0x2D7EBA0 VA: 0x2D7EBA0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D7EBE0 Offset: 0x2D7EBE0 VA: 0x2D7EBE0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TeammateChatBubbleCoroutine>d__158 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19810
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarWindowController <>4__this; // 0x20
	public UIAvatarWindowController.TeamAvatar ta; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D7EBE8 Offset: 0x2D7EBE8 VA: 0x2D7EBE8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D7EC14 Offset: 0x2D7EC14 VA: 0x2D7EC14 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D7EC18 Offset: 0x2D7EC18 VA: 0x2D7EC18 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D7EE34 Offset: 0x2D7EE34 VA: 0x2D7EE34 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D7EE3C Offset: 0x2D7EE3C VA: 0x2D7EE3C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D7EE7C Offset: 0x2D7EE7C VA: 0x2D7EE7C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
