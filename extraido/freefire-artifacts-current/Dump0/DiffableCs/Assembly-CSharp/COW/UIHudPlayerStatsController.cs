// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPlayerStatsController : UIBaseController // TypeDefIndex: 21816
{

	// Fields
	private UIHudPlayerStatsView m_View; // 0xB0
	private HMGPJFPFGNN m_BindPlayer; // 0xB8
	private Player m_Player; // 0xD0
	private UIModelMatch m_ModelMatch; // 0xD8
	private bool m_IsPlayerDieing; // 0xE0
	private MutableString m_HPTextBuilder; // 0xE8
	public readonly float ColorPlayerStatsAlpha; // 0xF0
	public readonly Color ColorDisableEquipmentStat; // 0xF4
	private Coroutine m_MaxChangeHpBarChangeCor; // 0x108
	private bool m_ShowEclipseManExecuteBar; // 0x110
	private bool m_HasShowEclipseManFlashEffect; // 0x111
	private int m_EclipseManExecuteValue; // 0x114
	private VisualInstanceHolder m_ExecuteBarHeadVfxHolder; // 0x118
	private bool m_IsShowMedKitHp; // 0x120
	private int MedKitHp; // 0x124
	private int m_MedKitBaseHp; // 0x128
	private UGC_CommonHudSwitchController.ESwitchValue m_IsHPNodeVisibilityByUGC; // 0x12C
	private UGC_CommonHudSwitchController.ESwitchValue m_IsEPNodeVisibilityByUGC; // 0x130
	private UGC_CommonHudSwitchController.ESwitchValue m_IsSkillsNodeVisibilityByUGC; // 0x134
	private UIHudPlayerStatsSPEPType1Controller m_SPEPType1Ctrl; // 0x138
	private UIHudPlayerStatsSPEPType2Controller m_SPEPType2Ctrl; // 0x140
	private UIHudPlayerStatsController.EHpBarIconVfx m_CurHpBarIconVfx; // 0x148
	private const int SkillMaxY = 47;
	private const int SkillMiddleY = 28;
	private const int SkillLowY = 12;
	private const int SkillOffSetY_LvSysShow = 40;
	private const int SkillOffsetY_MetropolisShow = 42;
	private const int LevelSysY_EPShow = 41;
	private const int LevelSysY_EPHide = 28;
	private const float MetropolisY_EPShow = 30;
	private const float MetropolisY_EPHide = 16;
	private bool m_InHypeMode; // 0x14C
	private float HypeNodePosY_EPShow; // 0x150
	private float HypeNodePosY_EPHide; // 0x154
	private float m_LastEffectTime; // 0x158
	private float m_EffectAnimationTime; // 0x15C
	private uint m_DelayCallID; // 0x160
	private uint m_AddExpDelayCallID; // 0x164
	private UIHudSkillKnockDownBleedController m_KnockedDownBleedCtrl; // 0x168
	private bool m_LongPressed; // 0x170
	private UIHudPlayerStatsController.ELongPressType m_LongPressedType; // 0x174
	private UIHudPlayerStatsController.ELongPressType m_CurShowType; // 0x178
	private UIHudFlagBattleHypeProcessBarController m_FlagBattleHypeProcessBarCtrl; // 0x180
	private UIHudHypeSliderController m_HypeSliderCtrl; // 0x188
	private UIHudBigHeadHypeSliderController m_BigHeadHypeSliderCtrl; // 0x190
	private UIHudFourSymbolsHypeProcessBarController m_FourSymbolsHypeSliderCtrl; // 0x198
	private UIHudMetropolisPlayerInfoController m_MetropolisPlayer; // 0x1A0
	private UIHudLevelPlayerStatsController m_BattleLevelPlayerStatsCtrl; // 0x1A8
	private UIHudBooyahBountyPlayerInfoController m_BooyahBountyPlayerCtrl; // 0x1B0
	private VisualInstanceHolder m_HpBarIconVfxHolder; // 0x1B8
	private VisualInstanceHolder m_HpBarVfxHolder; // 0x1C0
	private VisualInstanceHolder m_PlayerStatsHpTitleVfxHolder; // 0x1C8
	private VisualInstanceHolder m_HpBarVFXWithInternalHolder; // 0x1D0
	private VisualInstanceHolder m_HpBarRecoverVFXHolder; // 0x1D8
	private VisualInstanceHolder m_HpBarRecoverFullVFXHolder; // 0x1E0
	private VisualInstanceHolder m_HpBarRecoverOuterVFXHolder; // 0x1E8
	private Vector3 m_HpBarVFXWithInternalOffset; // 0x1F0
	private VisualInstanceHolder.OnInstanceAttached m_HpBarVFXWithInternalCallback; // 0x200
	private GameObject m_HpBarVFXWithInternalGo; // 0x208
	private float m_HpBarVFXWithInternalLastShowTime; // 0x210
	private float m_HpBarVFXWithInternalMaintainSec; // 0x214
	private float m_HpBarVFXWithInternalInternalSec; // 0x218
	private uint m_nDelayCallHideImmortalitySuccessKilledEffect; // 0x21C
	private GameObject m_goImmortalitySuccessKilledEffect; // 0x220
	private float m_fBemarkIceWallStartTimer; // 0x228
	private float m_fBemarkIceWallEndTimer; // 0x22C
	private bool m_bIsShowBeMarkIceWall; // 0x230
	private Color ARMORCOLOR; // 0x234
	private Color LIFECOLOR; // 0x244
	private float m_LastBarShowRate; // 0x254
	private Player m_LastPlayer; // 0x258
	private Player m_MaxHpReduceHudAnimationPlayer; // 0x260
	private float m_MaxHpReduceHudAnimationDuration; // 0x268
	private int m_LastMaxHpReduceHudCSRound; // 0x26C

	// Properties
	public int MedKitBaseHp { get; }
	private Transform FSHypeNode { get; }
	private Transform HypeNode { get; }
	private Vector3 MetropolisRootPos { get; }

	// Methods

	// RVA: 0x37D3C48 Offset: 0x37D3C48 VA: 0x37D3C48
	public int get_MedKitBaseHp() { }

	// RVA: 0x37D3CA0 Offset: 0x37D3CA0 VA: 0x37D3CA0
	private Transform get_FSHypeNode() { }

	// RVA: 0x37D3D68 Offset: 0x37D3D68 VA: 0x37D3D68
	public Transform GetFourSymbolsHypeNode() { }

	// RVA: 0x37D3DC8 Offset: 0x37D3DC8 VA: 0x37D3DC8
	private Transform get_HypeNode() { }

	// RVA: 0x37D3E90 Offset: 0x37D3E90 VA: 0x37D3E90
	private Vector3 get_MetropolisRootPos() { }

	// RVA: 0x37D3F94 Offset: 0x37D3F94 VA: 0x37D3F94
	public Vector3 GetMetropolisPlayerInfoPos() { }

	// RVA: 0x37D4074 Offset: 0x37D4074 VA: 0x37D4074
	private void OnMedkitHpChange(UiPlayerstatsChangemedhpContext ctx) { }

	// RVA: 0x37D4208 Offset: 0x37D4208 VA: 0x37D4208
	public static ResourceID GetResourceID() { }

	// RVA: 0x37D42B4 Offset: 0x37D42B4 VA: 0x37D42B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37D5FD4 Offset: 0x37D5FD4 VA: 0x37D5FD4
	private void OnHandleGetOverrideMatchSetting() { }

	// RVA: 0x37D5D08 Offset: 0x37D5D08 VA: 0x37D5D08
	private void RefreshBooyahBountySetting() { }

	// RVA: 0x37D6034 Offset: 0x37D6034 VA: 0x37D6034
	private void HideImmortalitySuccessKilledEffect() { }

	// RVA: 0x37D6190 Offset: 0x37D6190 VA: 0x37D6190
	private void OnPlayerSkillImmortalitySuccessKilled() { }

	// RVA: 0x37D6520 Offset: 0x37D6520 VA: 0x37D6520
	private void SyncBeMarkIceWall(float endTimer) { }

	// RVA: 0x37D66BC Offset: 0x37D66BC VA: 0x37D66BC
	private void RefreshBeMarkIceWallUI() { }

	// RVA: 0x37D6818 Offset: 0x37D6818 VA: 0x37D6818
	private void SyncSlowDownMarked(UiHudSlowdownMarkedContext ctx) { }

	// RVA: 0x37D692C Offset: 0x37D692C VA: 0x37D692C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x37D74B4 Offset: 0x37D74B4 VA: 0x37D74B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37D8084 Offset: 0x37D8084 VA: 0x37D8084
	private void Update() { }

	// RVA: 0x37D7E68 Offset: 0x37D7E68 VA: 0x37D7E68
	private void ReleaseAllVfxInstances() { }

	// RVA: 0x37D8174 Offset: 0x37D8174 VA: 0x37D8174
	private void UpdateCheckHpBarIconVfx() { }

	// RVA: 0x37D89B0 Offset: 0x37D89B0 VA: 0x37D89B0
	private void TryShowEighth_GP_InfiniteHealerHPBarVfx(bool show) { }

	// RVA: 0x37D8B54 Offset: 0x37D8B54 VA: 0x37D8B54
	public void OnMarkedByPetSkillCuringEnemy(float duration, bool markTimeBeReduced) { }

	// RVA: 0x37D7F48 Offset: 0x37D7F48 VA: 0x37D7F48
	private void CancelDelayCall() { }

	// RVA: 0x37D8E28 Offset: 0x37D8E28 VA: 0x37D8E28 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x37D8E94 Offset: 0x37D8E94 VA: 0x37D8E94
	private void HideCuringEnemy() { }

	// RVA: 0x37D8F34 Offset: 0x37D8F34 VA: 0x37D8F34
	private void RefreshLifeCount() { }

	// RVA: 0x37D911C Offset: 0x37D911C VA: 0x37D911C
	private void RefreshAP() { }

	// RVA: 0x37D9254 Offset: 0x37D9254 VA: 0x37D9254
	private void RefreshAPIcon() { }

	// RVA: 0x37D95F0 Offset: 0x37D95F0 VA: 0x37D95F0
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x37D9B58 Offset: 0x37D9B58 VA: 0x37D9B58
	private void UpdateMarkStatus(bool show) { }

	// RVA: 0x37DA1B0 Offset: 0x37DA1B0 VA: 0x37DA1B0
	private void OnPlayerPostInit() { }

	// RVA: 0x37DAA4C Offset: 0x37DAA4C VA: 0x37DAA4C
	private void ForceInitHpDamage() { }

	// RVA: 0x37DAF64 Offset: 0x37DAF64 VA: 0x37DAF64
	private void OnHPChanged(GEvent data) { }

	// RVA: 0x37DBF90 Offset: 0x37DBF90 VA: 0x37DBF90
	private void OnSPChange(GEvent data) { }

	// RVA: 0x37DADF0 Offset: 0x37DADF0 VA: 0x37DADF0
	private void RefreshSP(Player.IHBFIPOLCDC type = 0, uint newValue = 0, uint oldValue = 0) { }

	// RVA: 0x37DC194 Offset: 0x37DC194 VA: 0x37DC194
	private void OnShowTutorialHP() { }

	// RVA: 0x37DC280 Offset: 0x37DC280 VA: 0x37DC280
	private void OnInventoryPickup(LGDPEFPFOBK ctx) { }

	// RVA: 0x37DC44C Offset: 0x37DC44C VA: 0x37DC44C
	private void OnPlayerPersonaStateChange(GEvent evt) { }

	// RVA: 0x37DC5F8 Offset: 0x37DC5F8 VA: 0x37DC5F8
	private void OnMAXHPChanged(LocalPlayerMaxhpChangedContext ctx) { }

	// RVA: 0x37DC77C Offset: 0x37DC77C VA: 0x37DC77C
	private void OnEPChanged(GEvent data) { }

	// RVA: 0x37DC928 Offset: 0x37DC928 VA: 0x37DC928
	private void OnPlayerSkillChanged(uint playerID) { }

	// RVA: 0x37DCAA4 Offset: 0x37DCAA4 VA: 0x37DCAA4
	public void RefreshNodeHeightByEPSP(bool currentShow, bool show) { }

	// RVA: 0x37DACAC Offset: 0x37DACAC VA: 0x37DACAC
	private void RefreshEP(bool directSet = false) { }

	// RVA: 0x37DA320 Offset: 0x37DA320 VA: 0x37DA320
	private void RefreshMAXHP() { }

	// RVA: 0x37DCE70 Offset: 0x37DCE70 VA: 0x37DCE70
	private void RefreshMaxHpReduceHudAnimation(float target) { }

	// RVA: 0x37DD190 Offset: 0x37DD190 VA: 0x37DD190
	private float GetHPFillAmountWithMaxHpMask(float hpRatio) { }

	// RVA: 0x37DDCE8 Offset: 0x37DDCE8 VA: 0x37DDCE8
	private void RefreshHPBarWithMaxHpMask() { }

	// RVA: 0x37DE0DC Offset: 0x37DE0DC VA: 0x37DE0DC
	private void OnCSMaxHpReduceHudPhaseChanged(UiHudStartnewphaseContext context) { }

	// RVA: 0x37DBDF4 Offset: 0x37DBDF4 VA: 0x37DBDF4
	private void OnCSMaxHpReduceHudRoundChanged() { }

	// RVA: 0x37DDAFC Offset: 0x37DDAFC VA: 0x37DDAFC
	private bool IsWaitingForCSMaxHpReduceHudAnimation() { }

	// RVA: 0x37DDEB4 Offset: 0x37DDEB4 VA: 0x37DDEB4
	private void TryResetMaxHpReduceHudAnimationForCSRound(float target) { }

	// RVA: 0x37DD3F0 Offset: 0x37DD3F0 VA: 0x37DD3F0
	private void StopMaxChangeHpBarShowAnim() { }

	[IteratorStateMachine]
	// RVA: 0x37DD5B4 Offset: 0x37DD5B4 VA: 0x37DD5B4
	private IEnumerator PlayProgressBarAnim(UIProgressBar bar, float endValue, float duration = 0.5, bool syncHPWithMask = false) { }

	// RVA: 0x37DE144 Offset: 0x37DE144 VA: 0x37DE144
	private void RefreshEPEffect() { }

	[IDTag(1)]
	// RVA: 0x37D4190 Offset: 0x37D4190 VA: 0x37D4190
	private void RefreshHP(bool isDead) { }

	[IDTag(0)]
	// RVA: 0x37DB2DC Offset: 0x37DB2DC VA: 0x37DB2DC
	private void RefreshHP(bool isDead, ushort oldValue, ushort newValue, bool hasDelta) { }

	// RVA: 0x37D99D4 Offset: 0x37D99D4 VA: 0x37D99D4
	private void OnRefreshEclipseManExecuteBar() { }

	// RVA: 0x37DD6BC Offset: 0x37DD6BC VA: 0x37DD6BC
	private void RefreshExecuteBar() { }

	// RVA: 0x37DE3E4 Offset: 0x37DE3E4 VA: 0x37DE3E4
	private void ShowEclipseManExecuteFlashEffect(Vector3 pos) { }

	// RVA: 0x37DE678 Offset: 0x37DE678 VA: 0x37DE678
	private void ReplayForceUpdateUI() { }

	// RVA: 0x37DE738 Offset: 0x37DE738 VA: 0x37DE738
	private void OnAddPlayer() { }

	[IDTag(1)]
	// RVA: 0x37DE898 Offset: 0x37DE898 VA: 0x37DE898
	private void OnObservePlayer(OnSwitchLocalPlayerContext ctx) { }

	[IDTag(0)]
	// RVA: 0x37DEB00 Offset: 0x37DEB00 VA: 0x37DEB00
	private void OnObservePlayer(StartObserveTargetContext ctx) { }

	// RVA: 0x37DE914 Offset: 0x37DE914 VA: 0x37DE914
	private void OnObservePlayerInternal(Player player) { }

	// RVA: 0x37DEC20 Offset: 0x37DEC20 VA: 0x37DEC20
	private void OnRemoveMapMark(UiRemovemapmarkContext ctx) { }

	// RVA: 0x37DEDA0 Offset: 0x37DEDA0 VA: 0x37DEDA0
	private void OnUpdateMapMark(UiUpdatemapmarkContext ctx) { }

	// RVA: 0x37DEF58 Offset: 0x37DEF58 VA: 0x37DEF58
	private void OnKnockDownFlagChange(uint playerId, bool isKnockDown) { }

	// RVA: 0x37DF0B8 Offset: 0x37DF0B8 VA: 0x37DF0B8
	private void CheckSpectatorTargetOnOpen() { }

	// RVA: 0x37DF31C Offset: 0x37DF31C VA: 0x37DF31C
	private void RecycleSkillTemplateCtrl(UIHudSkillTemplateController skillTemplateController) { }

	// RVA: 0x37DF4D4 Offset: 0x37DF4D4 VA: 0x37DF4D4
	private void OnShowWeaponDamageEnhance(PlayerIdentiyChangedContext ctx) { }

	// RVA: 0x37DF658 Offset: 0x37DF658 VA: 0x37DF658
	private void OnWeaponDamageRateChanged(PlayerWeaponDamageRateChangedContext ctx) { }

	// RVA: 0x37DF828 Offset: 0x37DF828 VA: 0x37DF828
	private void OnShowAntiCloth(bool show) { }

	// RVA: 0x37DF8B0 Offset: 0x37DF8B0 VA: 0x37DF8B0
	public void CreateHypeModeProcessBar() { }

	// RVA: 0x37DFBF8 Offset: 0x37DFBF8 VA: 0x37DFBF8
	private void OnHudSelectionChanged() { }

	// RVA: 0x37DFF9C Offset: 0x37DFF9C VA: 0x37DFF9C
	private void OnTrainingZoneChanged(int zone_type) { }

	// RVA: 0x37E0040 Offset: 0x37E0040 VA: 0x37E0040
	private void OnEnquipmentEquipStateChanged(GEvent InParams) { }

	// RVA: 0x37D9BE0 Offset: 0x37D9BE0 VA: 0x37D9BE0
	private void RefreshStrengthenArmorUI() { }

	// RVA: 0x37E02BC Offset: 0x37E02BC VA: 0x37E02BC
	private void OnAndrewSkillEffectCountChange(GEvent evt) { }

	// RVA: 0x37E01FC Offset: 0x37E01FC VA: 0x37E01FC
	private void RefreshPlayerStrengthenArmorUI() { }

	// RVA: 0x37E0464 Offset: 0x37E0464 VA: 0x37E0464
	private void UpdateFSModePosInt(int value) { }

	// RVA: 0x37E0558 Offset: 0x37E0558 VA: 0x37E0558
	public void OnPinMark() { }

	// RVA: 0x37DEB7C Offset: 0x37DEB7C VA: 0x37DEB7C
	private void ResetSlowDownMark() { }

	// RVA: 0x37E07A4 Offset: 0x37E07A4 VA: 0x37E07A4
	private void OnHPForceEffect(GEvent evt) { }

	// RVA: 0x37E0AD0 Offset: 0x37E0AD0 VA: 0x37E0AD0
	public void HideHPByUGC(UGC_CommonHudSwitchController.ESwitchValue switchValue) { }

	// RVA: 0x37E0C10 Offset: 0x37E0C10 VA: 0x37E0C10
	public void HideEPByUGC(UGC_CommonHudSwitchController.ESwitchValue switchValue) { }

	// RVA: 0x37E0D54 Offset: 0x37E0D54 VA: 0x37E0D54
	public void HideSkillsByUGC(UGC_CommonHudSwitchController.ESwitchValue switchValue) { }

	// RVA: 0x37E0EB4 Offset: 0x37E0EB4 VA: 0x37E0EB4
	public GameObject GetGameObjectByUGC(UGC_CommonHudSwitchController.EPlayerHudSwitchType hudType) { }

	// RVA: 0x37D584C Offset: 0x37D584C VA: 0x37D584C
	private void TryOpenBattleLevelPlayerStatsCtrl() { }

	// RVA: 0x37E10D0 Offset: 0x37E10D0 VA: 0x37E10D0
	private void OnBattleLevelLocalPlayerSelectionConfirm() { }

	// RVA: 0x37D9CC8 Offset: 0x37D9CC8 VA: 0x37D9CC8
	private void RefreshBattleLevelVisibilityOnBind() { }

	// RVA: 0x37E1304 Offset: 0x37E1304 VA: 0x37E1304
	private void TryReleasePlayerStatsHpTitleVfx() { }

	// RVA: 0x37E1388 Offset: 0x37E1388 VA: 0x37E1388
	private void StartPlayerStatsHpTitleVfx(ResourceID hpTitleVfx) { }

	// RVA: 0x37D9FF0 Offset: 0x37D9FF0 VA: 0x37D9FF0
	private void RefreshCustomVisualEffectStyleHpTitleVfxOnBind() { }

	// RVA: 0x37E1670 Offset: 0x37E1670 VA: 0x37E1670
	private void OnCustomVisualEffectStyleHpTitleVfxChanged(uint playerID) { }

	// RVA: 0x37E19B0 Offset: 0x37E19B0 VA: 0x37E19B0
	private void OnShowPlayerHPBarRecoverVFX(GEvent gEvent) { }

	// RVA: 0x37E1C64 Offset: 0x37E1C64 VA: 0x37E1C64
	private void OnHidePlayerHPBarRecoverVFX() { }

	// RVA: 0x37E1CC4 Offset: 0x37E1CC4 VA: 0x37E1CC4
	private void ReleaseHpBarRecoverVFXWithInterval() { }

	// RVA: 0x37E1D88 Offset: 0x37E1D88 VA: 0x37E1D88
	private void OnShowPlayerHPBarVFXWithInternal(GEvent gEvent) { }

	// RVA: 0x37E1E8C Offset: 0x37E1E8C VA: 0x37E1E8C
	private void ShowHpBarVFXWithInterval(ResourceID resID, float internalSec, float maintainSec) { }

	// RVA: 0x37E203C Offset: 0x37E203C VA: 0x37E203C
	private void DelegateLoadFountainModel(GameObject go) { }

	// RVA: 0x37D8578 Offset: 0x37D8578 VA: 0x37D8578
	private void RefreshHpBarVFXWithInterval() { }

	// RVA: 0x37D8778 Offset: 0x37D8778 VA: 0x37D8778
	private void RefreshHpBarRecoverVFX() { }

	// RVA: 0x37D8928 Offset: 0x37D8928 VA: 0x37D8928
	private void ReleaseHpBarVFXWithInterval() { }

	// RVA: 0x37E2200 Offset: 0x37E2200 VA: 0x37E2200
	private void OnGotInfiniteEffect() { }

	// RVA: 0x37E225C Offset: 0x37E225C VA: 0x37E225C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x37E243C Offset: 0x37E243C VA: 0x37E243C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x37E2558 Offset: 0x37E2558 VA: 0x37E2558
	private void <OnUIOpen>b__89_0(bool press) { }

	// RVA: 0x37E2568 Offset: 0x37E2568 VA: 0x37E2568
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37E2570 Offset: 0x37E2570 VA: 0x37E2570
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x37E2578 Offset: 0x37E2578 VA: 0x37E2578
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x37E2580 Offset: 0x37E2580 VA: 0x37E2580
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x37E2588 Offset: 0x37E2588 VA: 0x37E2588
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EHpBarIconVfx // TypeDefIndex: 21812
{

	// Fields
	public int value__; // 0x0
	public const UIHudPlayerStatsController.EHpBarIconVfx None = 0;
	public const UIHudPlayerStatsController.EHpBarIconVfx JBEPSkill = 1;
	public const UIHudPlayerStatsController.EHpBarIconVfx Eighth_GP_InfiniteHealer = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ELongPressType // TypeDefIndex: 21813
{

	// Fields
	public int value__; // 0x0
	public const UIHudPlayerStatsController.ELongPressType exp = 1;
	public const UIHudPlayerStatsController.ELongPressType level = 2;
	public const UIHudPlayerStatsController.ELongPressType weaponDamageRate = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass139_0 // TypeDefIndex: 21814
{

	// Fields
	public Vector3 killEffectPos; // 0x10
	public Vector3 hudScale; // 0x1C
	public Vector3 pos; // 0x28

	// Methods

	// RVA: 0x37E2590 Offset: 0x37E2590 VA: 0x37E2590
	public void .ctor() { }

	// RVA: 0x37E2598 Offset: 0x37E2598 VA: 0x37E2598
	internal void <ShowEclipseManExecuteFlashEffect>b__0(uint uniqueID, ResourceID vfxResID, GameObject instance) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressBarAnim>d__133 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21815
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIProgressBar bar; // 0x20
	public float endValue; // 0x28
	public bool syncHPWithMask; // 0x2C
	public UIHudPlayerStatsController <>4__this; // 0x30
	public float duration; // 0x38
	private float <startValue>5__2; // 0x3C
	private float <startTime>5__3; // 0x40
	private float <percent>5__4; // 0x44

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x37E2700 Offset: 0x37E2700 VA: 0x37E2700
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x37E272C Offset: 0x37E272C VA: 0x37E272C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x37E2730 Offset: 0x37E2730 VA: 0x37E2730 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x37E2A20 Offset: 0x37E2A20 VA: 0x37E2A20 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x37E2A28 Offset: 0x37E2A28 VA: 0x37E2A28 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x37E2A68 Offset: 0x37E2A68 VA: 0x37E2A68 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
