// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAnnouncement : UIBaseModel // TypeDefIndex: 25309
{

	// Fields
	public const uint PropID_AnnounceRetOK = 2;
	public const uint PropID_AnnounceRetFailed = 4;
	private const string ANNOUNCEMENT_READED_FORMAT = "Announcement{0}";
	public bool IsAnnouncementShowed; // 0x1C
	[CompilerGenerated]
	private UIModelAnnouncement.DataState <CurrentDataState>k__BackingField; // 0x20
	private bool m_CanProcessDeferredSplashResponse; // 0x24
	private bool m_LoginActivityDescRequestCompleted; // 0x25
	private Action m_DeferredSplashResponse; // 0x28
	private Action m_DeferredActivityInfoResponse; // 0x30
	private int m_LoginSessionGeneration; // 0x38
	private List<AnnoucementInfo> m_AnnouncementDataList; // 0x40
	private UIModelLobbyAds.AdInfo m_SurveyAnnouncementData; // 0x48

	// Properties
	public UIModelAnnouncement.DataState CurrentDataState { get; set; }
	public List<AnnoucementInfo> AnnouncementDataList { get; }
	public UIModelLobbyAds.AdInfo SurveyAnnouncementData { get; }

	// Methods

	// RVA: 0x465B948 Offset: 0x465B948 VA: 0x465B948 Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x465B9A8 Offset: 0x465B9A8 VA: 0x465B9A8
	public UIModelAnnouncement.DataState get_CurrentDataState() { }

	[CompilerGenerated]
	// RVA: 0x465B9B0 Offset: 0x465B9B0 VA: 0x465B9B0
	public void set_CurrentDataState(UIModelAnnouncement.DataState value) { }

	// RVA: 0x465B9B8 Offset: 0x465B9B8 VA: 0x465B9B8
	public List<AnnoucementInfo> get_AnnouncementDataList() { }

	// RVA: 0x465BA10 Offset: 0x465BA10 VA: 0x465BA10
	public UIModelLobbyAds.AdInfo get_SurveyAnnouncementData() { }

	// RVA: 0x465BA70 Offset: 0x465BA70 VA: 0x465BA70 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x465BBB0 Offset: 0x465BBB0 VA: 0x465BBB0 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x465BC88 Offset: 0x465BC88 VA: 0x465BC88
	public HttpRequest RequestAnnouncementSplashActivityData(float timeout = 0, bool forceUpdate = false, LoadingType loadingType = 0, bool isLogin = false, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0, bool deferResponseUntilLobbyRequest = false, Nullable<bool> isVeteranOverride, Nullable<HttpManager.EHttpChannel> processChannelOverride) { }

	// RVA: 0x465C1B4 Offset: 0x465C1B4 VA: 0x465C1B4
	public void AllowDeferredSplashResponse() { }

	// RVA: 0x465C248 Offset: 0x465C248 VA: 0x465C248
	public void NotifyLoginActivityDescRequestCompleted() { }

	// RVA: 0x465C300 Offset: 0x465C300 VA: 0x465C300
	private void TryProcessDeferredActivityInfoResponse() { }

	// RVA: 0x465C390 Offset: 0x465C390 VA: 0x465C390
	private void ProcessAnnouncementSplashActivityDataResponse(HttpErrorCode errorCode, object res, bool isLogin, HttpManager.EHttpChannel processChannel, bool deferActivityInfoUntilLoginActivityDescResponse) { }

	// RVA: 0x465C130 Offset: 0x465C130 VA: 0x465C130
	public static EAnnouncement.Os AnnouncementOs() { }

	// RVA: 0x465C174 Offset: 0x465C174 VA: 0x465C174
	public static EAnnouncement.AndroidChannel AnnouncementAndroidChannel() { }

	// RVA: 0x465CD28 Offset: 0x465CD28 VA: 0x465CD28
	private void UpdateTipsNum() { }

	// RVA: 0x465CE64 Offset: 0x465CE64 VA: 0x465CE64
	public bool IsUnreadAnnouncement(uint id) { }

	// RVA: 0x465CF74 Offset: 0x465CF74 VA: 0x465CF74
	public void SetReadAnnouncement(uint id) { }

	// RVA: 0x465C9A0 Offset: 0x465C9A0 VA: 0x465C9A0
	public bool CheckCanShowByQuality(EAnnouncement.PhoneQuality quality) { }

	// RVA: 0x465CB58 Offset: 0x465CB58 VA: 0x465CB58
	public bool CheckCanShowByAccountID(string lastNums) { }

	// RVA: 0x465D08C Offset: 0x465D08C VA: 0x465D08C
	public void UpdateSurveyAnnouncementData() { }

	// RVA: 0x465D4C0 Offset: 0x465D4C0 VA: 0x465D4C0
	private int SortSurveyAnnouncementData(AnnoucementInfo a, AnnoucementInfo b) { }

	// RVA: 0x465D574 Offset: 0x465D574 VA: 0x465D574
	public void .ctor() { }

	// RVA: 0x465D600 Offset: 0x465D600 VA: 0x465D600
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x465D608 Offset: 0x465D608 VA: 0x465D608
	public void <>iFixBaseProxy_Login(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DataState // TypeDefIndex: 25304
{

	// Fields
	public int value__; // 0x0
	public const UIModelAnnouncement.DataState None = 0;
	public const UIModelAnnouncement.DataState Fetching = 1;
	public const UIModelAnnouncement.DataState Fetched = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25305
{

	// Fields
	public static readonly UIModelAnnouncement.<>c <>9; // 0x0
	public static Comparison<AnnoucementInfo> <>9__27_1; // 0x8
	public static Predicate<AnnoucementInfo> <>9__35_0; // 0x10

	// Methods

	// RVA: 0x465D610 Offset: 0x465D610 VA: 0x465D610
	private static void .cctor() { }

	// RVA: 0x465D674 Offset: 0x465D674 VA: 0x465D674
	public void .ctor() { }

	// RVA: 0x465D67C Offset: 0x465D67C VA: 0x465D67C
	internal int <ProcessAnnouncementSplashActivityDataResponse>b__27_1(AnnoucementInfo a, AnnoucementInfo b) { }

	// RVA: 0x465D6B4 Offset: 0x465D6B4 VA: 0x465D6B4
	internal bool <UpdateSurveyAnnouncementData>b__35_0(AnnoucementInfo data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 25306
{

	// Fields
	public int requestSessionGeneration; // 0x10
	public UIModelAnnouncement <>4__this; // 0x18
	public bool isLogin; // 0x20
	public Nullable<HttpManager.EHttpChannel> processChannelOverride; // 0x24
	public HttpManager.EHttpChannel channel; // 0x2C
	public bool deferResponseUntilLobbyRequest; // 0x30

	// Methods

	// RVA: 0x465C128 Offset: 0x465C128 VA: 0x465C128
	public void .ctor() { }

	// RVA: 0x465D6E4 Offset: 0x465D6E4 VA: 0x465D6E4
	internal void <RequestAnnouncementSplashActivityData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_1 // TypeDefIndex: 25307
{

	// Fields
	public HttpErrorCode errorCode; // 0x10
	public object res; // 0x18
	public UIModelAnnouncement.<>c__DisplayClass23_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x465D838 Offset: 0x465D838 VA: 0x465D838
	public void .ctor() { }

	// RVA: 0x465D840 Offset: 0x465D840 VA: 0x465D840
	internal void <RequestAnnouncementSplashActivityData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 25308
{

	// Fields
	public HttpErrorCode errorCode; // 0x10
	public CSGetActivityInfoRes activityRes; // 0x18
	public HttpManager.EHttpChannel processChannel; // 0x20

	// Methods

	// RVA: 0x465C998 Offset: 0x465C998 VA: 0x465C998
	public void .ctor() { }

	// RVA: 0x465D8C0 Offset: 0x465D8C0 VA: 0x465D8C0
	internal void <ProcessAnnouncementSplashActivityDataResponse>b__0() { }
}
