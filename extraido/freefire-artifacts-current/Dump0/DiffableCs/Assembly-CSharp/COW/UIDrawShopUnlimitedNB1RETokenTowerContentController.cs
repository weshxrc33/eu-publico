// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedNB1RETokenTowerContentController : UIDrawShopUnlimitedTokenTowerContentController // TypeDefIndex: 20393
{

	// Fields
	private const string NB1RE_ENTER_ANIM_DAILY_KEY = "DrawShopNB1REEnterAnimDaily_{0}_{1}";
	private const uint TransformItemId = 270090363;
	private const uint NormalNarutoBundleId = 271480146;
	private const string ENTER_VO_RES_NAME = "SOUND_OB55_NB1RE_GACHA_VO_YELLOW_OPEN";
	private const string SPECIAL_VO_RES_NAME = "SOUND_OB55_NB1RE_GACHA_VO_YELLOW_YES";
	private const uint GrandPrizeBundleId = 271480146;
	private const float ENTER_REVEAL_DELAY_TIME = 3.5;
	private UIDrawShopUnlimitedNB1RETransfigurationController m_NB1RETransfigurationController; // 0x2B8
	private GameObject m_EnterTML; // 0x2C0
	private PlayableDirector m_EnterTMLPD; // 0x2C8
	private GameObject m_IdleTML; // 0x2D0
	private PlayableDirector m_IdleTMLPD; // 0x2D8
	private bool m_IsPlayingEnterAnim; // 0x2E0
	private uint m_EnterAnimDelayCall; // 0x2E4
	private uint m_EnterRevealDelayCall; // 0x2E8
	private bool m_EnterAnimRevealed; // 0x2EC
	private uint m_ResetIdleDelayCall; // 0x2F0
	private bool m_IsIdleHiddenByPreviewPopWindow; // 0x2F4

	// Methods

	// RVA: 0x305EBDC Offset: 0x305EBDC VA: 0x305EBDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x305EC90 Offset: 0x305EC90 VA: 0x305EC90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x305F160 Offset: 0x305F160 VA: 0x305F160 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x305F50C Offset: 0x305F50C VA: 0x305F50C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x305F600 Offset: 0x305F600 VA: 0x305F600 Slot: 69
	public override void OnContentShow() { }

	// RVA: 0x305FF90 Offset: 0x305FF90 VA: 0x305FF90 Slot: 66
	public override void OnContentClose() { }

	// RVA: 0x3060080 Offset: 0x3060080 VA: 0x3060080 Slot: 67
	public override void OnTempHidePreview() { }

	// RVA: 0x3060184 Offset: 0x3060184 VA: 0x3060184 Slot: 68
	public override void OnRecoverPreview() { }

	// RVA: 0x3060238 Offset: 0x3060238 VA: 0x3060238 Slot: 77
	protected override bool IsFirstTimeEnterPool() { }

	// RVA: 0x3060294 Offset: 0x3060294 VA: 0x3060294 Slot: 83
	protected override uint[] GetCarouselModelIds() { }

	// RVA: 0x30602F4 Offset: 0x30602F4 VA: 0x30602F4 Slot: 82
	public override void ResetToDefaultPreview() { }

	// RVA: 0x3060520 Offset: 0x3060520 VA: 0x3060520 Slot: 73
	public override void OnSkipDrawAnimation() { }

	// RVA: 0x30608D4 Offset: 0x30608D4 VA: 0x30608D4 Slot: 105
	protected override void OnRewardWindowClosed(object[] param) { }

	// RVA: 0x3061124 Offset: 0x3061124 VA: 0x3061124
	private void OnNB1RECardPoolItemSelected(UiDrawshopUnlimitedCardPoolItemSelectedContext ctx) { }

	// RVA: 0x3061254 Offset: 0x3061254 VA: 0x3061254
	public bool ExitNB1REIdleForPreview() { }

	// RVA: 0x30616A0 Offset: 0x30616A0 VA: 0x30616A0
	public void EnterNB1REIdleFromPreview() { }

	// RVA: 0x3061734 Offset: 0x3061734 VA: 0x3061734
	public void ResetNB1REToDefaultPreview() { }

	// RVA: 0x30617A8 Offset: 0x30617A8 VA: 0x30617A8
	public bool ShowNB1RENormalNarutoPreview() { }

	// RVA: 0x306180C Offset: 0x306180C VA: 0x306180C
	private UIDrawShopUnlimitedNB1RETokenTowerContentController.NB1REPreviewState PrepareNB1RENormalNarutoPreview() { }

	// RVA: 0x3061D0C Offset: 0x3061D0C VA: 0x3061D0C
	public bool ShowNB1RETransformPreview(int previewType) { }

	// RVA: 0x305EE90 Offset: 0x305EE90 VA: 0x305EE90
	private void RefreshNB1RETransfiguration() { }

	// RVA: 0x30603F0 Offset: 0x30603F0 VA: 0x30603F0
	private void SetNB1RETransfigurationActive(bool active) { }

	// RVA: 0x30615CC Offset: 0x30615CC VA: 0x30615CC
	private UIDrawShopPreviewManager GetNB1REPreviewManager() { }

	// RVA: 0x30612D8 Offset: 0x30612D8 VA: 0x30612D8
	private bool IsNB1REMainRewardCard(BaseItemInfo itemInfo) { }

	// RVA: 0x30613CC Offset: 0x30613CC VA: 0x30613CC
	private void ScheduleResetToDefaultPreview() { }

	// RVA: 0x305F204 Offset: 0x305F204 VA: 0x305F204
	private void CancelResetIdleDelayCall() { }

	// RVA: 0x305F95C Offset: 0x305F95C VA: 0x305F95C
	private void PlayEnterAnim() { }

	// RVA: 0x306059C Offset: 0x306059C VA: 0x306059C
	private void FinishEnterAnim(bool skipped) { }

	// RVA: 0x305F2B8 Offset: 0x305F2B8 VA: 0x305F2B8
	private void ClearEnterAnim() { }

	// RVA: 0x3061E24 Offset: 0x3061E24 VA: 0x3061E24
	private void DestroyEnterTML() { }

	// RVA: 0x3062124 Offset: 0x3062124 VA: 0x3062124
	private void ScheduleEnterReveal() { }

	// RVA: 0x30622F8 Offset: 0x30622F8 VA: 0x30622F8
	private void RevealEnterAnim() { }

	// RVA: 0x3062244 Offset: 0x3062244 VA: 0x3062244
	private void CancelEnterRevealDelayCall() { }

	// RVA: 0x305FCE0 Offset: 0x305FCE0 VA: 0x305FCE0
	private void PlayIdle() { }

	// RVA: 0x305F394 Offset: 0x305F394 VA: 0x305F394
	private void DestroyIdle() { }

	// RVA: 0x30623A8 Offset: 0x30623A8 VA: 0x30623A8
	public void HideNB1REIdleForPreviewPopWindow() { }

	// RVA: 0x30624E8 Offset: 0x30624E8 VA: 0x30624E8
	public void RecoverNB1REIdleAfterPreviewPopWindow() { }

	// RVA: 0x3060F94 Offset: 0x3060F94 VA: 0x3060F94
	private void PlayNB1REVO(string resName) { }

	// RVA: 0x3061F38 Offset: 0x3061F38 VA: 0x3061F38
	private void HidePreviewAvatar() { }

	// RVA: 0x30614EC Offset: 0x30614EC VA: 0x30614EC
	private void RecoverPreviewAvatar() { }

	// RVA: 0x3062598 Offset: 0x3062598 VA: 0x3062598
	private string GetEnterAnimDailyKey() { }

	// RVA: 0x305F700 Offset: 0x305F700 VA: 0x305F700
	private bool ShouldPlayDailyEnterAnim() { }

	// RVA: 0x3062018 Offset: 0x3062018 VA: 0x3062018
	private void SetDailyEnterAnimWatched() { }

	// RVA: 0x30626DC Offset: 0x30626DC VA: 0x30626DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x306275C Offset: 0x306275C VA: 0x306275C
	private void <ScheduleResetToDefaultPreview>b__43_0() { }

	[CompilerGenerated]
	// RVA: 0x3062794 Offset: 0x3062794 VA: 0x3062794
	private void <PlayEnterAnim>b__45_0() { }

	[CompilerGenerated]
	// RVA: 0x306279C Offset: 0x306279C VA: 0x306279C
	private void <ScheduleEnterReveal>b__49_0() { }

	// RVA: 0x30627A4 Offset: 0x30627A4 VA: 0x30627A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30627A8 Offset: 0x30627A8 VA: 0x30627A8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x306280C Offset: 0x306280C VA: 0x306280C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3062810 Offset: 0x3062810 VA: 0x3062810
	public void <>iFixBaseProxy_OnContentShow() { }

	// RVA: 0x3062814 Offset: 0x3062814 VA: 0x3062814
	public void <>iFixBaseProxy_OnContentClose() { }

	// RVA: 0x3062818 Offset: 0x3062818 VA: 0x3062818
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x3062820 Offset: 0x3062820 VA: 0x3062820
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x3062828 Offset: 0x3062828 VA: 0x3062828
	public bool <>iFixBaseProxy_IsFirstTimeEnterPool() { }

	// RVA: 0x3062830 Offset: 0x3062830 VA: 0x3062830
	public uint[] <>iFixBaseProxy_GetCarouselModelIds() { }

	// RVA: 0x3062930 Offset: 0x3062930 VA: 0x3062930
	public void <>iFixBaseProxy_ResetToDefaultPreview() { }

	// RVA: 0x30629F8 Offset: 0x30629F8 VA: 0x30629F8
	public void <>iFixBaseProxy_OnSkipDrawAnimation() { }

	// RVA: 0x30629FC Offset: 0x30629FC VA: 0x30629FC
	public void <>iFixBaseProxy_OnRewardWindowClosed(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum NB1REPreviewState // TypeDefIndex: 20392
{

	// Fields
	public int value__; // 0x0
	public const UIDrawShopUnlimitedNB1RETokenTowerContentController.NB1REPreviewState Failed = 0;
	public const UIDrawShopUnlimitedNB1RETokenTowerContentController.NB1REPreviewState NotReady = 1;
	public const UIDrawShopUnlimitedNB1RETokenTowerContentController.NB1REPreviewState Ready = 2;
}
