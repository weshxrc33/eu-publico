// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAdminAbuseMatchPopWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15699
{

	// Fields
	private UIAdminAbuseMatchPopWndView m_View; // 0xF0
	private UIModelAdminAbuse m_ModelAdminAbuse; // 0xF8
	private UIModelAdminAbuse.GMTargetMatchPreviewResult m_LastPreviewResult; // 0x100
	private string m_LastPreviewInputText; // 0x108
	private string m_TargetEnterInputText; // 0x110
	private bool m_IsSearching; // 0x118
	private UIAdminAbuseMatchPopWndController.ESearchBtnState m_SearchBtnState; // 0x11C
	private float m_NextClickAnimationTime; // 0x120
	private bool m_NeedResetClickAnimation; // 0x124
	private UINewDownloadInfoController m_MapDownloader; // 0x128
	private uint m_DownloadMapConfigId; // 0x130
	private static readonly Color SearchTipsSuccessColor; // 0x0
	private static readonly Color SearchTipsErrorColor; // 0x10
	private const float ClickAnimationCooldown = 0.33;
	private const string ClickAnimationName = "UIFX_UIAdminAbuseMatchPopWnd_In02";
	private const float MapDownloaderOffsetX = 47;

	// Methods

	// RVA: 0x1A5F0E4 Offset: 0x1A5F0E4 VA: 0x1A5F0E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A5F190 Offset: 0x1A5F190 VA: 0x1A5F190 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A5FA9C Offset: 0x1A5FA9C VA: 0x1A5FA9C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1A5FB08 Offset: 0x1A5FB08 VA: 0x1A5FB08 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1A5FB78 Offset: 0x1A5FB78 VA: 0x1A5FB78 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1A5E8AC Offset: 0x1A5E8AC VA: 0x1A5E8AC
	public void SetViewData(string cdn) { }

	// RVA: 0x1A5F800 Offset: 0x1A5F800 VA: 0x1A5F800
	private void ResetSearchUI() { }

	// RVA: 0x1A600D0 Offset: 0x1A600D0 VA: 0x1A600D0
	private void OnSearchInputChange() { }

	// RVA: 0x1A60200 Offset: 0x1A60200 VA: 0x1A60200
	private void OnSearchInputGetFocus() { }

	// RVA: 0x1A5FDB0 Offset: 0x1A5FDB0 VA: 0x1A5FDB0
	private void RefreshSearchIconState() { }

	// RVA: 0x1A5FCF0 Offset: 0x1A5FCF0 VA: 0x1A5FCF0
	private void SetSearchControlsEnabled(bool enabled) { }

	// RVA: 0x1A60274 Offset: 0x1A60274 VA: 0x1A60274
	private void ClearSearchInputAndState() { }

	// RVA: 0x1A5FE8C Offset: 0x1A5FE8C VA: 0x1A5FE8C
	private void SetTargetEnterEnabled(bool enabled) { }

	// RVA: 0x1A60368 Offset: 0x1A60368 VA: 0x1A60368
	private void SetMatchEnabled(bool enabled) { }

	// RVA: 0x1A60430 Offset: 0x1A60430 VA: 0x1A60430
	private void SetQuickEnterEnabled(bool enabled) { }

	// RVA: 0x1A5FF54 Offset: 0x1A5FF54 VA: 0x1A5FF54
	private void ClearSearchTips() { }

	// RVA: 0x1A604F8 Offset: 0x1A604F8 VA: 0x1A604F8
	private void SetSearchTips(string tip, bool isSuccess) { }

	// RVA: 0x1A60698 Offset: 0x1A60698 VA: 0x1A60698
	private string FormatMatchDuration(long roomCreateTime) { }

	// RVA: 0x1A60828 Offset: 0x1A60828 VA: 0x1A60828
	private string BuildFoundMatchTips(UIModelAdminAbuse.GMTargetMatchPreviewResult result) { }

	// RVA: 0x1A60A7C Offset: 0x1A60A7C VA: 0x1A60A7C
	private bool IsMatchMakingOrPending() { }

	// RVA: 0x1A5F8F4 Offset: 0x1A5F8F4 VA: 0x1A5F8F4
	private void RefreshMatchButtonsByMatchMakingState() { }

	// RVA: 0x1A60B4C Offset: 0x1A60B4C VA: 0x1A60B4C
	private bool CanTargetEnter() { }

	// RVA: 0x1A60C58 Offset: 0x1A60C58 VA: 0x1A60C58 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1A60CB8 Offset: 0x1A60CB8 VA: 0x1A60CB8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1A61088 Offset: 0x1A61088 VA: 0x1A61088
	private void OnStartMatchMaking(StartMatchmakingContext param) { }

	// RVA: 0x1A610E8 Offset: 0x1A610E8 VA: 0x1A610E8
	private void OnEndMatchMaking(EndMatchmakingContext ctx) { }

	// RVA: 0x1A61228 Offset: 0x1A61228 VA: 0x1A61228
	private bool TryParseSearchInput(out ulong targetId) { }

	// RVA: 0x1A60DFC Offset: 0x1A60DFC VA: 0x1A60DFC
	private void RequestSearchPreview() { }

	// RVA: 0x1A612EC Offset: 0x1A612EC VA: 0x1A612EC
	private void OnSearchButtonClick() { }

	// RVA: 0x1A6135C Offset: 0x1A6135C VA: 0x1A6135C
	private void OnBtnTargetEnterClick() { }

	// RVA: 0x1A616A8 Offset: 0x1A616A8 VA: 0x1A616A8
	private void OnBtnMatchClick() { }

	// RVA: 0x1A61774 Offset: 0x1A61774 VA: 0x1A61774
	private void OnBtnEnterClick() { }

	// RVA: 0x1A615D8 Offset: 0x1A615D8 VA: 0x1A615D8
	private void PlayClickAnimation() { }

	// RVA: 0x1A61840 Offset: 0x1A61840 VA: 0x1A61840
	private void OnSearchPreviewResultCallback(string searchedInput, UIModelAdminAbuse.GMTargetMatchPreviewResult result) { }

	// RVA: 0x1A61E70 Offset: 0x1A61E70 VA: 0x1A61E70
	public void .ctor() { }

	// RVA: 0x1A61EF4 Offset: 0x1A61EF4 VA: 0x1A61EF4
	private static void .cctor() { }

	// RVA: 0x1A61F50 Offset: 0x1A61F50 VA: 0x1A61F50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A61F58 Offset: 0x1A61F58 VA: 0x1A61F58
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1A61F60 Offset: 0x1A61F60 VA: 0x1A61F60
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1A61F68 Offset: 0x1A61F68 VA: 0x1A61F68
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESearchBtnState // TypeDefIndex: 15696
{

	// Fields
	public int value__; // 0x0
	public const UIAdminAbuseMatchPopWndController.ESearchBtnState Search = 0;
	public const UIAdminAbuseMatchPopWndController.ESearchBtnState Clear = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 15697
{

	// Fields
	public UIAdminAbuseMatchPopWndController <>4__this; // 0x10
	public string searchedInput; // 0x18

	// Methods

	// RVA: 0x1A612E4 Offset: 0x1A612E4 VA: 0x1A612E4
	public void .ctor() { }

	// RVA: 0x1A61F70 Offset: 0x1A61F70 VA: 0x1A61F70
	internal void <RequestSearchPreview>b__0(UIModelAdminAbuse.GMTargetMatchPreviewResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 15698
{

	// Fields
	public uint mapConfigId; // 0x10

	// Methods

	// RVA: 0x1A61E68 Offset: 0x1A61E68 VA: 0x1A61E68
	public void .ctor() { }

	// RVA: 0x1A61F94 Offset: 0x1A61F94 VA: 0x1A61F94
	internal void <OnSearchPreviewResultCallback>b__0() { }
}
