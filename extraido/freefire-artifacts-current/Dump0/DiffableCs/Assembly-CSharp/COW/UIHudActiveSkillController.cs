// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudActiveSkillController : UIHudButtonBaseController, INotifyHudConfigChanged // TypeDefIndex: 21080
{

	// Fields
	public const uint VISIBILITY_STATE_EighthLand = 268435456;
	public const uint VISIBILITY_STATE_IIVFloatingLand = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	public const uint VISIBILITY_STATE_FOLLOWDRIVER = 134217728;
	public const uint VISIBILITY_STATE_AIR_VORTEX = 67108864;
	private bool m_HiddenByAirVortexOrSnowOwl; // 0xB8
	private const string EXTRA_BG_SPRITE_POWER_UP = "FF_UI_ingame_Ninth_GP_SkillMighty_Upgrade_SkillBtn_glow_bg";
	private const string POWER_UP_GLOW_BG_NAME = "PowerUpGlowBg";
	private const string DEFAULT_TAKE_EFFECT_PROGRESS_SPRITE = "UI_normal_ring";
	private const int TECH_DEVICE_SKILL_HUD_DEFAULT_INDEX = 1;
	private UIHudActiveSkillView m_View; // 0xC0
	private int m_Index; // 0xC8
	private OOADMBAGAPO m_ActiveSkill; // 0xD0
	private GMMMMILOFCE m_EnergyHudSkill; // 0xD8
	private bool m_EnergyHudHasData; // 0xE0
	private bool m_EnergyHudWasFull; // 0xE1
	private bool m_EnergyHudWasTakingEffect; // 0xE2
	private bool m_EnergyHudWasInLongCooldown; // 0xE3
	private ResourceID m_AppliedTakeEffectProgressSprite; // 0xE4
	private ResourceID m_AppliedRetriggerEffectRes; // 0xE8
	private NetworkPet m_LocalPet; // 0xF0
	private float m_BanSkillStartTime; // 0xF8
	private float m_BanSkillEndTime; // 0xFC
	private float m_BanSkillDuration; // 0x100
	private bool m_IsBanTipsShowed; // 0x104
	private string m_StrButtonAction; // 0x108
	private float multiscale; // 0x110
	private float m_BGRangeRadius; // 0x114
	private Vector3 m_DefaultPos; // 0x118
	private UIHudActiveSkillController.EBtnType m_BtnType; // 0x124
	private bool m_IsChargeBtn; // 0x128
	private float m_ChargeTime; // 0x12C
	private bool m_IsThrowSkillLineOn; // 0x130
	private bool m_IsEffectTipsShowed; // 0x131
	private bool m_IsCDTipsShowed; // 0x132
	private BitArray m_InvalidUseState; // 0x138
	private AudioResource m_DragSkillSound; // 0x140
	private uint m_DragSkillSoundDelayCall; // 0x148
	private uint m_ReduceCDEffectId; // 0x14C
	private uint m_ReviveFlyingPetHintVfxId; // 0x150
	private bool m_isTechDeviceSkillHud; // 0x154
	private int m_TouchKey; // 0x158
	private EntityVisualEffectManager m_VfxMgr; // 0x160
	private Dictionary<uint, uint> m_OneShotVfxIds; // 0x168
	private UIHudSkillMightyEnergyController m_SkillMightyEnergyCtrl; // 0x170
	private UISprite m_PowerUpGlowBgSprite; // 0x178
	private BAIENMJIEEB m_BorrowedSkillCard; // 0x180
	private VisualInstanceHolder m_BorrowedSkillVfx; // 0x188
	private Animation m_BorrowedSkillAnimation; // 0x190
	private uint m_BorrowedSkillTipsDelayCall; // 0x198
	private const string BorrowedSkillAnimationName = "UIFX_UIHudActiveSkill_BtnActiveSkill_SkillSprite";
	private const float BorrowedSkillRevealDuration = 2;
	private const string BorrowedSkillTipsLocKey = "T_56_HJH_CSRANDOMEVENT_STEALSKILL_TIP";
	private List<GameObject> m_PetSkillAnimationGameObject; // 0x1A0
	private VisualInstanceHolder m_UIFXCanUseHolder; // 0x1A8
	private VisualInstanceHolder m_UIFXCopiedSkillHolder; // 0x1B0
	private GameObject m_playerSkillBloodPoolHighLightVfx; // 0x1B8
	private ResourceID m_playerSkillBloodPoolHighLightVfxResId; // 0x1C0
	private static readonly Color IconDefaultColor; // 0x0
	private static readonly Color IconInvalidColor; // 0x10
	private uint m_LastCanRetriggerCnt; // 0x1C4
	private int m_lastCanUsePhaseCount; // 0x1C8
	private uint m_SkillCdReducedVfxHolder; // 0x1CC
	private ResourceID m_CurrentSkillCdVfxResId; // 0x1D0
	private bool m_IsHolding; // 0x1D4
	private bool m_HiddenByShootingGame; // 0x1D5
	private float m_BtnDownTime; // 0x1D8
	private readonly ResourceID m_ElectricGirlBigHealAlertVfxRes; // 0x1DC
	private VisualInstanceHolder m_ElectricGirlBigHealAlertVfx; // 0x1E0
	private readonly ResourceID m_ElectricGirlBindTargetVfxRes; // 0x1E8
	private VisualInstanceHolder m_ElectricGirlBindTargetVfx; // 0x1F0
	private readonly ResourceID m_ElectricGirlCanBindVfxRes; // 0x1F8
	private VisualInstanceHolder m_ElectricGirlCanBindVfx; // 0x200
	private bool m_HasShowHomerGuide; // 0x208
	private bool m_IsHomerActiveSkill; // 0x209
	private bool m_HasShowHomerNotFindGuide; // 0x20A
	private uint m_DelayCallId; // 0x20C
	private UITutorialWithCharacterForGlobalMissionController m_TutController; // 0x210
	private uint m_WaitingToPerksVfxHolder; // 0x218

	// Properties
	private EntityVisualEffectManager VfxMgr { get; }

	// Methods

	// RVA: 0x33C8E10 Offset: 0x33C8E10 VA: 0x33C8E10
	private EntityVisualEffectManager get_VfxMgr() { }

	// RVA: 0x33C8EA0 Offset: 0x33C8EA0 VA: 0x33C8EA0
	public void SetAsTechDeviceSkillHud() { }

	// RVA: 0x33C8FD0 Offset: 0x33C8FD0 VA: 0x33C8FD0
	private int GetTechDeviceSkillHudIndex(Player player) { }

	// RVA: 0x33C9404 Offset: 0x33C9404 VA: 0x33C9404
	private void RefreshTechDeviceSkillHudIndex(Player player) { }

	// RVA: 0x33C94F8 Offset: 0x33C94F8 VA: 0x33C94F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x33C95A4 Offset: 0x33C95A4 VA: 0x33C95A4 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x33C9604 Offset: 0x33C9604 VA: 0x33C9604
	public static bool DontDestroy() { }

	// RVA: 0x33C9650 Offset: 0x33C9650 VA: 0x33C9650 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33C98E4 Offset: 0x33C98E4 VA: 0x33C98E4
	private void InitIsNewUI() { }

	// RVA: 0x33C9200 Offset: 0x33C9200 VA: 0x33C9200
	private void ChangeSkillBG() { }

	// RVA: 0x33C9A1C Offset: 0x33C9A1C VA: 0x33C9A1C
	private void RefreshPowerUpGlowBg() { }

	// RVA: 0x33C9C38 Offset: 0x33C9C38 VA: 0x33C9C38
	private uint GetCurrentActiveSkillId() { }

	// RVA: 0x33C9CC0 Offset: 0x33C9CC0 VA: 0x33C9CC0
	private bool ShouldShowPowerUpGlowBg(uint skillId) { }

	// RVA: 0x33C9E4C Offset: 0x33C9E4C VA: 0x33C9E4C
	private UISprite GetPowerUpGlowBgSprite(bool createIfMissing) { }

	// RVA: 0x33C9B44 Offset: 0x33C9B44 VA: 0x33C9B44
	private void HidePowerUpGlowBg() { }

	// RVA: 0x33CA240 Offset: 0x33CA240 VA: 0x33CA240 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x33CC128 Offset: 0x33CC128 VA: 0x33CC128
	private void OnSkillHoldingChange(uint skillID) { }

	// RVA: 0x33CC4C8 Offset: 0x33CC4C8 VA: 0x33CC4C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33CBE48 Offset: 0x33CBE48 VA: 0x33CBE48
	private void OnFollowDriverStateChanged() { }

	// RVA: 0x33CD814 Offset: 0x33CD814 VA: 0x33CD814 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x33CD874 Offset: 0x33CD874 VA: 0x33CD874
	private string OnBotAgentGetRunTimeData() { }

	// RVA: 0x33CD900 Offset: 0x33CD900 VA: 0x33CD900
	private static bool ShouldInterruptFollowEmote(string skillType) { }

	// RVA: 0x33CDBF0 Offset: 0x33CDBF0 VA: 0x33CDBF0
	private static void InterruptFollowEmoteForActiveSkill() { }

	// RVA: 0x33CDD2C Offset: 0x33CDD2C VA: 0x33CDD2C Slot: 45
	protected override void RefreshVisibility(bool move = false) { }

	// RVA: 0x33CE0F4 Offset: 0x33CE0F4 VA: 0x33CE0F4
	private void OnSkillConditionChanged(uint skillID) { }

	// RVA: 0x33CE2F4 Offset: 0x33CE2F4 VA: 0x33CE2F4
	public bool IsCopiedSkill() { }

	// RVA: 0x33CC1B4 Offset: 0x33CC1B4 VA: 0x33CC1B4
	private void RefreshUseState() { }

	// RVA: 0x33CE374 Offset: 0x33CE374 VA: 0x33CE374
	private void TryShowUIFXCopiedSkill() { }

	// RVA: 0x33CE5E4 Offset: 0x33CE5E4 VA: 0x33CE5E4
	private void OnEPChanged(GEvent data) { }

	// RVA: 0x33CEB30 Offset: 0x33CEB30 VA: 0x33CEB30
	private void OnSkillSkinChange() { }

	// RVA: 0x33CE6C8 Offset: 0x33CE6C8 VA: 0x33CE6C8
	private void UpdateBloodPoolEffect() { }

	// RVA: 0x33CEB90 Offset: 0x33CEB90 VA: 0x33CEB90 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x33CEC28 Offset: 0x33CEC28 VA: 0x33CEC28
	private void RefreshVisibilityWithSkillType(UInt128 activeGroup) { }

	// RVA: 0x33CEDBC Offset: 0x33CEDBC VA: 0x33CEDBC
	public void OnAddLocalPlayer() { }

	// RVA: 0x33CF7B0 Offset: 0x33CF7B0 VA: 0x33CF7B0
	public void SetActiveSkill() { }

	// RVA: 0x33CF810 Offset: 0x33CF810 VA: 0x33CF810
	private void HideActiveSkill() { }

	// RVA: 0x33C9180 Offset: 0x33C9180 VA: 0x33C9180
	public void SetIndex(int index) { }

	// RVA: 0x33CFA7C Offset: 0x33CFA7C VA: 0x33CFA7C
	public int GetIndex() { }

	// RVA: 0x33CFADC Offset: 0x33CFADC VA: 0x33CFADC
	public void OnActiveSkillAdded(uint index) { }

	// RVA: 0x33CFCB8 Offset: 0x33CFCB8 VA: 0x33CFCB8
	public void PlaySkillPowerUpSelectedEffectIfTakingEffect() { }

	// RVA: 0x33CFD30 Offset: 0x33CFD30 VA: 0x33CFD30
	public bool IsInRetriggerStage() { }

	// RVA: 0x33CFDD0 Offset: 0x33CFDD0 VA: 0x33CFDD0
	private void SetCanRetriggerCnt() { }

	// RVA: 0x33CFF04 Offset: 0x33CFF04 VA: 0x33CFF04
	public bool IsSkillTakingEffect() { }

	// RVA: 0x33CEE24 Offset: 0x33CEE24 VA: 0x33CEE24
	public void ShowActiveSkill() { }

	// RVA: 0x33D07C4 Offset: 0x33D07C4 VA: 0x33D07C4
	private void OnSpectatorShowTargetHud(bool show) { }

	// RVA: 0x33D083C Offset: 0x33D083C VA: 0x33D083C
	private void OnShowForceTutorialGuide(uint tutoriaEvent) { }

	// RVA: 0x33D0970 Offset: 0x33D0970 VA: 0x33D0970
	private void OnObTargetChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x33D09D4 Offset: 0x33D09D4 VA: 0x33D09D4
	private void OnObTargetSkillChanged(UiCurrentPlayerSkillChangedContext ctx) { }

	// RVA: 0x33D051C Offset: 0x33D051C VA: 0x33D051C
	private void SetEnhanced(uint skillLevel) { }

	// RVA: 0x33D0A38 Offset: 0x33D0A38 VA: 0x33D0A38
	private void OnAddLocalPet() { }

	// RVA: 0x33D0BA0 Offset: 0x33D0BA0 VA: 0x33D0BA0
	private void OnChangActiveSkillState(uint skillId, bool isBan) { }

	// RVA: 0x33CD688 Offset: 0x33CD688 VA: 0x33CD688
	private void ResetBanState() { }

	// RVA: 0x33D0D20 Offset: 0x33D0D20 VA: 0x33D0D20
	public float BanSkillProgress() { }

	// RVA: 0x33D0DE8 Offset: 0x33D0DE8 VA: 0x33D0DE8
	private void OnUpdateSkillIcon() { }

	// RVA: 0x33CFF78 Offset: 0x33CFF78 VA: 0x33CFF78
	public void UpdateIcon() { }

	// RVA: 0x33CD360 Offset: 0x33CD360 VA: 0x33CD360
	private void ApplySkillSkin(ResourceID progressSprite, ResourceID retriggerEffectRes) { }

	// RVA: 0x33D03C4 Offset: 0x33D03C4 VA: 0x33D03C4
	private void RefreshTutorialLabel() { }

	// RVA: 0x33CFB60 Offset: 0x33CFB60 VA: 0x33CFB60
	private void PlayReadyAgainEffect() { }

	// RVA: 0x33D1014 Offset: 0x33D1014 VA: 0x33D1014
	private void SetInvalidUseState(uint flag, bool isInvalid) { }

	// RVA: 0x33CB5C0 Offset: 0x33CB5C0 VA: 0x33CB5C0
	private void ResetEnergySkillHud() { }

	// RVA: 0x33D0160 Offset: 0x33D0160 VA: 0x33D0160
	private void UpdateEnergySkillHud(GMMMMILOFCE energySkill) { }

	// RVA: 0x33D10F8 Offset: 0x33D10F8 VA: 0x33D10F8
	private void RefreshAirVortexSkillVisibility() { }

	// RVA: 0x33D1254 Offset: 0x33D1254 VA: 0x33D1254
	protected void Update() { }

	// RVA: 0x33D3314 Offset: 0x33D3314 VA: 0x33D3314
	private void OnActionCancelPressed() { }

	// RVA: 0x33D34B4 Offset: 0x33D34B4 VA: 0x33D34B4
	private void OnChangeCancelHudTarget(int newTarget) { }

	// RVA: 0x33D3610 Offset: 0x33D3610 VA: 0x33D3610
	private void OnMiniPhaseChanged(uint id) { }

	// RVA: 0x33D2914 Offset: 0x33D2914 VA: 0x33D2914
	private void UpdateReviveFlyingPetHint() { }

	// RVA: 0x33CB54C Offset: 0x33CB54C VA: 0x33CB54C
	private void ClearReviveFlyingPetHint() { }

	// RVA: 0x33D2EF4 Offset: 0x33D2EF4 VA: 0x33D2EF4
	private void ShowPetSkillAnim(bool show) { }

	// RVA: 0x33D3684 Offset: 0x33D3684 VA: 0x33D3684
	private void OnMiniGameStart(int value) { }

	// RVA: 0x33D37B0 Offset: 0x33D37B0 VA: 0x33D37B0
	private void OnMiniGameClose() { }

	// RVA: 0x33D3868 Offset: 0x33D3868 VA: 0x33D3868
	private void OnSecondSkillTutorialShow() { }

	// RVA: 0x33D39A8 Offset: 0x33D39A8 VA: 0x33D39A8
	private void TryResetDragBtn() { }

	// RVA: 0x33CDDA4 Offset: 0x33CDDA4 VA: 0x33CDDA4
	private void ResetDragBtn() { }

	// RVA: 0x33D3C74 Offset: 0x33D3C74 VA: 0x33D3C74
	public void OnPinMark() { }

	// RVA: 0x33D3EAC Offset: 0x33D3EAC VA: 0x33D3EAC Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x33D4614 Offset: 0x33D4614 VA: 0x33D4614
	private UIHudActiveSkillController.EBtnDownFailReason CanBtnDown() { }

	// RVA: 0x33D4AA4 Offset: 0x33D4AA4 VA: 0x33D4AA4 Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x33D4CC0 Offset: 0x33D4CC0 VA: 0x33D4CC0
	public void ForceBtnUpFromParentVisibility() { }

	// RVA: 0x33CE1F4 Offset: 0x33CE1F4 VA: 0x33CE1F4
	private void OnElectricGirlAimeTarget() { }

	// RVA: 0x33D0E58 Offset: 0x33D0E58 VA: 0x33D0E58
	private void TryShowElectricGirlCancelBtn() { }

	// RVA: 0x33D504C Offset: 0x33D504C VA: 0x33D504C
	private void OnElectricGirlBigHealAlert(uint skillId, uint _alertBigHeal) { }

	// RVA: 0x33D4EE8 Offset: 0x33D4EE8 VA: 0x33D4EE8
	private void ShowElectricGirlBigHealAlert(bool show) { }

	// RVA: 0x33D4D84 Offset: 0x33D4D84 VA: 0x33D4D84
	private void ShowElectricGirlBindVfx(bool show) { }

	// RVA: 0x33D50F8 Offset: 0x33D50F8 VA: 0x33D50F8
	private void OnElectricSkillStatusChange(uint skillId, uint _newState) { }

	// RVA: 0x33D5280 Offset: 0x33D5280 VA: 0x33D5280
	private void OnSkillCancelBtnClick() { }

	// RVA: 0x33CD6EC Offset: 0x33CD6EC VA: 0x33CD6EC
	private void ClearDragSound() { }

	// RVA: 0x33CB74C Offset: 0x33CB74C VA: 0x33CB74C
	private void ResetGuideFlag() { }

	// RVA: 0x33D53A4 Offset: 0x33D53A4 VA: 0x33D53A4
	private void OnEquipGunShowHomerGuide(LGDPEFPFOBK newItem) { }

	// RVA: 0x33D571C Offset: 0x33D571C VA: 0x33D571C
	private void DelayShowHomerSkillHint() { }

	// RVA: 0x33D5890 Offset: 0x33D5890 VA: 0x33D5890
	private void OnHomerNotFindEnemy() { }

	// RVA: 0x33D5D2C Offset: 0x33D5D2C VA: 0x33D5D2C
	private void CloseNotFindEnemyGuide() { }

	// RVA: 0x33D2CF4 Offset: 0x33D2CF4 VA: 0x33D2CF4
	private void RepeatShowHomerGuide() { }

	// RVA: 0x33D5E04 Offset: 0x33D5E04 VA: 0x33D5E04
	private void SetBuildGuideClickHint(uint guideType) { }

	// RVA: 0x33D5F4C Offset: 0x33D5F4C VA: 0x33D5F4C
	private void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x33D3A20 Offset: 0x33D3A20 VA: 0x33D3A20
	private void SetRightAxisEnabled(bool enabled) { }

	// RVA: 0x33D6258 Offset: 0x33D6258 VA: 0x33D6258 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x33CF908 Offset: 0x33CF908 VA: 0x33CF908
	private void TryEnableTouchThroughArea() { }

	// RVA: 0x33D48C0 Offset: 0x33D48C0 VA: 0x33D48C0
	private string GetActiveSkillBanKey() { }

	// RVA: 0x33D2AE8 Offset: 0x33D2AE8 VA: 0x33D2AE8
	private void UpdateShowNextCanPressTimeTxt() { }

	// RVA: 0x33D65AC Offset: 0x33D65AC VA: 0x33D65AC
	public UIButton GetBtn() { }

	// RVA: 0x33CBAD8 Offset: 0x33CBAD8 VA: 0x33CBAD8
	private void ShowRefreshCdView() { }

	// RVA: 0x33CBBFC Offset: 0x33CBBFC VA: 0x33CBBFC
	private void RefreshEffectingPauseView() { }

	// RVA: 0x33D6614 Offset: 0x33D6614 VA: 0x33D6614
	private void OnSkillPerksStatusChangeEvent(uint skillId) { }

	// RVA: 0x33CB828 Offset: 0x33CB828 VA: 0x33CB828
	private void RefreshSkillPerksBtn() { }

	// RVA: 0x33D66A0 Offset: 0x33D66A0 VA: 0x33D66A0
	private void ShowSkillPerksVfx(LCIOEBAJDMG skillPerksStatus) { }

	// RVA: 0x33D700C Offset: 0x33D700C VA: 0x33D700C
	private void OnSkillPerksBtnClick() { }

	// RVA: 0x33D714C Offset: 0x33D714C VA: 0x33D714C
	private void EventPlayVfxWithDuration(uint skillId, uint _resIdUint) { }

	// RVA: 0x33D249C Offset: 0x33D249C VA: 0x33D249C
	private void UpdateBorrowedSkillVfx() { }

	// RVA: 0x33CD1C8 Offset: 0x33CD1C8 VA: 0x33CD1C8
	private void ClearBorrowedSkillVfx() { }

	// RVA: 0x33D6D24 Offset: 0x33D6D24 VA: 0x33D6D24
	private void PlayOneShotVfx(ResourceID resId, Transform trans, float duration = 3) { }

	// RVA: 0x33D6360 Offset: 0x33D6360 VA: 0x33D6360
	private void DetachAllOneShotVfx() { }

	// RVA: 0x33D725C Offset: 0x33D725C VA: 0x33D725C
	private void ShowReduceCDEffect() { }

	// RVA: 0x33D7488 Offset: 0x33D7488 VA: 0x33D7488
	private void OnShowEclipseManSkillRefreshEffect() { }

	// RVA: 0x33CC004 Offset: 0x33CC004 VA: 0x33CC004
	private void InitSkillMightyEnergy() { }

	// RVA: 0x33D75AC Offset: 0x33D75AC VA: 0x33D75AC
	private void OnSkillMightyEnergyEvent(uint id, uint newValue) { }

	[IDTag(1)]
	// RVA: 0x33CF664 Offset: 0x33CF664 VA: 0x33CF664
	private void TryOpenSkillMightyEnergyCtrl() { }

	[IDTag(0)]
	// RVA: 0x33D762C Offset: 0x33D762C VA: 0x33D762C
	private void TryOpenSkillMightyEnergyCtrl(uint currentValue) { }

	// RVA: 0x33D783C Offset: 0x33D783C VA: 0x33D783C
	private bool IsSkillMightyEnergyFeatureAvailable(Player player) { }

	// RVA: 0x33C931C Offset: 0x33C931C VA: 0x33C931C
	private void ReleaseSkillMightyEnergyCtrl() { }

	// RVA: 0x33D7928 Offset: 0x33D7928 VA: 0x33D7928 Slot: 60
	public void NotifyHudConfigChanged(HudConfigItem config) { }

	// RVA: 0x33D7990 Offset: 0x33D7990 VA: 0x33D7990
	public bool TryGetSkillMightyEnergyFillSpriteWorldPosition(out Vector3 worldPosition) { }

	// RVA: 0x33D059C Offset: 0x33D059C VA: 0x33D059C
	private void UpdateSkillMightyEnergySide() { }

	// RVA: 0x33D7AD4 Offset: 0x33D7AD4 VA: 0x33D7AD4
	public void .ctor() { }

	// RVA: 0x33D7C78 Offset: 0x33D7C78 VA: 0x33D7C78
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x33D7CD0 Offset: 0x33D7CD0 VA: 0x33D7CD0
	private void <OnBtnDown>b__146_0() { }

	[CompilerGenerated]
	// RVA: 0x33D7DC4 Offset: 0x33D7DC4 VA: 0x33D7DC4
	private void <ShowSkillPerksVfx>b__188_0() { }

	[CompilerGenerated]
	// RVA: 0x33D7EB8 Offset: 0x33D7EB8 VA: 0x33D7EB8
	private void <UpdateBorrowedSkillVfx>b__191_0() { }

	// RVA: 0x33D8040 Offset: 0x33D8040 VA: 0x33D8040
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x33D8048 Offset: 0x33D8048 VA: 0x33D8048
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33D8050 Offset: 0x33D8050 VA: 0x33D8050
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x33D8058 Offset: 0x33D8058 VA: 0x33D8058
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x33D8060 Offset: 0x33D8060 VA: 0x33D8060
	public void <>iFixBaseProxy_RefreshVisibility(bool P0) { }

	// RVA: 0x33D8068 Offset: 0x33D8068 VA: 0x33D8068
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }

	// RVA: 0x33D8070 Offset: 0x33D8070 VA: 0x33D8070
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x33D8078 Offset: 0x33D8078 VA: 0x33D8078
	public void <>iFixBaseProxy_OnBtnUp() { }

	// RVA: 0x33D8080 Offset: 0x33D8080 VA: 0x33D8080
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EInvalidUseReason // TypeDefIndex: 21077
{

	// Fields
	public int value__; // 0x0
	public const UIHudActiveSkillController.EInvalidUseReason InCD = 1;
	public const UIHudActiveSkillController.EInvalidUseReason RetriggerTimesLimit = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBtnType // TypeDefIndex: 21078
{

	// Fields
	public int value__; // 0x0
	public const UIHudActiveSkillController.EBtnType Click = 0;
	public const UIHudActiveSkillController.EBtnType Drag = 1;
	public const UIHudActiveSkillController.EBtnType Press = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EBtnDownFailReason // TypeDefIndex: 21079
{

	// Fields
	public int value__; // 0x0
	public const UIHudActiveSkillController.EBtnDownFailReason None = 0;
	public const UIHudActiveSkillController.EBtnDownFailReason InUse = 1;
	public const UIHudActiveSkillController.EBtnDownFailReason InCD = 2;
	public const UIHudActiveSkillController.EBtnDownFailReason Ban = 3;
	public const UIHudActiveSkillController.EBtnDownFailReason CannotCharge = 4;
}
