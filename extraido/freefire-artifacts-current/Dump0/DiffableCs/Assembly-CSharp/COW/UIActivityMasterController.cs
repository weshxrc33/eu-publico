// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityMasterController : UIActivityPopWindowBase, IUIModelDataChangeObserver // TypeDefIndex: 15363
{

	// Fields
	private UIModelActivity m_ModelActivity; // 0x198
	private UIModelAnnouncement m_ModelAnnouncement; // 0x1A0
	private UIModelFriendReunion m_ModelFriendReunion; // 0x1A8
	private IEnumerator m_WaitInitHttpRequest; // 0x1B0
	private bool m_IsInitializing; // 0x1B8
	private string m_TabPath; // 0x1C0
	private UINavigationUtil.UINavigationFrom m_UGCCenterReturnTo; // 0x1C8

	// Methods

	// RVA: 0x195C658 Offset: 0x195C658 VA: 0x195C658
	public static ResourceID GetResourceID() { }

	// RVA: 0x195C6FC Offset: 0x195C6FC VA: 0x195C6FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x195CC68 Offset: 0x195CC68 VA: 0x195CC68
	private void OnContentChanged(uint contentId) { }

	// RVA: 0x195CE48 Offset: 0x195CE48 VA: 0x195CE48
	private string BuildContentLogPath(UIActivityPopWindowBase.CategoryTabData categoryData, uint contentId) { }

	// RVA: 0x195CFE4 Offset: 0x195CFE4 VA: 0x195CFE4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x195D088 Offset: 0x195D088 VA: 0x195D088
	public void SetUGCCenterReturnTo(UINavigationUtil.UINavigationFrom returnTo) { }

	// RVA: 0x195D0E8 Offset: 0x195D0E8 VA: 0x195D0E8 Slot: 58
	public override void OnNavigationClosed() { }

	[IteratorStateMachine]
	// RVA: 0x195CB8C Offset: 0x195CB8C VA: 0x195CB8C
	private IEnumerator WaitInitHttpRequest(HttpRequest request, bool waitEsportsWebRequest) { }

	// RVA: 0x195D220 Offset: 0x195D220 VA: 0x195D220 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x195D444 Offset: 0x195D444 VA: 0x195D444 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x195D4FC Offset: 0x195D4FC VA: 0x195D4FC Slot: 80
	public override void PrepareTopTabData() { }

	// RVA: 0x195EC30 Offset: 0x195EC30 VA: 0x195EC30 Slot: 81
	protected override int GetDefaultTabIndex() { }

	// RVA: 0x195EDB0 Offset: 0x195EDB0 VA: 0x195EDB0
	private int CompareCategoryInfo(UIActivityPopWindowBase.CategoryTabData aTabData, UIActivityPopWindowBase.CategoryTabData bTabData) { }

	// RVA: 0x195E64C Offset: 0x195E64C VA: 0x195E64C
	private static ulong ParseFestivalStartTime(string rawStartTime) { }

	// RVA: 0x195E3C4 Offset: 0x195E3C4 VA: 0x195E3C4
	private UIActivityPopWindowBase.CategoryTabData PrepareActivityFestival(EventTabType festivalType) { }

	// RVA: 0x195EAB8 Offset: 0x195EAB8 VA: 0x195EAB8
	private List<ActivityGroupDesc> FilterStandardGroupsForEvents(List<ActivityGroupDesc> groups) { }

	// RVA: 0x195E84C Offset: 0x195E84C VA: 0x195E84C
	private UIActivityPopWindowBase.CategoryTabData PrepareFeatures() { }

	// RVA: 0x195EEF4 Offset: 0x195EEF4 VA: 0x195EEF4 Slot: 84
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x195F210 Offset: 0x195F210 VA: 0x195F210 Slot: 85
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x195F2C4 Offset: 0x195F2C4 VA: 0x195F2C4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x195F374 Offset: 0x195F374 VA: 0x195F374
	private UIActivityBaseController <PrepareTopTabData>b__18_1() { }

	[CompilerGenerated]
	// RVA: 0x195F418 Offset: 0x195F418 VA: 0x195F418
	private UIActivityBaseController <PrepareTopTabData>b__18_2() { }

	[CompilerGenerated]
	// RVA: 0x195F4BC Offset: 0x195F4BC VA: 0x195F4BC
	private UIActivityBaseController <PrepareActivityFestival>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x195F560 Offset: 0x195F560 VA: 0x195F560
	private UIActivityBaseController <PrepareFeatures>b__24_0() { }

	// RVA: 0x195F604 Offset: 0x195F604 VA: 0x195F604
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x195F60C Offset: 0x195F60C VA: 0x195F60C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x195F614 Offset: 0x195F614 VA: 0x195F614
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x195F61C Offset: 0x195F61C VA: 0x195F61C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x195F624 Offset: 0x195F624 VA: 0x195F624
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x195F62C Offset: 0x195F62C VA: 0x195F62C
	public void <>iFixBaseProxy_PrepareTopTabData() { }

	// RVA: 0x195F634 Offset: 0x195F634 VA: 0x195F634
	public int <>iFixBaseProxy_GetDefaultTabIndex() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ActivityCategory // TypeDefIndex: 15360
{

	// Fields
	public int value__; // 0x0
	public const UIActivityMasterController.ActivityCategory None = 0;
	public const UIActivityMasterController.ActivityCategory Activity = 1;
	public const UIActivityMasterController.ActivityCategory Announcement = 2;
	public const UIActivityMasterController.ActivityCategory SignIn = 3;
	public const UIActivityMasterController.ActivityCategory EPChallenge = 4;
	public const UIActivityMasterController.ActivityCategory FestivalActivity1 = 5;
	public const UIActivityMasterController.ActivityCategory FestivalActivity2 = 6;
	public const UIActivityMasterController.ActivityCategory MegaFestival = 7;
	public const UIActivityMasterController.ActivityCategory NewAnnouncement = 8;
	public const UIActivityMasterController.ActivityCategory FestivalActivity3 = 9;
	public const UIActivityMasterController.ActivityCategory ReleaseNotes = 10;
	public const UIActivityMasterController.ActivityCategory ReturnFeatures = 11;
	public const UIActivityMasterController.ActivityCategory EsportsCalendar = 12;
	public const UIActivityMasterController.ActivityCategory Anniversary10Collection = 13;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15361
{

	// Fields
	public static readonly UIActivityMasterController.<>c <>9; // 0x0
	public static Action <>9__18_0; // 0x8
	public static Predicate<UIActivityPopWindowBase.CategoryTabData> <>9__19_0; // 0x10

	// Methods

	// RVA: 0x195F63C Offset: 0x195F63C VA: 0x195F63C
	private static void .cctor() { }

	// RVA: 0x195F6A0 Offset: 0x195F6A0 VA: 0x195F6A0
	public void .ctor() { }

	// RVA: 0x195F6A8 Offset: 0x195F6A8 VA: 0x195F6A8
	internal void <PrepareTopTabData>b__18_0() { }

	// RVA: 0x195F7AC Offset: 0x195F7AC VA: 0x195F7AC
	internal bool <GetDefaultTabIndex>b__19_0(UIActivityPopWindowBase.CategoryTabData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitInitHttpRequest>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15362
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HttpRequest request; // 0x20
	public bool waitEsportsWebRequest; // 0x28
	public UIActivityMasterController <>4__this; // 0x30
	private UIWaitingForRequestCircleController <uiLoadingController>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x195F820 Offset: 0x195F820 VA: 0x195F820
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x195F84C Offset: 0x195F84C VA: 0x195F84C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x195F850 Offset: 0x195F850 VA: 0x195F850 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x195FB00 Offset: 0x195FB00 VA: 0x195FB00 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x195FB08 Offset: 0x195FB08 VA: 0x195FB08 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x195FB48 Offset: 0x195FB48 VA: 0x195FB48 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
