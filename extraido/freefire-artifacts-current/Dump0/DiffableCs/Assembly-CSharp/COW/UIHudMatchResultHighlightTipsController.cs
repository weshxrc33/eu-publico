// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultHighlightTipsController : UIBaseController // TypeDefIndex: 21662
{

	// Fields
	private UIHudMatchResultHighlightTipsView m_View; // 0xB0
	private ulong m_MatchId; // 0xB8
	private EHighlightDisplayType m_DisplayType; // 0xC0
	private Action m_PlayAction; // 0xC8
	private uint m_RestartUIFXDelayCallId; // 0xD0

	// Methods

	// RVA: 0x36F2B80 Offset: 0x36F2B80 VA: 0x36F2B80
	public static ResourceID GetResourceID() { }

	// RVA: 0x36F2C2C Offset: 0x36F2C2C VA: 0x36F2C2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36F2F18 Offset: 0x36F2F18 VA: 0x36F2F18 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x36F2FE0 Offset: 0x36F2FE0 VA: 0x36F2FE0
	public void SetView(ulong matchId = 0, EHighlightDisplayType displayType = 1, uint posterCommentsId = 0) { }

	// RVA: 0x36F3714 Offset: 0x36F3714 VA: 0x36F3714
	private void SetUIFXActiveByDisplayType(EHighlightDisplayType displayType) { }

	// RVA: 0x36F47D0 Offset: 0x36F47D0 VA: 0x36F47D0
	private void OnMatchResultMainUIShown() { }

	// RVA: 0x36F4884 Offset: 0x36F4884 VA: 0x36F4884
	private bool ShouldReplayUIFXOnMatchResultShown() { }

	// RVA: 0x36F48F0 Offset: 0x36F48F0 VA: 0x36F48F0
	private void RestartUIFX() { }

	// RVA: 0x36F4AE8 Offset: 0x36F4AE8 VA: 0x36F4AE8
	private void DelayRestartUIFX() { }

	// RVA: 0x36F42E8 Offset: 0x36F42E8 VA: 0x36F42E8
	private string GetHighlightPhotoTypeLogDetail(List<AlbumPhotoInfo> highlightPhotos) { }

	// RVA: 0x36F3ECC Offset: 0x36F3ECC VA: 0x36F3ECC
	private EHighLightPlayType GetHighestPriorityPhotoHighlightType(List<AlbumPhotoInfo> highlightPhotos, out uint killCount) { }

	// RVA: 0x36F4154 Offset: 0x36F4154 VA: 0x36F4154
	private string GetPhotoHighlightLabel(EHighLightPlayType highlightType, uint killCount) { }

	// RVA: 0x36F4B60 Offset: 0x36F4B60 VA: 0x36F4B60
	private string FormatHighlightCount(uint killCount) { }

	// RVA: 0x36F3820 Offset: 0x36F3820 VA: 0x36F3820
	private string FormatGetHighlightShowLabel(BaseHighlightInfo info, EHighLightPlayType highLightPlayType) { }

	// RVA: 0x36F4C78 Offset: 0x36F4C78 VA: 0x36F4C78
	public void SetPlayAction(Action playAction) { }

	// RVA: 0x36F4CE8 Offset: 0x36F4CE8 VA: 0x36F4CE8
	private void OnPlayBtnClick() { }

	// RVA: 0x36F4E84 Offset: 0x36F4E84 VA: 0x36F4E84
	private void PlaySingleHighlightWithScreenShot() { }

	// RVA: 0x36F5280 Offset: 0x36F5280 VA: 0x36F5280
	private void PlaySingleHighlight() { }

	// RVA: 0x36F53AC Offset: 0x36F53AC VA: 0x36F53AC
	public UIWidget GetVideoWindowWidget() { }

	// RVA: 0x36F4630 Offset: 0x36F4630 VA: 0x36F4630
	private void AdjustNoIcon() { }

	// RVA: 0x36F5414 Offset: 0x36F5414 VA: 0x36F5414
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x36F54AC Offset: 0x36F54AC VA: 0x36F54AC
	private void <PlaySingleHighlightWithScreenShot>b__21_0() { }

	// RVA: 0x36F54B0 Offset: 0x36F54B0 VA: 0x36F54B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36F54B8 Offset: 0x36F54B8 VA: 0x36F54B8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
