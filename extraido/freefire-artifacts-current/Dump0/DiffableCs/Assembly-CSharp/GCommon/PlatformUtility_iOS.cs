// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class PlatformUtility_iOS // TypeDefIndex: 38958
{

	// Fields
	private static Action<PlatformUtility_iOS.DeliveredNotification[]> _OnGetDeliveredNotifications; // 0x0
	private static Dictionary<string, Action<string, string>> _CopyVideoCallbacks; // 0x8
	private static Dictionary<string, Action<PlatformUtility_iOS.ActivityViewControllerResult>> _ActivityViewControllerCallbacks; // 0x10
	public const string TEMP_VIDEO_FILE_NAME = "Free Fire Video.mp4";
	private static Action _OnScreenSizeChanged; // 0x18
	public static string MonitorNetworkReachabilityHostName; // 0x20
	private static uint _GetHostAddrID; // 0x28
	private static object _GetHostAddrID_Lock; // 0x30
	public const int KEYCHAIN_SYNCHRONIZATION_MODE_ANY = 0;
	public const int KEYCHAIN_SYNCHRONIZATION_MODE_NO = 1;
	public const int KEYCHAIN_SYNCHRONIZATION_MODE_YES = 2;
	private static Action<bool> _RecordAudioPermissionCallback; // 0x38
	private static Action<bool> _CameraPermissionCallback; // 0x40
	private static Action<bool> _LocationWhenInUsePermissionCallback; // 0x48
	private static Action<bool> _CalendarReadPermissionCallback; // 0x50
	private static Action<bool> _CalendarWritePermissionCallback; // 0x58
	private static PlatformUtility_iOS.GameCenterAuthCallback _GameCenter_AuthCallback; // 0x60
	private static Action<bool, bool, string> _GameCenter_AuthHandlers; // 0x68
	public static readonly string LOCAL_NOTIFICATION_TAG_TEMPLATE; // 0x70
	private static Action<bool, string> _onScheduledLocalNotificationDone; // 0x78
	private static Action<bool, string> _onUnscheduleLocalNotificationDone; // 0x80
	private static Action<PlatformUtility.LocalNotificationAuthorizationStatus> _onGotLocalNotifcationAuthorizationStatus; // 0x88
	private static Action<bool> _onGotLocalNotificationAuthorizationResponse; // 0x90

	// Properties
	public static string TempPath { get; }

	// Methods

	// RVA: 0x71951FC Offset: 0x71951FC VA: 0x71951FC
	public static void SetSwapLandscapeOrientationsWhenAutoRotate(bool swap) { }

	// RVA: 0x7195204 Offset: 0x7195204 VA: 0x7195204
	public static bool NeedToSwapLandscapeOrientationsWhenAutoRotate() { }

	// RVA: 0x719523C Offset: 0x719523C VA: 0x719523C
	public static void SetDynamicFontFallbackToNotDefGlyph(bool fallback) { }

	// RVA: 0x718B87C Offset: 0x718B87C VA: 0x718B87C
	public static void SetUnitySendMessageGameObjectName(string gameObjectName) { }

	// RVA: 0x719526C Offset: 0x719526C VA: 0x719526C
	public static void SetBlockNativeCallbacksAfterWillTerminate(bool enabled) { }

	// RVA: 0x718BA48 Offset: 0x718BA48 VA: 0x718BA48
	public static PlatformUtility_iOS.UserInterfaceIdom GetUserInterfaceIdom() { }

	// RVA: 0x718BAB4 Offset: 0x718BAB4 VA: 0x718BAB4
	public static PlatformUtility.OpenedWith GetOpenedWith() { }

	// RVA: 0x718BCAC Offset: 0x718BCAC VA: 0x718BCAC
	public static void ClearOpenedWith() { }

	// RVA: 0x718C0B8 Offset: 0x718C0B8 VA: 0x718C0B8
	public static bool CanReadClipboardSilently() { }

	// RVA: 0x718C144 Offset: 0x718C144 VA: 0x718C144
	public static void CopyStringToClipboard(string content) { }

	// RVA: 0x7193660 Offset: 0x7193660 VA: 0x7193660
	internal static void OnGetDeliveredNotifications(string data) { }

	// RVA: 0x718BE00 Offset: 0x718BE00 VA: 0x718BE00
	public static void GetDeliveredNotifications(Action<PlatformUtility_iOS.DeliveredNotification[]> callback) { }

	// RVA: 0x718BF60 Offset: 0x718BF60 VA: 0x718BF60
	public static bool CanOpenUrl(string url) { }

	// RVA: 0x718C1D8 Offset: 0x718C1D8 VA: 0x718C1D8
	public static string CopyStringFromClipboard() { }

	// RVA: 0x7195368 Offset: 0x7195368 VA: 0x7195368
	public static string CopyImageToClipboard(string url) { }

	// RVA: 0x7195400 Offset: 0x7195400 VA: 0x7195400
	public static void SetFileContentToClipboard(string key, string filePath) { }

	// RVA: 0x718C2B0 Offset: 0x718C2B0 VA: 0x718C2B0
	public static void SelectImageFromAlbum() { }

	// RVA: 0x718C450 Offset: 0x718C450 VA: 0x718C450
	public static void SelectVideoFromAlbum() { }

	// RVA: 0x7195498 Offset: 0x7195498 VA: 0x7195498
	public static void CopyFile(string sourceFile, string targetFile) { }

	// RVA: 0x7195528 Offset: 0x7195528 VA: 0x7195528
	public static bool ShareFile(string caption, string filePath, string uti) { }

	// RVA: 0x718C878 Offset: 0x718C878 VA: 0x718C878
	public static bool ShareImage(string caption, string filePath) { }

	// RVA: 0x718C004 Offset: 0x718C004 VA: 0x718C004
	public static string get_TempPath() { }

	// RVA: 0x71930B0 Offset: 0x71930B0 VA: 0x71930B0
	internal static void OnCopiedVideoFromPhotoLibrary(PlatformUtility_iOS.CopyFromPhotoLibraryResult result) { }

	// RVA: 0x719565C Offset: 0x719565C VA: 0x719565C
	public static bool CopyVideoFromPhotoLibrary(string localIdentifier, string filePath, Action<string, string> callback) { }

	// RVA: 0x7193368 Offset: 0x7193368 VA: 0x7193368
	internal static void OnActivityViewControllerCompleted(PlatformUtility_iOS.ActivityViewControllerResult avcResult) { }

	// RVA: 0x718C678 Offset: 0x718C678 VA: 0x718C678
	public static bool ShareText(string text, Rect rect, Action<PlatformUtility_iOS.ActivityViewControllerResult> callback) { }

	// RVA: 0x718B0F0 Offset: 0x718B0F0 VA: 0x718B0F0
	public static void ClearTempFiles() { }

	// RVA: 0x718CA8C Offset: 0x718CA8C VA: 0x718CA8C
	public static bool ShareVideo(string caption, string filePath, Rect rect, Action<PlatformUtility_iOS.ActivityViewControllerResult> callback) { }

	// RVA: 0x718CE6C Offset: 0x718CE6C VA: 0x718CE6C
	public static void NativeLog(string text) { }

	// RVA: 0x71958B4 Offset: 0x71958B4 VA: 0x71958B4
	public static string GetSystemInfo_Machine() { }

	// RVA: 0x719591C Offset: 0x719591C VA: 0x719591C
	public static string GetSystemInfo_SysName() { }

	// RVA: 0x7195984 Offset: 0x7195984 VA: 0x7195984
	public static string GetSystemInfo_Version() { }

	// RVA: 0x71959EC Offset: 0x71959EC VA: 0x71959EC
	public static string GetSystemInfo_Release() { }

	// RVA: 0x7195A54 Offset: 0x7195A54 VA: 0x7195A54
	public static bool IsSystemVersionAtLeast(int major, int minor = 0, int patch = 0) { }

	// RVA: 0x7195A8C Offset: 0x7195A8C VA: 0x7195A8C
	public static float GetScreenWidth() { }

	// RVA: 0x7195A94 Offset: 0x7195A94 VA: 0x7195A94
	public static float GetScreenHeight() { }

	// RVA: 0x7195A9C Offset: 0x7195A9C VA: 0x7195A9C
	public static void SetScreenSizeChangedCallback(Action callback) { }

	// RVA: 0x7193C54 Offset: 0x7193C54 VA: 0x7193C54
	internal static void OnScreenSizeChanged(string msg) { }

	// RVA: 0x7195B08 Offset: 0x7195B08 VA: 0x7195B08
	public static bool IsIpad() { }

	// RVA: 0x71900CC Offset: 0x71900CC VA: 0x71900CC
	public static PlatformUtility_iOS.UIEdgeInsets GetScreenSafeAreaInsets() { }

	// RVA: 0x718FF9C Offset: 0x718FF9C VA: 0x718FF9C
	public static bool HasScreenInsets() { }

	// RVA: 0x7195DC8 Offset: 0x7195DC8 VA: 0x7195DC8
	public static bool HasHorizontalScreenInsets() { }

	// RVA: 0x719600C Offset: 0x719600C VA: 0x719600C
	public static bool HasVerticalScreenInsets() { }

	// RVA: 0x718D06C Offset: 0x718D06C VA: 0x718D06C
	public static bool IsVPN() { }

	// RVA: 0x718D0FC Offset: 0x718D0FC VA: 0x718D0FC
	public static string GetNetworkType() { }

	// RVA: 0x718D230 Offset: 0x718D230 VA: 0x718D230
	public static string GetNetworkName() { }

	// RVA: 0x718D7D8 Offset: 0x718D7D8 VA: 0x718D7D8
	public static void StartMonitoringNetworks() { }

	// RVA: 0x718DB28 Offset: 0x718DB28 VA: 0x718DB28
	public static void StopMonitoringNetworks() { }

	// RVA: 0x718E268 Offset: 0x718E268 VA: 0x718E268
	public static void ToggleBatteryReport(bool shouldReport) { }

	// RVA: 0x718E2D4 Offset: 0x718E2D4 VA: 0x718E2D4
	public static float GetBatteryLevel() { }

	// RVA: 0x718ED98 Offset: 0x718ED98 VA: 0x718ED98
	public static bool IsBatteryCharging() { }

	// RVA: 0x718E5D0 Offset: 0x718E5D0 VA: 0x718E5D0
	public static int GetAppMemory() { }

	// RVA: 0x718E784 Offset: 0x718E784 VA: 0x718E784
	public static int GetAvailMemory() { }

	// RVA: 0x718E9BC Offset: 0x718E9BC VA: 0x718E9BC
	public static ulong GetPhysicalMemory() { }

	// RVA: 0x71963A8 Offset: 0x71963A8 VA: 0x71963A8
	public static long GetFreeStorageWithByte() { }

	// RVA: 0x71963B0 Offset: 0x71963B0 VA: 0x71963B0
	public static long GetTotalStorageWithByte() { }

	// RVA: 0x71963B8 Offset: 0x71963B8 VA: 0x71963B8
	public static ulong GetFreeStorage() { }

	// RVA: 0x71963D0 Offset: 0x71963D0 VA: 0x71963D0
	public static ulong GetTotalStorage() { }

	// RVA: 0x71963E8 Offset: 0x71963E8 VA: 0x71963E8
	public static void UpdateStatusBar() { }

	// RVA: 0x71963F0 Offset: 0x71963F0 VA: 0x71963F0
	public static void UpdateHomeIndicator() { }

	// RVA: 0x71963F8 Offset: 0x71963F8 VA: 0x71963F8
	public static bool IsAdvertisingTrackingEnabled() { }

	// RVA: 0x7196430 Offset: 0x7196430 VA: 0x7196430
	public static string GetIDFA() { }

	// RVA: 0x7196498 Offset: 0x7196498 VA: 0x7196498
	public static string[] GetPreferredLanguages() { }

	// RVA: 0x71965DC Offset: 0x71965DC VA: 0x71965DC
	public static PlatformUtility_iOS.IPAddr_GetIPs GetIPs(PlatformUtility_iOS.ENetworkType_GetIPs networkType, AddressFamily af) { }

	// RVA: 0x718DD24 Offset: 0x718DD24 VA: 0x718DD24
	public static bool SupportGetHostAddr() { }

	// RVA: 0x718DD40 Offset: 0x718DD40 VA: 0x718DD40
	public static PlatformUtility_iOS.GetHostAddrResult GetHostAddrSync(PlatformUtility_iOS.ENetworkType_GetIPs networkType, PlatformUtility_iOS.EIPType localIpType, PlatformUtility_iOS.EIPType remoteIpType, string host) { }

	// RVA: 0x719697C Offset: 0x719697C VA: 0x719697C
	public static PlatformUtility_iOS.NSError GetKeyChainError() { }

	// RVA: 0x7196AAC Offset: 0x7196AAC VA: 0x7196AAC
	public static string GetRandomUUID() { }

	// RVA: 0x7196B14 Offset: 0x7196B14 VA: 0x7196B14
	public static string GetKeyChainItemString(string service, string account, string access_group, int synchronizationMode) { }

	// RVA: 0x7196C94 Offset: 0x7196C94 VA: 0x7196C94
	public static bool SetKeyChainItemString(string service, string account, string value, string access_group, int synchronizationMode) { }

	// RVA: 0x7196E38 Offset: 0x7196E38 VA: 0x7196E38
	public static void DeleteKeyChainItem(string service, string account, string access_group) { }

	// RVA: 0x718CF30 Offset: 0x718CF30 VA: 0x718CF30
	public static string GetValueFromInfoPropertyList(string key) { }

	// RVA: 0x718EBF8 Offset: 0x718EBF8 VA: 0x718EBF8
	public static string GetPlatformInfo() { }

	// RVA: 0x7196FA0 Offset: 0x7196FA0 VA: 0x7196FA0
	public static bool DeterminedRecordAudioPermission() { }

	// RVA: 0x7196FD8 Offset: 0x7196FD8 VA: 0x7196FD8
	public static bool HasRecordAudioPermission() { }

	// RVA: 0x7193EB4 Offset: 0x7193EB4 VA: 0x7193EB4
	internal static void OnRequestRecordAudioPermission(bool result) { }

	// RVA: 0x7197018 Offset: 0x7197018 VA: 0x7197018
	public static void RequestRecordAudioPermission(Action<bool> callback) { }

	// RVA: 0x719708C Offset: 0x719708C VA: 0x719708C
	public static bool DeterminedCameraPermission() { }

	// RVA: 0x71970C4 Offset: 0x71970C4 VA: 0x71970C4
	public static bool HasCameraPermission() { }

	// RVA: 0x7194050 Offset: 0x7194050 VA: 0x7194050
	internal static void OnRequestCameraPermission(bool result) { }

	// RVA: 0x7197104 Offset: 0x7197104 VA: 0x7197104
	public static void RequestCameraPermission(Action<bool> callback) { }

	// RVA: 0x7197178 Offset: 0x7197178 VA: 0x7197178
	public static bool DeterminedLocationPermission() { }

	// RVA: 0x71971B0 Offset: 0x71971B0 VA: 0x71971B0
	public static bool HasLocationWhenInUsePermission() { }

	// RVA: 0x71941EC Offset: 0x71941EC VA: 0x71941EC
	internal static void OnRequestLocationWhenInUsePermission(bool result) { }

	// RVA: 0x71971F0 Offset: 0x71971F0 VA: 0x71971F0
	public static void RequestLocationWhenInUsePermission(Action<bool> callback) { }

	// RVA: 0x7197264 Offset: 0x7197264 VA: 0x7197264
	public static bool DeterminedCalendarReadPermission() { }

	// RVA: 0x719729C Offset: 0x719729C VA: 0x719729C
	public static bool HasCalendarReadPermission() { }

	// RVA: 0x7194388 Offset: 0x7194388 VA: 0x7194388
	internal static void OnRequestCalendarReadPermission(bool result) { }

	// RVA: 0x71972DC Offset: 0x71972DC VA: 0x71972DC
	public static void RequestCalendarReadPermission(Action<bool> callback) { }

	// RVA: 0x7197350 Offset: 0x7197350 VA: 0x7197350
	public static bool DeterminedCalendarWritePermission() { }

	// RVA: 0x7197388 Offset: 0x7197388 VA: 0x7197388
	public static bool HasCalendarWritePermission() { }

	// RVA: 0x7194524 Offset: 0x7194524 VA: 0x7194524
	internal static void OnRequestCalendarWritePermission(bool result) { }

	// RVA: 0x71973C8 Offset: 0x71973C8 VA: 0x71973C8
	public static void RequestCalendarWritePermission(Action<bool> callback) { }

	// RVA: 0x718BEDC Offset: 0x718BEDC VA: 0x718BEDC
	public static void GoToFFSettings() { }

	// RVA: 0x718AE4C Offset: 0x718AE4C VA: 0x718AE4C
	public static bool GetLocationServiceEnabledForDevice() { }

	// RVA: 0x719745C Offset: 0x719745C VA: 0x719745C
	public static PlatformUtility_iOS.AppTrackingAuthroizationStatus GetAppTrackingAuthorizationStatus() { }

	// RVA: 0x7197464 Offset: 0x7197464 VA: 0x7197464
	public static void GameCenter_RegisterAuthHandler(Action<bool, bool, string> authHandler) { }

	// RVA: 0x7197614 Offset: 0x7197614 VA: 0x7197614
	public static void GameCenter_UnregisterAuthHandler(Action<bool, bool, string> authHandler) { }

	[MonoPInvokeCallback]
	// RVA: 0x71950F4 Offset: 0x71950F4 VA: 0x71950F4
	private static void _OnGameCenterAuth(bool showViewController, bool hasViewController, string error) { }

	// RVA: 0x719774C Offset: 0x719774C VA: 0x719774C
	public static void GameCenter_Auth(bool showViewController) { }

	// RVA: 0x71979C4 Offset: 0x71979C4 VA: 0x71979C4
	public static bool GameCenter_IsAuthed() { }

	// RVA: 0x71979FC Offset: 0x71979FC VA: 0x71979FC
	private static string MakeTag(int type, string guid) { }

	// RVA: 0x7190A08 Offset: 0x7190A08 VA: 0x7190A08
	public static void ScheduleLocalNotification(int type, string guid, string title, string subtitle, string content, string url, long time_ms, int times, int interval_ms, Action<bool, string> done) { }

	// RVA: 0x71948FC Offset: 0x71948FC VA: 0x71948FC
	internal static void scheduledLocalNotification(string tag) { }

	// RVA: 0x7190C2C Offset: 0x7190C2C VA: 0x7190C2C
	public static void UnscheduleLocalNotification(string tag, Action<bool, string> done) { }

	// RVA: 0x7194AD4 Offset: 0x7194AD4 VA: 0x7194AD4
	internal static void unscheduledLocalNotifcation(string tag) { }

	// RVA: 0x7190E30 Offset: 0x7190E30 VA: 0x7190E30
	public static void UnscheduleAllLocalNotifications() { }

	// RVA: 0x7190E9C Offset: 0x7190E9C VA: 0x7190E9C
	public static void ClearAllNotifications() { }

	// RVA: 0x7197C04 Offset: 0x7197C04 VA: 0x7197C04
	public static void GetLocalNotificationAuthorizationStatus(Action<PlatformUtility.LocalNotificationAuthorizationStatus> callback) { }

	// RVA: 0x7197DB0 Offset: 0x7197DB0 VA: 0x7197DB0
	public static void RequestLocalNotificationAuthorization(Action<bool> callback) { }

	// RVA: 0x7194C1C Offset: 0x7194C1C VA: 0x7194C1C
	internal static void gotLocalNotificationAuthorizationStatus(string status) { }

	// RVA: 0x7194E74 Offset: 0x7194E74 VA: 0x7194E74
	internal static void gotLocalNotificationAuthorizationResponse(string granted) { }

	// RVA: 0x7197F5C Offset: 0x7197F5C VA: 0x7197F5C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class TaskBasicInfo // TypeDefIndex: 38931
{

	// Fields
	public int user_time_s; // 0x10
	public int user_time_ms; // 0x14
	public int system_time_s; // 0x18
	public int system_time_ms; // 0x1C
	public int suspend_count; // 0x20
	public ulong resident_size; // 0x28

	// Methods

	// RVA: 0x71980DC Offset: 0x71980DC VA: 0x71980DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class HostStatistics // TypeDefIndex: 38932
{

	// Fields
	public ulong page_size; // 0x10
	public uint active_count; // 0x18
	public uint inactive_count; // 0x1C
	public uint free_count; // 0x20
	public uint purgeable_count; // 0x24
	public uint reactivations; // 0x28
	public uint speculative_count; // 0x2C
	public uint wire_count; // 0x30
	public uint zero_fill_count; // 0x34
	public uint cow_faults; // 0x38
	public uint faults; // 0x3C
	public uint pageins; // 0x40
	public uint pageouts; // 0x44
	public uint hits; // 0x48
	public uint lookups; // 0x4C
	public uint purges; // 0x50

	// Methods

	// RVA: 0x71980E4 Offset: 0x71980E4 VA: 0x71980E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class UIEdgeInsets // TypeDefIndex: 38933
{

	// Fields
	public float top; // 0x10
	public float bottom; // 0x14
	public float left; // 0x18
	public float right; // 0x1C

	// Methods

	// RVA: 0x71980EC Offset: 0x71980EC VA: 0x71980EC
	private static bool Zero(float f) { }

	// RVA: 0x7195BD8 Offset: 0x7195BD8 VA: 0x7195BD8
	public bool NoInsets() { }

	// RVA: 0x7195F14 Offset: 0x7195F14 VA: 0x7195F14
	public bool NoHorizontalInsets() { }

	// RVA: 0x7196158 Offset: 0x7196158 VA: 0x7196158
	public bool NoVerticalInsets() { }

	// RVA: 0x719815C Offset: 0x719815C VA: 0x719815C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class NSError // TypeDefIndex: 38934
{

	// Fields
	public int code; // 0x10
	public string domain; // 0x18
	public string description; // 0x20
	public string debugDescription; // 0x28
	public string localizedDescription; // 0x30
	public const int CODE_MISSING_ENTITLEMENT = -34018;

	// Methods

	// RVA: 0x7198164 Offset: 0x7198164 VA: 0x7198164
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class UTI // TypeDefIndex: 38935
{

	// Fields
	public const string PUBLIC_IMAGE = "public.image";
	public const string PUBLIC_JPEG = "public.jpeg";
	public const string PUBLIC_MOVIE = "public.movie";
	public const string PUBLIC_URL = "public.url";
	public const string PUBLIC_URL_FILE = "public.file-url";
	public const string PUBLIC_TEXT_PLAIN_UTF8 = "public.utf8-plain-text";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ENetworkType_GetIPs // TypeDefIndex: 38936
{

	// Fields
	public int value__; // 0x0
	public const PlatformUtility_iOS.ENetworkType_GetIPs Wifi = 0;
	public const PlatformUtility_iOS.ENetworkType_GetIPs Cellular = 1;
	public const PlatformUtility_iOS.ENetworkType_GetIPs ALL = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EIPType // TypeDefIndex: 38937
{

	// Fields
	public int value__; // 0x0
	public const PlatformUtility_iOS.EIPType IPv4 = 0;
	public const PlatformUtility_iOS.EIPType IPv6 = 1;
	public const PlatformUtility_iOS.EIPType Both = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct IPAddr_GetIPs // TypeDefIndex: 38938
{

	// Fields
	public static readonly PlatformUtility_iOS.IPAddr_GetIPs NONE; // 0x0
	public string WifiAddr; // 0x0
	public string CellularAddr; // 0x8

	// Methods

	// RVA: 0x7198234 Offset: 0x7198234 VA: 0x7198234
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class _ // TypeDefIndex: 38939
{

	// Methods

	// RVA: 0x7195244 Offset: 0x7195244 VA: 0x7195244
	public static extern void setUnitySendMessageGameObjectName(string gameObjectName) { }

	// RVA: 0x7195270 Offset: 0x7195270 VA: 0x7195270
	public static extern void setBlockNativeCallbacksAfterWillTerminate(int enabled) { }

	// RVA: 0x7195490 Offset: 0x7195490 VA: 0x7195490
	public static extern void selectImageFromAlbum() { }

	// RVA: 0x7195494 Offset: 0x7195494 VA: 0x7195494
	public static extern void selectVideoFromAlbum() { }

	// RVA: 0x71952CC Offset: 0x71952CC VA: 0x71952CC
	public static extern void copyStringToClipboard(string content) { }

	// RVA: 0x7195334 Offset: 0x7195334 VA: 0x7195334
	public static extern string copyStringFromClipboard() { }

	// RVA: 0x71952FC Offset: 0x71952FC VA: 0x71952FC
	public static extern void getDeliveredNotifications() { }

	// RVA: 0x7195300 Offset: 0x7195300 VA: 0x7195300
	public static extern int canOpenUrl(string url) { }

	// RVA: 0x7195274 Offset: 0x7195274 VA: 0x7195274
	public static extern uint getUserInterfaceIdiom() { }

	// RVA: 0x7195278 Offset: 0x7195278 VA: 0x7195278
	public static extern string getOpenedWith() { }

	// RVA: 0x71952AC Offset: 0x71952AC VA: 0x71952AC
	public static extern void clearOpenedWith() { }

	// RVA: 0x71952B0 Offset: 0x71952B0 VA: 0x71952B0
	public static extern bool canReadClipboardSilently() { }

	// RVA: 0x71953B4 Offset: 0x71953B4 VA: 0x71953B4
	public static extern string copyImageToClipboard(string path) { }

	// RVA: 0x7195448 Offset: 0x7195448 VA: 0x7195448
	public static extern void setFileContentToClipboard(string key, string filePath) { }

	// RVA: 0x7195620 Offset: 0x7195620 VA: 0x7195620
	public static extern string getTempPath() { }

	// RVA: 0x7195770 Offset: 0x7195770 VA: 0x7195770
	public static extern bool copyVideoFromPhotoLibrary(string localId, string filePath) { }

	// RVA: 0x71954E0 Offset: 0x71954E0 VA: 0x71954E0
	public static extern void copyFile(string sourceFile, string targetFile) { }

	// RVA: 0x71955A4 Offset: 0x71955A4 VA: 0x71955A4
	public static extern bool shareFile(string caption, string path, string uti) { }

	// RVA: 0x71957D8 Offset: 0x71957D8 VA: 0x71957D8
	public static extern bool presentActivityViewController(string content, string uti, string caption, float centerX, float centerY, float width, float height) { }

	// RVA: 0x719588C Offset: 0x719588C VA: 0x719588C
	public static extern void nativeLog(string log) { }

	// RVA: 0x71958E8 Offset: 0x71958E8 VA: 0x71958E8
	public static extern string getSystemInfo_Machine() { }

	// RVA: 0x7195950 Offset: 0x7195950 VA: 0x7195950
	public static extern string getSystemInfo_SysName() { }

	// RVA: 0x7195A20 Offset: 0x7195A20 VA: 0x7195A20
	public static extern string getSystemInfo_Release() { }

	// RVA: 0x71959B8 Offset: 0x71959B8 VA: 0x71959B8
	public static extern string getSystemInfo_Version() { }

	// RVA: 0x7195A70 Offset: 0x7195A70 VA: 0x7195A70
	public static extern bool isSystemVersionAtLeast(int major, int minor, int patch) { }

	// RVA: 0x7196250 Offset: 0x7196250 VA: 0x7196250
	public static extern bool isVPN() { }

	// RVA: 0x719626C Offset: 0x719626C VA: 0x719626C
	public static extern string getCurrentRadioAccessTechnology() { }

	// RVA: 0x71962A0 Offset: 0x71962A0 VA: 0x71962A0
	public static extern string getHomeCellularServiceProviderName() { }

	// RVA: 0x71962D4 Offset: 0x71962D4 VA: 0x71962D4
	public static extern void startMonitoringNetworkReachability_HostName(string hostName) { }

	// RVA: 0x71962FC Offset: 0x71962FC VA: 0x71962FC
	public static extern void stopMonitoringNetworkReachability() { }

	// RVA: 0x719631C Offset: 0x719631C VA: 0x719631C
	public static extern float getBatteryLevel() { }

	// RVA: 0x7196320 Offset: 0x7196320 VA: 0x7196320
	public static extern bool isBatteryCharging() { }

	// RVA: 0x7196300 Offset: 0x7196300 VA: 0x7196300
	public static extern bool toggleBatteryReport(bool shouldReport) { }

	// RVA: 0x719633C Offset: 0x719633C VA: 0x719633C
	public static extern string getTaskBasicInfo() { }

	// RVA: 0x7196370 Offset: 0x7196370 VA: 0x7196370
	public static extern string getHostStatistics() { }

	// RVA: 0x71963A4 Offset: 0x71963A4 VA: 0x71963A4
	public static extern ulong getPhysicalMemory() { }

	// RVA: 0x71963AC Offset: 0x71963AC VA: 0x71963AC
	public static extern ulong getFreeStorage() { }

	// RVA: 0x71963B4 Offset: 0x71963B4 VA: 0x71963B4
	public static extern ulong getTotalStorage() { }

	// RVA: 0x71963EC Offset: 0x71963EC VA: 0x71963EC
	public static extern void updateStatusBar() { }

	// RVA: 0x71963F4 Offset: 0x71963F4 VA: 0x71963F4
	public static extern void updateHomeIndicator() { }

	// RVA: 0x7196414 Offset: 0x7196414 VA: 0x7196414
	public static extern bool isAdvertisingTrackingEnabled() { }

	// RVA: 0x7196464 Offset: 0x7196464 VA: 0x7196464
	public static extern string getIDFA() { }

	// RVA: 0x7195A90 Offset: 0x7195A90 VA: 0x7195A90
	public static extern float getScreenWidth() { }

	// RVA: 0x7195A98 Offset: 0x7195A98 VA: 0x7195A98
	public static extern float getScreenHeight() { }

	// RVA: 0x7195BA4 Offset: 0x7195BA4 VA: 0x7195BA4
	public static extern string getScreenSafeAreaInsets() { }

	// RVA: 0x71965A4 Offset: 0x71965A4 VA: 0x71965A4
	public static extern ulong getPreferredLanguages() { }

	// RVA: 0x71965A8 Offset: 0x71965A8 VA: 0x71965A8
	public static extern string getPreferredLanguageAt(ulong index) { }

	// RVA: 0x71968B0 Offset: 0x71968B0 VA: 0x71968B0
	public static extern string getIPs(int networkType, int ipType) { }

	// RVA: 0x71968E4 Offset: 0x71968E4 VA: 0x71968E4
	public static extern bool supportGetHostAddr() { }

	// RVA: 0x7196900 Offset: 0x7196900 VA: 0x7196900
	public static extern string getHostAddrSync(uint id, int networkType, int localIpType, int remoteIpType, string host) { }

	// RVA: 0x7196AE0 Offset: 0x7196AE0 VA: 0x7196AE0
	public static extern string getRandomUUID() { }

	// RVA: 0x7196A78 Offset: 0x7196A78 VA: 0x7196A78
	public static extern string getKeyChainError() { }

	// RVA: 0x7196D90 Offset: 0x7196D90 VA: 0x7196D90
	public static extern bool setKeyChainItemString(string service, string account, string password, string group, int synchronizationMode) { }

	// RVA: 0x7196BFC Offset: 0x7196BFC VA: 0x7196BFC
	public static extern string getKeyChainItemString(string service, string account, string group, int synchronizationMode) { }

	// RVA: 0x7196EA4 Offset: 0x7196EA4 VA: 0x7196EA4
	public static extern bool deleteKeyChainItem(string service, string account, string group) { }

	// RVA: 0x7196F20 Offset: 0x7196F20 VA: 0x7196F20
	public static extern string getValueFromInfoPropertyList(string key) { }

	// RVA: 0x7196F6C Offset: 0x7196F6C VA: 0x7196F6C
	public static extern string getPlatformInfo() { }

	// RVA: 0x7196FBC Offset: 0x7196FBC VA: 0x7196FBC
	public static extern bool determinedRecordAudioPermission() { }

	// RVA: 0x7196FF4 Offset: 0x7196FF4 VA: 0x7196FF4
	public static extern bool hasRecordAudioPermission() { }

	// RVA: 0x7197088 Offset: 0x7197088 VA: 0x7197088
	public static extern void requestRecordAudioPermission() { }

	// RVA: 0x71970A8 Offset: 0x71970A8 VA: 0x71970A8
	public static extern bool determinedCameraPermission() { }

	// RVA: 0x71970E0 Offset: 0x71970E0 VA: 0x71970E0
	public static extern bool hasCameraPermission() { }

	// RVA: 0x7197174 Offset: 0x7197174 VA: 0x7197174
	public static extern void requestCameraPermission() { }

	// RVA: 0x7197194 Offset: 0x7197194 VA: 0x7197194
	public static extern bool determinedLocationPermission() { }

	// RVA: 0x71971CC Offset: 0x71971CC VA: 0x71971CC
	public static extern bool hasLocationWhenInUsePermission() { }

	// RVA: 0x7197260 Offset: 0x7197260 VA: 0x7197260
	public static extern void requestLocationWhenInUsePermission() { }

	// RVA: 0x7197280 Offset: 0x7197280 VA: 0x7197280
	public static extern bool determinedCalendarReadPermission() { }

	// RVA: 0x71972B8 Offset: 0x71972B8 VA: 0x71972B8
	public static extern bool hasCalendarReadPermission() { }

	// RVA: 0x719734C Offset: 0x719734C VA: 0x719734C
	public static extern void requestCalendarReadPermission() { }

	// RVA: 0x719736C Offset: 0x719736C VA: 0x719736C
	public static extern bool determinedCalendarWritePermission() { }

	// RVA: 0x71973A4 Offset: 0x71973A4 VA: 0x71973A4
	public static extern bool hasCalendarWritePermission() { }

	// RVA: 0x7197438 Offset: 0x7197438 VA: 0x7197438
	public static extern void requestCalendarWritePermission() { }

	// RVA: 0x719743C Offset: 0x719743C VA: 0x719743C
	public static extern void goToFFSettings() { }

	// RVA: 0x7197440 Offset: 0x7197440 VA: 0x7197440
	public static extern bool getLocationServiceEnabledForDevice() { }

	// RVA: 0x7197460 Offset: 0x7197460 VA: 0x7197460
	public static extern int getAppTrackingAuthorizationStatus() { }

	// RVA: 0x7195200 Offset: 0x7195200 VA: 0x7195200
	public static extern void setSwapLandscapeOrientationsWhenAutoRotate(bool swap) { }

	// RVA: 0x7195220 Offset: 0x7195220 VA: 0x7195220
	public static extern bool needToSwapLandscapeOrientationWhenAutoRotate() { }

	// RVA: 0x71979BC Offset: 0x71979BC VA: 0x71979BC
	public static extern void gameCenter_SetAuthCallback(IntPtr funcPtr) { }

	// RVA: 0x71979C0 Offset: 0x71979C0 VA: 0x71979C0
	public static extern void gameCenter_Auth(bool showViewController) { }

	// RVA: 0x71979E0 Offset: 0x71979E0 VA: 0x71979E0
	public static extern bool gameCenter_IsAuthed() { }

	// RVA: 0x7195240 Offset: 0x7195240 VA: 0x7195240
	public static extern void SetDynamicFontFallbackToNotDefGlyph(bool fallback) { }

	// RVA: 0x7197DAC Offset: 0x7197DAC VA: 0x7197DAC
	public static extern void getLocalNotificationAuthorizationStatus() { }

	// RVA: 0x7197F58 Offset: 0x7197F58 VA: 0x7197F58
	public static extern void requestLocalNotificationAuthorization() { }

	// RVA: 0x7197AEC Offset: 0x7197AEC VA: 0x7197AEC
	public static extern void scheduleLocalNotification(int notifyt_type, string tag, string title, string subtitle, string content, string url, long time_ms, int times, int interval_ms) { }

	// RVA: 0x7197BD4 Offset: 0x7197BD4 VA: 0x7197BD4
	public static extern void unscheduleLocalNotification(string tag) { }

	// RVA: 0x7197BFC Offset: 0x7197BFC VA: 0x7197BFC
	public static extern void unscheduleAllLocalNotifications() { }

	// RVA: 0x7197C00 Offset: 0x7197C00 VA: 0x7197C00
	public static extern void clearAllNotifications() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UserInterfaceIdom // TypeDefIndex: 38940
{

	// Fields
	public int value__; // 0x0
	public const PlatformUtility_iOS.UserInterfaceIdom Unspecified = 0;
	public const PlatformUtility_iOS.UserInterfaceIdom iPhone = 1;
	public const PlatformUtility_iOS.UserInterfaceIdom iPad = 2;
	public const PlatformUtility_iOS.UserInterfaceIdom AppleTV = 3;
	public const PlatformUtility_iOS.UserInterfaceIdom CarPlay = 4;
	public const PlatformUtility_iOS.UserInterfaceIdom Mac = 5;
	public const PlatformUtility_iOS.UserInterfaceIdom Vision = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DeliveredNotification // TypeDefIndex: 38941
{

	// Fields
	public long Date; // 0x10
	public Dictionary<string, string> UserInfo; // 0x18

	// Methods

	// RVA: 0x71952F4 Offset: 0x71952F4 VA: 0x71952F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class CopyFromPhotoLibraryResult // TypeDefIndex: 38942
{

	// Fields
	public string Path; // 0x10
	public string Error; // 0x18

	// Methods

	// RVA: 0x7198238 Offset: 0x7198238 VA: 0x7198238
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ActivityViewControllerResult // TypeDefIndex: 38943
{

	// Fields
	public string Content; // 0x10
	public bool Completed; // 0x18
	public string ActivityType; // 0x20
	public string Error; // 0x28

	// Methods

	// RVA: 0x7198240 Offset: 0x7198240 VA: 0x7198240
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class HostAddr // TypeDefIndex: 38944
{

	// Fields
	public uint id; // 0x10
	public PlatformUtility_iOS.ENetworkType_GetIPs networkType; // 0x14
	public PlatformUtility_iOS.EIPType localIpType; // 0x18
	public PlatformUtility_iOS.EIPType remoteIpType; // 0x1C
	public string host; // 0x20
	public string resultHost; // 0x28
	public string resultAddr; // 0x30

	// Methods

	// RVA: 0x7198248 Offset: 0x7198248 VA: 0x7198248
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class GetHostAddrResult // TypeDefIndex: 38945
{

	// Fields
	public PlatformUtility_iOS.HostAddr[] results; // 0x10

	// Methods

	// RVA: 0x7198250 Offset: 0x7198250 VA: 0x7198250
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AppTrackingAuthroizationStatus // TypeDefIndex: 38946
{

	// Fields
	public int value__; // 0x0
	public const PlatformUtility_iOS.AppTrackingAuthroizationStatus NotDetermined = 0;
	public const PlatformUtility_iOS.AppTrackingAuthroizationStatus Restricted = 1;
	public const PlatformUtility_iOS.AppTrackingAuthroizationStatus Denied = 2;
	public const PlatformUtility_iOS.AppTrackingAuthroizationStatus Authorized = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class GameCenterAuthCallback : MulticastDelegate // TypeDefIndex: 38947
{

	// Methods

	// RVA: 0x7197918 Offset: 0x7197918 VA: 0x7197918
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7198328 Offset: 0x7198328 VA: 0x7198328 Slot: 13
	public virtual void Invoke(bool showViewController, bool hasViewController, string error);

	// RVA: 0x719833C Offset: 0x719833C VA: 0x719833C Slot: 14
	public virtual IAsyncResult BeginInvoke(bool showViewController, bool hasViewController, string error, AsyncCallback callback, object object);

	// RVA: 0x7198410 Offset: 0x7198410 VA: 0x7198410 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38948
{

	// Fields
	public static readonly PlatformUtility_iOS.<>c <>9; // 0x0
	public static Action <>9__56_0; // 0x8

	// Methods

	// RVA: 0x719841C Offset: 0x719841C VA: 0x719841C
	private static void .cctor() { }

	// RVA: 0x7198480 Offset: 0x7198480 VA: 0x7198480
	public void .ctor() { }

	// RVA: 0x7198488 Offset: 0x7198488 VA: 0x7198488
	internal void <OnScreenSizeChanged>b__56_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_0 // TypeDefIndex: 38949
{

	// Fields
	public bool result; // 0x10

	// Methods

	// RVA: 0x7197010 Offset: 0x7197010 VA: 0x7197010
	public void .ctor() { }

	// RVA: 0x7198538 Offset: 0x7198538 VA: 0x7198538
	internal void <OnRequestRecordAudioPermission>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass108_0 // TypeDefIndex: 38950
{

	// Fields
	public bool result; // 0x10

	// Methods

	// RVA: 0x71970FC Offset: 0x71970FC VA: 0x71970FC
	public void .ctor() { }

	// RVA: 0x71985FC Offset: 0x71985FC VA: 0x71985FC
	internal void <OnRequestCameraPermission>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass113_0 // TypeDefIndex: 38951
{

	// Fields
	public bool result; // 0x10

	// Methods

	// RVA: 0x71971E8 Offset: 0x71971E8 VA: 0x71971E8
	public void .ctor() { }

	// RVA: 0x71986C0 Offset: 0x71986C0 VA: 0x71986C0
	internal void <OnRequestLocationWhenInUsePermission>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass118_0 // TypeDefIndex: 38952
{

	// Fields
	public bool result; // 0x10

	// Methods

	// RVA: 0x71972D4 Offset: 0x71972D4 VA: 0x71972D4
	public void .ctor() { }

	// RVA: 0x7198784 Offset: 0x7198784 VA: 0x7198784
	internal void <OnRequestCalendarReadPermission>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 38953
{

	// Fields
	public bool result; // 0x10

	// Methods

	// RVA: 0x71973C0 Offset: 0x71973C0 VA: 0x71973C0
	public void .ctor() { }

	// RVA: 0x7198848 Offset: 0x7198848 VA: 0x7198848
	internal void <OnRequestCalendarWritePermission>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 38954
{

	// Fields
	public bool showViewController; // 0x10
	public bool hasViewController; // 0x11
	public string error; // 0x18

	// Methods

	// RVA: 0x7197744 Offset: 0x7197744 VA: 0x7197744
	public void .ctor() { }

	// RVA: 0x719890C Offset: 0x719890C VA: 0x719890C
	internal void <_OnGameCenterAuth>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 38955
{

	// Fields
	public PlatformUtility_iOS.CopyFromPhotoLibraryResult result; // 0x10

	// Methods

	// RVA: 0x7195654 Offset: 0x7195654 VA: 0x7195654
	public void .ctor() { }

	// RVA: 0x71989D8 Offset: 0x71989D8 VA: 0x71989D8
	internal void <OnCopiedVideoFromPhotoLibrary>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 38956
{

	// Fields
	public PlatformUtility_iOS.ActivityViewControllerResult avcResult; // 0x10

	// Methods

	// RVA: 0x71957D0 Offset: 0x71957D0 VA: 0x71957D0
	public void .ctor() { }

	// RVA: 0x7198D20 Offset: 0x7198D20 VA: 0x7198D20
	internal void <OnActivityViewControllerCompleted>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 38957
{

	// Fields
	public string filePath; // 0x10
	public Action<PlatformUtility_iOS.ActivityViewControllerResult> callback; // 0x18
	public string caption; // 0x20
	public Rect rect; // 0x28
	public Action<PlatformUtility_iOS.ActivityViewControllerResult> <>9__1; // 0x38

	// Methods

	// RVA: 0x7195884 Offset: 0x7195884 VA: 0x7195884
	public void .ctor() { }

	// RVA: 0x71990A8 Offset: 0x71990A8 VA: 0x71990A8
	internal void <ShareVideo>b__0(string actualFilePath, string error) { }

	// RVA: 0x719939C Offset: 0x719939C VA: 0x719939C
	internal void <ShareVideo>b__1(PlatformUtility_iOS.ActivityViewControllerResult result) { }
}
