// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class PlatformUtility // TypeDefIndex: 38929
{

	// Fields
	private static PlatformUtility.LogCallback OnLog; // 0x0
	private static PlatformUtility.LogCallback OnLogError; // 0x8
	private static PlatformUtility.UserInterfaceIdiom _UserInterfaceIdiom; // 0x10
	public static bool LogClipboard; // 0x14
	internal static Action<string> _SelectImageFromAlbumCallback; // 0x18
	internal static Action<string> _SelectVideoFromAlbumCallback; // 0x20
	private static PlatformUtility.NetworkCallbackStatus _Before; // 0x28
	private static PlatformUtility.NetworkCallbackStatus _After; // 0x30
	internal static List<PlatformUtility.NetworkCallbackHolder> _NetworkCallbacks; // 0x38
	public static PlatformUtility.BatteryChargingChangedCallback OnBatteryChargingChanged; // 0x40
	public static PlatformUtility.BatteryLevelChangedCallback OnBatteryLevelChanged; // 0x48
	[CompilerGenerated]
	private static bool <OptimizePInvokePerf>k__BackingField; // 0x50
	[CompilerGenerated]
	private static bool <CacheTotalMemory>k__BackingField; // 0x51
	private static int _TotalMemory; // 0x54
	private static int _CachedSystemPhysicalMemory; // 0x58
	private static Action _OnTakenScreenshot; // 0x60
	public static bool StripURIOnTakenScreenshot; // 0x68
	private static Dictionary<string, Func<string, bool>> _TakenScreenshotFilters; // 0x70
	private static HashSet<PlatformUtility.TakenSreenshotMaskToken> _TakenScreenshotMaskTokens; // 0x78

	// Properties
	public static string VersionCode { get; }
	public static bool IsBuiltForMobileOnStandalone { get; }
	public static bool IsRunningMobileOnStandalone { get; }
	public static bool OptimizePInvokePerf { get; set; }
	public static bool CacheTotalMemory { get; set; }

	// Methods

	// RVA: 0x718ADBC Offset: 0x718ADBC VA: 0x718ADBC
	public static bool CanGetLocationServiceEnabledForDevice() { }

	// RVA: 0x718ADC4 Offset: 0x718ADC4 VA: 0x718ADC4
	public static bool CanGotoLocationServiceSettingForDevice() { }

	// RVA: 0x718ADCC Offset: 0x718ADCC VA: 0x718ADCC
	public static bool GetLocationServiceEnabledForDevice() { }

	// RVA: 0x718AE68 Offset: 0x718AE68 VA: 0x718AE68
	public static bool GotoLocationServiceSettingForDevice() { }

	// RVA: 0x718AE70 Offset: 0x718AE70 VA: 0x718AE70
	public static void Init(PlatformUtility.PlatformUtilityOption option) { }

	// RVA: 0x718B2CC Offset: 0x718B2CC VA: 0x718B2CC
	public static void SetLogCallbacks(PlatformUtility.LogCallback onLog, PlatformUtility.LogCallback onLogError) { }

	// RVA: 0x718B350 Offset: 0x718B350 VA: 0x718B350
	internal static void LogFormat(string format, object[] parameters) { }

	// RVA: 0x718B43C Offset: 0x718B43C VA: 0x718B43C
	internal static void Log(string log) { }

	// RVA: 0x718B500 Offset: 0x718B500 VA: 0x718B500
	internal static string ToJSON(Dictionary<string, string> dict) { }

	// RVA: 0x718B748 Offset: 0x718B748 VA: 0x718B748
	internal static void LogError(string logError) { }

	// RVA: 0x718B80C Offset: 0x718B80C VA: 0x718B80C
	public static void SetUnitySendMessageGameObjectName(string gameObjectName) { }

	// RVA: 0x718B8A4 Offset: 0x718B8A4 VA: 0x718B8A4
	public static PlatformUtility.UserInterfaceIdiom GetUserInterfaceIdiom() { }

	// RVA: 0x718BA4C Offset: 0x718BA4C VA: 0x718BA4C
	public static PlatformUtility.OpenedWith GetOpenedWith() { }

	// RVA: 0x718BC44 Offset: 0x718BC44 VA: 0x718BC44
	public static void ClearOpenedWith() { }

	// RVA: 0x718BCB0 Offset: 0x718BCB0 VA: 0x718BCB0
	public static void GetDeliveredNotifications(Action<PlatformUtility.DeliveredNotification[]> onGetDeliveredNotifications) { }

	// RVA: 0x718BE70 Offset: 0x718BE70 VA: 0x718BE70
	public static void SetCanHandleLowMemory(bool canHandle) { }

	// RVA: 0x718BE74 Offset: 0x718BE74 VA: 0x718BE74
	public static void GotoOpSysAppSettings() { }

	// RVA: 0x718BEE0 Offset: 0x718BEE0 VA: 0x718BEE0
	public static bool CanOpenUrl(string url) { }

	// RVA: 0x718BF98 Offset: 0x718BF98 VA: 0x718BF98
	public static string GetTempCachePath() { }

	// RVA: 0x718C038 Offset: 0x718C038 VA: 0x718C038
	public static bool CanReadClipboardSilently() { }

	// RVA: 0x718C0D4 Offset: 0x718C0D4 VA: 0x718C0D4
	public static void CopyStringToClipboard(string content) { }

	// RVA: 0x718C16C Offset: 0x718C16C VA: 0x718C16C
	public static string CopyStringFromClipboard() { }

	// RVA: 0x718C20C Offset: 0x718C20C VA: 0x718C20C
	public static void SelectImageFromAlbum(Action<string> callback, bool legacy = false) { }

	// RVA: 0x718C2B4 Offset: 0x718C2B4 VA: 0x718C2B4
	internal static void OnSelectedImageFromAlbum(string path) { }

	// RVA: 0x718C3AC Offset: 0x718C3AC VA: 0x718C3AC
	public static void SelectVideoFromAlbum(Action<string> callback) { }

	// RVA: 0x718C454 Offset: 0x718C454 VA: 0x718C454
	internal static void OnSelectedVideoFromAlbum(string path) { }

	// RVA: 0x718C54C Offset: 0x718C54C VA: 0x718C54C
	public static void SendText(string caption, string text, Rect rect, Action<string, PlatformUtility.SendContentResult> callback) { }

	// RVA: 0x718C7EC Offset: 0x718C7EC VA: 0x718C7EC
	public static bool SendImage(string text, string filePath) { }

	// RVA: 0x718C928 Offset: 0x718C928 VA: 0x718C928
	public static bool SendVideo(string caption, string filePath, Rect rect, Action<string, PlatformUtility.SendContentResult> callback) { }

	// RVA: 0x718CDFC Offset: 0x718CDFC VA: 0x718CDFC
	public static void NativeLog(string text) { }

	// RVA: 0x718CE94 Offset: 0x718CE94 VA: 0x718CE94
	public static string get_VersionCode() { }

	// RVA: 0x718CF7C Offset: 0x718CF7C VA: 0x718CF7C
	public static uint IsVulkanSupported() { }

	// RVA: 0x718CFEC Offset: 0x718CFEC VA: 0x718CFEC
	public static bool IsVPN() { }

	// RVA: 0x718D088 Offset: 0x718D088 VA: 0x718D088
	public static string GetNetworkType() { }

	// RVA: 0x718D1B8 Offset: 0x718D1B8 VA: 0x718D1B8
	public static string GetNetworkName() { }

	// RVA: 0x718D264 Offset: 0x718D264 VA: 0x718D264
	internal static void TriggerNetworkCallback(int vpn, int wifi, int cellular) { }

	// RVA: 0x718D35C Offset: 0x718D35C VA: 0x718D35C
	public static void StartMonitoringNetworks(PlatformUtility.INetworkCallback callback) { }

	// RVA: 0x718D844 Offset: 0x718D844 VA: 0x718D844
	public static void StopMonitoringNetworks(PlatformUtility.INetworkCallback callback) { }

	// RVA: 0x718DB2C Offset: 0x718DB2C VA: 0x718DB2C
	public static PlatformUtility.ResolveDNSResult ResolveDNS(PlatformUtility.NetworkInterface networkInterface, string host) { }

	// RVA: 0x718DBB8 Offset: 0x718DBB8 VA: 0x718DBB8
	private static PlatformUtility.ResolveDNSResult _ResolveDNS_iOS(PlatformUtility.NetworkInterface networkInterface, string host) { }

	// RVA: 0x718E1E8 Offset: 0x718E1E8 VA: 0x718E1E8
	public static void ToggleBatteryReport(bool shouldReport) { }

	// RVA: 0x718E26C Offset: 0x718E26C VA: 0x718E26C
	public static float GetBatteryLevel() { }

	// RVA: 0x718E2D8 Offset: 0x718E2D8 VA: 0x718E2D8
	public static bool get_IsBuiltForMobileOnStandalone() { }

	// RVA: 0x718E2E0 Offset: 0x718E2E0 VA: 0x718E2E0
	public static bool get_IsRunningMobileOnStandalone() { }

	// RVA: 0x718E350 Offset: 0x718E350 VA: 0x718E350
	public static bool IsOplusDevice() { }

	[CompilerGenerated]
	// RVA: 0x718E358 Offset: 0x718E358 VA: 0x718E358
	public static bool get_OptimizePInvokePerf() { }

	[CompilerGenerated]
	// RVA: 0x718E3D4 Offset: 0x718E3D4 VA: 0x718E3D4
	public static void set_OptimizePInvokePerf(bool value) { }

	[CompilerGenerated]
	// RVA: 0x718E460 Offset: 0x718E460 VA: 0x718E460
	public static bool get_CacheTotalMemory() { }

	[CompilerGenerated]
	// RVA: 0x718E4DC Offset: 0x718E4DC VA: 0x718E4DC
	public static void set_CacheTotalMemory(bool value) { }

	// RVA: 0x718E568 Offset: 0x718E568 VA: 0x718E568
	public static int GetAppMemory() { }

	// RVA: 0x7185F60 Offset: 0x7185F60 VA: 0x7185F60
	public static int GetAvailMemory() { }

	// RVA: 0x718E944 Offset: 0x718E944 VA: 0x718E944
	public static int GetTotalMemory() { }

	// RVA: 0x718E9C0 Offset: 0x718E9C0 VA: 0x718E9C0
	public static int GetSystemPhysicalMemory() { }

	// RVA: 0x718EB8C Offset: 0x718EB8C VA: 0x718EB8C
	public static string GetPlatformInfo() { }

	// RVA: 0x718EC2C Offset: 0x718EC2C VA: 0x718EC2C
	public static bool IsTotalMemoryAboveThreshold(float number_gigabytes) { }

	// RVA: 0x718ED10 Offset: 0x718ED10 VA: 0x718ED10
	public static int GetLowMemoryThreshold() { }

	// RVA: 0x718ED18 Offset: 0x718ED18 VA: 0x718ED18
	public static bool IsBatteryCharging() { }

	// RVA: 0x718EDB4 Offset: 0x718EDB4 VA: 0x718EDB4
	public static float GetWifiSignalLevel() { }

	// RVA: 0x718EDBC Offset: 0x718EDBC VA: 0x718EDBC
	public static int IntPtrBytes() { }

	// RVA: 0x718EDC4 Offset: 0x718EDC4 VA: 0x718EDC4
	public static bool Is32BitsProcess() { }

	// RVA: 0x718EE24 Offset: 0x718EE24 VA: 0x718EE24
	public static bool Is64BitsProcess() { }

	// RVA: 0x718EE84 Offset: 0x718EE84 VA: 0x718EE84
	public static bool SupportInAppReview() { }

	// RVA: 0x718EE8C Offset: 0x718EE8C VA: 0x718EE8C
	public static bool DoInAppReview(Action<bool> callback) { }

	// RVA: 0x718EE94 Offset: 0x718EE94 VA: 0x718EE94
	public static void RegisterTakenScreenshotCallback(Action action) { }

	// RVA: 0x718EFD8 Offset: 0x718EFD8 VA: 0x718EFD8
	public static void UnregisterTakenScreenshotCallback(Action action) { }

	// RVA: 0x718F0BC Offset: 0x718F0BC VA: 0x718F0BC
	public static void RegisterTakenScreenshotFilter(string name, Func<string, bool> filterFunc) { }

	// RVA: 0x718F354 Offset: 0x718F354 VA: 0x718F354
	public static void UnregisterTakenScreenshotFilter(string name) { }

	// RVA: 0x718F514 Offset: 0x718F514 VA: 0x718F514
	internal static void OnTakenScreenshot(string clue) { }

	// RVA: 0x718FEDC Offset: 0x718FEDC VA: 0x718FEDC
	public static bool HasDisplayCutout() { }

	// RVA: 0x7190014 Offset: 0x7190014 VA: 0x7190014
	public static PlatformUtility.DisplayCutout GetDisplayCutout() { }

	// RVA: 0x71901C4 Offset: 0x71901C4 VA: 0x71901C4
	public static void SetLocalNtfLog(bool log) { }

	// RVA: 0x71901C8 Offset: 0x71901C8 VA: 0x71901C8
	public static bool SupportsLocalNotification() { }

	// RVA: 0x7190280 Offset: 0x7190280 VA: 0x7190280
	public static void InitLocalNotification() { }

	// RVA: 0x7190284 Offset: 0x7190284 VA: 0x7190284
	public static bool ShouldSetupLocalNotificationChannels() { }

	// RVA: 0x719028C Offset: 0x719028C VA: 0x719028C
	public static bool HasLocalNotificationChannels() { }

	// RVA: 0x7190294 Offset: 0x7190294 VA: 0x7190294
	public static void SetupLocalNotificationChannel(string channel_id, string channel_name, string channel_description, PlatformUtility.LocalNotificationImportance importance) { }

	// RVA: 0x7190298 Offset: 0x7190298 VA: 0x7190298
	public static void ScheduleLocalNtf(PlatformUtility.NtfParams param, Action<bool, string> done) { }

	// RVA: 0x71907C8 Offset: 0x71907C8 VA: 0x71907C8
	private static void ScheduleLocalNotification(int type, string guid, string channel_id, string title, string content, string url, long time_utc_ms, int times, int interval_ms, Action<bool, string> done) { }

	// RVA: 0x7190B4C Offset: 0x7190B4C VA: 0x7190B4C
	public static void UnscheduleLocalNotification(int type, string guid, Action<bool, string> done) { }

	// RVA: 0x71908EC Offset: 0x71908EC VA: 0x71908EC
	private static void ScheduleLocalNotification(int type, string channel_id, string title, string content, string url, long time_ms, int times, int interval_ms, Action<bool, string> done) { }

	// RVA: 0x7190CB4 Offset: 0x7190CB4 VA: 0x7190CB4
	public static void UnscheduleLocalNotification(int type, Action<bool, string> done) { }

	// RVA: 0x7190DC8 Offset: 0x7190DC8 VA: 0x7190DC8
	public static void UnscheduleAllLocalNotifications() { }

	// RVA: 0x7190E34 Offset: 0x7190E34 VA: 0x7190E34
	public static void ClearAllNotifications() { }

	// RVA: 0x7190EA0 Offset: 0x7190EA0 VA: 0x7190EA0
	public static void SetupTimeoutSettings(PlatformUtility.LocalNtfTimeoutSettings settings) { }

	// RVA: 0x7190EA4 Offset: 0x7190EA4 VA: 0x7190EA4
	public static PlatformUtility.LocalNtfDelayRecords GetLocalNtfDelayRecords() { }

	// RVA: 0x7190EAC Offset: 0x7190EAC VA: 0x7190EAC
	public static void ClearLocalNtfDelayRecords() { }

	// RVA: 0x7190EB0 Offset: 0x7190EB0 VA: 0x7190EB0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class LogCallback : MulticastDelegate // TypeDefIndex: 38897
{

	// Methods

	// RVA: 0x7191148 Offset: 0x7191148 VA: 0x7191148
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x71911FC Offset: 0x71911FC VA: 0x71911FC Slot: 13
	public virtual void Invoke(string log);

	// RVA: 0x7191210 Offset: 0x7191210 VA: 0x7191210 Slot: 14
	public virtual IAsyncResult BeginInvoke(string log, AsyncCallback callback, object object);

	// RVA: 0x7191260 Offset: 0x7191260 VA: 0x7191260 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlatformUtilityOption // TypeDefIndex: 38898
{

	// Methods

	// RVA: 0x719126C Offset: 0x719126C VA: 0x719126C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UserInterfaceIdiom // TypeDefIndex: 38899
{

	// Fields
	public int value__; // 0x0
	public const PlatformUtility.UserInterfaceIdiom Unknown = -1;
	public const PlatformUtility.UserInterfaceIdiom Unspecified = 0;
	public const PlatformUtility.UserInterfaceIdiom Phone = 1;
	public const PlatformUtility.UserInterfaceIdiom Pad = 2;
	public const PlatformUtility.UserInterfaceIdiom TV = 3;
	public const PlatformUtility.UserInterfaceIdiom Car = 4;
	public const PlatformUtility.UserInterfaceIdiom Computer = 5;
	public const PlatformUtility.UserInterfaceIdiom HMD = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OpenedWith // TypeDefIndex: 38900
{

	// Fields
	public Dictionary<string, string> Params; // 0x10
	public string Url; // 0x18
	public string WebUrl; // 0x20
	public string DeferredDeepLink; // 0x28
	public int NotifyType; // 0x30

	// Properties
	public bool HasParams { get; }
	public bool HasUrl { get; }
	public bool HasWebUrl { get; }
	public bool HasNotifyType { get; }

	// Methods

	// RVA: 0x7191274 Offset: 0x7191274 VA: 0x7191274
	public bool get_HasParams() { }

	// RVA: 0x71912D0 Offset: 0x71912D0 VA: 0x71912D0
	public bool get_HasUrl() { }

	// RVA: 0x71912F0 Offset: 0x71912F0 VA: 0x71912F0
	public bool get_HasWebUrl() { }

	// RVA: 0x7191310 Offset: 0x7191310 VA: 0x7191310
	public bool get_HasNotifyType() { }

	// RVA: 0x7191320 Offset: 0x7191320 VA: 0x7191320
	public static bool HasValue(PlatformUtility.OpenedWith ow) { }

	// RVA: 0x71913B0 Offset: 0x71913B0 VA: 0x71913B0
	public void FromJson(string json) { }

	// RVA: 0x7191788 Offset: 0x7191788 VA: 0x7191788
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DeliveredNotification // TypeDefIndex: 38901
{

	// Fields
	public long RecvTime; // 0x10
	public Dictionary<string, string> Data; // 0x18
	private static readonly DateTime EPOCH_UTC; // 0x0

	// Methods

	// RVA: 0x7191790 Offset: 0x7191790 VA: 0x7191790
	private void .ctor() { }

	// RVA: 0x7191798 Offset: 0x7191798 VA: 0x7191798
	public static PlatformUtility.DeliveredNotification _() { }

	// RVA: 0x71917F0 Offset: 0x71917F0 VA: 0x71917F0
	public static PlatformUtility.DeliveredNotification _(Dictionary<string, string> data) { }

	// RVA: 0x7191928 Offset: 0x7191928 VA: 0x7191928
	public static PlatformUtility.DeliveredNotification _(PlatformUtility_iOS.DeliveredNotification ntf) { }

	// RVA: 0x71919B8 Offset: 0x71919B8 VA: 0x71919B8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SendContentResult // TypeDefIndex: 38902
{

	// Fields
	public bool Completed; // 0x10
	public string SendTarget; // 0x18
	public string Error; // 0x20

	// Methods

	// RVA: 0x7191A38 Offset: 0x7191A38 VA: 0x7191A38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class NetworkType // TypeDefIndex: 38903
{

	// Fields
	public const string UNKNOWN = "Unknown";
	public const string WIFI = "WIFI";
	public const string CELLULAR = "Cellular";
	public const string CELLULAR_2G = "2G";
	public const string CELLULAR_3G = "3G";
	public const string CELLULAR_4G = "4G";
	public const string CELLULAR_5G = "5G";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NetworkCallbackStatus // TypeDefIndex: 38904
{

	// Fields
	[CompilerGenerated]
	private bool <WIFI>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <Cellular>k__BackingField; // 0x11
	[CompilerGenerated]
	private bool <VPN>k__BackingField; // 0x12

	// Properties
	public bool WIFI { get; set; }
	public bool Cellular { get; set; }
	public bool VPN { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7191A40 Offset: 0x7191A40 VA: 0x7191A40
	public bool get_WIFI() { }

	[CompilerGenerated]
	// RVA: 0x7191A48 Offset: 0x7191A48 VA: 0x7191A48
	internal void set_WIFI(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7191A50 Offset: 0x7191A50 VA: 0x7191A50
	public bool get_Cellular() { }

	[CompilerGenerated]
	// RVA: 0x7191A58 Offset: 0x7191A58 VA: 0x7191A58
	internal void set_Cellular(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7191A60 Offset: 0x7191A60 VA: 0x7191A60
	public bool get_VPN() { }

	[CompilerGenerated]
	// RVA: 0x7191A68 Offset: 0x7191A68 VA: 0x7191A68
	internal void set_VPN(bool value) { }

	// RVA: 0x719108C Offset: 0x719108C VA: 0x719108C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface INetworkCallback // TypeDefIndex: 38905
{

	// Methods

	//  Slot: 0
	public abstract void OnNetworkCallback(PlatformUtility.NetworkCallbackStatus before, PlatformUtility.NetworkCallbackStatus after);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal class NetworkCallbackHolder // TypeDefIndex: 38906
{

	// Fields
	[CompilerGenerated]
	private PlatformUtility.INetworkCallback <Callback>k__BackingField; // 0x10
	internal bool Monitor; // 0x18

	// Properties
	public PlatformUtility.INetworkCallback Callback { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7191A70 Offset: 0x7191A70 VA: 0x7191A70
	public PlatformUtility.INetworkCallback get_Callback() { }

	[CompilerGenerated]
	// RVA: 0x7191A78 Offset: 0x7191A78 VA: 0x7191A78
	private void set_Callback(PlatformUtility.INetworkCallback value) { }

	// RVA: 0x718D7A4 Offset: 0x718D7A4 VA: 0x718D7A4
	public void .ctor(PlatformUtility.INetworkCallback callback) { }

	// RVA: 0x7191A80 Offset: 0x7191A80 VA: 0x7191A80
	internal bool Holding(PlatformUtility.INetworkCallback callback) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NetworkInterface // TypeDefIndex: 38907
{

	// Fields
	public int value__; // 0x0
	public const PlatformUtility.NetworkInterface None = -1;
	public const PlatformUtility.NetworkInterface WIFI = 0;
	public const PlatformUtility.NetworkInterface Cellular = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ResolveDNSResult // TypeDefIndex: 38908
{

	// Fields
	public PlatformUtility.NetworkInterface NetworkInterface; // 0x10
	public string Host; // 0x18
	[CompilerGenerated]
	private List<string> <IPv4>k__BackingField; // 0x20
	[CompilerGenerated]
	private List<string> <IPv6>k__BackingField; // 0x28

	// Properties
	public List<string> IPv4 { get; set; }
	public List<string> IPv6 { get; set; }

	// Methods

	// RVA: 0x718E004 Offset: 0x718E004 VA: 0x718E004
	public void .ctor(PlatformUtility.NetworkInterface networkInterface, string host) { }

	[CompilerGenerated]
	// RVA: 0x7191A90 Offset: 0x7191A90 VA: 0x7191A90
	public List<string> get_IPv4() { }

	[CompilerGenerated]
	// RVA: 0x7191A98 Offset: 0x7191A98 VA: 0x7191A98
	private void set_IPv4(List<string> value) { }

	[CompilerGenerated]
	// RVA: 0x7191AA0 Offset: 0x7191AA0 VA: 0x7191AA0
	public List<string> get_IPv6() { }

	[CompilerGenerated]
	// RVA: 0x7191AA8 Offset: 0x7191AA8 VA: 0x7191AA8
	private void set_IPv6(List<string> value) { }

	// RVA: 0x718E0D8 Offset: 0x718E0D8 VA: 0x718E0D8
	public void Add(string ip) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BatteryChargingChangedCallback : MulticastDelegate // TypeDefIndex: 38909
{

	// Methods

	// RVA: 0x7191B20 Offset: 0x7191B20 VA: 0x7191B20
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7191BC4 Offset: 0x7191BC4 VA: 0x7191BC4 Slot: 13
	public virtual void Invoke(bool charging);

	// RVA: 0x7191BD8 Offset: 0x7191BD8 VA: 0x7191BD8 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool charging, AsyncCallback callback, object object);

	// RVA: 0x7191C94 Offset: 0x7191C94 VA: 0x7191C94 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BatteryLevelChangedCallback : MulticastDelegate // TypeDefIndex: 38910
{

	// Methods

	// RVA: 0x7191D08 Offset: 0x7191D08 VA: 0x7191D08
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7191DAC Offset: 0x7191DAC VA: 0x7191DAC Slot: 13
	public virtual void Invoke(float level);

	// RVA: 0x7191DC0 Offset: 0x7191DC0 VA: 0x7191DC0 Slot: 14
	public virtual IAsyncResult BeginInvoke(float level, AsyncCallback callback, object object);

	// RVA: 0x7191E7C Offset: 0x7191E7C VA: 0x7191E7C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TakenSreenshotMaskToken : IDisposable // TypeDefIndex: 38911
{

	// Fields
	[CompilerGenerated]
	private string <Reason>k__BackingField; // 0x10
	[CompilerGenerated]
	private string[] <MaskForClues>k__BackingField; // 0x18

	// Properties
	public string Reason { get; set; }
	public string[] MaskForClues { get; set; }

	// Methods

	// RVA: 0x7191E88 Offset: 0x7191E88 VA: 0x7191E88
	public static PlatformUtility.TakenSreenshotMaskToken Create(string reason, string[] maskForClues) { }

	[CompilerGenerated]
	// RVA: 0x7192090 Offset: 0x7192090 VA: 0x7192090
	public string get_Reason() { }

	[CompilerGenerated]
	// RVA: 0x7192098 Offset: 0x7192098 VA: 0x7192098
	private void set_Reason(string value) { }

	[CompilerGenerated]
	// RVA: 0x71920A0 Offset: 0x71920A0 VA: 0x71920A0
	public string[] get_MaskForClues() { }

	[CompilerGenerated]
	// RVA: 0x71920A8 Offset: 0x71920A8 VA: 0x71920A8
	private void set_MaskForClues(string[] value) { }

	// RVA: 0x7191EF4 Offset: 0x7191EF4 VA: 0x7191EF4
	private void .ctor(string reason, string[] maskForClues) { }

	// RVA: 0x71920B0 Offset: 0x71920B0 VA: 0x71920B0 Slot: 4
	public void Dispose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DisplayCutout // TypeDefIndex: 38912
{

	// Fields
	public float top; // 0x10
	public float bottom; // 0x14
	public float left; // 0x18
	public float right; // 0x1C

	// Methods

	// RVA: 0x71901BC Offset: 0x71901BC VA: 0x71901BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LocalNotificationImportance // TypeDefIndex: 38913
{

	// Fields
	public int value__; // 0x0
	public const PlatformUtility.LocalNotificationImportance Unspecified = -1000;
	public const PlatformUtility.LocalNotificationImportance None = 0;
	public const PlatformUtility.LocalNotificationImportance Min = 1;
	public const PlatformUtility.LocalNotificationImportance Low = 2;
	public const PlatformUtility.LocalNotificationImportance Default = 3;
	public const PlatformUtility.LocalNotificationImportance High = 4;
	public const PlatformUtility.LocalNotificationImportance Max = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LocalNotificationAuthorizationStatus // TypeDefIndex: 38914
{

	// Fields
	public int value__; // 0x0
	public const PlatformUtility.LocalNotificationAuthorizationStatus NotDetermined = 0;
	public const PlatformUtility.LocalNotificationAuthorizationStatus Denied = 1;
	public const PlatformUtility.LocalNotificationAuthorizationStatus Authorized = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NtfParams // TypeDefIndex: 38915
{

	// Fields
	public int Type; // 0x10
	public string GUID; // 0x18
	public string Channel; // 0x20
	public string Title; // 0x28
	public string Content; // 0x30
	public string DeepLinkUrl; // 0x38
	public long Time_UTC_MS; // 0x40
	public int TotalTimes; // 0x48
	public int Interval_MS; // 0x4C

	// Methods

	// RVA: 0x7192210 Offset: 0x7192210 VA: 0x7192210
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LocalNtfTimeoutSettings // TypeDefIndex: 38916
{

	// Fields
	public Dictionary<int, int> TimeoutMins; // 0x10

	// Methods

	// RVA: 0x7192218 Offset: 0x7192218 VA: 0x7192218
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LocalNtfDelayRecords // TypeDefIndex: 38918
{

	// Fields
	public PlatformUtility.LocalNtfDelayRecords.NtfDelay[] NtfDelays; // 0x10

	// Methods

	// RVA: 0x7192220 Offset: 0x7192220 VA: 0x7192220
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NtfDelay // TypeDefIndex: 38917
{

	// Fields
	public int Type; // 0x10
	public int Delay; // 0x14
	public int Timeout; // 0x18

	// Methods

	// RVA: 0x7192228 Offset: 0x7192228 VA: 0x7192228
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38919
{

	// Fields
	public static readonly PlatformUtility.<>c <>9; // 0x0
	public static Converter<PlatformUtility_iOS.DeliveredNotification, PlatformUtility.DeliveredNotification> <>9__22_1; // 0x8

	// Methods

	// RVA: 0x7192230 Offset: 0x7192230 VA: 0x7192230
	private static void .cctor() { }

	// RVA: 0x7192294 Offset: 0x7192294 VA: 0x7192294
	public void .ctor() { }

	// RVA: 0x719229C Offset: 0x719229C VA: 0x719229C
	internal PlatformUtility.DeliveredNotification <GetDeliveredNotifications>b__22_1(PlatformUtility_iOS.DeliveredNotification r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 38920
{

	// Fields
	public string clue; // 0x10

	// Methods

	// RVA: 0x718FE54 Offset: 0x718FE54 VA: 0x718FE54
	public void .ctor() { }

	// RVA: 0x7192384 Offset: 0x7192384 VA: 0x7192384
	internal void <OnTakenScreenshot>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 38921
{

	// Fields
	public Action<PlatformUtility.DeliveredNotification[]> onGetDeliveredNotifications; // 0x10

	// Methods

	// RVA: 0x718BDF8 Offset: 0x718BDF8 VA: 0x718BDF8
	public void .ctor() { }

	// RVA: 0x71924B8 Offset: 0x71924B8 VA: 0x71924B8
	internal void <GetDeliveredNotifications>b__0(PlatformUtility_iOS.DeliveredNotification[] results) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 38922
{

	// Fields
	public string path; // 0x10

	// Methods

	// RVA: 0x718C3A4 Offset: 0x718C3A4 VA: 0x718C3A4
	public void .ctor() { }

	// RVA: 0x719260C Offset: 0x719260C VA: 0x719260C
	internal void <OnSelectedImageFromAlbum>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 38923
{

	// Fields
	public string path; // 0x10

	// Methods

	// RVA: 0x718C544 Offset: 0x718C544 VA: 0x718C544
	public void .ctor() { }

	// RVA: 0x71926F0 Offset: 0x71926F0 VA: 0x71926F0
	internal void <OnSelectedVideoFromAlbum>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 38924
{

	// Fields
	public Action<string, PlatformUtility.SendContentResult> callback; // 0x10

	// Methods

	// RVA: 0x718C670 Offset: 0x718C670 VA: 0x718C670
	public void .ctor() { }

	// RVA: 0x71927D4 Offset: 0x71927D4 VA: 0x71927D4
	internal void <SendText>b__0(PlatformUtility_iOS.ActivityViewControllerResult iosResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 38925
{

	// Fields
	public Action<string, PlatformUtility.SendContentResult> callback; // 0x10

	// Methods

	// RVA: 0x718CA84 Offset: 0x718CA84 VA: 0x718CA84
	public void .ctor() { }

	// RVA: 0x719289C Offset: 0x719289C VA: 0x719289C
	internal void <SendVideo>b__0(PlatformUtility_iOS.ActivityViewControllerResult iosResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 38926
{

	// Fields
	public int vpn; // 0x10
	public int wifi; // 0x14
	public int cellular; // 0x18

	// Methods

	// RVA: 0x718D354 Offset: 0x718D354 VA: 0x718D354
	public void .ctor() { }

	// RVA: 0x7192964 Offset: 0x7192964 VA: 0x7192964
	internal void <TriggerNetworkCallback>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 38927
{

	// Fields
	public PlatformUtility.INetworkCallback callback; // 0x10

	// Methods

	// RVA: 0x718D75C Offset: 0x718D75C VA: 0x718D75C
	public void .ctor() { }

	// RVA: 0x7192C1C Offset: 0x7192C1C VA: 0x7192C1C
	internal bool <StartMonitoringNetworks>b__0(PlatformUtility.NetworkCallbackHolder h) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 38928
{

	// Fields
	public PlatformUtility.INetworkCallback callback; // 0x10

	// Methods

	// RVA: 0x718DB20 Offset: 0x718DB20 VA: 0x718DB20
	public void .ctor() { }

	// RVA: 0x7192C40 Offset: 0x7192C40 VA: 0x7192C40
	internal bool <StopMonitoringNetworks>b__0(PlatformUtility.NetworkCallbackHolder h) { }
}
