// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudStackedFeedbackNotificationController : UIBaseController // TypeDefIndex: 22074
{

	// Fields
	private UIHudStackedFeedbackNotificationView m_View; // 0xB0
	protected uint m_DelayCallID; // 0xB8
	private const string m_OutAnima = "UIHudStackedFeedbackNotification_Out";
	private float KnockDownDelayTime; // 0xBC
	private float NextWaitDelay; // 0xC0
	private float StopOrReplacePlayingDelay; // 0xC4
	private float ReplacePlayingDelay; // 0xC8
	private float LastOneDelay; // 0xCC
	private List<Queue<NotificationData>> m_QueueList; // 0xD0
	private Dictionary<ulong, List<RecyleFeedbackItem>> m_NotificationItemDic; // 0xD8
	private RecyleAnimationRoot[] m_NodeAnimations; // 0xE0
	private int LastIndex; // 0xE8
	private bool playing; // 0xEC
	private int m_WeakCount; // 0xF0
	private int m_FeedbackCount; // 0xF4
	private NotificationType m_LastPlayingNotifyType; // 0xF8
	private byte m_LastPriority; // 0xFC
	private float m_LastPlayingNotifyTime; // 0x100
	private float m_lastKnockDownTime; // 0x104
	private uint m_KnockDownDelayWait; // 0x108
	private HashSet<int> m_SkipSet; // 0x110
	private HashSet<int> m_UnCombineSet; // 0x118
	private const float TweenDurExt = 0.1;
	private GameObject m_SoundKillGo; // 0x120
	private Queue<MGAHBMFOLCP> m_PendingHighlightMsgs; // 0x128
	private uint m_HighlightPhotoDelayID; // 0x130
	protected IEnumerator m_KillEnr; // 0x138
	protected Queue<NotificationData> m_KillParams; // 0x140

	// Methods

	// RVA: 0x3904FE8 Offset: 0x3904FE8 VA: 0x3904FE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39055A0 Offset: 0x39055A0 VA: 0x39055A0
	private void DoCache() { }

	// RVA: 0x3905BA4 Offset: 0x3905BA4 VA: 0x3905BA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3905C50 Offset: 0x3905C50 VA: 0x3905C50 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3905EF4 Offset: 0x3905EF4 VA: 0x3905EF4
	private void ClearQueue() { }

	// RVA: 0x3906250 Offset: 0x3906250 VA: 0x3906250 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x39064E4 Offset: 0x39064E4 VA: 0x39064E4
	private void OnSkipFeedback(int open, int value) { }

	// RVA: 0x3906B14 Offset: 0x3906B14 VA: 0x3906B14
	private bool IsReplayStateJumping() { }

	// RVA: 0x3906BDC Offset: 0x3906BDC VA: 0x3906BDC
	private void OnShowNotify(GEvent edata) { }

	// RVA: 0x3906D80 Offset: 0x3906D80 VA: 0x3906D80
	private void AddToQueue(NotificationData data) { }

	[IteratorStateMachine]
	// RVA: 0x3907558 Offset: 0x3907558 VA: 0x3907558
	private IEnumerator PlayKillNotificationDelay() { }

	// RVA: 0x39071B8 Offset: 0x39071B8 VA: 0x39071B8
	private void DoQueueLogic(NotificationData data) { }

	// RVA: 0x3907634 Offset: 0x3907634 VA: 0x3907634
	private bool CanReplace(bool isKnockDown, float nowTime) { }

	// RVA: 0x39076F8 Offset: 0x39076F8 VA: 0x39076F8
	private bool ReplacePlayingNotify(NotificationData data) { }

	// RVA: 0x3907854 Offset: 0x3907854 VA: 0x3907854
	private bool NeedWaitKnockDownDelay(float nowTime, bool curKnockDown) { }

	// RVA: 0x3907ABC Offset: 0x3907ABC VA: 0x3907ABC
	private void Stop2PlayImmediately(NotificationData data) { }

	// RVA: 0x39078F8 Offset: 0x39078F8 VA: 0x39078F8
	private void WaitForKnockDown(NotificationData data, float delay) { }

	// RVA: 0x3906098 Offset: 0x3906098 VA: 0x3906098
	private void ClearKnockDownDelay() { }

	// RVA: 0x3908174 Offset: 0x3908174 VA: 0x3908174
	private void OnTakeHighlightPhoto(UiIngameTakehighlightphotoContext ctx) { }

	// RVA: 0x3906154 Offset: 0x3906154 VA: 0x3906154
	private void ClearHighlightPhotoDelay() { }

	// RVA: 0x3908554 Offset: 0x3908554 VA: 0x3908554
	private void TryTakeHighlightPhotoAfterDisplay() { }

	// RVA: 0x39083C0 Offset: 0x39083C0 VA: 0x39083C0
	private void ExecuteHighlightPhoto() { }

	// RVA: 0x3908840 Offset: 0x3908840 VA: 0x3908840
	private void PlayKnockdownAfter() { }

	// RVA: 0x3907CDC Offset: 0x3907CDC VA: 0x3907CDC
	private bool ReplaceQueueData(NotificationData data) { }

	// RVA: 0x3907E68 Offset: 0x3907E68 VA: 0x3907E68
	private void PlayNotifyShow(NotificationData data) { }

	// RVA: 0x39089A0 Offset: 0x39089A0 VA: 0x39089A0
	private void TryStartOrNext(NotificationData data) { }

	// RVA: 0x3908B58 Offset: 0x3908B58 VA: 0x3908B58
	private void TryStart(bool hasBefore) { }

	// RVA: 0x3909A20 Offset: 0x3909A20 VA: 0x3909A20
	private bool HasNext() { }

	// RVA: 0x3909C64 Offset: 0x3909C64 VA: 0x3909C64
	private bool HasRealNext() { }

	// RVA: 0x3908CE8 Offset: 0x3908CE8 VA: 0x3908CE8
	private NotificationData GetFirst() { }

	// RVA: 0x3909E9C Offset: 0x3909E9C VA: 0x3909E9C
	private ulong GetSkinType(NotificationType nType, uint skinid) { }

	// RVA: 0x3908F58 Offset: 0x3908F58 VA: 0x3908F58
	private void ShowNotifyIcon(NotificationData data, bool hasBeforePlay) { }

	// RVA: 0x390A0D4 Offset: 0x390A0D4 VA: 0x390A0D4
	private void OnAnimationEnd(int index) { }

	// RVA: 0x3908094 Offset: 0x3908094 VA: 0x3908094
	private void ResetAnimationData(RecyleAnimationRoot aniData) { }

	// RVA: 0x3905730 Offset: 0x3905730 VA: 0x3905730
	private RecyleFeedbackItem ShowIconWithType(ulong iconType, Type uiType, NotificationData data, Transform parent) { }

	// RVA: 0x390A208 Offset: 0x390A208 VA: 0x390A208
	private void WaitNext() { }

	// RVA: 0x3909F1C Offset: 0x3909F1C VA: 0x3909F1C
	private RecyleAnimationRoot GetUseAnimation() { }

	// RVA: 0x390A2D8 Offset: 0x390A2D8 VA: 0x390A2D8
	private void OnPlayKillAudio(UiHudKillhudhidePlaysoundContext ctx) { }

	// RVA: 0x390A36C Offset: 0x390A36C VA: 0x390A36C
	private void PlayKillAudio(int killStack, uint scannerMarkAddCoin, HMGPJFPFGNN victimPlayerID) { }

	// RVA: 0x390A7DC Offset: 0x390A7DC VA: 0x390A7DC
	private ResourceID GetKillAudioResID(int killStack, uint scannerMarkAddCoin, HMGPJFPFGNN victimPlayerID) { }

	// RVA: 0x390AA70 Offset: 0x390AA70 VA: 0x390AA70
	private void PlaySoundKillAudio() { }

	// RVA: 0x3906AB0 Offset: 0x3906AB0 VA: 0x3906AB0
	public void DebugLog(object message) { }

	// RVA: 0x390AC30 Offset: 0x390AC30 VA: 0x390AC30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x390AE4C Offset: 0x390AE4C VA: 0x390AE4C
	private void <TryTakeHighlightPhotoAfterDisplay>b__48_0() { }

	// RVA: 0x390AE50 Offset: 0x390AE50 VA: 0x390AE50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x390AE58 Offset: 0x390AE58 VA: 0x390AE58
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x390AE60 Offset: 0x390AE60 VA: 0x390AE60
	public void <>iFixBaseProxy_OnUIReInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 22069
{

	// Fields
	public UIHudStackedFeedbackNotificationController <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x3906AA8 Offset: 0x3906AA8 VA: 0x3906AA8
	public void .ctor() { }

	// RVA: 0x390AE68 Offset: 0x390AE68 VA: 0x390AE68
	internal void <OnSkipFeedback>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 22070
{

	// Fields
	public int index; // 0x10
	public UIHudStackedFeedbackNotificationController <>4__this; // 0x18

	// Methods

	// RVA: 0x390A0BC Offset: 0x390A0BC VA: 0x390A0BC
	public void .ctor() { }

	// RVA: 0x390AE88 Offset: 0x390AE88 VA: 0x390AE88
	internal void <ShowNotifyIcon>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_1 // TypeDefIndex: 22071
{

	// Fields
	public int index; // 0x10
	public UIHudStackedFeedbackNotificationController <>4__this; // 0x18

	// Methods

	// RVA: 0x390A0C4 Offset: 0x390A0C4 VA: 0x390A0C4
	public void .ctor() { }

	// RVA: 0x390AEA8 Offset: 0x390AEA8 VA: 0x390AEA8
	internal void <ShowNotifyIcon>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_2 // TypeDefIndex: 22072
{

	// Fields
	public int index; // 0x10
	public UIHudStackedFeedbackNotificationController <>4__this; // 0x18

	// Methods

	// RVA: 0x390A0CC Offset: 0x390A0CC VA: 0x390A0CC
	public void .ctor() { }

	// RVA: 0x390AEC8 Offset: 0x390AEC8 VA: 0x390AEC8
	internal void <ShowNotifyIcon>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayKillNotificationDelay>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22073
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudStackedFeedbackNotificationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3907608 Offset: 0x3907608 VA: 0x3907608
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x390AEE8 Offset: 0x390AEE8 VA: 0x390AEE8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x390AEEC Offset: 0x390AEEC VA: 0x390AEEC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x390B01C Offset: 0x390B01C VA: 0x390B01C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x390B024 Offset: 0x390B024 VA: 0x390B024 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x390B064 Offset: 0x390B064 VA: 0x390B064 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
