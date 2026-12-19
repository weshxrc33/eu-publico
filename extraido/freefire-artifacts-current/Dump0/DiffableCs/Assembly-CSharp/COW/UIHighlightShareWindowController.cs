// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHighlightShareWindowController : UIPopupWindowController // TypeDefIndex: 21052
{

	// Fields
	private UIHighlightShareWindowView m_View; // 0xF0
	private ReplayKitVideoPreviewWindowController m_ReplayKitVideoPreviewWindowCtrl; // 0xF8
	private UIHudMatchResultHighlightTipsController m_MatchResultHighlightTipsCtrl; // 0x100
	private UIImageSharePreviewWindowController m_ImageShareCtrl; // 0x108
	private List<AlbumPhotoInfo> m_HighlightPhotos; // 0x110
	private byte[] m_ResultPageImage; // 0x118
	private byte[] m_HonorChallengePageImage; // 0x120
	private byte[] m_PosterPageImage; // 0x128
	private byte[] m_AdminAbusePageImage; // 0x130
	private ulong m_MatchId; // 0x138
	private MatchResultHighlightWindowInfo m_MatchResultHighlightWindowInfo; // 0x140
	private UIModelTakePhoto m_ModelTakePhoto; // 0x148
	private MatchStats m_MatchStats; // 0x150
	private UIHudAdminAbuseShareController m_AdminAbuseShareCtrl; // 0x158
	private UIWaitingForRequestCircleController m_AdminAbuseWaitingCircle; // 0x160
	private UIModelAdminAbuse m_ModelAdminAbuse; // 0x168

	// Methods

	// RVA: 0x33A1E98 Offset: 0x33A1E98 VA: 0x33A1E98
	private void RefreshAdminAbuseShareTab() { }

	// RVA: 0x33A2240 Offset: 0x33A2240 VA: 0x33A2240
	private void OnAdminAbuseShareImageSaved(int result) { }

	// RVA: 0x33A29D0 Offset: 0x33A29D0 VA: 0x33A29D0
	private void SelectDefaultShareTab() { }

	// RVA: 0x33A39B4 Offset: 0x33A39B4 VA: 0x33A39B4
	private void EnsureImageShareCtrl() { }

	// RVA: 0x33A3BB0 Offset: 0x33A3BB0 VA: 0x33A3BB0
	private void SetImageShareVisible(bool visible) { }

	// RVA: 0x33A2564 Offset: 0x33A2564 VA: 0x33A2564
	private void SetAdminAbuseShareWaiting(bool visible) { }

	// RVA: 0x33A3CE0 Offset: 0x33A3CE0 VA: 0x33A3CE0
	private void OnClickAdminAbuseTab() { }

	// RVA: 0x33A3E8C Offset: 0x33A3E8C VA: 0x33A3E8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x33A3F40 Offset: 0x33A3F40 VA: 0x33A3F40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33A4400 Offset: 0x33A4400 VA: 0x33A4400 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x33A44CC Offset: 0x33A44CC VA: 0x33A44CC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x33A45F8 Offset: 0x33A45F8 VA: 0x33A45F8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33A477C Offset: 0x33A477C VA: 0x33A477C
	private void OnClickToggleVideo() { }

	// RVA: 0x33A3198 Offset: 0x33A3198 VA: 0x33A3198
	private void OnClickTogglePhoto() { }

	// RVA: 0x33A34AC Offset: 0x33A34AC VA: 0x33A34AC
	private void OnClickToggleScore() { }

	// RVA: 0x33A3878 Offset: 0x33A3878 VA: 0x33A3878
	private void OnClickToggleResult() { }

	// RVA: 0x33A2778 Offset: 0x33A2778 VA: 0x33A2778
	private void ShowMatchResultPage(byte[] imageBytes, string filePath, bool isFunResultPage = false) { }

	// RVA: 0x33A2DD8 Offset: 0x33A2DD8 VA: 0x33A2DD8
	private void OnClickToggleRoom() { }

	// RVA: 0x33A4B0C Offset: 0x33A4B0C VA: 0x33A4B0C
	private ShareImageData CreateMatchResultImageData(byte[] imageBytes, string filePath, bool isFunResultPage = false) { }

	// RVA: 0x33A4C6C Offset: 0x33A4C6C VA: 0x33A4C6C
	private EventLogger.EventShareMatchResultPosterExtraInfo CreateMatchResultPosterExtraInfo(bool isPoster) { }

	// RVA: 0x33A49D8 Offset: 0x33A49D8 VA: 0x33A49D8
	public void ShowHighlightPhoto(AlbumPhotoInfo highlightInfo) { }

	// RVA: 0x33A505C Offset: 0x33A505C VA: 0x33A505C
	public void SetHighlightWindowShareView(MatchResultHighlightWindowInfo highlightWindowInfo, bool hasHighlightVideo, MatchStats matchStats) { }

	// RVA: 0x33A5908 Offset: 0x33A5908 VA: 0x33A5908
	public static bool CanShowFunResultShare(MatchStats matchStats, bool isNormalMatchResult) { }

	// RVA: 0x33A2C70 Offset: 0x33A2C70 VA: 0x33A2C70
	private bool IsFunResultShareAvailable() { }

	// RVA: 0x33A2B98 Offset: 0x33A2B98 VA: 0x33A2B98
	private bool IsHonorChallengeResult() { }

	// RVA: 0x33A5AB8 Offset: 0x33A5AB8 VA: 0x33A5AB8
	private static bool IsFunResultLeagueRoom(uint roomType) { }

	// RVA: 0x33A5BB8 Offset: 0x33A5BB8 VA: 0x33A5BB8
	private static bool IsFunResultGameMode(uint gameMode) { }

	// RVA: 0x33A5B20 Offset: 0x33A5B20 VA: 0x33A5B20
	public static bool IsPlayerMatchVictory(MatchStats matchStats) { }

	// RVA: 0x33A5C24 Offset: 0x33A5C24 VA: 0x33A5C24
	public void OnLeftArrowBtnClick(long picTimeTicks) { }

	// RVA: 0x33A5E8C Offset: 0x33A5E8C VA: 0x33A5E8C
	public void OnRightArrowBtnClick(long picTimeTicks) { }

	// RVA: 0x33A3B2C Offset: 0x33A3B2C VA: 0x33A3B2C
	private void IncreaseBtnDepth() { }

	// RVA: 0x33A4D48 Offset: 0x33A4D48 VA: 0x33A4D48
	private void SetPhotoViewPos() { }

	[IteratorStateMachine]
	// RVA: 0x33A5858 Offset: 0x33A5858 VA: 0x33A5858
	private IEnumerator SetVideoViewPos() { }

	// RVA: 0x33A6134 Offset: 0x33A6134 VA: 0x33A6134
	public void .ctor() { }

	// RVA: 0x33A613C Offset: 0x33A613C VA: 0x33A613C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33A6144 Offset: 0x33A6144 VA: 0x33A6144
	public int <>iFixBaseProxy_MinGroupDepth() { }

	// RVA: 0x33A614C Offset: 0x33A614C VA: 0x33A614C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x33A6154 Offset: 0x33A6154 VA: 0x33A6154
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 21048
{

	// Fields
	public AlbumPhotoInfo highlightInfo; // 0x10
	public UIHighlightShareWindowController <>4__this; // 0x18

	// Methods

	// RVA: 0x33A5054 Offset: 0x33A5054 VA: 0x33A5054
	public void .ctor() { }

	// RVA: 0x33A615C Offset: 0x33A615C VA: 0x33A615C
	internal void <ShowHighlightPhoto>b__0(bool success, MediaMgr.IAlbumImageTexture img, string failTipStr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 21049
{

	// Fields
	public long picTimeTicks; // 0x10

	// Methods

	// RVA: 0x33A5E84 Offset: 0x33A5E84 VA: 0x33A5E84
	public void .ctor() { }

	// RVA: 0x33A6684 Offset: 0x33A6684 VA: 0x33A6684
	internal bool <OnLeftArrowBtnClick>b__0(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 21050
{

	// Fields
	public long picTimeTicks; // 0x10

	// Methods

	// RVA: 0x33A6100 Offset: 0x33A6100 VA: 0x33A6100
	public void .ctor() { }

	// RVA: 0x33A66A4 Offset: 0x33A66A4 VA: 0x33A66A4
	internal bool <OnRightArrowBtnClick>b__0(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetVideoViewPos>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21051
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHighlightShareWindowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x33A6108 Offset: 0x33A6108 VA: 0x33A6108
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x33A66C4 Offset: 0x33A66C4 VA: 0x33A66C4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x33A66C8 Offset: 0x33A66C8 VA: 0x33A66C8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x33A6900 Offset: 0x33A6900 VA: 0x33A6900 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x33A6908 Offset: 0x33A6908 VA: 0x33A6908 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x33A6948 Offset: 0x33A6948 VA: 0x33A6948 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
