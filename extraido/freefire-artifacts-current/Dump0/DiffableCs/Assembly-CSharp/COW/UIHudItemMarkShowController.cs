// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudItemMarkShowController : UIHudNameBaseController // TypeDefIndex: 21566
{

	// Fields
	private UIHudItemMarkShowView m_View; // 0x108
	private Vector3 m_bindWorldPosition; // 0x110
	[CompilerGenerated]
	private IFACBAGHDAE <ItemMarkType>k__BackingField; // 0x11C
	[CompilerGenerated]
	private uint <ItemMarkId>k__BackingField; // 0x120
	[CompilerGenerated]
	private uint <ItemMarkObjectId>k__BackingField; // 0x124
	private string ItemMarkName; // 0x128
	[CompilerGenerated]
	private int <MarkTeamIndex>k__BackingField; // 0x130
	private Transform m_DistTrans; // 0x138
	private Vector3[] m_DistPosArray; // 0x140
	private Transform m_Transform; // 0x148
	private Transform m_ContainerTrans; // 0x150
	private UISprite m_EnemyMarkSprite; // 0x158
	public float SqrAlphaThreshold; // 0x160
	private int m_EnemyLineLen; // 0x164
	private int m_PickUpLineLen; // 0x168
	private int m_EnemyLineWidth; // 0x16C
	private int m_PickUpLineWidth; // 0x170
	private float m_EnemyLineBaseY; // 0x174
	private float m_PickUpLineBaseY; // 0x178
	private int m_MarkPointBaseWidth; // 0x17C
	private int m_MarkPointBaseHeight; // 0x180
	private const float DefaultContainerInnerY = 125;
	private float m_ContainerInnerY; // 0x184
	private float m_ContainerInnerX; // 0x188
	private float m_BeamAngle; // 0x18C
	private float m_BeamTargetAngle; // 0x190
	private bool m_BeamAngleNeedSnap; // 0x194
	private bool m_BeamPerspectiveActive; // 0x195
	private UIWidget m_DistanceBg; // 0x198
	private int m_BeamTargetHeight; // 0x1A0
	private int m_BeamTargetWidth; // 0x1A4
	private float m_DistanceValue; // 0x1A8
	private const float HideThreshold = 100;
	private HMGPJFPFGNN m_PlayerID; // 0x1B0
	private UISprite m_TargetLine; // 0x1C8
	private Queue<UIHudItemMarkShowController.OkItem> m_okItems; // 0x1D0
	private bool m_showGuide; // 0x1D8
	private bool m_isPointTypeMark; // 0x1D9
	private bool m_showResponseEffect; // 0x1DA
	private float m_OverlapAlpha; // 0x1DC
	private float m_AimAlpha; // 0x1E0
	private bool m_IsLocalPreviewController; // 0x1E4
	private bool m_IsLocalPreviewVisible; // 0x1E5
	private UIRevivePointMapIconController m_RevivePointCtrl; // 0x1E8
	private UILockAirDropIconController m_LockAirDropCtrl; // 0x1F0
	private UIHudTreasuryMarkShowController m_TreasuryCtrl; // 0x1F8
	private UIMapContenBigItemIconController m_BigItemIconCtrl; // 0x200
	private UIHudEnergyDeviceMapItemController m_EnergyDeviceCtrl; // 0x208
	private UIHudRiftPassagePosMarkController m_RiftPassageCtrl; // 0x210
	private uint m_ParachuteLeaderMarkEffect; // 0x218
	private bool m_IsFloatingLandMark; // 0x21C
	private bool m_IsCaptainFlagMark; // 0x21D
	private bool m_IsParachuteBeam; // 0x21E
	private HMGPJFPFGNN m_ViewerFlightPlayerID; // 0x220
	private bool m_ViewerFlightEligible; // 0x238
	private bool m_ViewerHasSeenFlight; // 0x239
	private float m_ViewerFlightBridgeUntil; // 0x23C
	private bool m_Beam3DWanted; // 0x240
	private bool m_Beam3DDriving; // 0x241
	private bool m_BeamProxyHidden; // 0x242
	private int m_Beam3DProxyHeight; // 0x244
	private float m_Beam3DTopUi; // 0x248
	private int m_RuleBeamHeight; // 0x24C
	private ItemMarkBeam3D m_Beam3D; // 0x250
	private UISprite m_Beam3DTemplate; // 0x258
	private bool m_PreviewSnappedEnemy; // 0x260
	private Color m_TeamArrowColor; // 0x264
	private Color m_TeamBeamColor; // 0x274
	private bool m_PreviewContentValid; // 0x284
	private ResourceID m_PreviewContentIconID; // 0x288
	private string m_PreviewContentIconName; // 0x290
	private bool m_PreviewContentEnemy; // 0x298
	private Color m_PreviewContentColor; // 0x29C
	private ResourceID m_PreviewResolvedIcon; // 0x2AC
	private int m_PreviewIconAttemptFrame; // 0x2B0
	private int m_PreviewIconGeneration; // 0x2B4
	private bool m_PreviewIconLoading; // 0x2B8
	private float m_PreviewIconLoadStartedAt; // 0x2BC
	private const float PreviewIconLoadTimeout = 5;
	private Transform m_PreviewFootFollower; // 0x2C0
	private bool m_ParachuteBeamEffectPlayed; // 0x2C8
	private ParticleSystem[] m_JvjiaoParticles; // 0x2D0
	private float[] m_JvjiaoBaseAlpha; // 0x2D8
	private Color m_JvjiaoColor; // 0x2E0
	private bool m_HasJvjiaoColor; // 0x2F0
	private Coroutine m_BeamGrowCoroutine; // 0x2F8
	private readonly List<UIWidget> m_HeadWidgetBuffer; // 0x300
	private readonly List<UIWidget> m_SpecialHeadWidgets; // 0x308
	private readonly List<UIWidget> m_SpecialHeadWidgetsTemp; // 0x310
	private bool m_SpecialHeadWidgetsDirty; // 0x318
	private int m_SpecialHeadWidgetsFrame; // 0x31C
	private const int SpecialHeadWidgetsRefreshFrames = 15;
	private Vector2 m_HeadBoundsMin; // 0x320
	private Vector2 m_HeadBoundsMax; // 0x328
	private readonly List<Vector3> m_HeadRectCorners; // 0x330
	private UIWidget m_HeadAlignmentFrame; // 0x338
	private Vector2 m_DistanceBoundsMin; // 0x340
	private Vector2 m_DistanceBoundsMax; // 0x348
	private bool m_DistanceBoundsDirty; // 0x350
	private int m_DistanceBoundsFrame; // 0x354
	private int m_DistanceBoundsWidth; // 0x358
	private int m_DistanceBoundsHeight; // 0x35C
	private bool m_LayoutWasVisible; // 0x360
	private bool m_LayoutDistanceWasVisible; // 0x361
	private bool m_HeadBoundsFound; // 0x362
	private bool m_HeadBoundsDirty; // 0x363
	private int m_HeadBoundsFrame; // 0x364
	private const int HeadBoundsRefreshFrames = 15;
	private const float ItemMarkHeadLineGapBlackBg = 0;
	private bool m_IsBeamGrowing; // 0x368
	private bool m_EdgeArrowActive; // 0x369
	private Vector3 m_EdgeArrowSavedPosition; // 0x36C
	private Quaternion m_EdgeArrowSavedRotation; // 0x378
	private bool m_needCheckArea; // 0x388
	private float m_playerEnterAreaHideTime; // 0x38C
	private float m_pinCheckDistance; // 0x390
	private bool m_startCheckEnterArea; // 0x394

	// Properties
	public Vector3 MarkWorldPosition { get; }
	public IFACBAGHDAE ItemMarkType { get; set; }
	public uint ItemMarkId { get; set; }
	public uint ItemMarkObjectId { get; set; }
	public int MarkTeamIndex { get; set; }
	public bool IsRiftPassageMark { get; }

	// Methods

	// RVA: 0x366DFB0 Offset: 0x366DFB0 VA: 0x366DFB0
	public Vector3 get_MarkWorldPosition() { }

	[CompilerGenerated]
	// RVA: 0x366E014 Offset: 0x366E014 VA: 0x366E014
	public IFACBAGHDAE get_ItemMarkType() { }

	[CompilerGenerated]
	// RVA: 0x366E01C Offset: 0x366E01C VA: 0x366E01C
	private void set_ItemMarkType(IFACBAGHDAE value) { }

	[CompilerGenerated]
	// RVA: 0x366E024 Offset: 0x366E024 VA: 0x366E024
	public uint get_ItemMarkId() { }

	[CompilerGenerated]
	// RVA: 0x366E02C Offset: 0x366E02C VA: 0x366E02C
	private void set_ItemMarkId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x366E034 Offset: 0x366E034 VA: 0x366E034
	public uint get_ItemMarkObjectId() { }

	[CompilerGenerated]
	// RVA: 0x366E03C Offset: 0x366E03C VA: 0x366E03C
	private void set_ItemMarkObjectId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x366E044 Offset: 0x366E044 VA: 0x366E044
	public int get_MarkTeamIndex() { }

	[CompilerGenerated]
	// RVA: 0x366E04C Offset: 0x366E04C VA: 0x366E04C
	private void set_MarkTeamIndex(int value) { }

	// RVA: 0x366E054 Offset: 0x366E054 VA: 0x366E054
	public bool get_IsRiftPassageMark() { }

	// RVA: 0x366E0D0 Offset: 0x366E0D0 VA: 0x366E0D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x366E17C Offset: 0x366E17C VA: 0x366E17C Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x366E1D8 Offset: 0x366E1D8 VA: 0x366E1D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x366F68C Offset: 0x366F68C VA: 0x366F68C
	private void OnLocalIIV1v1BattleChanged(bool inBattle) { }

	// RVA: 0x366F528 Offset: 0x366F528 VA: 0x366F528
	private void RefreshIIV1v1BattleState() { }

	// RVA: 0x366F6F4 Offset: 0x366F6F4 VA: 0x366F6F4
	private void OnLocalGB_GP_GulagBattleChanged() { }

	// RVA: 0x366F858 Offset: 0x366F858 VA: 0x366F858
	private void RefreshTeammateEighthIcon(uint PlayerID, uint iconType) { }

	// RVA: 0x366F3CC Offset: 0x366F3CC VA: 0x366F3CC
	private void RefreshEightInLandState() { }

	// RVA: 0x366F8D4 Offset: 0x366F8D4 VA: 0x366F8D4
	private void OnLocalPlayerPhysicsStateChange(GEvent data) { }

	// RVA: 0x366FBB0 Offset: 0x366FBB0 VA: 0x366FBB0
	private void OnMarkObjectStateChanged(UiHudObjectmarkStateChangeContext data) { }

	// RVA: 0x366FF9C Offset: 0x366FF9C VA: 0x366FF9C
	private void RefreshMarkByObjectState(DJPPHMNBDGN objType, uint objectId) { }

	// RVA: 0x36705C8 Offset: 0x36705C8 VA: 0x36705C8
	internal static ResourceID ResolveLevelObjectMarkIconRes(DJPPHMNBDGN objectType, string markName, uint levelObjectId) { }

	// RVA: 0x3670968 Offset: 0x3670968 VA: 0x3670968
	internal static ResourceID ResolvePreviewMarkIconRes(IFACBAGHDAE markType, uint markId, uint levelObjectId, Vector3 position) { }

	// RVA: 0x36700AC Offset: 0x36700AC VA: 0x36700AC
	private bool TryRefreshMarkIconByObject(DJPPHMNBDGN objType, uint objectId) { }

	// RVA: 0x366FE80 Offset: 0x366FE80 VA: 0x366FE80
	private void ResetPlayerMeteoriteAirdropPointUI() { }

	// RVA: 0x366FF1C Offset: 0x366FF1C VA: 0x366FF1C
	private bool NeedRefreshObject(DJPPHMNBDGN levelObject) { }

	// RVA: 0x3670498 Offset: 0x3670498 VA: 0x3670498
	private void ResetPointUI() { }

	// RVA: 0x3671200 Offset: 0x3671200 VA: 0x3671200 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3671294 Offset: 0x3671294 VA: 0x3671294 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36717F4 Offset: 0x36717F4 VA: 0x36717F4
	private void OnTeamParachuteModeChange(UiTeamParachuteModeChangeContext ctx) { }

	// RVA: 0x366F9C4 Offset: 0x366F9C4 VA: 0x366F9C4
	private void UpdatearachuteLeaderMarkEffect(bool b) { }

	// RVA: 0x3671AA8 Offset: 0x3671AA8 VA: 0x3671AA8
	public void SetUIShowData(IFACBAGHDAE markType, uint markId, string markName, uint levelObjectId, int teamIndex, Vector3 targetPosition, HMGPJFPFGNN playerID, bool playMarkSound) { }

	[IDTag(1)]
	// RVA: 0x367671C Offset: 0x367671C VA: 0x367671C
	public void ShowLocalPreview(Vector3 targetPosition, string iconResName, bool snappedEnemy = false) { }

	// RVA: 0x3671544 Offset: 0x3671544 VA: 0x3671544
	private void InvalidateLocalPreviewContent() { }

	// RVA: 0x367731C Offset: 0x367731C VA: 0x367731C
	private void RefreshLocalPreviewIcon(string iconResName, ResourceID iconResId, bool hasIcon) { }

	[IDTag(0)]
	// RVA: 0x3676820 Offset: 0x3676820 VA: 0x3676820
	public void ShowLocalPreview(Vector3 targetPosition, string iconResName, ResourceID iconResId, bool snappedEnemy) { }

	// RVA: 0x3677D40 Offset: 0x3677D40 VA: 0x3677D40
	private void UpdatePreviewDistanceAndBeam() { }

	// RVA: 0x36783D8 Offset: 0x36783D8 VA: 0x36783D8
	private void SetPreviewDistanceVisible(float distance) { }

	// RVA: 0x3678670 Offset: 0x3678670 VA: 0x3678670
	public void HideLocalPreview() { }

	// RVA: 0x3677728 Offset: 0x3677728 VA: 0x3677728
	public static Color GetPreviewBeamColor(bool snappedEnemy) { }

	// RVA: 0x3677878 Offset: 0x3677878 VA: 0x3677878
	private static Color GetPreviewColor(bool snappedEnemy, bool useBeamColors) { }

	// RVA: 0x367881C Offset: 0x367881C VA: 0x367881C
	public void SetPreviewFootFollower(Transform follower) { }

	// RVA: 0x367888C Offset: 0x367888C VA: 0x367888C
	private void SyncPreviewFootFollower() { }

	// RVA: 0x3678A54 Offset: 0x3678A54 VA: 0x3678A54
	public bool TryGetPreviewFootPosition(out Vector3 position) { }

	// RVA: 0x3678BB8 Offset: 0x3678BB8 VA: 0x3678BB8
	private void TryPlayParachuteBeamEffectOnce() { }

	// RVA: 0x3678DFC Offset: 0x3678DFC VA: 0x3678DFC
	private void SetParachuteBeamEffectColor(Color color) { }

	// RVA: 0x367778C Offset: 0x367778C VA: 0x367778C
	private void StopParachuteBeamEffect() { }

	// RVA: 0x3670C4C Offset: 0x3670C4C VA: 0x3670C4C
	private static ResourceID GetPlayerMeteoriteAirdropMarkerIcon(Vector3 targetPosition) { }

	// RVA: 0x36755C4 Offset: 0x36755C4 VA: 0x36755C4
	private ResourceID GetIconRes(DJPPHMNBDGN levelOjbectType) { }

	[IteratorStateMachine]
	// RVA: 0x367664C Offset: 0x367664C VA: 0x367664C
	private IEnumerator MarkLineCoroutine(UISprite targetLine) { }

	// RVA: 0x36791D0 Offset: 0x36791D0 VA: 0x36791D0
	private void RestoreBeamFill() { }

	// RVA: 0x36761B0 Offset: 0x36761B0 VA: 0x36761B0
	private void StopBeamGrow() { }

	// RVA: 0x367653C Offset: 0x367653C VA: 0x367653C
	private void CompleteBeamGrowth() { }

	// RVA: 0x3679498 Offset: 0x3679498 VA: 0x3679498
	private void EnsureConfirmedFlightBeamComplete() { }

	// RVA: 0x3675098 Offset: 0x3675098 VA: 0x3675098
	private void ResetBeamState() { }

	// RVA: 0x3677F38 Offset: 0x3677F38 VA: 0x3677F38
	private void ApplyBeamSize(float distance) { }

	// RVA: 0x367965C Offset: 0x367965C VA: 0x367965C
	private void AccumulateHeadBounds(UIWidget widget, ref Vector2 min, ref Vector2 max, ref bool found) { }

	// RVA: 0x3679954 Offset: 0x3679954 VA: 0x3679954
	private bool TryGetHeadBounds(out Vector2 min, out Vector2 max) { }

	// RVA: 0x367612C Offset: 0x367612C VA: 0x367612C
	private void MarkSpecialHeadWidgetsDirty() { }

	// RVA: 0x3670FDC Offset: 0x3670FDC VA: 0x3670FDC
	private void MarkHeadBoundsDirty() { }

	// RVA: 0x3679D00 Offset: 0x3679D00 VA: 0x3679D00
	private static bool IsHeadWidgetVisible(UIWidget widget) { }

	// RVA: 0x367A56C Offset: 0x367A56C VA: 0x367A56C
	private static bool AddHeadWidget(List<UIWidget> output, UIWidget widget) { }

	// RVA: 0x367A684 Offset: 0x367A684 VA: 0x367A684
	private void CollectSpecialHeadWidgetsUnder(Transform root) { }

	// RVA: 0x367A7B4 Offset: 0x367A7B4 VA: 0x367A7B4
	private void RefreshSpecialHeadWidgets() { }

	// RVA: 0x3679DF8 Offset: 0x3679DF8 VA: 0x3679DF8
	private void CollectHeadWidgets(List<UIWidget> output) { }

	// RVA: 0x367A0E0 Offset: 0x367A0E0 VA: 0x367A0E0
	private void CacheHeadRectCorners(UIWidget widget) { }

	// RVA: 0x367A90C Offset: 0x367A90C VA: 0x367A90C
	private bool TryMeasureHeadBeamGap(out float gap, out float lateral) { }

	// RVA: 0x367ACFC Offset: 0x367ACFC VA: 0x367ACFC
	private void UpdateHeadAlignment() { }

	// RVA: 0x367B3AC Offset: 0x367B3AC VA: 0x367B3AC
	private Vector2 RotateByBeamAngle(Vector2 v) { }

	// RVA: 0x367B48C Offset: 0x367B48C VA: 0x367B48C
	private Vector2 UnrotateByBeamAngle(Vector2 v) { }

	// RVA: 0x367B11C Offset: 0x367B11C VA: 0x367B11C
	private float GetBeamTopLocalY(float uiLineTopY) { }

	// RVA: 0x367B1AC Offset: 0x367B1AC VA: 0x367B1AC
	private Vector2 GetBeamTipOffset(float lineTopY) { }

	// RVA: 0x367B56C Offset: 0x367B56C VA: 0x367B56C
	private void ApplyBeamRotation() { }

	// RVA: 0x36787B4 Offset: 0x36787B4 VA: 0x36787B4
	private void ResetBeamPerspective() { }

	// RVA: 0x367B7B8 Offset: 0x367B7B8 VA: 0x367B7B8
	private bool ComputeBeam3DWanted() { }

	// RVA: 0x3676034 Offset: 0x3676034 VA: 0x3676034
	private void RefreshBeam3DWanted() { }

	// RVA: 0x3679398 Offset: 0x3679398 VA: 0x3679398
	private static void SetWidgetEnabled(UIWidget widget, bool enable) { }

	// RVA: 0x367BAC4 Offset: 0x367BAC4 VA: 0x367BAC4
	private void SetBeamProxyHidden(bool hidden) { }

	// RVA: 0x367B9F0 Offset: 0x367B9F0 VA: 0x367B9F0
	private void HideBeam3D() { }

	// RVA: 0x367B958 Offset: 0x367B958 VA: 0x367B958
	private void EndBeam3DDriving() { }

	// RVA: 0x36715F8 Offset: 0x36715F8 VA: 0x36715F8
	private void ReleaseBeam3D() { }

	// RVA: 0x36716CC Offset: 0x36716CC VA: 0x36716CC
	private void DestroyBeam3D() { }

	// RVA: 0x367BBC4 Offset: 0x367BBC4 VA: 0x367BBC4
	private bool TryGetUiPixelsPerUnit(out float pixelsPerUnit) { }

	// RVA: 0x367BE38 Offset: 0x367BE38 VA: 0x367BE38
	private void UpdateBeam3D() { }

	// RVA: 0x367C698 Offset: 0x367C698 VA: 0x367C698
	private void RestoreUiBeam() { }

	// RVA: 0x3677B7C Offset: 0x3677B7C VA: 0x3677B7C
	private bool ComputeBeamPerspectiveActive() { }

	// RVA: 0x367C770 Offset: 0x367C770 VA: 0x367C770
	private bool TryGetBeamUpScreenDir(out Vector2 dir) { }

	// RVA: 0x367CA58 Offset: 0x367CA58 VA: 0x367CA58
	private void UpdateBeamPerspective() { }

	// RVA: 0x367CE04 Offset: 0x367CE04 VA: 0x367CE04
	private void UpdateEdgeDistanceLayout() { }

	// RVA: 0x367D388 Offset: 0x367D388 VA: 0x367D388
	private void UpdateInnerDistanceLayout() { }

	// RVA: 0x367D188 Offset: 0x367D188 VA: 0x367D188
	private void RefreshDistanceBounds() { }

	// RVA: 0x367D708 Offset: 0x367D708 VA: 0x367D708
	private void UpdateMarkLayout() { }

	// RVA: 0x367622C Offset: 0x367622C VA: 0x367622C
	private void ApplyBeamSizeByCurrentDistance() { }

	// RVA: 0x367D904 Offset: 0x367D904 VA: 0x367D904 Slot: 58
	protected override bool NeedKeepInScreen() { }

	[IDTag(1)]
	// RVA: 0x367D964 Offset: 0x367D964 VA: 0x367D964
	private void ForceHide(byte data) { }

	[IDTag(0)]
	// RVA: 0x367DA18 Offset: 0x367DA18 VA: 0x367DA18
	private void ForceHide() { }

	// RVA: 0x367DA78 Offset: 0x367DA78 VA: 0x367DA78
	private void ResetUI() { }

	// RVA: 0x367DFF0 Offset: 0x367DFF0 VA: 0x367DFF0
	public void PlaySameTypeMarkEffect() { }

	// RVA: 0x3674FCC Offset: 0x3674FCC VA: 0x3674FCC
	private void HideSameTypeMarkEffect() { }

	[IDTag(1)]
	// RVA: 0x367E0E0 Offset: 0x367E0E0 VA: 0x367E0E0
	public void RemoveMarkUI(IFACBAGHDAE markType, uint markId, uint levelObjectId) { }

	[IDTag(0)]
	// RVA: 0x367E1A0 Offset: 0x367E1A0 VA: 0x367E1A0
	public void RemoveMarkUI() { }

	// RVA: 0x367E1F8 Offset: 0x367E1F8 VA: 0x367E1F8 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x367E2CC Offset: 0x367E2CC VA: 0x367E2CC Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x367E41C Offset: 0x367E41C VA: 0x367E41C Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x367E48C Offset: 0x367E48C VA: 0x367E48C Slot: 74
	protected override Vector4 GetWidgetDirOffset() { }

	// RVA: 0x367E504 Offset: 0x367E504 VA: 0x367E504 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x367E564 Offset: 0x367E564 VA: 0x367E564
	private void LateUpdateItemMark() { }

	// RVA: 0x36719F0 Offset: 0x36719F0 VA: 0x36719F0
	private void UpdateCaptainFlagState() { }

	// RVA: 0x36758DC Offset: 0x36758DC VA: 0x36758DC
	private bool IsCaptainFlagEligible(HMGPJFPFGNN ownerID) { }

	// RVA: 0x367FB70 Offset: 0x367FB70 VA: 0x367FB70
	private void ApplyCaptainFlagVisual(bool captain) { }

	// RVA: 0x367FF44 Offset: 0x367FF44 VA: 0x367FF44 Slot: 62
	protected override void OnDistanceChanged(float distance) { }

	// RVA: 0x367FFF0 Offset: 0x367FFF0 VA: 0x367FFF0 Slot: 61
	protected override bool NeedOptDistanceUpdate() { }

	// RVA: 0x3680050 Offset: 0x3680050 VA: 0x3680050 Slot: 72
	protected override void OnDistanceLabelChanged() { }

	// RVA: 0x367642C Offset: 0x367642C VA: 0x367642C
	private bool IsViewerInParachuteBeamPhase() { }

	// RVA: 0x3675B10 Offset: 0x3675B10 VA: 0x3675B10
	private void UpdateViewerFlightState() { }

	// RVA: 0x367EBEC Offset: 0x367EBEC VA: 0x367EBEC
	private void UpdateMarkAlpha() { }

	// RVA: 0x36800D8 Offset: 0x36800D8 VA: 0x36800D8
	internal bool TryGetOverlapScreenPosition(out Vector2 screenPosition) { }

	// RVA: 0x3680484 Offset: 0x3680484 VA: 0x3680484
	internal bool TryGetAimCancelScreenPosition(out Vector2 screenPosition) { }

	// RVA: 0x36805D4 Offset: 0x36805D4 VA: 0x36805D4
	private bool TryGetAimCancelBeamSegment(out Vector2 bottom, out Vector2 top) { }

	// RVA: 0x36809BC Offset: 0x36809BC VA: 0x36809BC
	internal bool IsAimCancelHit(Vector2 center, float iconRadius, float beamRadius) { }

	// RVA: 0x367FAA4 Offset: 0x367FAA4 VA: 0x367FAA4
	public void UpdateMarkVible() { }

	// RVA: 0x3680344 Offset: 0x3680344 VA: 0x3680344
	public bool CheckLocalPlayerAndMarkInSameArea() { }

	// RVA: 0x3680B80 Offset: 0x3680B80 VA: 0x3680B80 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x3680BE8 Offset: 0x3680BE8 VA: 0x3680BE8 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x3680C44 Offset: 0x3680C44 VA: 0x3680C44 Slot: 77
	protected override void OnTrainingZoneChanged(int zone_type) { }

	// RVA: 0x3680CC0 Offset: 0x3680CC0 VA: 0x3680CC0 Slot: 65
	protected override void OnHudOutScreen(OUTSCREEN_DIRCTION_TYPE OutType) { }

	// RVA: 0x36814F8 Offset: 0x36814F8 VA: 0x36814F8
	private bool IsEnemyPointMark() { }

	// RVA: 0x367B2D0 Offset: 0x367B2D0 VA: 0x367B2D0
	private bool IsEnemyHeadMark() { }

	// RVA: 0x3681248 Offset: 0x3681248 VA: 0x3681248
	private void UpdateEdgeArrowMode(OUTSCREEN_DIRCTION_TYPE outType) { }

	// RVA: 0x367E930 Offset: 0x367E930 VA: 0x367E930
	private void UpdateEdgeArrowRotation() { }

	// RVA: 0x367E7C4 Offset: 0x367E7C4 VA: 0x367E7C4
	private void UpdateMarkPointVisible() { }

	// RVA: 0x3681674 Offset: 0x3681674 VA: 0x3681674
	private void OnMarkBtnClick(GameObject obj) { }

	// RVA: 0x3681AAC Offset: 0x3681AAC VA: 0x3681AAC
	private void OnRecvQuickChat(HudRecvQuickChatMessageContext ctx) { }

	// RVA: 0x367103C Offset: 0x367103C VA: 0x367103C
	private void InitCheckPlayerInArea() { }

	// RVA: 0x367F284 Offset: 0x367F284 VA: 0x367F284
	private void UpdateCheckPlayerInArea() { }

	// RVA: 0x3675034 Offset: 0x3675034 VA: 0x3675034
	private void ClearCheckPlayerInArea() { }

	// RVA: 0x367F7A0 Offset: 0x367F7A0 VA: 0x367F7A0
	private void UpdateJumpSuggest() { }

	// RVA: 0x3682620 Offset: 0x3682620 VA: 0x3682620
	public void OnRevivePointStateChanged(uint id, int stateValue) { }

	// RVA: 0x3682960 Offset: 0x3682960 VA: 0x3682960
	public void OnRevivePointTimeChanged(uint id, int time) { }

	// RVA: 0x3682ADC Offset: 0x3682ADC VA: 0x3682ADC
	public void OnRevivePointAdvancedChanged(uint id, bool advanced) { }

	// RVA: 0x3682C58 Offset: 0x3682C58 VA: 0x3682C58
	private void OnLockAirDropIntStateChanged(uint id, int stateValue) { }

	// RVA: 0x3682F88 Offset: 0x3682F88 VA: 0x3682F88
	private void OnLockAirDropIntStepChanged(uint id, int step) { }

	// RVA: 0x3683104 Offset: 0x3683104 VA: 0x3683104
	private void OnLockAirDropIntTimeChanged(uint id, int time) { }

	// RVA: 0x3683280 Offset: 0x3683280 VA: 0x3683280
	private void OnInteractAreaStateChanged(GEvent param) { }

	// RVA: 0x36833F4 Offset: 0x36833F4 VA: 0x36833F4
	private void OnInteractAreaTimeChanged(GEvent param) { }

	// RVA: 0x3683568 Offset: 0x3683568 VA: 0x3683568
	private void OnEnergyDeviceLayoutChanged(uint id) { }

	// RVA: 0x3683700 Offset: 0x3683700 VA: 0x3683700
	private void OnUpdateTreasuryState(UiUpdateTreasuryStateContext ctx) { }

	// RVA: 0x36752F0 Offset: 0x36752F0 VA: 0x36752F0
	private bool RefreshSpecialMarkShowView(Vector3 poition, DJPPHMNBDGN levelObjectType, uint levelObjectId = 0) { }

	// RVA: 0x3683C68 Offset: 0x3683C68 VA: 0x3683C68
	private bool RefreshLLevelObjectMarkShowView(DJPPHMNBDGN levelObjectType, PBJNFPCLIJA levelObject) { }

	// RVA: 0x3683910 Offset: 0x3683910 VA: 0x3683910
	private bool IsLLevelObject(DJPPHMNBDGN levelObjectType) { }

	// RVA: 0x3684518 Offset: 0x3684518 VA: 0x3684518
	private bool RefreshLevelObjectMarkShowView(DJPPHMNBDGN levelObjectType, BaseLevelObject levelObject) { }

	// RVA: 0x36756E8 Offset: 0x36756E8 VA: 0x36756E8
	private bool RefreshRiftPassageView() { }

	// RVA: 0x3685280 Offset: 0x3685280 VA: 0x3685280
	public void RefreshRiftPassageState() { }

	// RVA: 0x368545C Offset: 0x368545C VA: 0x368545C
	public void PlayRiftPassageTransit() { }

	// RVA: 0x3683974 Offset: 0x3683974 VA: 0x3683974
	private PBJNFPCLIJA GetLLevelObjectByLevelObjectType(Vector3 position, DJPPHMNBDGN levelObjectType) { }

	// RVA: 0x3683F6C Offset: 0x3683F6C VA: 0x3683F6C
	private BaseLevelObject GetLevelObjectByLevelObjectType(Vector3 position, DJPPHMNBDGN levelObjectType) { }

	// RVA: 0x366F2F0 Offset: 0x366F2F0 VA: 0x366F2F0
	private void HideResponseEffect() { }

	// RVA: 0x36823AC Offset: 0x36823AC VA: 0x36823AC
	private void ShowResponseEffect() { }

	// RVA: 0x368552C Offset: 0x368552C VA: 0x368552C
	private void OnAstrolGateRemoved(int objectID) { }

	// RVA: 0x3685608 Offset: 0x3685608 VA: 0x3685608
	private void OnCampFireRemoved(int objectID) { }

	// RVA: 0x36856E4 Offset: 0x36856E4 VA: 0x36856E4
	private void OnMapThrowerSmokeRemoved() { }

	// RVA: 0x3685784 Offset: 0x3685784 VA: 0x3685784
	private void OnSpaceShieldRemoved(int objectID) { }

	// RVA: 0x3683838 Offset: 0x3683838 VA: 0x3683838
	private void SetTreasuryLocalPosition(EUIHudTreasuryMapState state) { }

	// RVA: 0x3685860 Offset: 0x3685860 VA: 0x3685860
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3685AE4 Offset: 0x3685AE4 VA: 0x3685AE4
	private void <OnUIInit>b__87_0() { }

	// RVA: 0x3685B40 Offset: 0x3685B40 VA: 0x3685B40
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3685BBC Offset: 0x3685BBC VA: 0x3685BBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3685BC4 Offset: 0x3685BC4 VA: 0x3685BC4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3685BCC Offset: 0x3685BCC VA: 0x3685BCC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3685BD4 Offset: 0x3685BD4 VA: 0x3685BD4
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x3685BDC Offset: 0x3685BDC VA: 0x3685BDC
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x3685BE4 Offset: 0x3685BE4 VA: 0x3685BE4
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x3685BEC Offset: 0x3685BEC VA: 0x3685BEC
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x3685BF4 Offset: 0x3685BF4 VA: 0x3685BF4
	public Vector4 <>iFixBaseProxy_GetWidgetDirOffset() { }

	// RVA: 0x3685BFC Offset: 0x3685BFC VA: 0x3685BFC
	public void <>iFixBaseProxy_LateUpdate() { }

	// RVA: 0x3685C04 Offset: 0x3685C04 VA: 0x3685C04
	public void <>iFixBaseProxy_OnDistanceChanged(float P0) { }

	// RVA: 0x3685C0C Offset: 0x3685C0C VA: 0x3685C0C
	public bool <>iFixBaseProxy_NeedOptDistanceUpdate() { }

	// RVA: 0x3685C14 Offset: 0x3685C14 VA: 0x3685C14
	public void <>iFixBaseProxy_OnDistanceLabelChanged() { }

	// RVA: 0x3685C1C Offset: 0x3685C1C VA: 0x3685C1C
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x3685C24 Offset: 0x3685C24 VA: 0x3685C24
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x3685C2C Offset: 0x3685C2C VA: 0x3685C2C
	public void <>iFixBaseProxy_OnTrainingZoneChanged(int P0) { }

	// RVA: 0x3685C34 Offset: 0x3685C34 VA: 0x3685C34
	public void <>iFixBaseProxy_OnHudOutScreen(OUTSCREEN_DIRCTION_TYPE P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class OkItem // TypeDefIndex: 21563
{

	// Fields
	public UISprite icon; // 0x10
	public UILabel label; // 0x18
	public int teamIndex; // 0x20

	// Methods

	// RVA: 0x3689A84 Offset: 0x3689A84 VA: 0x3689A84
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass120_0 // TypeDefIndex: 21564
{

	// Fields
	public int generation; // 0x10
	public UIHudItemMarkShowController <>4__this; // 0x18

	// Methods

	// RVA: 0x3689A8C Offset: 0x3689A8C VA: 0x3689A8C
	public void .ctor() { }

	// RVA: 0x3689A94 Offset: 0x3689A94 VA: 0x3689A94
	internal void <RefreshLocalPreviewIcon>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MarkLineCoroutine>d__141 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21565
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISprite targetLine; // 0x20
	public UIHudItemMarkShowController <>4__this; // 0x28
	private float <speed>5__2; // 0x30
	private float <percent>5__3; // 0x34
	private bool <useFill>5__4; // 0x38
	private int <endLength>5__5; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3689AD8 Offset: 0x3689AD8 VA: 0x3689AD8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3689B04 Offset: 0x3689B04 VA: 0x3689B04 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3689B08 Offset: 0x3689B08 VA: 0x3689B08 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3689D6C Offset: 0x3689D6C VA: 0x3689D6C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3689D74 Offset: 0x3689D74 VA: 0x3689D74 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3689DB4 Offset: 0x3689DB4 VA: 0x3689DB4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
