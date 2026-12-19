// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCWorkshopPlayPreferencesWndController : UIPopupWindowController // TypeDefIndex: 23791
{

	// Fields
	private const string ANIM_TIP_IN = "UIFX_UIUGCWorkshopPlayPreferencesWnd_TipIcon_In";
	private const string ANIM_TIP_OUT = "UIFX_UIUGCWorkshopPlayPreferencesWnd_TipIcon_Out";
	private const string ANIM_SELECTION_IN = "UIFX_UIUGCWorkshopPlayPreferencesWnd_SelectionCon_In";
	private const string ANIM_SELECTION_LEFT = "UIFX_UIUGCWorkshopPlayPreferencesWnd_SelectionCon_Left";
	private const string ANIM_SELECTION_RIGHT = "UIFX_UIUGCWorkshopPlayPreferencesWnd_SelectionCon_Right";
	private const string LOC_SKIP = "T_17_O_WEBVIEWCRASH_SKIP";
	private const string LOC_SKIP_WITHPARAM = "T_53_SQF_WS_PLAYER_PREFERENCES_SKIP";
	private int m_CurrentIndex; // 0xF0
	private int m_SkipCountDown; // 0xF4
	private uint m_SkipDelayCall; // 0xF8
	private UIUGCWorkshopPlayPreferencesWndView m_View; // 0x100
	private UIModelSceneEdit m_Model; // 0x108
	private EventLogger.EventTypeUGCPlatformStartSurveySubmitTriggerReason m_Trigger_reason; // 0x110
	private EventLogger.EventTypeUGCPlatformStartSurveySubmitChoice m_CurrentChoice; // 0x114
	private List<WorkShopPlayerStartTag> m_DataList; // 0x118
	private List<EventLogger.UGCPlatformStartSurveySubmitDetail> m_SelectedDetails; // 0x120
	private List<UIUGCWorkshopPlayPreferencesProgressItemController> m_ProgressItems; // 0x128

	// Properties
	private WorkShopPlayerStartTag CurrentData { get; }

	// Methods

	// RVA: 0x4108710 Offset: 0x4108710 VA: 0x4108710
	public static ResourceID GetResourceID() { }

	// RVA: 0x41087C4 Offset: 0x41087C4 VA: 0x41087C4
	private WorkShopPlayerStartTag get_CurrentData() { }

	// RVA: 0x4108884 Offset: 0x4108884 VA: 0x4108884 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4109000 Offset: 0x4109000 VA: 0x4109000 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x41090C0 Offset: 0x41090C0 VA: 0x41090C0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x41091A8 Offset: 0x41091A8 VA: 0x41091A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4108D20 Offset: 0x4108D20 VA: 0x4108D20
	private void InitView() { }

	// RVA: 0x4109714 Offset: 0x4109714 VA: 0x4109714
	private void RefreshView() { }

	// RVA: 0x4109B04 Offset: 0x4109B04 VA: 0x4109B04
	private void RefreshViewInternal() { }

	// RVA: 0x41097F4 Offset: 0x41097F4 VA: 0x41097F4
	private void RefreshProgress() { }

	// RVA: 0x4109E74 Offset: 0x4109E74 VA: 0x4109E74
	private void OnSkipBtnClick() { }

	// RVA: 0x4109EF0 Offset: 0x4109EF0 VA: 0x4109EF0
	private void OnFullScreenBtnClick() { }

	// RVA: 0x410A004 Offset: 0x410A004 VA: 0x410A004
	private void OnLeftBtnClick() { }

	// RVA: 0x410A250 Offset: 0x410A250 VA: 0x410A250
	private void OnRightBtnClick() { }

	// RVA: 0x410A068 Offset: 0x410A068 VA: 0x410A068
	private void Select(EventLogger.EventTypeUGCPlatformStartSurveySubmitChoice choice) { }

	// RVA: 0x41099E8 Offset: 0x41099E8 VA: 0x41099E8
	private void PlaySelectionEnter() { }

	// RVA: 0x41098D4 Offset: 0x41098D4 VA: 0x41098D4
	private void PlaySelectionExit(string animName) { }

	// RVA: 0x4109444 Offset: 0x4109444 VA: 0x4109444
	private void RefreshSkipCountDown() { }

	// RVA: 0x4109D04 Offset: 0x4109D04 VA: 0x4109D04
	private void SetCdnTexture(UINetworkTexture tex, string url) { }

	// RVA: 0x410A2B4 Offset: 0x410A2B4 VA: 0x410A2B4
	private void SetInputEnabled(bool enabled) { }

	// RVA: 0x410A448 Offset: 0x410A448 VA: 0x410A448
	public void SetViewData(EventLogger.EventTypeUGCPlatformStartSurveySubmitTriggerReason reason) { }

	// RVA: 0x410A4B0 Offset: 0x410A4B0 VA: 0x410A4B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x410A5EC Offset: 0x410A5EC VA: 0x410A5EC
	private void <OnFullScreenBtnClick>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x410A720 Offset: 0x410A720 VA: 0x410A720
	private void <PlaySelectionEnter>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x410A7C8 Offset: 0x410A7C8 VA: 0x410A7C8
	private void <PlaySelectionExit>b__34_0() { }

	[CompilerGenerated]
	// RVA: 0x410A890 Offset: 0x410A890 VA: 0x410A890
	private void <RefreshSkipCountDown>b__35_0() { }

	// RVA: 0x410A894 Offset: 0x410A894 VA: 0x410A894
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x410A89C Offset: 0x410A89C VA: 0x410A89C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x410A8A4 Offset: 0x410A8A4 VA: 0x410A8A4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x410A8AC Offset: 0x410A8AC VA: 0x410A8AC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23789
{

	// Fields
	public static readonly UIUGCWorkshopPlayPreferencesWndController.<>c <>9; // 0x0
	public static Comparison<WorkShopPlayerStartTag> <>9__20_0; // 0x8

	// Methods

	// RVA: 0x410A8B4 Offset: 0x410A8B4 VA: 0x410A8B4
	private static void .cctor() { }

	// RVA: 0x410A918 Offset: 0x410A918 VA: 0x410A918
	public void .ctor() { }

	// RVA: 0x410A920 Offset: 0x410A920 VA: 0x410A920
	internal int <OnUIInit>b__20_0(WorkShopPlayerStartTag a, WorkShopPlayerStartTag b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 23790
{

	// Fields
	public UIUGCWorkshopPlayPreferencesWndController <>4__this; // 0x10
	public UINetworkTexture tex; // 0x18

	// Methods

	// RVA: 0x410A440 Offset: 0x410A440 VA: 0x410A440
	public void .ctor() { }

	// RVA: 0x410A94C Offset: 0x410A94C VA: 0x410A94C
	internal void <SetCdnTexture>b__0() { }
}
