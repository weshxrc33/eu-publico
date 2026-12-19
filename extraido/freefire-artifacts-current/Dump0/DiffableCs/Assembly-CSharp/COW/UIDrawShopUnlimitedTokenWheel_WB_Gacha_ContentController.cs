// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedTokenWheel_WB_Gacha_ContentController : UIDrawShopUnlimitedTokenWheelContentController // TypeDefIndex: 16587
{

	// Fields
	private UIDrawShopUnlimitedWBTransfigurationController m_WBTransfigurationController; // 0x250
	private const string WBEnterAnimDailyKey = "WBDrawShopEnterAnimDaily_{0}_{1}";
	private uint m_WBEnterAnimDelayCall; // 0x258
	private GameObject m_WBEnterTML; // 0x260
	private PlayableDirector m_WBEnterTMLPD; // 0x268
	private bool m_WBEnterAnimUsingPreviewComponent; // 0x270
	private GameObject m_WBIdleTML; // 0x278
	private PlayableDirector m_WBIdleTMLPD; // 0x280
	private bool m_IsPreviewHiddenByWBIdle; // 0x288
	private bool m_IsIdleHiddenByPreviewPopWindow; // 0x289
	private bool m_IsPlayingEnterAnim; // 0x28A
	private bool m_WaitingWBEnterAnimDownload; // 0x28B
	private bool m_WaitingWBIdleDownload; // 0x28C
	private bool m_WaitingWBEnterAnimNeedSkipAnim; // 0x28D
	private bool m_SkipDefaultCarouselPreviewAfterWBEnterAnim; // 0x28E

	// Methods

	// RVA: 0x1E46F38 Offset: 0x1E46F38 VA: 0x1E46F38
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E46FEC Offset: 0x1E46FEC VA: 0x1E46FEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E47448 Offset: 0x1E47448 VA: 0x1E47448 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E477A8 Offset: 0x1E477A8 VA: 0x1E477A8 Slot: 59
	protected override void OnRefreshContentUI() { }

	[IDTag(1)]
	// RVA: 0x1E47814 Offset: 0x1E47814 VA: 0x1E47814 Slot: 118
	public override void ShowPreview(uint itemID = 0) { }

	[IDTag(2)]
	// RVA: 0x1E47B5C Offset: 0x1E47B5C VA: 0x1E47B5C Slot: 119
	public override void ShowPreview(BaseItemInfo itemInfo) { }

	[IDTag(0)]
	// RVA: 0x1E47BCC Offset: 0x1E47BCC VA: 0x1E47BCC
	public void ShowPreview(BaseItemInfo itemInfo, bool notShowAvatar) { }

	// RVA: 0x1E47ED0 Offset: 0x1E47ED0 VA: 0x1E47ED0
	public bool ShowWBNormalPreview() { }

	// RVA: 0x1E483D4 Offset: 0x1E483D4 VA: 0x1E483D4
	public bool ShowWBTransformPreview(int previewType) { }

	// RVA: 0x1E48544 Offset: 0x1E48544 VA: 0x1E48544
	public void EnterWBIdleFromPreview() { }

	// RVA: 0x1E481A8 Offset: 0x1E481A8 VA: 0x1E481A8
	public bool ExitWBIdleForPreview() { }

	// RVA: 0x1E488E0 Offset: 0x1E488E0 VA: 0x1E488E0
	private bool IsCoveredByPreviewPopup() { }

	// RVA: 0x1E48CA0 Offset: 0x1E48CA0 VA: 0x1E48CA0 Slot: 82
	public override void ResetToDefaultPreview() { }

	// RVA: 0x1E47D28 Offset: 0x1E47D28 VA: 0x1E47D28
	private void ShowWBSpecialIdleAndTransfiguration() { }

	// RVA: 0x1E48D78 Offset: 0x1E48D78 VA: 0x1E48D78 Slot: 120
	protected override void OnCardPoolItemSelected(UiDrawshopUnlimitedCardPoolItemSelectedContext ctx) { }

	// RVA: 0x1E48F9C Offset: 0x1E48F9C VA: 0x1E48F9C
	private bool IsCardPoolItemRare(uint poolAwardIndex) { }

	// RVA: 0x1E47958 Offset: 0x1E47958 VA: 0x1E47958
	private bool TryShowBundleTransformerPreviewByItemId(uint itemID) { }

	// RVA: 0x1E49090 Offset: 0x1E49090 VA: 0x1E49090
	private bool IsDrawShopRareItem(uint itemID) { }

	// RVA: 0x1E48234 Offset: 0x1E48234 VA: 0x1E48234
	private BaseItemInfo GetDefaultPreviewBaseItemInfo() { }

	// RVA: 0x1E484AC Offset: 0x1E484AC VA: 0x1E484AC
	private uint GetWBTransformerItemId() { }

	// RVA: 0x1E48F14 Offset: 0x1E48F14 VA: 0x1E48F14
	private bool IsWBMainRewardCard(BaseItemInfo itemInfo) { }

	// RVA: 0x1E492D0 Offset: 0x1E492D0 VA: 0x1E492D0
	private bool ShouldPlayWBIdleForRewardItem(BaseItemInfo itemInfo) { }

	// RVA: 0x1E493B0 Offset: 0x1E493B0 VA: 0x1E493B0
	private BaseItemInfo GetCurrentPreviewRewardItem() { }

	// RVA: 0x1E48300 Offset: 0x1E48300 VA: 0x1E48300
	private UIDrawShopPreviewManager GetWBPreviewManager() { }

	// RVA: 0x1E47AC8 Offset: 0x1E47AC8 VA: 0x1E47AC8
	private void RecoverWBPreviewUIForManualPreview() { }

	// RVA: 0x1E470B8 Offset: 0x1E470B8 VA: 0x1E470B8
	private void RefreshWBTransfiguration() { }

	// RVA: 0x1E49128 Offset: 0x1E49128 VA: 0x1E49128
	private BaseItemInfo GetBundleTransformerPreviewItemInfo(BaseItemInfo itemInfo) { }

	// RVA: 0x1E495C4 Offset: 0x1E495C4 VA: 0x1E495C4
	private bool IsBundleRewardItem(BaseItemInfo itemInfo) { }

	// RVA: 0x1E49694 Offset: 0x1E49694 VA: 0x1E49694 Slot: 69
	public override void OnContentShow() { }

	// RVA: 0x1E499B4 Offset: 0x1E499B4 VA: 0x1E499B4 Slot: 66
	public override void OnContentClose() { }

	// RVA: 0x1E49B24 Offset: 0x1E49B24 VA: 0x1E49B24 Slot: 67
	public override void OnTempHidePreview() { }

	// RVA: 0x1E49C6C Offset: 0x1E49C6C VA: 0x1E49C6C Slot: 68
	public override void OnRecoverPreview() { }

	// RVA: 0x1E49950 Offset: 0x1E49950 VA: 0x1E49950
	private void ShowContentAfterWBEnterAnim(bool needSkipAnim) { }

	// RVA: 0x1E4979C Offset: 0x1E4979C VA: 0x1E4979C
	private bool ShouldPlayWBEnterAnim() { }

	// RVA: 0x1E49D34 Offset: 0x1E49D34 VA: 0x1E49D34
	private string GetWBEnterAnimDailyKey() { }

	// RVA: 0x1E49E64 Offset: 0x1E49E64 VA: 0x1E49E64
	private void SetWBEnterAnimDailyWatched() { }

	// RVA: 0x1E497FC Offset: 0x1E497FC VA: 0x1E497FC
	private bool TryPlayWBEnterAnim(bool needSkipAnim) { }

	// RVA: 0x1E4A624 Offset: 0x1E4A624 VA: 0x1E4A624
	private ResourceID GetEnterAnimResID() { }

	// RVA: 0x1E4A6D8 Offset: 0x1E4A6D8 VA: 0x1E4A6D8
	private ResourceID GetIdleResID() { }

	// RVA: 0x1E49F70 Offset: 0x1E49F70 VA: 0x1E49F70
	private bool IsWBEnterAnimAssetReady() { }

	// RVA: 0x1E4A064 Offset: 0x1E4A064 VA: 0x1E4A064
	private List<ResourceID> GetWBEnterAnimResList() { }

	// RVA: 0x1E4A220 Offset: 0x1E4A220 VA: 0x1E4A220
	private void PlayWBEnterAnim(bool needSkipAnim) { }

	// RVA: 0x1E4AD08 Offset: 0x1E4AD08 VA: 0x1E4AD08
	private void FinishWBEnterAnim(bool skipped, bool needSkipAnim) { }

	// RVA: 0x1E4ABFC Offset: 0x1E4ABFC VA: 0x1E4ABFC
	private void TempHidePreviewForWBEnterAnim() { }

	// RVA: 0x1E48B6C Offset: 0x1E48B6C VA: 0x1E48B6C
	private void RecoverPreviewAfterWBEnterAnim() { }

	// RVA: 0x1E4A8D4 Offset: 0x1E4A8D4 VA: 0x1E4A8D4
	private void CopyPreviewCameraPanZoomToTimeline(GameObject timelineRoot) { }

	// RVA: 0x1E4752C Offset: 0x1E4752C VA: 0x1E4752C
	private void ClearWBEnterAnim() { }

	// RVA: 0x1E4A794 Offset: 0x1E4A794 VA: 0x1E4A794
	private void DestroyWBEnterTML() { }

	// RVA: 0x1E485AC Offset: 0x1E485AC VA: 0x1E485AC
	private void PlayWBSpecialIdle() { }

	// RVA: 0x1E4AF00 Offset: 0x1E4AF00 VA: 0x1E4AF00
	public void TryFinishWBEnterAnim() { }

	// RVA: 0x1E4AFE0 Offset: 0x1E4AFE0 VA: 0x1E4AFE0
	public void HideWBIdleForPreviewPopWindow() { }

	// RVA: 0x1E4B1CC Offset: 0x1E4B1CC VA: 0x1E4B1CC
	public void RecoverWBIdleAfterPreviewPopWindow() { }

	// RVA: 0x1E47688 Offset: 0x1E47688 VA: 0x1E47688
	private void DestroyWBSpecialIdle() { }

	// RVA: 0x1E4AE6C Offset: 0x1E4AE6C VA: 0x1E4AE6C
	private void TempHidePreviewForWBIdle() { }

	// RVA: 0x1E4B280 Offset: 0x1E4B280 VA: 0x1E4B280 Slot: 73
	public override void OnSkipDrawAnimation() { }

	// RVA: 0x1E4B304 Offset: 0x1E4B304 VA: 0x1E4B304 Slot: 75
	public override void OnSkipFullScreenAnimation() { }

	// RVA: 0x1E4B384 Offset: 0x1E4B384 VA: 0x1E4B384 Slot: 103
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E4B428 Offset: 0x1E4B428 VA: 0x1E4B428 Slot: 104
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E4B5E4 Offset: 0x1E4B5E4 VA: 0x1E4B5E4 Slot: 85
	protected override void ShowCarouselPreview(uint itemId) { }

	// RVA: 0x1E4B684 Offset: 0x1E4B684 VA: 0x1E4B684
	public void .ctor() { }

	// RVA: 0x1E4B68C Offset: 0x1E4B68C VA: 0x1E4B68C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E4B694 Offset: 0x1E4B694 VA: 0x1E4B694
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1E4B69C Offset: 0x1E4B69C VA: 0x1E4B69C
	public void <>iFixBaseProxy_OnRefreshContentUI() { }

	// RVA: 0x1E4B6A4 Offset: 0x1E4B6A4 VA: 0x1E4B6A4
	public void <>iFixBaseProxy_ShowPreview(uint P0) { }

	// RVA: 0x1E4B6AC Offset: 0x1E4B6AC VA: 0x1E4B6AC
	public void <>iFixBaseProxy_ShowPreview(BaseItemInfo P0) { }

	// RVA: 0x1E4B6B4 Offset: 0x1E4B6B4 VA: 0x1E4B6B4
	public void <>iFixBaseProxy_ResetToDefaultPreview() { }

	// RVA: 0x1E4B6BC Offset: 0x1E4B6BC VA: 0x1E4B6BC
	public void <>iFixBaseProxy_OnCardPoolItemSelected(UiDrawshopUnlimitedCardPoolItemSelectedContext P0) { }

	// RVA: 0x1E4B6C4 Offset: 0x1E4B6C4 VA: 0x1E4B6C4
	public void <>iFixBaseProxy_OnContentShow() { }

	// RVA: 0x1E4B6CC Offset: 0x1E4B6CC VA: 0x1E4B6CC
	public void <>iFixBaseProxy_OnContentClose() { }

	// RVA: 0x1E4B6D4 Offset: 0x1E4B6D4 VA: 0x1E4B6D4
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x1E4B6DC Offset: 0x1E4B6DC VA: 0x1E4B6DC
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x1E4B6E4 Offset: 0x1E4B6E4 VA: 0x1E4B6E4
	public void <>iFixBaseProxy_OnSkipDrawAnimation() { }

	// RVA: 0x1E4B6EC Offset: 0x1E4B6EC VA: 0x1E4B6EC
	public void <>iFixBaseProxy_OnSkipFullScreenAnimation() { }

	// RVA: 0x1E4B6F4 Offset: 0x1E4B6F4 VA: 0x1E4B6F4
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x1E4B6FC Offset: 0x1E4B6FC VA: 0x1E4B6FC
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1E4B704 Offset: 0x1E4B704 VA: 0x1E4B704
	public void <>iFixBaseProxy_ShowCarouselPreview(uint P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 16586
{

	// Fields
	public UIDrawShopUnlimitedTokenWheel_WB_Gacha_ContentController <>4__this; // 0x10
	public bool needSkipAnim; // 0x18

	// Methods

	// RVA: 0x1E4A78C Offset: 0x1E4A78C VA: 0x1E4A78C
	public void .ctor() { }

	// RVA: 0x1E4B70C Offset: 0x1E4B70C VA: 0x1E4B70C
	internal void <PlayWBEnterAnim>b__0() { }
}
