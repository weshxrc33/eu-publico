// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class PlatformUtilityHandler : MonoBehaviour // TypeDefIndex: 38930
{

	// Fields
	private const string PLATFORM_UTILITY_HANDLER = "PlatformUtilityHandler";
	private static PlatformUtilityHandler _I; // 0x0

	// Methods

	// RVA: 0x718AEE0 Offset: 0x718AEE0 VA: 0x718AEE0
	public static void Init() { }

	// RVA: 0x7192C64 Offset: 0x7192C64 VA: 0x7192C64
	public void OnBatteryChargingChanged(string message) { }

	// RVA: 0x7192D50 Offset: 0x7192D50 VA: 0x7192D50
	public void OnBatteryLevelChanged(string message) { }

	// RVA: 0x7192E24 Offset: 0x7192E24 VA: 0x7192E24
	public void OnSelectedImageFromAlbum(string path) { }

	// RVA: 0x7192EA4 Offset: 0x7192EA4 VA: 0x7192EA4
	public void OnSelectedVideoFromAlbum(string path) { }

	// RVA: 0x7192F24 Offset: 0x7192F24 VA: 0x7192F24
	public void OnCopiedVideoFromPhotoLibrary(string msg) { }

	// RVA: 0x71931DC Offset: 0x71931DC VA: 0x71931DC
	public void activityViewController_completion(string msg) { }

	// RVA: 0x71935E0 Offset: 0x71935E0 VA: 0x71935E0
	public void onGetDeliveredNotifications(string message) { }

	// RVA: 0x7193BEC Offset: 0x7193BEC VA: 0x7193BEC
	public void OnScreenSizeChanged(string msg) { }

	// RVA: 0x7193D9C Offset: 0x7193D9C VA: 0x7193D9C
	public void OnTakenScreenshot() { }

	// RVA: 0x7193E0C Offset: 0x7193E0C VA: 0x7193E0C
	public void onRequestRecordAudioPermission(string boolResult) { }

	// RVA: 0x7193FA8 Offset: 0x7193FA8 VA: 0x7193FA8
	public void onRequestCameraPermission(string boolResult) { }

	// RVA: 0x7194144 Offset: 0x7194144 VA: 0x7194144
	public void onRequestLocationWhenInUsePermission(string boolResult) { }

	// RVA: 0x71942E0 Offset: 0x71942E0 VA: 0x71942E0
	public void onRequestCalendarReadPermission(string boolResult) { }

	// RVA: 0x719447C Offset: 0x719447C VA: 0x719447C
	public void onRequestCalendarWritePermission(string boolResult) { }

	// RVA: 0x7194618 Offset: 0x7194618 VA: 0x7194618
	public void OnNetworkReachabilityCallback(string data) { }

	// RVA: 0x71947EC Offset: 0x71947EC VA: 0x71947EC
	public void scheduledLocalNotification(string tag) { }

	// RVA: 0x71949C4 Offset: 0x71949C4 VA: 0x71949C4
	public void unscheduledLocalNotification(string tag) { }

	// RVA: 0x7194B9C Offset: 0x7194B9C VA: 0x7194B9C
	public void gotLocalNotificationAuthorizationStatus(string status) { }

	// RVA: 0x7194DF4 Offset: 0x7194DF4 VA: 0x7194DF4
	public void gotLocalNotificationAuthorizationResponse(string granted) { }

	// RVA: 0x7195074 Offset: 0x7195074 VA: 0x7195074
	public void .ctor() { }
}
