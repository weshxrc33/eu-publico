// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedSilverbladeTokenTowerContentController : UIDrawShopUnlimitedTokenTowerContentController // TypeDefIndex: 16568
{

	// Fields
	private UIDrawShopSilverbladeLegendClothPrivilegeController m_PrivilegeController; // 0x2B8
	private UILaunchTagFrameController m_LaunchTagCtrl; // 0x2C0
	private GameObject m_IdleTML; // 0x2C8
	private PlayableDirector m_IdleTMLPD; // 0x2D0
	private uint m_ResetIdleDelayCall; // 0x2D8
	private bool m_IsIdleHiddenByPreviewPopWindow; // 0x2DC
	private int m_EnterVOSoundTicket; // 0x2E0
	private int m_DrawVOSoundTicket; // 0x2E4

	// Methods

	// RVA: 0x1E334E0 Offset: 0x1E334E0 VA: 0x1E334E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E3358C Offset: 0x1E3358C VA: 0x1E3358C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E33880 Offset: 0x1E33880 VA: 0x1E33880 Slot: 69
	public override void OnContentShow() { }

	// RVA: 0x1E33E10 Offset: 0x1E33E10 VA: 0x1E33E10 Slot: 66
	public override void OnContentClose() { }

	// RVA: 0x1E33EEC Offset: 0x1E33EEC VA: 0x1E33EEC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1E33F50 Offset: 0x1E33F50 VA: 0x1E33F50 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E33FB4 Offset: 0x1E33FB4 VA: 0x1E33FB4 Slot: 67
	public override void OnTempHidePreview() { }

	// RVA: 0x1E342A8 Offset: 0x1E342A8 VA: 0x1E342A8 Slot: 68
	public override void OnRecoverPreview() { }

	// RVA: 0x1E34428 Offset: 0x1E34428 VA: 0x1E34428 Slot: 77
	protected override bool IsFirstTimeEnterPool() { }

	// RVA: 0x1E3447C Offset: 0x1E3447C VA: 0x1E3447C Slot: 83
	protected override uint[] GetCarouselModelIds() { }

	// RVA: 0x1E344D4 Offset: 0x1E344D4 VA: 0x1E344D4 Slot: 82
	public override void ResetToDefaultPreview() { }

	// RVA: 0x1E34864 Offset: 0x1E34864 VA: 0x1E34864 Slot: 87
	public override void OnDrawSuccess(object[] param) { }

	// RVA: 0x1E348D4 Offset: 0x1E348D4 VA: 0x1E348D4 Slot: 103
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E3496C Offset: 0x1E3496C VA: 0x1E3496C Slot: 104
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E34DC8 Offset: 0x1E34DC8 VA: 0x1E34DC8 Slot: 105
	protected override void OnRewardWindowClosed(object[] param) { }

	// RVA: 0x1E35410 Offset: 0x1E35410 VA: 0x1E35410
	public void HideSilverbladeIdleForPreviewPopWindow() { }

	// RVA: 0x1E354F4 Offset: 0x1E354F4 VA: 0x1E354F4
	public void RecoverSilverbladeIdleAfterPreviewPopWindow() { }

	// RVA: 0x1E3559C Offset: 0x1E3559C VA: 0x1E3559C
	private void OnSilverbladeCardPoolItemSelected(UiDrawshopUnlimitedCardPoolItemSelectedContext ctx) { }

	// RVA: 0x1E3565C Offset: 0x1E3565C VA: 0x1E3565C
	private void ExitIdleForPreview() { }

	// RVA: 0x1E338F4 Offset: 0x1E338F4 VA: 0x1E338F4
	private void RefreshPrivilege() { }

	// RVA: 0x1E33CF8 Offset: 0x1E33CF8 VA: 0x1E33CF8
	private void ScheduleResetToDefaultPreview() { }

	// RVA: 0x1E34028 Offset: 0x1E34028 VA: 0x1E34028
	private void CancelResetIdleDelayCall() { }

	// RVA: 0x1E3452C Offset: 0x1E3452C VA: 0x1E3452C
	private void PlayIdle() { }

	// RVA: 0x1E340DC Offset: 0x1E340DC VA: 0x1E340DC
	private void DestroyIdle() { }

	// RVA: 0x1E34A48 Offset: 0x1E34A48 VA: 0x1E34A48
	private void RefreshSpecialLaunchTag() { }

	// RVA: 0x1E33694 Offset: 0x1E33694 VA: 0x1E33694
	private void ShowSpecialLaunchTag(bool show) { }

	// RVA: 0x1E33E74 Offset: 0x1E33E74 VA: 0x1E33E74
	private void ClearSilverbladeDisplay() { }

	// RVA: 0x1E356EC Offset: 0x1E356EC VA: 0x1E356EC
	private UIDrawShopPreviewManager GetSilverbladePreviewManager() { }

	// RVA: 0x1E34358 Offset: 0x1E34358 VA: 0x1E34358
	private bool IsCoveredByPreviewPopWindow() { }

	// RVA: 0x1E34F78 Offset: 0x1E34F78 VA: 0x1E34F78
	private ResourceID GetDrawVOResourceID(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1E35864 Offset: 0x1E35864 VA: 0x1E35864
	private bool IsSilverbladeGrandPrize(uint chestId, uint itemId) { }

	// RVA: 0x1E33B8C Offset: 0x1E33B8C VA: 0x1E33B8C
	private void PlayEnterVO() { }

	// RVA: 0x1E34204 Offset: 0x1E34204 VA: 0x1E34204
	private void StopEnterVO() { }

	// RVA: 0x1E3534C Offset: 0x1E3534C VA: 0x1E3534C
	private void PlayDrawVO(ResourceID voID) { }

	// RVA: 0x1E357C0 Offset: 0x1E357C0 VA: 0x1E357C0
	private void StopDrawVO() { }

	// RVA: 0x1E35930 Offset: 0x1E35930 VA: 0x1E35930
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E359B8 Offset: 0x1E359B8 VA: 0x1E359B8
	private void <ScheduleResetToDefaultPreview>b__28_0() { }

	// RVA: 0x1E359F0 Offset: 0x1E359F0 VA: 0x1E359F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E359F8 Offset: 0x1E359F8 VA: 0x1E359F8
	public void <>iFixBaseProxy_OnContentShow() { }

	// RVA: 0x1E35A00 Offset: 0x1E35A00 VA: 0x1E35A00
	public void <>iFixBaseProxy_OnContentClose() { }

	// RVA: 0x1E35A08 Offset: 0x1E35A08 VA: 0x1E35A08
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1E35A10 Offset: 0x1E35A10 VA: 0x1E35A10
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1E35A18 Offset: 0x1E35A18 VA: 0x1E35A18
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x1E35A20 Offset: 0x1E35A20 VA: 0x1E35A20
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x1E35A28 Offset: 0x1E35A28 VA: 0x1E35A28
	public bool <>iFixBaseProxy_IsFirstTimeEnterPool() { }

	// RVA: 0x1E35A30 Offset: 0x1E35A30 VA: 0x1E35A30
	public uint[] <>iFixBaseProxy_GetCarouselModelIds() { }

	// RVA: 0x1E35A38 Offset: 0x1E35A38 VA: 0x1E35A38
	public void <>iFixBaseProxy_ResetToDefaultPreview() { }

	// RVA: 0x1E35A40 Offset: 0x1E35A40 VA: 0x1E35A40
	public void <>iFixBaseProxy_OnDrawSuccess(object[] P0) { }

	// RVA: 0x1E35A48 Offset: 0x1E35A48 VA: 0x1E35A48
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x1E35A50 Offset: 0x1E35A50 VA: 0x1E35A50
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1E35A58 Offset: 0x1E35A58 VA: 0x1E35A58
	public void <>iFixBaseProxy_OnRewardWindowClosed(object[] P0) { }
}
