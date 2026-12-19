// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCrosshairsController : UIBaseController // TypeDefIndex: 21277
{

	// Fields
	private const uint VISIBILITY_STATE_NORMAL = 1;
	private const uint VISIBILITY_STATE_HIT = 2;
	private static readonly Color AIM_COLOR_NO_TARGET; // 0x0
	private static readonly Color AIM_COLOR_HAS_TARGET; // 0x10
	private static readonly Color AIM_COLOR_AIM_OBJECT; // 0x20
	private static readonly Color AIM_COLOR_AIM_HEAL; // 0x30
	private static readonly Color AIM_COLOR_BR_SHOP_TOKEN_FRIEND; // 0x40
	private static readonly Color AIM_COLOR_HAS_TARGET_NOBLOOD; // 0x50
	private static readonly Color AIM_COLOR_AIM_OBJECT_NOBLOOD; // 0x60
	private static readonly Color CHARGE_COLOR_NO_TARGET; // 0x70
	private static readonly Color CHARGE_COLOR_HAS_TARGET; // 0x80
	private static readonly Color GUNSIGHTCENTER_COLOR_NO_TARGET; // 0x90
	private static readonly Color GUNSIGHTCENTER_COLOR_HAS_TARGET; // 0xA0
	private static readonly Color GUNSIGHTCENTER_COLOR_THERMAL_HAS_TARGET; // 0xB0
	private static readonly Color AIM_COLOR_BLOOD_POOL; // 0xC0
	private static readonly Color TECH_GUNSIGHTCENTER_COLOR; // 0xD0
	private static readonly Color CHANGE_RELOAD_SPEED_NORMAL_COLOR; // 0xE0
	private static readonly Color RELOAD_NORMAL_COLOR; // 0xF0
	private static readonly Color CHANGE_RELOAD_SPEED_FAIL; // 0x100
	private UIHudCrosshairsView m_View; // 0xB0
	private BitArrayBoolean m_CrosshairVisibility; // 0xB8
	private bool m_LastSightingState; // 0xC0
	private Vector3 defaultSize; // 0xC4
	private GameObject m_BuildingCrossHair; // 0xD0
	private BoxCollider[] m_BuildingCrossHairColliders; // 0xD8
	private VisualInstanceHolder m_BuildingCrossHairHolder; // 0xE0
	private float m_ShieldBrokenAnimTime; // 0xE8
	private SpawnObjectCrossHairTrigger m_BuildingCrossHairTrigger; // 0xF0
	private IceWallCrossHairTrigger[] m_IcewallTriggers; // 0xF8
	private VisualInstanceHolder m_IceWallEquipmentCrossHairHolder; // 0x100
	private GameObject m_IceWallEquipmentCrossHair; // 0x108
	private LevelObjectIceWallEquipmentPreview m_IceWallEquipmentPreview; // 0x110
	private float m_OriginAngle; // 0x118
	private Vector3 m_OriginPos; // 0x11C
	private ResourceID m_BuildingCrossHairID; // 0x128
	private bool m_StartCharge; // 0x12C
	private bool m_AdminObservedMeleeCharge; // 0x12D
	private float m_ChargDuration; // 0x130
	private float m_WeaponMaxChargeTime; // 0x134
	private bool m_LastInSight; // 0x138
	private EKGCLNDJDMO m_CurSightAttachmentData; // 0x140
	private bool m_HitHintIsHeadShot; // 0x148
	private uint m_HitHintDelayId; // 0x14C
	private uint m_HitHintKeepDelayId; // 0x150
	private uint m_HitHintHeadshotDelayId; // 0x154
	private uint m_KillHintDelayId; // 0x158
	private uint m_KillHintHeadshotDelayId; // 0x15C
	private uint m_KillHintNoneHeadshotDelayId; // 0x160
	private uint m_FlashHintDelayId; // 0x164
	private uint m_ProtectHintDelayId; // 0x168
	private uint m_ArmorBrokenDelayId; // 0x16C
	private float m_LastHitTime; // 0x170
	private float m_LastOverlapPlayerCheckTime; // 0x174
	private GDKBIHNOKBH.IMFCKJILKGK m_ObserverMode; // 0x178
	private int m_CurAimType; // 0x17C
	private bool m_IsReloading; // 0x180
	private float m_ReloadTime; // 0x184
	private float m_ReloadTotalTime; // 0x188
	private float m_SegmentReloadTotalTime; // 0x18C
	private float m_SegmentReloadTime; // 0x190
	private float m_ReloadAccelerateStart; // 0x194
	private float m_ReloadAccelerateEnd; // 0x198
	private float m_ReloadAccelerateSpan; // 0x19C
	private bool m_CanReloadAccelerate; // 0x1A0
	private float m_ReloadAccelerateSpeed; // 0x1A4
	private bool m_IsSegmentReload; // 0x1A8
	private bool m_IsGrenadeGunFiring; // 0x1A9
	private bool m_IsFiring; // 0x1AA
	private Dictionary<int, UISprite> m_AimCenterMap; // 0x1B0
	private Dictionary<int, GameObject> m_AimMap; // 0x1B8
	private Dictionary<int, Transform> m_AimScaleMap; // 0x1C0
	private Dictionary<int, UISprite[]> m_AimColorMap; // 0x1C8
	private const float RECOIL_CROSSHAIR_UPDATE_SPEED = 5;
	private UIHudCrosshairsController.RecoilCrosshairBinding m_RecoilCrosshair; // 0x1D0
	private float m_HitHintScale; // 0x1D8
	private float m_HitHintTimeSpeed; // 0x1DC
	private float m_KillHintScale; // 0x1E0
	private float m_KillHintTimeSpeed; // 0x1E4
	private int m_ContinuousHitHint; // 0x1E8
	private float m_ContinuousHitHintScale; // 0x1EC
	private float m_ContinuousHitHintTime; // 0x1F0
	private bool m_IsKeepShooting; // 0x1F4
	private uint m_DelayShowArmorAnim; // 0x1F8
	private uint m_DelayPlayBrokenSound; // 0x1FC
	private Dictionary<int, UISprite> m_HelmetIconDic; // 0x200
	private Dictionary<int, UISprite> m_VestIconDic; // 0x208
	private float m_OriginAlpha; // 0x210
	private UIHudCrosshairsFireBoyTrait m_FireBoyTrait; // 0x218
	private UIHudCrosshairsAutoPathBombTrait m_AutoPathBombTrait; // 0x220
	private UIHudCrosshairsAutoPathBombTraitV2 m_AutoPathBombTraitV2; // 0x228
	private Skill2NBGPShadowTrait m_2NBGPShadowTrait; // 0x230
	private UIHudCrosshairsUAVPathIndicator m_UAVPathIndicator; // 0x238
	private HMGPJFPFGNN m_LastAimTargetPlayerID; // 0x240
	private float heightScale; // 0x258
	private int m_PenetrableViewOriginWidth; // 0x25C
	private int m_PenetrableViewOriginHeight; // 0x260
	private GameObject m_DynamicCrosshair; // 0x268
	private ResourceID m_CurrentDynamicCrosshairResID; // 0x270
	private Transform m_DynamicCrosshairScaleTransform; // 0x278
	private UISprite[] m_DynamicCrosshairSprites; // 0x280
	private UIHudWeaponProgressBarController m_ProgressBar; // 0x288
	private UIHudCrosshairsMountGrenadeProgress1xController m_MountGrenadeProgress1x; // 0x290
	private UIHudCrosshairsMountGrenadeProgress2xController m_MountGrenadeProgress2x; // 0x298
	private UIHudCrosshairsMountGrenadeProgress4xController m_MountGrenadeProgress4x; // 0x2A0
	private UIHudCrosshairsMountGrenadeProgressHipController m_MountGrenadeProgressHip; // 0x2A8
	private UIHudCrosshairReloadAcclerate m_ReloadAcclerate; // 0x2B0
	private MutableString m_ReloadTimeSb; // 0x2B8
	private Queue<UIHudCrosshairsController.ScaleTweenSeq> m_QueueScaleTween; // 0x2C0
	private Queue<UIHudCrosshairsController.PositionTweenSeq> m_QueuePositionTween; // 0x2C8
	private Queue<UIHudCrosshairsController.RotationTweenSeq> m_QueueRotationTween; // 0x2D0
	public ResourceID m_ScopeOpeningVFXResID; // 0x2D8
	public GameObject m_ScopeOpeningVFX; // 0x2E0
	public ResourceID m_ScopeVFXResID; // 0x2E8
	public GameObject m_ScopeVFX; // 0x2F0
	private uint m_AsyncLoadReskinSightUITicket; // 0x2F8
	private Dictionary<int, uint> m_AsyncLoadTicks; // 0x300
	private const int KEYGunShieldLeft = 1;
	private const int KEYGunShieldRight = 2;
	private const int KEYSightUICenter = 3;
	private const int KEYSightUICenterHeal = 4;
	private bool isIceWall; // 0x308
	private Material m_ColorMaterial; // 0x310
	private int _Color; // 0x318
	private Color alertcolor; // 0x31C
	private Color normalcolor; // 0x32C
	private List<Renderer> renderers; // 0x340
	private List<Renderer> m_MeshRenderers; // 0x348
	private bool m_showAlert; // 0x350
	private const float PENETRATE_STEP_LENGTH = 0.015;
	private float m_LastUpdateAnimingTargetTime; // 0x354
	private bool m_IsLastPenetratable; // 0x358
	private LLKBKJNHFAO m_WeaponMountGrenadeHip; // 0x360
	private VisualInstanceHolder m_KisameEnableUI; // 0x368
	private float m_LastIceWallChangedTime; // 0x370
	private const int MAXPELLET = 15;
	private AccumulateDamageEvent m_AccumulateDamage; // 0x378
	private uint m_DelayID; // 0x380
	private List<UISprite> m_Pellets; // 0x388
	private float m_LastShowTime; // 0x390
	private int m_LastShowCount; // 0x394
	private bool m_IsShowEffecting; // 0x398

	// Properties
	public GameObject BuildingCrossHair { get; }
	public BoxCollider[] BuildingCrossHairColliders { get; }

	// Methods

	// RVA: 0x347E7E8 Offset: 0x347E7E8 VA: 0x347E7E8
	public GameObject get_BuildingCrossHair() { }

	// RVA: 0x347E848 Offset: 0x347E848 VA: 0x347E848
	public BoxCollider[] get_BuildingCrossHairColliders() { }

	// RVA: 0x347E8A8 Offset: 0x347E8A8 VA: 0x347E8A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x347E954 Offset: 0x347E954 VA: 0x347E954 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x347E9B4 Offset: 0x347E9B4 VA: 0x347E9B4
	public static bool DontDestroy() { }

	// RVA: 0x347EA00 Offset: 0x347EA00 VA: 0x347EA00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x347EB7C Offset: 0x347EB7C VA: 0x347EB7C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3481C5C Offset: 0x3481C5C VA: 0x3481C5C
	private void InitArmorUI() { }

	// RVA: 0x3482100 Offset: 0x3482100 VA: 0x3482100 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3484B2C Offset: 0x3484B2C VA: 0x3484B2C
	private bool IsAdminFreeCamMode() { }

	// RVA: 0x3484BE8 Offset: 0x3484BE8 VA: 0x3484BE8
	private void OnObserverCameraModeChanged(bool isFree) { }

	// RVA: 0x34866CC Offset: 0x34866CC VA: 0x34866CC
	private bool TryGetAdminObservedNetworkChargeDuration(LLKBKJNHFAO weapon, out float duration) { }

	// RVA: 0x3485E50 Offset: 0x3485E50 VA: 0x3485E50
	private bool RefreshAdminObservedMeleeCharge(LLKBKJNHFAO weapon) { }

	// RVA: 0x348692C Offset: 0x348692C VA: 0x348692C
	private void ResetAdminObservedMeleeCharge() { }

	// RVA: 0x3486A80 Offset: 0x3486A80 VA: 0x3486A80
	private void FrameTick() { }

	// RVA: 0x348D8B4 Offset: 0x348D8B4 VA: 0x348D8B4
	private void RefreshLaserSightCrosshair(LLKBKJNHFAO weaponOnHand, Player localPlayer) { }

	// RVA: 0x348FB18 Offset: 0x348FB18 VA: 0x348FB18
	private void OnReplayJumpFinished() { }

	// RVA: 0x348FC40 Offset: 0x348FC40 VA: 0x348FC40
	private void OnReloadSpeedChangeAvailable(WeaponReloadSpeedChangeAvailableContext ctx) { }

	// RVA: 0x348E954 Offset: 0x348E954 VA: 0x348E954
	private int GetOldTypeCrosshair(bool isNormalUseSniper, int newTypeCrosshair) { }

	// RVA: 0x348F058 Offset: 0x348F058 VA: 0x348F058
	private bool IsObTargetInChargeState() { }

	// RVA: 0x348E700 Offset: 0x348E700 VA: 0x348E700
	private bool NeedChangeForHealingGunTarget(bool heuristicTargetIsFriend, FDAJGPHKDCE aimTarget, ONIFEDDFOOH player) { }

	// RVA: 0x348D480 Offset: 0x348D480 VA: 0x348D480
	private void ChangeColor(bool showAlert) { }

	// RVA: 0x349026C Offset: 0x349026C VA: 0x349026C
	private bool CheckIsWallPenetratable() { }

	// RVA: 0x3490A28 Offset: 0x3490A28 VA: 0x3490A28
	private Vector3 GetTraceDirection(Vector3 normalDir, Vector3 flyDir) { }

	// RVA: 0x348FDC8 Offset: 0x348FDC8 VA: 0x348FDC8
	private void FindMaterial() { }

	// RVA: 0x3490B68 Offset: 0x3490B68 VA: 0x3490B68
	private void ResetColor() { }

	// RVA: 0x3490CCC Offset: 0x3490CCC VA: 0x3490CCC
	private void Update() { }

	// RVA: 0x3490D2C Offset: 0x3490D2C VA: 0x3490D2C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3484E24 Offset: 0x3484E24 VA: 0x3484E24
	private void ResetSightingPresentation(bool force) { }

	// RVA: 0x348F584 Offset: 0x348F584 VA: 0x348F584
	private void UpdateScaleTween() { }

	// RVA: 0x348F770 Offset: 0x348F770 VA: 0x348F770
	private void UpdatePositionTween() { }

	// RVA: 0x348F940 Offset: 0x348F940 VA: 0x348F940
	private void UpdateRotationTween() { }

	// RVA: 0x34910B4 Offset: 0x34910B4 VA: 0x34910B4
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x348E2E4 Offset: 0x348E2E4 VA: 0x348E2E4
	private void RefreshMountGrenadeHip(LLKBKJNHFAO weapon) { }

	// RVA: 0x3490ED8 Offset: 0x3490ED8 VA: 0x3490ED8
	private void RefreshMountGrenadeProgress() { }

	// RVA: 0x3493018 Offset: 0x3493018 VA: 0x3493018
	private void OnChargeStateChangeParam(float value) { }

	// RVA: 0x348F340 Offset: 0x348F340 VA: 0x348F340
	private bool IsWeaponChargeSoundManaged(LLKBKJNHFAO weapon) { }

	// RVA: 0x3486278 Offset: 0x3486278 VA: 0x3486278
	private void OnChargeStateChange(bool data) { }

	// RVA: 0x3493098 Offset: 0x3493098 VA: 0x3493098
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x3493390 Offset: 0x3493390 VA: 0x3493390
	private void OnSightingFired(UiSightingFiredContext ctx) { }

	[IDTag(1)]
	// RVA: 0x34936C4 Offset: 0x34936C4 VA: 0x34936C4
	private void StartScaleTween(GameObject InObject, float InStartScale1, float InEndScale1, float InDuration1, float InEndScale2, float InDuration2) { }

	[IDTag(0)]
	// RVA: 0x3492E8C Offset: 0x3492E8C VA: 0x3492E8C
	private void StartScaleTween(GameObject target, float startScale, float endScale, float duration) { }

	// RVA: 0x34840F8 Offset: 0x34840F8 VA: 0x34840F8
	private void TurnOffSighting() { }

	// RVA: 0x34938F4 Offset: 0x34938F4 VA: 0x34938F4
	private void OnInventoryOpened() { }

	// RVA: 0x3493954 Offset: 0x3493954 VA: 0x3493954
	private void OnInventoryTryUseMedkit() { }

	// RVA: 0x34939B4 Offset: 0x34939B4 VA: 0x34939B4
	private void OnInventoryTryUseRepairKit() { }

	// RVA: 0x3493A14 Offset: 0x3493A14 VA: 0x3493A14
	private void OnLeaderboardOpened() { }

	// RVA: 0x3493A74 Offset: 0x3493A74 VA: 0x3493A74
	private void OnFastRunningActivated() { }

	// RVA: 0x3493AD4 Offset: 0x3493AD4 VA: 0x3493AD4
	private void OnCameraModeChanged(bool isOpen) { }

	// RVA: 0x3493B3C Offset: 0x3493B3C VA: 0x3493B3C
	private void OnScreenshot(UiScreenshotContext ctx) { }

	// RVA: 0x348CC34 Offset: 0x348CC34 VA: 0x348CC34
	private void UpdateKisameShark() { }

	// RVA: 0x3493BE0 Offset: 0x3493BE0 VA: 0x3493BE0
	private void OnLocalPlayerAutoFlightHit() { }

	[IDTag(1)]
	// RVA: 0x3493DFC Offset: 0x3493DFC VA: 0x3493DFC
	private void LocalPlayerHitEffect(bool isHeadShot) { }

	[IDTag(0)]
	// RVA: 0x3493FEC Offset: 0x3493FEC VA: 0x3493FEC
	private void LocalPlayerHitEffect() { }

	// RVA: 0x34946DC Offset: 0x34946DC VA: 0x34946DC
	private void OnLocalPlayerHitOthersSimple() { }

	// RVA: 0x349483C Offset: 0x349483C VA: 0x349483C
	private void OnLocalPlayerHitOthers(GEvent data) { }

	// RVA: 0x3494E2C Offset: 0x3494E2C VA: 0x3494E2C
	private void OnFlashHitEnemy() { }

	// RVA: 0x3494CD0 Offset: 0x3494CD0 VA: 0x3494CD0
	private void ShowFlashHint() { }

	// RVA: 0x3494E8C Offset: 0x3494E8C VA: 0x3494E8C
	private void OnLocalPlayerKillOthers(KillOtherPlayerContext ctx) { }

	// RVA: 0x3495464 Offset: 0x3495464 VA: 0x3495464
	private void OnLocalPlayerKnockDownOthers(PlayerKnockdownContext ctx) { }

	[IteratorStateMachine]
	// RVA: 0x3495844 Offset: 0x3495844 VA: 0x3495844
	private IEnumerator PlayHitEffect() { }

	// RVA: 0x34958F8 Offset: 0x34958F8 VA: 0x34958F8
	private void OnUpdateAimTraceClosePos(GEvent data) { }

	// RVA: 0x348CE5C Offset: 0x348CE5C VA: 0x348CE5C
	private void UpdateIceWallEquipmentCrossHair(Player localPlayer, LLKBKJNHFAO weaponOnHand, bool inVehicle) { }

	// RVA: 0x3495CDC Offset: 0x3495CDC VA: 0x3495CDC
	private void OnIceWallCrossHairChange(UiIcewallCrosshairChangeContext ctx) { }

	// RVA: 0x3496088 Offset: 0x3496088 VA: 0x3496088
	private void OnCustomCrossHairChange(uint data0, bool mshow) { }

	// RVA: 0x349626C Offset: 0x349626C VA: 0x349626C
	private void OnIceWallEquipmentCrossHairChange(uint resourceId, bool show) { }

	// RVA: 0x3483DFC Offset: 0x3483DFC VA: 0x3483DFC
	private void ReleaseBuildingCrossHair() { }

	// RVA: 0x3483FE0 Offset: 0x3483FE0 VA: 0x3483FE0
	private void ReleaseIceWallEquipmentCrossHair() { }

	// RVA: 0x3496400 Offset: 0x3496400 VA: 0x3496400
	private void OnBuildingCrossHairLoaded(GameObject obj) { }

	// RVA: 0x3496664 Offset: 0x3496664 VA: 0x3496664
	private void OnIceWallEquipmentCrossHairLoaded(GameObject obj) { }

	// RVA: 0x3496938 Offset: 0x3496938 VA: 0x3496938
	private void OnRedEnvelopeCrossHairChange(UiRedEnvelopeCrosshairChangeContext ctx) { }

	// RVA: 0x3496B08 Offset: 0x3496B08 VA: 0x3496B08
	private void OnMatchEnd() { }

	// RVA: 0x3496C18 Offset: 0x3496C18 VA: 0x3496C18
	private void OnShowFireBanned() { }

	// RVA: 0x3496CC8 Offset: 0x3496CC8 VA: 0x3496CC8
	private void OnShowHitTotal(GEvent gevent) { }

	// RVA: 0x3496ED4 Offset: 0x3496ED4 VA: 0x3496ED4
	private void DelayShowHitMaker() { }

	// RVA: 0x3497414 Offset: 0x3497414 VA: 0x3497414
	private void OnShieldGunShieldHide() { }

	[IteratorStateMachine]
	// RVA: 0x3497644 Offset: 0x3497644 VA: 0x3497644
	private IEnumerator ShieldGunShieldBrokenHide() { }

	// RVA: 0x34976F8 Offset: 0x34976F8 VA: 0x34976F8
	private void OnReplayObserverModeChange(int value) { }

	// RVA: 0x348D618 Offset: 0x348D618 VA: 0x348D618
	private void SetIceWallOnZoneTips(GameObject iceWall) { }

	// RVA: 0x3497760 Offset: 0x3497760 VA: 0x3497760
	private void OnWeaponReload(WeaponReloadContext ctx) { }

	// RVA: 0x3497E20 Offset: 0x3497E20 VA: 0x3497E20
	private void OnWeaponReloadChangeSpeedFail(bool isLocalPlayer) { }

	// RVA: 0x3497F2C Offset: 0x3497F2C VA: 0x3497F2C
	private void OnWeaponReloadSpeedChanged(float value, bool isLocalPlayer) { }

	// RVA: 0x3498038 Offset: 0x3498038 VA: 0x3498038
	private void OnWeaponReloadEnd() { }

	// RVA: 0x348E9D8 Offset: 0x348E9D8 VA: 0x348E9D8
	private void SetAimColor(int aimType, bool isAimingEnemy, bool isAimmingRed, bool isAimingInvalid, bool isPenetrateGrande, bool forHealingBullet, bool isAimColorAlwaysNormal, bool useBRShopTokenFriendColor) { }

	// RVA: 0x34942F0 Offset: 0x34942F0 VA: 0x34942F0
	private void SetAnimaitonState(GameObject go, Animation anim, float scale, float timeSpeed) { }

	// RVA: 0x3498164 Offset: 0x3498164 VA: 0x3498164
	private void OnHitArmor(GEvent data) { }

	// RVA: 0x34989C4 Offset: 0x34989C4 VA: 0x34989C4
	private void ShowIcon(UISprite targetIcon) { }

	// RVA: 0x3498B90 Offset: 0x3498B90 VA: 0x3498B90
	private void OnArmorBroken(UiHudArmorBrokenContext ctx) { }

	// RVA: 0x3499424 Offset: 0x3499424 VA: 0x3499424
	private void OnShieldBroken(GEvent evt) { }

	// RVA: 0x3484340 Offset: 0x3484340 VA: 0x3484340
	private void ClearScopeVFX() { }

	// RVA: 0x34844C4 Offset: 0x34844C4 VA: 0x34844C4
	private void ClearScopeOpeningVFX() { }

	// RVA: 0x3484648 Offset: 0x3484648 VA: 0x3484648
	private void ClearAsyncLoadReskinSightUITicket() { }

	// RVA: 0x348DB34 Offset: 0x348DB34 VA: 0x348DB34
	private bool LoadDynamicCrosshair(ResourceID crosshairResID) { }

	// RVA: 0x3484904 Offset: 0x3484904 VA: 0x3484904
	private void ClearDynamicCrosshair() { }

	// RVA: 0x348F424 Offset: 0x348F424 VA: 0x348F424
	private bool IsRecoilCrosshairType(int aimType) { }

	// RVA: 0x3481A08 Offset: 0x3481A08 VA: 0x3481A08
	private void InitRecoilCrosshairs() { }

	[IDTag(0)]
	// RVA: 0x3499C44 Offset: 0x3499C44 VA: 0x3499C44
	private void UpdateRecoilCrosshair(int aimType, float scatterFactor, bool force) { }

	[IDTag(1)]
	// RVA: 0x348F494 Offset: 0x348F494 VA: 0x348F494
	private void UpdateRecoilCrosshair(int aimType, float scatterFactor) { }

	// RVA: 0x348D9FC Offset: 0x348D9FC VA: 0x348D9FC
	private bool ShouldUseDynamicCrosshair(LLKBKJNHFAO weaponOnHand) { }

	// RVA: 0x348E284 Offset: 0x348E284 VA: 0x348E284
	private int GetDynamicCrosshairType() { }

	// RVA: 0x3499FE4 Offset: 0x3499FE4 VA: 0x3499FE4
	private void OnReskinSightLoaded(UISprite sprite) { }

	// RVA: 0x3492B7C Offset: 0x3492B7C VA: 0x3492B7C
	private void BindAtlasSprite(ResourceID InResID, UISprite InSprite, int loadKey, Action<UISprite> action) { }

	// RVA: 0x349A1E8 Offset: 0x349A1E8 VA: 0x349A1E8
	private void MakePixelPerfect(UISprite InSprite) { }

	// RVA: 0x348180C Offset: 0x348180C VA: 0x348180C
	private void SetPenetrableViewScale(float scale) { }

	// RVA: 0x349A0D0 Offset: 0x349A0D0 VA: 0x349A0D0
	private void ClearAsyncLoadTick(int value) { }

	// RVA: 0x34846F0 Offset: 0x34846F0 VA: 0x34846F0
	private void ClearAllAsyncLoadTicks() { }

	// RVA: 0x349A2E4 Offset: 0x349A2E4 VA: 0x349A2E4
	public void .ctor() { }

	// RVA: 0x349A8BC Offset: 0x349A8BC VA: 0x349A8BC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x349AA14 Offset: 0x349AA14 VA: 0x349AA14
	private void <LocalPlayerHitEffect>b__191_0() { }

	[CompilerGenerated]
	// RVA: 0x349AA90 Offset: 0x349AA90 VA: 0x349AA90
	private void <LocalPlayerHitEffect>b__192_0() { }

	[CompilerGenerated]
	// RVA: 0x349AB0C Offset: 0x349AB0C VA: 0x349AB0C
	private void <LocalPlayerHitEffect>b__192_1() { }

	[CompilerGenerated]
	// RVA: 0x349AB88 Offset: 0x349AB88 VA: 0x349AB88
	private void <OnLocalPlayerHitOthers>b__194_0() { }

	[CompilerGenerated]
	// RVA: 0x349AC04 Offset: 0x349AC04 VA: 0x349AC04
	private void <ShowFlashHint>b__196_0() { }

	[CompilerGenerated]
	// RVA: 0x349AC80 Offset: 0x349AC80 VA: 0x349AC80
	private void <OnLocalPlayerKillOthers>b__197_0() { }

	[CompilerGenerated]
	// RVA: 0x349ACFC Offset: 0x349ACFC VA: 0x349ACFC
	private void <OnLocalPlayerKillOthers>b__197_1() { }

	[CompilerGenerated]
	// RVA: 0x349AD78 Offset: 0x349AD78 VA: 0x349AD78
	private void <OnLocalPlayerKillOthers>b__197_2() { }

	[CompilerGenerated]
	// RVA: 0x349ADF4 Offset: 0x349ADF4 VA: 0x349ADF4
	private void <OnShowHitTotal>b__219_0() { }

	[CompilerGenerated]
	// RVA: 0x349ADF8 Offset: 0x349ADF8 VA: 0x349ADF8
	private void <OnArmorBroken>b__234_0() { }

	[CompilerGenerated]
	// RVA: 0x349AE38 Offset: 0x349AE38 VA: 0x349AE38
	private void <OnArmorBroken>b__234_1() { }

	[CompilerGenerated]
	// RVA: 0x349AE78 Offset: 0x349AE78 VA: 0x349AE78
	private void <OnShieldBroken>b__235_0() { }

	// RVA: 0x349AEB8 Offset: 0x349AEB8 VA: 0x349AEB8
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x349AEC0 Offset: 0x349AEC0 VA: 0x349AEC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x349AEC8 Offset: 0x349AEC8 VA: 0x349AEC8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x349AED0 Offset: 0x349AED0 VA: 0x349AED0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x349AED8 Offset: 0x349AED8 VA: 0x349AED8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RecoilCrosshairBinding // TypeDefIndex: 21268
{

	// Fields
	public GameObject root; // 0x10
	public GameObject center; // 0x18
	public Transform up; // 0x20
	public Transform bottom; // 0x28
	public Transform left; // 0x30
	public Transform right; // 0x38
	public Vector3 upBasePos; // 0x40
	public Vector3 bottomBasePos; // 0x4C
	public Vector3 leftBasePos; // 0x58
	public Vector3 rightBasePos; // 0x64

	// Methods

	// RVA: 0x34A13A8 Offset: 0x34A13A8 VA: 0x34A13A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ScaleTweenSeq // TypeDefIndex: 21269
{

	// Fields
	public float startScale; // 0x10
	public float endScale; // 0x14
	public float duration; // 0x18
	public bool start; // 0x1C
	public bool end; // 0x1D
	public float time; // 0x20
	public GameObject target; // 0x28

	// Methods

	// RVA: 0x34A13B0 Offset: 0x34A13B0 VA: 0x34A13B0
	public void .ctor(GameObject target, float startScale, float endScale, float duration) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PositionTweenSeq // TypeDefIndex: 21270
{

	// Fields
	public Vector3 startPosition; // 0x10
	public Vector3 endPosition; // 0x1C
	public float duration; // 0x28
	public bool start; // 0x2C
	public bool end; // 0x2D
	public float time; // 0x30
	public GameObject target; // 0x38

	// Methods

	// RVA: 0x34A140C Offset: 0x34A140C VA: 0x34A140C
	public void .ctor(GameObject target, Vector3 startPosition, Vector3 endPosition, float duration) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RotationTweenSeq // TypeDefIndex: 21271
{

	// Fields
	public Vector3 startRotation; // 0x10
	public Vector3 endRotation; // 0x1C
	public float duration; // 0x28
	public bool start; // 0x2C
	public bool end; // 0x2D
	public float tiem; // 0x30
	public GameObject target; // 0x38

	// Methods

	// RVA: 0x34A1490 Offset: 0x34A1490 VA: 0x34A1490
	public void .ctor(GameObject target, Vector3 startRotation, Vector3 endRotation, float duration) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21272
{

	// Fields
	public static readonly UIHudCrosshairsController.<>c <>9; // 0x0
	public static Action <>9__234_2; // 0x8
	public static Action <>9__235_1; // 0x10

	// Methods

	// RVA: 0x34A1514 Offset: 0x34A1514 VA: 0x34A1514
	private static void .cctor() { }

	// RVA: 0x34A1578 Offset: 0x34A1578 VA: 0x34A1578
	public void .ctor() { }

	// RVA: 0x34A1580 Offset: 0x34A1580 VA: 0x34A1580
	internal void <OnArmorBroken>b__234_2() { }

	// RVA: 0x34A165C Offset: 0x34A165C VA: 0x34A165C
	internal void <OnShieldBroken>b__235_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass232_0 // TypeDefIndex: 21273
{

	// Fields
	public UISprite curIcon; // 0x10

	// Methods

	// RVA: 0x34A1738 Offset: 0x34A1738 VA: 0x34A1738
	public void .ctor() { }

	// RVA: 0x34A1740 Offset: 0x34A1740 VA: 0x34A1740
	internal void <OnHitArmor>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass248_0 // TypeDefIndex: 21274
{

	// Fields
	public UIHudCrosshairsController <>4__this; // 0x10
	public Action<UISprite> action; // 0x18

	// Methods

	// RVA: 0x34A1840 Offset: 0x34A1840 VA: 0x34A1840
	public void .ctor() { }

	// RVA: 0x34A1848 Offset: 0x34A1848 VA: 0x34A1848
	internal void <BindAtlasSprite>b__0(UISprite sprite) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayHitEffect>d__199 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21275
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCrosshairsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x34A18A4 Offset: 0x34A18A4 VA: 0x34A18A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x34A18D0 Offset: 0x34A18D0 VA: 0x34A18D0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x34A18D4 Offset: 0x34A18D4 VA: 0x34A18D4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x34A1A20 Offset: 0x34A1A20 VA: 0x34A1A20 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x34A1A28 Offset: 0x34A1A28 VA: 0x34A1A28 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x34A1A68 Offset: 0x34A1A68 VA: 0x34A1A68 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShieldGunShieldBrokenHide>d__222 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21276
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCrosshairsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x34A1A70 Offset: 0x34A1A70 VA: 0x34A1A70
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x34A1A9C Offset: 0x34A1A9C VA: 0x34A1A9C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x34A1AA0 Offset: 0x34A1AA0 VA: 0x34A1AA0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x34A1B78 Offset: 0x34A1B78 VA: 0x34A1B78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x34A1B80 Offset: 0x34A1B80 VA: 0x34A1B80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x34A1BC0 Offset: 0x34A1BC0 VA: 0x34A1BC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
