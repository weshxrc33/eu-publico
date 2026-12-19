// Dll : Assembly-CSharp.dll
// Namespace: 
public class AppsFlyerObjectScript : MonoBehaviour, IAppsFlyerConversionData // TypeDefIndex: 556
{

	// Fields
	private const string PLAYER_PREFS_KEY_AF_DP = "AppsFlyer_AF_DP";
	private const string PLAYER_PREFS_KEY_DEEP_LINK_VALUE = "AppsFlyer_DeepLinkValue";
	[CompilerGenerated]
	private static AppsFlyerObjectScript <Instance>k__BackingField; // 0x0
	[CompilerGenerated]
	private string <AF_DP>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <DeepLinkValue>k__BackingField; // 0x28
	private bool _persistentDeferredDeepLinks; // 0x30

	// Properties
	public static AppsFlyerObjectScript Instance { get; set; }
	public string AF_DP { get; set; }
	public string DeepLinkValue { get; set; }
	public bool HasDeferredDeepLinks { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4B1A22C Offset: 0x4B1A22C VA: 0x4B1A22C
	public static AppsFlyerObjectScript get_Instance() { }

	[CompilerGenerated]
	// RVA: 0x4B1A278 Offset: 0x4B1A278 VA: 0x4B1A278
	private static void set_Instance(AppsFlyerObjectScript value) { }

	[CompilerGenerated]
	// RVA: 0x4B1A2D4 Offset: 0x4B1A2D4 VA: 0x4B1A2D4
	public string get_AF_DP() { }

	[CompilerGenerated]
	// RVA: 0x4B1A2DC Offset: 0x4B1A2DC VA: 0x4B1A2DC
	private void set_AF_DP(string value) { }

	[CompilerGenerated]
	// RVA: 0x4B1A2E4 Offset: 0x4B1A2E4 VA: 0x4B1A2E4
	public string get_DeepLinkValue() { }

	[CompilerGenerated]
	// RVA: 0x4B1A2EC Offset: 0x4B1A2EC VA: 0x4B1A2EC
	private void set_DeepLinkValue(string value) { }

	// RVA: 0x4B1A2F4 Offset: 0x4B1A2F4 VA: 0x4B1A2F4
	public bool get_HasDeferredDeepLinks() { }

	// RVA: 0x4B1A340 Offset: 0x4B1A340 VA: 0x4B1A340
	public void ConfigurePersistentDeferredDeepLinks(bool enabled) { }

	// RVA: 0x4B1A51C Offset: 0x4B1A51C VA: 0x4B1A51C
	public void ClearDeferredDeepLinks() { }

	// RVA: 0x4B1A64C Offset: 0x4B1A64C VA: 0x4B1A64C
	private void Awake() { }

	// RVA: 0x4B1A734 Offset: 0x4B1A734 VA: 0x4B1A734
	private void Start() { }

	// RVA: 0x4B1A810 Offset: 0x4B1A810 VA: 0x4B1A810
	private void HandleLog(string logString, string stackTrace, LogType type) { }

	// RVA: 0x4B1A814 Offset: 0x4B1A814 VA: 0x4B1A814 Slot: 4
	public void onConversionDataSuccess(string conversionData) { }

	// RVA: 0x4B1AD88 Offset: 0x4B1AD88 VA: 0x4B1AD88 Slot: 5
	public void onConversionDataFail(string error) { }

	// RVA: 0x4B1AE70 Offset: 0x4B1AE70 VA: 0x4B1AE70 Slot: 6
	public void onAppOpenAttribution(string attributionData) { }

	// RVA: 0x4B1AF58 Offset: 0x4B1AF58 VA: 0x4B1AF58 Slot: 7
	public void onAppOpenAttributionFailure(string error) { }

	// RVA: 0x4B1B040 Offset: 0x4B1B040 VA: 0x4B1B040
	public void .ctor() { }
}
