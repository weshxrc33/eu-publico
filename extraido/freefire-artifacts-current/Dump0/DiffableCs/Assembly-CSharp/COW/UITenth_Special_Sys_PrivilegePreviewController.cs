// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_PrivilegePreviewController : UIPrivilegePreviewController // TypeDefIndex: 15249
{

	// Fields
	private const float RESET_WEAPON_TRANSFORM_DURATION = 2;
	private const float CALLBACK_INTERVAL = 0.02;
	private SkinOwnAndOpenInfo m_SkinOwnAndOpenInfo; // 0x218
	private bool m_IsSpecialToggle; // 0x220
	private WeaponSkinFeature m_CurrentFeature; // 0x224
	private bool m_KeepAvatar; // 0x228
	private bool m_KeepPreviewRoot; // 0x229
	private bool m_RestorePreviewOnShow; // 0x22A
	private GameObject m_SoundCon; // 0x230
	private UILabel m_SoundLabel; // 0x238
	private Vector3 m_Model3DWorldPosition; // 0x240
	private Vector3 m_Model3DScale; // 0x24C
	private Vector3 m_Avatar3DWorldPosition; // 0x258
	private Vector3 m_Avatar3DScale; // 0x264
	private bool m_HasAvatar3DTransform; // 0x270
	private Camera m_Model3DUICamera; // 0x278
	private bool m_AlignPreviewToUICamera; // 0x280
	private Vector3 m_BaseAvatarPosition; // 0x284
	private Vector3 m_BaseAvatarScale; // 0x290
	private Vector3 m_BaseGroundShadowPosition; // 0x29C
	private bool m_HasBaseAvatarPosition; // 0x2A8
	private bool m_HasBaseGroundShadowPosition; // 0x2A9
	private uint m_ApplyDetailTransformDelayKey; // 0x2AC
	private GameObject m_BaseEffectObject; // 0x2B0
	private Vector3 m_BaseEffectPosition; // 0x2B8
	private Vector3 m_BaseEffectScale; // 0x2C4
	private bool m_IsWeaponPreview; // 0x2D0
	private bool m_IsPreviewContentVisible; // 0x2D1
	private uint m_ResetWeaponTransformDelayKey; // 0x2D4
	private Transform m_ResetWeaponTransform; // 0x2D8
	private Quaternion m_ResetStartRotation; // 0x2E0
	private Quaternion m_ResetTargetRotation; // 0x2F0
	private Vector3 m_ResetStartPosition; // 0x300
	private Vector3 m_ResetTargetPosition; // 0x30C
	private Vector3 m_ResetStartScale; // 0x318
	private Vector3 m_ResetTargetScale; // 0x324
	private float m_ResetWeaponTransformStartTime; // 0x330
	private UIFrontEndPreviewCommonController m_TenthSpecialPreviewCommonController; // 0x338
	private UIFrontEndPreviewController m_TenthSpecialPreviewUIController; // 0x340

	// Properties
	protected override bool UseEvoGunSightReskinPreviewScale { get; }

	// Methods

	// RVA: 0x18F5018 Offset: 0x18F5018 VA: 0x18F5018
	public static ResourceID GetResourceID() { }

	// RVA: 0x18F50C4 Offset: 0x18F50C4 VA: 0x18F50C4
	public void SetItemCameraDepth(float depth) { }

	// RVA: 0x18F5264 Offset: 0x18F5264 VA: 0x18F5264 Slot: 87
	public override UIFrontEndPreviewCommonController GetFrontEndPreviewCommonController() { }

	// RVA: 0x18F5364 Offset: 0x18F5364 VA: 0x18F5364 Slot: 88
	public override UIFrontEndPreviewController GetFrontEndPreviewUIController() { }

	// RVA: 0x18F5464 Offset: 0x18F5464 VA: 0x18F5464 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x18F5580 Offset: 0x18F5580 VA: 0x18F5580 Slot: 134
	protected override bool get_UseEvoGunSightReskinPreviewScale() { }

	// RVA: 0x18F55D8 Offset: 0x18F55D8 VA: 0x18F55D8
	public void SetSkinAndOwnOpenInfo(SkinOwnAndOpenInfo info) { }

	// RVA: 0x18F58B8 Offset: 0x18F58B8 VA: 0x18F58B8
	public void SetSpecialToggle(bool isSpecialToggle) { }

	// RVA: 0x18F5918 Offset: 0x18F5918 VA: 0x18F5918
	public void UpdateModel3DAnchor(Vector3 worldPosition, Vector3 scale, Camera uiCamera) { }

	// RVA: 0x18F59F8 Offset: 0x18F59F8 VA: 0x18F59F8
	public void SetModel3DTransform(Vector3 worldPosition, Vector3 scale, Camera uiCamera, bool alignPreviewToUICamera) { }

	// RVA: 0x18F612C Offset: 0x18F612C VA: 0x18F612C
	public void SetAvatar3DTransform(Vector3 worldPosition, Vector3 scale, Camera uiCamera, bool alignPreviewToUICamera) { }

	// RVA: 0x18F62E0 Offset: 0x18F62E0 VA: 0x18F62E0
	public bool HasPreviewAvatar() { }

	// RVA: 0x18F6394 Offset: 0x18F6394 VA: 0x18F6394
	public void HidePreviewContent() { }

	// RVA: 0x18F66A0 Offset: 0x18F66A0 VA: 0x18F66A0
	public void ApplyCurrentPrivilegeVisibility() { }

	// RVA: 0x18F6484 Offset: 0x18F6484 VA: 0x18F6484
	public void SetPreviewCameraActiveState(bool active) { }

	// RVA: 0x18F6BE4 Offset: 0x18F6BE4 VA: 0x18F6BE4
	public void SetPreviewControllerActiveState(bool active) { }

	// RVA: 0x18F6C4C Offset: 0x18F6C4C VA: 0x18F6C4C
	public void ResetWeaponTransFromDetail() { }

	// RVA: 0x18F6D10 Offset: 0x18F6D10 VA: 0x18F6D10 Slot: 144
	protected override void SetKillNotifyContainer() { }

	// RVA: 0x18F6D84 Offset: 0x18F6D84 VA: 0x18F6D84 Slot: 137
	protected override void SetAvatarPos() { }

	// RVA: 0x18F7314 Offset: 0x18F7314 VA: 0x18F7314 Slot: 140
	protected override void OnRefreshFeatureView(uint weaponSkinID, WeaponSkinFeature weaponSkinFeature) { }

	// RVA: 0x18F7C58 Offset: 0x18F7C58 VA: 0x18F7C58
	private void RememberPreviewRestoreTarget() { }

	// RVA: 0x18F68E4 Offset: 0x18F68E4 VA: 0x18F68E4
	public void EnsureAvatarVisibleAfterShow() { }

	// RVA: 0x18F76E4 Offset: 0x18F76E4 VA: 0x18F76E4
	public void RefreshChildPanelDepth() { }

	// RVA: 0x18F7ED4 Offset: 0x18F7ED4 VA: 0x18F7ED4
	private void AdjustChildPanelDepth(Transform container, int minDepth) { }

	// RVA: 0x18F5B14 Offset: 0x18F5B14 VA: 0x18F5B14
	private void ApplyLastKillPreviewTransform() { }

	// RVA: 0x18F6F90 Offset: 0x18F6F90 VA: 0x18F6F90
	private void ApplyAvatarModel3DAlignedTransform() { }

	// RVA: 0x18F5DA0 Offset: 0x18F5DA0 VA: 0x18F5DA0
	private void ApplyDetailPreviewTransform() { }

	// RVA: 0x18F8060 Offset: 0x18F8060 VA: 0x18F8060
	private Vector3 GetModel3DScreenAlignedPosition(Vector3 previewWorldPosition, Camera previewCamera, Vector3 uiWorldPosition) { }

	// RVA: 0x18F8340 Offset: 0x18F8340 VA: 0x18F8340 Slot: 138
	protected override void OndragStart(GameObject gameObject) { }

	// RVA: 0x18F842C Offset: 0x18F842C VA: 0x18F842C Slot: 139
	protected override void OndragEnd(GameObject gameObject) { }

	// RVA: 0x18F8740 Offset: 0x18F8740 VA: 0x18F8740
	private void ResetWeaponTransformHeartbeat() { }

	// RVA: 0x18F82B8 Offset: 0x18F82B8 VA: 0x18F82B8
	private Vector3 GetAvatarAlignWorldPosition() { }

	// RVA: 0x18F8254 Offset: 0x18F8254 VA: 0x18F8254
	private Vector3 GetAvatarAlignScale() { }

	// RVA: 0x18F565C Offset: 0x18F565C VA: 0x18F565C
	private void RestoreBasePreviewTransforms() { }

	// RVA: 0x18F78F4 Offset: 0x18F78F4 VA: 0x18F78F4
	private void ScheduleApplyDetailPreviewTransform() { }

	// RVA: 0x18F89B0 Offset: 0x18F89B0 VA: 0x18F89B0
	private void ApplyDetailPreviewTransformAfterDelay() { }

	// RVA: 0x18F5518 Offset: 0x18F5518 VA: 0x18F5518
	private void StopPreviewDelayCalls() { }

	// RVA: 0x18F761C Offset: 0x18F761C VA: 0x18F761C
	private void CancelDelayCall(ref uint delayKey) { }

	// RVA: 0x18F7E1C Offset: 0x18F7E1C VA: 0x18F7E1C
	private bool ShouldShowAvatarForCurrentFeature() { }

	// RVA: 0x18F8A20 Offset: 0x18F8A20 VA: 0x18F8A20
	private bool IsLastKillAnimationFeature() { }

	// RVA: 0x18F8AE4 Offset: 0x18F8AE4 VA: 0x18F8AE4
	private bool IsFistWeaponSkin() { }

	// RVA: 0x18F787C Offset: 0x18F787C VA: 0x18F787C
	private bool IsWeaponPrivilegeEffectFeature(WeaponSkinFeature feature) { }

	// RVA: 0x18F7A10 Offset: 0x18F7A10 VA: 0x18F7A10
	private void RefreshSoundView(WeaponSkinFeature feature, bool isABDownloaded) { }

	// RVA: 0x18F8B64 Offset: 0x18F8B64 VA: 0x18F8B64
	private void EnsureSoundView() { }

	// RVA: 0x18F8F78 Offset: 0x18F8F78 VA: 0x18F8F78 Slot: 136
	protected override void PlayFireSound() { }

	// RVA: 0x18F921C Offset: 0x18F921C VA: 0x18F921C Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x18F9274 Offset: 0x18F9274 VA: 0x18F9274 Slot: 147
	public override bool IsLoopKillNotify() { }

	// RVA: 0x18F92C8 Offset: 0x18F92C8 VA: 0x18F92C8
	public void .ctor() { }

	// RVA: 0x18F939C Offset: 0x18F939C VA: 0x18F939C
	public UIFrontEndPreviewCommonController <>iFixBaseProxy_GetFrontEndPreviewCommonController() { }

	// RVA: 0x18F93A4 Offset: 0x18F93A4 VA: 0x18F93A4
	public UIFrontEndPreviewController <>iFixBaseProxy_GetFrontEndPreviewUIController() { }

	// RVA: 0x18F93AC Offset: 0x18F93AC VA: 0x18F93AC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x18F93B4 Offset: 0x18F93B4 VA: 0x18F93B4
	public bool <>iFixBaseProxy_get_UseEvoGunSightReskinPreviewScale() { }

	// RVA: 0x18F93BC Offset: 0x18F93BC VA: 0x18F93BC
	public void <>iFixBaseProxy_SetKillNotifyContainer() { }

	// RVA: 0x18F93C4 Offset: 0x18F93C4 VA: 0x18F93C4
	public void <>iFixBaseProxy_SetAvatarPos() { }

	// RVA: 0x18F93CC Offset: 0x18F93CC VA: 0x18F93CC
	public void <>iFixBaseProxy_OnRefreshFeatureView(uint P0, WeaponSkinFeature P1) { }

	// RVA: 0x18F93D4 Offset: 0x18F93D4 VA: 0x18F93D4
	public void <>iFixBaseProxy_OndragStart(GameObject P0) { }

	// RVA: 0x18F93DC Offset: 0x18F93DC VA: 0x18F93DC
	public void <>iFixBaseProxy_OndragEnd(GameObject P0) { }

	// RVA: 0x18F93E4 Offset: 0x18F93E4 VA: 0x18F93E4
	public void <>iFixBaseProxy_PlayFireSound() { }

	// RVA: 0x18F93EC Offset: 0x18F93EC VA: 0x18F93EC
	public FrontendPreviewType <>iFixBaseProxy_GetPreviewUIType() { }

	// RVA: 0x18F93F4 Offset: 0x18F93F4 VA: 0x18F93F4
	public bool <>iFixBaseProxy_IsLoopKillNotify() { }
}
