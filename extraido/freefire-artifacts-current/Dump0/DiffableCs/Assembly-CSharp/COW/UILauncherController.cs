// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILauncherController : UIBaseController // TypeDefIndex: 32092
{

	// Fields
	public Action OnLaunchGame; // 0xB0
	public UILauncherController.CreateMessageBox OnCreateMessageBox; // 0xB8
	public bool IsRestart; // 0xC0
	private const uint UI_GROUP_HOTUPDATE = 2;
	private const uint UI_GROUP_MAX = 4;
	private const uint UI_GROUP_QUIT = 8;
	private UILauncherPopupMessageController m_MessageBox; // 0xC8
	private UILauncherMaxController m_FFMaxMessageBox; // 0xD0
	private UIPopupMessageBoxController m_QuitMessageBox; // 0xD8
	private UILauncherView m_View; // 0xE0
	private float m_Progress; // 0xE8
	private float m_TotalHotUpdatingMBytes; // 0xEC
	private bool m_IsHotUpdating; // 0xF0
	private bool m_IsUnzipping; // 0xF1
	private int m_LastSleepTimeout; // 0xF4
	private bool m_LastRunInBackground; // 0xF8
	private bool m_Cleanup; // 0xF9
	private UILauncherController.HttpVerInfo remoteVerInfo; // 0x100
	private bool m_NeedTrackHotUpdate; // 0x108
	private float m_ShowMessageSize; // 0x10C
	private bool m_IsDownloadingLoc; // 0x110
	private bool m_IsLoadingGame; // 0x111
	private bool m_IsDownloadingClothesCommon; // 0x112
	private uint m_NowDownloadingType; // 0x114
	private int m_LocErrorCount; // 0x118
	private string LAUNCHER_PREFS_KEY; // 0x120
	private bool m_NeedUseBackUpCDN; // 0x128
	private int m_RemoteFileInfoErrCount; // 0x12C
	private List<uint> m_LoginDownloadResList; // 0x130
	private string m_LoadingTxt; // 0x138
	private UIFFLogoController m_UIFFLogoCtrl; // 0x140
	public const string WhitelistVersion = "WhitelistVersion";
	public const string WhitelistSPVersion = "WhitelistSPVersion";
	public const string OplusLauncherEffectOptimizationPrefKey = "EnableOplusLauncherEffectOptimization";
	private static Nullable<bool> s_OplusLauncherEffectOptimizationPref; // 0x0
	private const float HOTUPDATE_DOWNLOAD_FINISH_PROGRESS = 40;
	private const float UNZIP_FINISH_PROGRESS = 50;
	private const float LOC_DOWNLOAD_FINISH_PROGRESS = 60;
	private const float MULTI_REGION_LATE_DOWNLOAD_START_PROGRESS = 90;
	private bool m_LateMultiRegionDownloadStarted; // 0x148
	private bool m_IsDownloadingMultiRegionLate; // 0x149
	private float m_MultiRegionDownloadStartProgress; // 0x14C
	private float m_FrontEndLoadingStartProgress; // 0x150
	private bool m_CanInGameHotupdate; // 0x154
	private static string NORMALREMOTEVERSION; // 0x8
	private static string ASTCREMOTEVERSION; // 0x10
	private uint m_PrevActiveGroup; // 0x158
	private uint m_LastActiveGroup; // 0x15C

	// Methods

	// RVA: 0x5507BC8 Offset: 0x5507BC8 VA: 0x5507BC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55082D8 Offset: 0x55082D8 VA: 0x55082D8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x5509270 Offset: 0x5509270 VA: 0x5509270
	private void AppFlyerTrackStart() { }

	// RVA: 0x55093C4 Offset: 0x55093C4 VA: 0x55093C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x5509624 Offset: 0x5509624 VA: 0x5509624
	private void Update() { }

	// RVA: 0x550A0C0 Offset: 0x550A0C0 VA: 0x550A0C0
	private void CheckIsFirstLauncherAfterMajorVersionUpdate() { }

	// RVA: 0x550A280 Offset: 0x550A280 VA: 0x550A280
	private void ShowLauncherPopupMessageBox(string info, UILauncherPopupMessageController.ELauncherMessageType mbType, Action onOK, UILauncherPopupMessageController.EButtonStyle buttonStyle = 1, string[] urlList, string patchNoteUrl, Action onRetry, string webViewUrl, string bgUrl, string maxUrl, bool allowCompatibleLogin = false, Action onCompatibleLogin) { }

	// RVA: 0x550A590 Offset: 0x550A590 VA: 0x550A590
	private bool IsLatestReleaseVersion(UILauncherController.HttpVerInfo verInfo) { }

	// RVA: 0x550A66C Offset: 0x550A66C VA: 0x550A66C
	private void SaveNotFirstStartUp() { }

	// RVA: 0x550A7A8 Offset: 0x550A7A8 VA: 0x550A7A8
	private void LoadResconf() { }

	// RVA: 0x550A958 Offset: 0x550A958 VA: 0x550A958
	private void LoadResconfAndLoc() { }

	// RVA: 0x550AC30 Offset: 0x550AC30 VA: 0x550AC30
	private void RetrieveVerInfo() { }

	// RVA: 0x550B854 Offset: 0x550B854 VA: 0x550B854
	private void OnGotVerInfo(HttpErrorCode errorCode, object res) { }

	// RVA: 0x550DC9C Offset: 0x550DC9C VA: 0x550DC9C
	private string GetClientMultiRegion() { }

	// RVA: 0x550DDFC Offset: 0x550DDFC VA: 0x550DDFC
	private void RefreshClientMultiRegion() { }

	// RVA: 0x550C9C4 Offset: 0x550C9C4 VA: 0x550C9C4
	private void StartVersionCheck() { }

	// RVA: 0x550DED8 Offset: 0x550DED8 VA: 0x550DED8
	private void OpenFFMaxIntro() { }

	// RVA: 0x5508A20 Offset: 0x5508A20 VA: 0x5508A20
	private void ReadReleaseVersion() { }

	// RVA: 0x5508D70 Offset: 0x5508D70 VA: 0x5508D70
	private void CheckVersion() { }

	// RVA: 0x550C740 Offset: 0x550C740 VA: 0x550C740
	private void OnColdUpdate(float spaceRequiredInGB = 0, bool allowCompatibleLogin = false) { }

	// RVA: 0x550E31C Offset: 0x550E31C VA: 0x550E31C
	private string GetSpaceByRule(float GB) { }

	// RVA: 0x550E524 Offset: 0x550E524 VA: 0x550E524
	public void OnUpdaterError() { }

	// RVA: 0x550DAB8 Offset: 0x550DAB8 VA: 0x550DAB8
	private void OnHotUpdateError(string detailErrorMessage = "") { }

	// RVA: 0x550E5B0 Offset: 0x550E5B0 VA: 0x550E5B0
	private void OnLocUpdateError(ResErrorCode last_err) { }

	[IDTag(1)]
	// RVA: 0x550E938 Offset: 0x550E938 VA: 0x550E938
	private void OnHotUpdateFinished(ResErrorCode result) { }

	[IDTag(0)]
	// RVA: 0x550E9A8 Offset: 0x550E9A8 VA: 0x550E9A8
	private void OnHotUpdateFinished(ResErrorCode result, bool is_from_pass) { }

	[IteratorStateMachine]
	// RVA: 0x550EE44 Offset: 0x550EE44 VA: 0x550EE44
	private IEnumerator StartLaunchGame() { }

	[IteratorStateMachine]
	// RVA: 0x550EF20 Offset: 0x550EF20 VA: 0x550EF20
	private IEnumerator StartHotUpdating() { }

	[IteratorStateMachine]
	// RVA: 0x550EFFC Offset: 0x550EFFC VA: 0x550EFFC
	private IEnumerator StartCheckVersion() { }

	[IteratorStateMachine]
	// RVA: 0x550F0D8 Offset: 0x550F0D8 VA: 0x550F0D8
	private IEnumerator StartLocDownload() { }

	[IteratorStateMachine]
	// RVA: 0x550F1B4 Offset: 0x550F1B4 VA: 0x550F1B4
	private IEnumerator StartLoginCommonDownload() { }

	// RVA: 0x5509FD4 Offset: 0x5509FD4 VA: 0x5509FD4
	private float ApplyLoadingProgressRange(float progress) { }

	// RVA: 0x550F290 Offset: 0x550F290 VA: 0x550F290
	public void DownloadMultiRegionBeforeClose(Action onFinished) { }

	// RVA: 0x550F5F8 Offset: 0x550F5F8 VA: 0x550F5F8
	public void StartLoginDownload(List<uint> type_List, Action<ResErrorCode> finished_callback) { }

	// RVA: 0x550E1A0 Offset: 0x550E1A0 VA: 0x550E1A0
	private void OnStartUpdating() { }

	// RVA: 0x550E25C Offset: 0x550E25C VA: 0x550E25C
	private void OnFinishUpdating() { }

	// RVA: 0x55088B8 Offset: 0x55088B8 VA: 0x55088B8
	private void SetActiveGroup(uint activeGroup) { }

	// RVA: 0x550F870 Offset: 0x550F870 VA: 0x550F870
	private void SetPreviousActiveGroup() { }

	// RVA: 0x550F8D4 Offset: 0x550F8D4 VA: 0x550F8D4
	private void OnLocDownloaded(ResErrorCode err_code, ResDownloadType type) { }

	// RVA: 0x550FA4C Offset: 0x550FA4C VA: 0x550FA4C
	private void OnOptionalCommonFileDownloaded(ResErrorCode err_code) { }

	// RVA: 0x5507F5C Offset: 0x5507F5C VA: 0x5507F5C
	private static bool IsOplusLauncherEffectOptimizationEnabled() { }

	// RVA: 0x55080B4 Offset: 0x55080B4 VA: 0x55080B4
	private void RefreshLauncherEffect() { }

	// RVA: 0x550FAEC Offset: 0x550FAEC VA: 0x550FAEC
	private void OnGotWhitelist(HttpErrorCode errorCode, object res) { }

	// RVA: 0x550FDC0 Offset: 0x550FDC0 VA: 0x550FDC0
	public void .ctor() { }

	// RVA: 0x550FF90 Offset: 0x550FF90 VA: 0x550FF90
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x55100A4 Offset: 0x55100A4 VA: 0x55100A4
	private void <OnGotVerInfo>b__62_0() { }

	[CompilerGenerated]
	// RVA: 0x55101DC Offset: 0x55101DC VA: 0x55101DC
	private void <OpenFFMaxIntro>b__66_0() { }

	[CompilerGenerated]
	// RVA: 0x55101E4 Offset: 0x55101E4 VA: 0x55101E4
	private void <CheckVersion>b__68_0(ResHotUpdateResult result) { }

	[CompilerGenerated]
	// RVA: 0x55104F0 Offset: 0x55104F0 VA: 0x55104F0
	private void <CheckVersion>b__68_1(ResHotUpdateResult result) { }

	[CompilerGenerated]
	// RVA: 0x5510684 Offset: 0x5510684 VA: 0x5510684
	private void <CheckVersion>b__68_2(ResHotUpdateResult result) { }

	[CompilerGenerated]
	// RVA: 0x5510C34 Offset: 0x5510C34 VA: 0x5510C34
	private void <OnColdUpdate>b__69_0() { }

	[CompilerGenerated]
	// RVA: 0x5510D6C Offset: 0x5510D6C VA: 0x5510D6C
	private void <OnColdUpdate>b__69_1() { }

	[CompilerGenerated]
	// RVA: 0x5510E3C Offset: 0x5510E3C VA: 0x5510E3C
	private void <OnHotUpdateError>b__72_0() { }

	[CompilerGenerated]
	// RVA: 0x5510F80 Offset: 0x5510F80 VA: 0x5510F80
	private void <OnLocUpdateError>b__73_0() { }

	[CompilerGenerated]
	// RVA: 0x5511020 Offset: 0x5511020 VA: 0x5511020
	private void <OnLocUpdateError>b__73_1() { }

	[CompilerGenerated]
	// RVA: 0x55110E8 Offset: 0x55110E8 VA: 0x55110E8
	private void <OnLocUpdateError>b__73_2() { }

	// RVA: 0x5511194 Offset: 0x5511194 VA: 0x5511194
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x551119C Offset: 0x551119C VA: 0x551119C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x55111A4 Offset: 0x55111A4 VA: 0x55111A4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CreateMessageBox : MulticastDelegate // TypeDefIndex: 32077
{

	// Methods

	// RVA: 0x5511254 Offset: 0x5511254 VA: 0x5511254
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x5511310 Offset: 0x5511310 VA: 0x5511310 Slot: 13
	public virtual UIBaseController Invoke(string path, Type classType);

	// RVA: 0x5511324 Offset: 0x5511324 VA: 0x5511324 Slot: 14
	public virtual IAsyncResult BeginInvoke(string path, Type classType, AsyncCallback callback, object object);

	// RVA: 0x5511380 Offset: 0x5511380 VA: 0x5511380 Slot: 15
	public virtual UIBaseController EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EHttpVerInfoErrorCode // TypeDefIndex: 32078
{

	// Fields
	public int value__; // 0x0
	public const UILauncherController.EHttpVerInfoErrorCode OK = 0;
	public const UILauncherController.EHttpVerInfoErrorCode ERROR = 1;
	public const UILauncherController.EHttpVerInfoErrorCode NOVERSIONFOUND = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HttpVerInfo // TypeDefIndex: 32079
{

	// Fields
	public uint code; // 0x10
	public bool is_server_open; // 0x14
	public bool is_firewall_open; // 0x15
	public bool need_track_hotupdate; // 0x16
	public double min_hint_size; // 0x18
	public string billboard_cdn_url; // 0x20
	public string billboard_msg; // 0x28
	public string patchnote_url; // 0x30
	public string web_url; // 0x38
	public string billboard_bg_url; // 0x40
	public string max_store; // 0x48
	public string max_web; // 0x50
	public string max_video; // 0x58
	public string remote_version; // 0x60
	public string remote_option_version; // 0x68
	public string remote_option_version_astc; // 0x70
	public string cdn_url; // 0x78
	public string abhotupdate_cdn_url; // 0x80
	public string backup_cdn_url; // 0x88
	public string server_url; // 0x90
	public bool is_review_server; // 0x98
	public string appstore_url; // 0xA0
	public string backup_appstore_url; // 0xA8
	public bool force_to_restart_app; // 0xB0
	public string country_code; // 0xB8
	public int gdpr_version; // 0xC0
	public string client_ip; // 0xC8
	public string maintenance_announcement; // 0xD0
	public string maintenance_region; // 0xD8
	public string[] need_check_ip_list; // 0xE0
	public string network_log_server; // 0xE8
	public string web_log_server; // 0xF0
	public int login_failed_count; // 0xF8
	public string test_url; // 0x100
	public string img_cdn_url; // 0x108
	public string core_url; // 0x110
	public string[] core_ip_list; // 0x118
	public bool is_update_btn_show; // 0x120
	public bool is_use_multi_download; // 0x121
	public bool use_login_optional_download; // 0x122
	public bool use_background_download; // 0x123
	public bool use_background_download_lobby; // 0x124
	public float use_backgound_download_mem_thredshold; // 0x128
	public bool garena_login; // 0x12C
	public bool garena_hint; // 0x12D
	public bool enable_clear_mem_when_autopause; // 0x12E
	public double space_required_in_GB; // 0x130
	public string gop_url; // 0x138
	public string login_download_optionalpack; // 0x140
	public string gamevar; // 0x148
	public string latest_release_version; // 0x150
	public bool use_multithread_hash; // 0x158
	public bool should_check_ab_load; // 0x159
	public bool should_check_ab_exist; // 0x15A
	public bool use_regional_gamevar; // 0x15B
	public bool enable_hash_pdcache; // 0x15C
	public int device_whitelist_priority; // 0x160
	public int quality_level; // 0x164
	public int graphic_level; // 0x168
	public bool show_high_framerate_UI; // 0x16C
	public int high_frame_default; // 0x170
	public string resolution_reduceRate_blit_type; // 0x178
	public int device_whitelist_sp_priority; // 0x180
	public uint apply_skin; // 0x184
	public bool enable_reduce_rate; // 0x188
	public bool enable_min_resolution_height; // 0x189
	public bool enable_min_height; // 0x18A
	public bool enable_unmap_web_view_vm; // 0x18B
	public string device_whitelist_version; // 0x190
	public string device_whitelist_sp_version; // 0x198
	public int whitelist_mask; // 0x1A0
	public string whitelist_info; // 0x1A8
	public int whitelist_sp_mask; // 0x1B0
	public string whitelist_sp_info; // 0x1B8
	public string force_refresh_restype; // 0x1C0
	public bool should_check_ab_size; // 0x1C8
	public string ggp_url; // 0x1D0
	public string abhotupdate_check; // 0x1D8
	public bool hotfile_force_update; // 0x1E0
	public string multi_region; // 0x1E8
	public long server_time; // 0x1F0
	public string vercfg_sign; // 0x1F8

	// Methods

	// RVA: 0x551138C Offset: 0x551138C VA: 0x551138C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HttpWhitelistInfo // TypeDefIndex: 32080
{

	// Fields
	public int whitelist_mask; // 0x10
	public string whitelist_info; // 0x18
	public int whitelist_sp_mask; // 0x20
	public string whitelist_sp_info; // 0x28

	// Methods

	// RVA: 0x551151C Offset: 0x551151C VA: 0x551151C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 32081
{

	// Fields
	public float toMB; // 0x10
	public UILauncherController <>4__this; // 0x18

	// Methods

	// RVA: 0x5510C2C Offset: 0x5510C2C VA: 0x5510C2C
	public void .ctor() { }

	// RVA: 0x5511590 Offset: 0x5511590 VA: 0x5511590
	internal void <CheckVersion>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_0 // TypeDefIndex: 32082
{

	// Fields
	public bool is_from_pass; // 0x10
	public UILauncherController <>4__this; // 0x18
	public Action<ResErrorCode> <>9__1; // 0x20

	// Methods

	// RVA: 0x550EE34 Offset: 0x550EE34 VA: 0x550EE34
	public void .ctor() { }

	// RVA: 0x55115D0 Offset: 0x55115D0 VA: 0x55115D0
	internal void <OnHotUpdateFinished>b__1(ResErrorCode error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_1 // TypeDefIndex: 32083
{

	// Fields
	public bool useMtHash; // 0x10
	public UILauncherController.<>c__DisplayClass75_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x550EE3C Offset: 0x550EE3C VA: 0x550EE3C
	public void .ctor() { }

	// RVA: 0x5511AAC Offset: 0x5511AAC VA: 0x5511AAC
	internal void <OnHotUpdateFinished>b__0(ResErrorCode ret, ResDownloadType type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_2 // TypeDefIndex: 32084
{

	// Fields
	public float toMB; // 0x10
	public UILauncherController.<>c__DisplayClass75_0 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x5511AA4 Offset: 0x5511AA4 VA: 0x5511AA4
	public void .ctor() { }

	// RVA: 0x5511FE4 Offset: 0x5511FE4 VA: 0x5511FE4
	internal void <OnHotUpdateFinished>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 32085
{

	// Fields
	public UILauncherController <>4__this; // 0x10
	public Action onFinished; // 0x18

	// Methods

	// RVA: 0x550F5F0 Offset: 0x550F5F0 VA: 0x550F5F0
	public void .ctor() { }

	// RVA: 0x551202C Offset: 0x551202C VA: 0x551202C
	internal void <DownloadMultiRegionBeforeClose>b__0(ResErrorCode error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 32086
{

	// Fields
	public Action<ResErrorCode> finished_callback; // 0x10
	public UILauncherController <>4__this; // 0x18
	public List<uint> type_List; // 0x20

	// Methods

	// RVA: 0x550F868 Offset: 0x550F868 VA: 0x550F868
	public void .ctor() { }

	// RVA: 0x5512114 Offset: 0x5512114 VA: 0x5512114
	internal void <StartLoginDownload>b__0(ResErrorCode _error_code, ResDownloadType _context_type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartCheckVersion>d__78 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32087
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILauncherController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x550F0AC Offset: 0x550F0AC VA: 0x550F0AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5512158 Offset: 0x5512158 VA: 0x5512158 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x551215C Offset: 0x551215C VA: 0x551215C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x551226C Offset: 0x551226C VA: 0x551226C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5512274 Offset: 0x5512274 VA: 0x5512274 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55122B4 Offset: 0x55122B4 VA: 0x55122B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartHotUpdating>d__77 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32088
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILauncherController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x550EFD0 Offset: 0x550EFD0 VA: 0x550EFD0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55122BC Offset: 0x55122BC VA: 0x55122BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55122C0 Offset: 0x55122C0 VA: 0x55122C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5512410 Offset: 0x5512410 VA: 0x5512410 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5512418 Offset: 0x5512418 VA: 0x5512418 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5512458 Offset: 0x5512458 VA: 0x5512458 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartLaunchGame>d__76 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32089
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILauncherController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x550EEF4 Offset: 0x550EEF4 VA: 0x550EEF4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5512460 Offset: 0x5512460 VA: 0x5512460 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5512464 Offset: 0x5512464 VA: 0x5512464 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x55125C0 Offset: 0x55125C0 VA: 0x55125C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55125C8 Offset: 0x55125C8 VA: 0x55125C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5512608 Offset: 0x5512608 VA: 0x5512608 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartLocDownload>d__79 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32090
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILauncherController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x550F188 Offset: 0x550F188 VA: 0x550F188
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5512610 Offset: 0x5512610 VA: 0x5512610 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5512614 Offset: 0x5512614 VA: 0x5512614 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x551278C Offset: 0x551278C VA: 0x551278C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5512794 Offset: 0x5512794 VA: 0x5512794 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55127D4 Offset: 0x55127D4 VA: 0x55127D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartLoginCommonDownload>d__80 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32091
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILauncherController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x550F264 Offset: 0x550F264 VA: 0x550F264
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55127DC Offset: 0x55127DC VA: 0x55127DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55127E0 Offset: 0x55127E0 VA: 0x55127E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5512950 Offset: 0x5512950 VA: 0x5512950 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5512958 Offset: 0x5512958 VA: 0x5512958 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5512998 Offset: 0x5512998 VA: 0x5512998 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
