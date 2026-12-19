// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCShareAchievementsController : UIPopupWindowController // TypeDefIndex: 22202
{

	// Fields
	private UIHudUGCShareAchievementsView m_View; // 0xF0
	private UIWorkshopMapItemController m_MapItemCtrl; // 0xF8
	private UIQRCodeController m_QRCodeCtrl; // 0x100
	private UIModelShare m_ModelShare; // 0x108
	private SceneEditSlotInfo m_Info; // 0x110
	private string m_Code; // 0x118
	private Texture2D m_QRCodeTexture; // 0x120
	private bool m_IsTakingScreenshot; // 0x128
	private EventLogger.EventShareUGCAchievementsExtraInfo m_ShareExtraInfo; // 0x130
	private readonly List<UIHudUGCShareAchievementsItemController> m_AchievementItemCtrls; // 0x138

	// Methods

	// RVA: 0x39AEBC4 Offset: 0x39AEBC4 VA: 0x39AEBC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x39AEC78 Offset: 0x39AEC78 VA: 0x39AEC78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39AF544 Offset: 0x39AF544 VA: 0x39AF544
	private void InitAchievementItems() { }

	[IDTag(0)]
	// RVA: 0x39AFAC4 Offset: 0x39AFAC4 VA: 0x39AFAC4
	public void SetViewData(SceneEditSlotInfo info) { }

	[IDTag(2)]
	// RVA: 0x39B0574 Offset: 0x39B0574 VA: 0x39B0574
	public void SetViewData(SceneEditSlotInfo info, IList<WorkshopAchievementInfo> achievements) { }

	[IDTag(1)]
	// RVA: 0x39B134C Offset: 0x39B134C VA: 0x39B134C
	public void SetViewData(SceneEditSlotInfo info, WorkshopAchievementInfo achievement) { }

	// RVA: 0x39B1B2C Offset: 0x39B1B2C VA: 0x39B1B2C
	private EventLogger.EventShare CreateShareLog(EventLogger.SharePlatform platform, bool isUseQRCode = false) { }

	// RVA: 0x39B124C Offset: 0x39B124C VA: 0x39B124C
	private void LogShareOpen() { }

	// RVA: 0x39AFE64 Offset: 0x39AFE64 VA: 0x39AFE64
	private void RefreshAuthorLevelIcon() { }

	// RVA: 0x39B00E4 Offset: 0x39B00E4 VA: 0x39B00E4
	private void RefreshMapCover() { }

	// RVA: 0x39B0278 Offset: 0x39B0278 VA: 0x39B0278
	private void RefreshQRCode() { }

	// RVA: 0x39B1C38 Offset: 0x39B1C38 VA: 0x39B1C38
	private void Share(Func<UIUtils.ShareUrlType, object[], bool> shareAction, EventLogger.SharePlatform platform) { }

	// RVA: 0x39B1E88 Offset: 0x39B1E88 VA: 0x39B1E88
	private void OnCopyLink() { }

	// RVA: 0x39B2094 Offset: 0x39B2094 VA: 0x39B2094
	private void OnCopyMapCode() { }

	// RVA: 0x39B2300 Offset: 0x39B2300 VA: 0x39B2300
	private void OnSavePicture() { }

	// RVA: 0x39B2588 Offset: 0x39B2588 VA: 0x39B2588
	private void OnLeftTopCaptured(byte[] pngBytes, EventLogger.EventShare shareLog) { }

	// RVA: 0x39B2754 Offset: 0x39B2754 VA: 0x39B2754
	private void OnSavePictureDone(string nativeId, string saveError, EventLogger.EventShare shareLog) { }

	[IteratorStateMachine]
	// RVA: 0x39B24AC Offset: 0x39B24AC VA: 0x39B24AC
	private IEnumerator CaptureNGUIWidget(UIWidget widget, Action<byte[]> callback) { }

	// RVA: 0x39B2914 Offset: 0x39B2914 VA: 0x39B2914 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39B2A30 Offset: 0x39B2A30 VA: 0x39B2A30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39B2ABC Offset: 0x39B2ABC VA: 0x39B2ABC
	private void <OnUIInit>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x39B2B48 Offset: 0x39B2B48 VA: 0x39B2B48
	private void <OnUIInit>b__11_1() { }

	[CompilerGenerated]
	// RVA: 0x39B2BD4 Offset: 0x39B2BD4 VA: 0x39B2BD4
	private void <OnUIInit>b__11_2() { }

	[CompilerGenerated]
	// RVA: 0x39B2C60 Offset: 0x39B2C60 VA: 0x39B2C60
	private void <OnUIInit>b__11_3() { }

	[CompilerGenerated]
	// RVA: 0x39B2CEC Offset: 0x39B2CEC VA: 0x39B2CEC
	private void <OnUIInit>b__11_4() { }

	// RVA: 0x39B2D78 Offset: 0x39B2D78 VA: 0x39B2D78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39B2D80 Offset: 0x39B2D80 VA: 0x39B2D80
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 22198
{

	// Fields
	public UIHudUGCShareAchievementsController <>4__this; // 0x10
	public EventLogger.EventShare shareLog; // 0x18

	// Methods

	// RVA: 0x39B24A4 Offset: 0x39B24A4 VA: 0x39B24A4
	public void .ctor() { }

	// RVA: 0x39B2D88 Offset: 0x39B2D88 VA: 0x39B2D88
	internal void <OnSavePicture>b__0(byte[] pngBytes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 22199
{

	// Fields
	public byte[] pngBytes; // 0x10
	public UIHudUGCShareAchievementsController <>4__this; // 0x18
	public EventLogger.EventShare shareLog; // 0x20
	public Action<byte[], string, string> <>9__1; // 0x28

	// Methods

	// RVA: 0x39B274C Offset: 0x39B274C VA: 0x39B274C
	public void .ctor() { }

	// RVA: 0x39B2DA8 Offset: 0x39B2DA8 VA: 0x39B2DA8
	internal void <OnLeftTopCaptured>b__0(MediaMgr.MediaType media, MediaMgr.MediaAccessType access, MediaMgr.MediaAuthStatus auth, string error) { }

	// RVA: 0x39B3224 Offset: 0x39B3224 VA: 0x39B3224
	internal void <OnLeftTopCaptured>b__1(byte[] data, string nativeId, string saveError) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_1 // TypeDefIndex: 22200
{

	// Fields
	public string nativeId; // 0x10
	public string saveError; // 0x18
	public UIHudUGCShareAchievementsController.<>c__DisplayClass25_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x39B3344 Offset: 0x39B3344 VA: 0x39B3344
	public void .ctor() { }

	// RVA: 0x39B334C Offset: 0x39B334C VA: 0x39B334C
	internal void <OnLeftTopCaptured>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureNGUIWidget>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22201
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWidget widget; // 0x20
	public Action<byte[]> callback; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x39B28E8 Offset: 0x39B28E8 VA: 0x39B28E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39B337C Offset: 0x39B337C VA: 0x39B337C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39B3380 Offset: 0x39B3380 VA: 0x39B3380 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39B367C Offset: 0x39B367C VA: 0x39B367C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39B3684 Offset: 0x39B3684 VA: 0x39B3684 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x39B36C4 Offset: 0x39B36C4 VA: 0x39B36C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
