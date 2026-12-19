// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDrawShopUnlimitedTokenTowerNB2REContentController : UIDrawShopUnlimitedTokenTowerContentController // TypeDefIndex: 16571
{

	// Fields
	private const uint GrandPrizeBundleId = 282558546;
	private Vector3 IdleLocalPosition; // 0x2B8
	private Quaternion IdleLocalRotation; // 0x2C4
	private const string FLIP_VO_YES_RES_NAME = "SOUND_OB50_2NBSYS_VO_GACHA_ITACHI_YES_DEFAULT";
	private const string FLIP_VO_NO_RES_NAME = "SOUND_OB50_2NBSYS_VO_GACHA_ITACHI_NO_DEFAULT";
	private GameObject m_IdleTML; // 0x2D8
	private PlayableDirector m_IdleTMLPD; // 0x2E0
	private UIDrawshopNB2LegendClothPrivilegeController m_NB2PrivilegeController; // 0x2E8
	private float m_IdleCameraPanX; // 0x2F0
	private float m_IdleCameraPanY; // 0x2F4
	private CameraPanZoom m_IdleCameraPanZoom; // 0x2F8
	private uint m_ResetIdleDelayCall; // 0x300
	private bool m_IsIdleHiddenByPreviewPopWindow; // 0x304

	// Methods

	// RVA: 0x1E36948 Offset: 0x1E36948 VA: 0x1E36948
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E369F4 Offset: 0x1E369F4 VA: 0x1E369F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E36D7C Offset: 0x1E36D7C VA: 0x1E36D7C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1E36FB0 Offset: 0x1E36FB0 VA: 0x1E36FB0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E3701C Offset: 0x1E3701C VA: 0x1E3701C Slot: 69
	public override void OnContentShow() { }

	// RVA: 0x1E372E8 Offset: 0x1E372E8 VA: 0x1E372E8 Slot: 66
	public override void OnContentClose() { }

	// RVA: 0x1E37354 Offset: 0x1E37354 VA: 0x1E37354 Slot: 67
	public override void OnTempHidePreview() { }

	// RVA: 0x1E374AC Offset: 0x1E374AC VA: 0x1E374AC Slot: 68
	public override void OnRecoverPreview() { }

	// RVA: 0x1E37550 Offset: 0x1E37550 VA: 0x1E37550 Slot: 77
	protected override bool IsFirstTimeEnterPool() { }

	// RVA: 0x1E375A4 Offset: 0x1E375A4 VA: 0x1E375A4 Slot: 83
	protected override uint[] GetCarouselModelIds() { }

	// RVA: 0x1E375FC Offset: 0x1E375FC VA: 0x1E375FC Slot: 82
	public override void ResetToDefaultPreview() { }

	// RVA: 0x1E37960 Offset: 0x1E37960 VA: 0x1E37960 Slot: 105
	protected override void OnRewardWindowClosed(object[] param) { }

	// RVA: 0x1E37C88 Offset: 0x1E37C88 VA: 0x1E37C88
	private bool HasGrandPrizeOrTokenInRefreshedPool(bool isSingle, uint index) { }

	// RVA: 0x1E3827C Offset: 0x1E3827C VA: 0x1E3827C
	private static uint GetPoolGoodsItemId(UIModelDrawShop.DrawShopTowerContentData towerData, uint goodsId) { }

	// RVA: 0x1E38418 Offset: 0x1E38418 VA: 0x1E38418
	private void OnNB2RECardPoolItemSelected(UiDrawshopUnlimitedCardPoolItemSelectedContext ctx) { }

	// RVA: 0x1E38518 Offset: 0x1E38518 VA: 0x1E38518
	public bool ExitNB2REIdleForPreview() { }

	// RVA: 0x1E36AE4 Offset: 0x1E36AE4 VA: 0x1E36AE4
	private void RefreshNB2LegendClothPrivilege() { }

	// RVA: 0x1E373D8 Offset: 0x1E373D8 VA: 0x1E373D8
	private UIDrawShopPreviewManager GetNB2REPreviewManager() { }

	// RVA: 0x1E38594 Offset: 0x1E38594 VA: 0x1E38594
	private bool IsNB2REMainRewardCard(BaseItemInfo itemInfo) { }

	// RVA: 0x1E371D0 Offset: 0x1E371D0 VA: 0x1E371D0
	private void ScheduleResetToDefaultPreview() { }

	// RVA: 0x1E36DE8 Offset: 0x1E36DE8 VA: 0x1E36DE8
	private void CancelResetIdleDelayCall() { }

	// RVA: 0x1E37654 Offset: 0x1E37654 VA: 0x1E37654
	private void PlayIdle() { }

	// RVA: 0x1E36E9C Offset: 0x1E36E9C VA: 0x1E36E9C
	private void DestroyIdle() { }

	// RVA: 0x1E3877C Offset: 0x1E3877C VA: 0x1E3877C
	public void HideNB2REIdleForPreviewPopWindow() { }

	// RVA: 0x1E3884C Offset: 0x1E3884C VA: 0x1E3884C
	public void RecoverNB2REIdleAfterPreviewPopWindow() { }

	// RVA: 0x1E37E30 Offset: 0x1E37E30 VA: 0x1E37E30
	private void PlayNB2REVO(string resName) { }

	// RVA: 0x1E386FC Offset: 0x1E386FC VA: 0x1E386FC
	private void HidePreviewAvatar() { }

	// RVA: 0x1E388F4 Offset: 0x1E388F4 VA: 0x1E388F4
	private void RestoreMixCameraForIdle(UIDrawShopPreviewManager previewManager) { }

	// RVA: 0x1E38BB4 Offset: 0x1E38BB4 VA: 0x1E38BB4
	private CameraPanZoom GetPreviewCameraPanZoom() { }

	// RVA: 0x1E3709C Offset: 0x1E3709C VA: 0x1E3709C
	private void CaptureIdleCameraPanBaseline() { }

	// RVA: 0x1E38AC0 Offset: 0x1E38AC0 VA: 0x1E38AC0
	private void RestoreIdleCameraPanBaseline() { }

	// RVA: 0x1E3861C Offset: 0x1E3861C VA: 0x1E3861C
	private void RecoverPreviewAvatar() { }

	// RVA: 0x1E38CC0 Offset: 0x1E38CC0 VA: 0x1E38CC0 Slot: 63
	public override void ShowViewOnOverAnimation() { }

	// RVA: 0x1E38D50 Offset: 0x1E38D50 VA: 0x1E38D50
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E38E10 Offset: 0x1E38E10 VA: 0x1E38E10
	private void <ScheduleResetToDefaultPreview>b__32_0() { }

	// RVA: 0x1E38E48 Offset: 0x1E38E48 VA: 0x1E38E48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E38E50 Offset: 0x1E38E50 VA: 0x1E38E50
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1E38E58 Offset: 0x1E38E58 VA: 0x1E38E58
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1E38E60 Offset: 0x1E38E60 VA: 0x1E38E60
	public void <>iFixBaseProxy_OnContentShow() { }

	// RVA: 0x1E38E68 Offset: 0x1E38E68 VA: 0x1E38E68
	public void <>iFixBaseProxy_OnContentClose() { }

	// RVA: 0x1E38E70 Offset: 0x1E38E70 VA: 0x1E38E70
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x1E38E78 Offset: 0x1E38E78 VA: 0x1E38E78
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x1E38E80 Offset: 0x1E38E80 VA: 0x1E38E80
	public bool <>iFixBaseProxy_IsFirstTimeEnterPool() { }

	// RVA: 0x1E38E88 Offset: 0x1E38E88 VA: 0x1E38E88
	public uint[] <>iFixBaseProxy_GetCarouselModelIds() { }

	// RVA: 0x1E38E90 Offset: 0x1E38E90 VA: 0x1E38E90
	public void <>iFixBaseProxy_ResetToDefaultPreview() { }

	// RVA: 0x1E38E98 Offset: 0x1E38E98 VA: 0x1E38E98
	public void <>iFixBaseProxy_OnRewardWindowClosed(object[] P0) { }

	// RVA: 0x1E38EA0 Offset: 0x1E38EA0 VA: 0x1E38EA0
	public void <>iFixBaseProxy_ShowViewOnOverAnimation() { }
}
