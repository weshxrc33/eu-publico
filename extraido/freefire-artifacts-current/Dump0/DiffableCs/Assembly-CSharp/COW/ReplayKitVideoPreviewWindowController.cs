// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class ReplayKitVideoPreviewWindowController : UIPopupWindowController // TypeDefIndex: 18435
{

	// Fields
	private ReplayKitVideoPreviewWindowView m_View; // 0xF0
	private int video_width; // 0xF8
	private int video_height; // 0xFC
	private ReplayKitVideoInfo videoInfo; // 0x100
	private uint videoPlayRepeatedKey; // 0x108
	private bool destroy; // 0x10C
	private FFVideoPlayer videoPlay; // 0x110
	private float mfRecordStartDragPoint; // 0x118
	private float mfRecordEndDragPoint; // 0x11C
	private float mfDragEndTimePoint; // 0x120
	private int video_length; // 0x124
	private bool mIsRecordReplayPreview; // 0x128
	private bool mNeedReturnToLobby; // 0x129
	private bool m_ClickSave; // 0x12A
	private bool m_IsHighlightShareView; // 0x12B
	private ulong m_HighlightMatchId; // 0x130
	private ulong m_SavedHighlightMatchId; // 0x138

	// Methods

	// RVA: 0x277991C Offset: 0x277991C VA: 0x277991C
	public static ResourceID GetResourceID() { }

	// RVA: 0x27799C8 Offset: 0x27799C8 VA: 0x27799C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x277A3EC Offset: 0x277A3EC VA: 0x277A3EC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x277A4E4 Offset: 0x277A4E4 VA: 0x277A4E4 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x277A5B0 Offset: 0x277A5B0 VA: 0x277A5B0 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(0)]
	// RVA: 0x2779424 Offset: 0x2779424 VA: 0x2779424
	public void PlayVideo(ReplayKitVideoInfo info, bool isRecordReplayPreview = false) { }

	// RVA: 0x277AC60 Offset: 0x277AC60 VA: 0x277AC60
	private void PlayVideoInternal(string videoPath) { }

	[IDTag(1)]
	// RVA: 0x277AD84 Offset: 0x277AD84 VA: 0x277AD84
	public void PlayVideo(string fileName) { }

	// RVA: 0x277A8B0 Offset: 0x277A8B0 VA: 0x277A8B0
	private void UpdateVideoTexture() { }

	// RVA: 0x277AED0 Offset: 0x277AED0 VA: 0x277AED0
	public void OnCloseClick() { }

	// RVA: 0x277B054 Offset: 0x277B054 VA: 0x277B054
	private void OnClickPlayBtn() { }

	// RVA: 0x277B11C Offset: 0x277B11C VA: 0x277B11C
	private void OnClickPauseBtn() { }

	// RVA: 0x277B1E4 Offset: 0x277B1E4 VA: 0x277B1E4
	public void PauseVideo(bool pause = true) { }

	// RVA: 0x277B25C Offset: 0x277B25C VA: 0x277B25C
	private void OnClickSaveBtn() { }

	// RVA: 0x277B898 Offset: 0x277B898 VA: 0x277B898
	private void OnVideoProgressCallback() { }

	// RVA: 0x277B9AC Offset: 0x277B9AC VA: 0x277B9AC
	private void OnDragVideoProgressStartCallback() { }

	// RVA: 0x277BA30 Offset: 0x277BA30 VA: 0x277BA30
	private void OnDragVideoProgressEndCallback() { }

	// RVA: 0x277BBE8 Offset: 0x277BBE8 VA: 0x277BBE8
	private void OnVideoPrepareCallback() { }

	// RVA: 0x277BD14 Offset: 0x277BD14 VA: 0x277BD14
	private void OnSaveRecordCallback(bool result, string message) { }

	// RVA: 0x277B644 Offset: 0x277B644 VA: 0x277B644
	private void ShowSaveRecordTips(bool result) { }

	// RVA: 0x277BD94 Offset: 0x277BD94 VA: 0x277BD94
	private void OnVideoSeekToCallback() { }

	// RVA: 0x277BDF0 Offset: 0x277BDF0 VA: 0x277BDF0
	private void ResetRecordDragPoint() { }

	// RVA: 0x277BE50 Offset: 0x277BE50 VA: 0x277BE50
	private void OnVideoStartCallback() { }

	// RVA: 0x277BF60 Offset: 0x277BF60 VA: 0x277BF60
	private void OnVideoEndCallback() { }

	// RVA: 0x277C0F4 Offset: 0x277C0F4 VA: 0x277C0F4
	private void OnOtherShareClick() { }

	// RVA: 0x277C36C Offset: 0x277C36C VA: 0x277C36C
	private void OnTikTokShareClick() { }

	// RVA: 0x277C658 Offset: 0x277C658 VA: 0x277C658
	private void OnSingleHighlightClickExit() { }

	// RVA: 0x277A264 Offset: 0x277A264 VA: 0x277A264
	private void ShowTipTok() { }

	// RVA: 0x277AB80 Offset: 0x277AB80 VA: 0x277AB80
	private string GetVideoPath(ReplayKitVideoInfo info) { }

	// RVA: 0x277C6BC Offset: 0x277C6BC VA: 0x277C6BC
	public void SetHighlightShareView(ulong matchId = 0) { }

	// RVA: 0x277C800 Offset: 0x277C800 VA: 0x277C800
	public void SetSavedHighlightMatchId(ulong matchId) { }

	// RVA: 0x277C9D0 Offset: 0x277C9D0 VA: 0x277C9D0
	public Vector3 GetWorldPosByDefaultShow(float[] defaultShowPos) { }

	// RVA: 0x277CC34 Offset: 0x277CC34 VA: 0x277CC34
	private Vector3 TransDefaultShowPosToWorldPos(Vector2 defaultPos) { }

	// RVA: 0x277CDA8 Offset: 0x277CDA8 VA: 0x277CDA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x277CDB0 Offset: 0x277CDB0 VA: 0x277CDB0
	private void <PlayVideo>b__22_0(bool result, string message) { }

	[CompilerGenerated]
	// RVA: 0x277CEDC Offset: 0x277CEDC VA: 0x277CEDC
	private void <OnClickSaveBtn>b__30_0(bool permission) { }

	[CompilerGenerated]
	// RVA: 0x277D1E4 Offset: 0x277D1E4 VA: 0x277D1E4
	private void <OnVideoStartCallback>b__39_0() { }

	// RVA: 0x277D384 Offset: 0x277D384 VA: 0x277D384
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x277D38C Offset: 0x277D38C VA: 0x277D38C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x277D394 Offset: 0x277D394 VA: 0x277D394
	public int <>iFixBaseProxy_MinGroupDepth() { }

	// RVA: 0x277D39C Offset: 0x277D39C VA: 0x277D39C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18434
{

	// Fields
	public static readonly ReplayKitVideoPreviewWindowController.<>c <>9; // 0x0
	public static Action<string, PlatformUtility.SendContentResult> <>9__41_0; // 0x8
	public static Action<int, string> <>9__42_0; // 0x10

	// Methods

	// RVA: 0x277D3A4 Offset: 0x277D3A4 VA: 0x277D3A4
	private static void .cctor() { }

	// RVA: 0x277D408 Offset: 0x277D408 VA: 0x277D408
	public void .ctor() { }

	// RVA: 0x277D410 Offset: 0x277D410 VA: 0x277D410
	internal void <OnOtherShareClick>b__41_0(string video, PlatformUtility.SendContentResult shareResult) { }

	// RVA: 0x277D554 Offset: 0x277D554 VA: 0x277D554
	internal void <OnTikTokShareClick>b__42_0(int code, string _msg) { }
}
