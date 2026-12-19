// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class DeviceIdentifier // TypeDefIndex: 12879
{

	// Fields
	private const string DEVICE_IDENTIFIER_FORMAT = "{0}|{1}";
	private const string PLAYER_PREFS_KEY_IOS_DEVICE_IDENTIFIER = "IOS_DEV_ID_0";
	private const string PLAYER_PREFS_KEY_IOS_DEVICE_IDENTIFIER_SAVED_TO_KEYCHAIN = "IOS_DEV_ID_KEYCHAIN_SAVED_0";
	private const int IOS_KEYCHAIN_ERROR_ITEM_NOT_FOUND = -25300;
	private static DateTime s_NextKeychainWriteRetryTime; // 0x0
	private const string PROVIDER_APPLE = "Apple";
	private const string IOS_KEYCHAIN_SERVICE = "com.garena.freefire";
	private const string IOS_KEYCHAIN_ACCOUNT_UUID = "random_uuid";

	// Properties
	private static string IOS_KEYCHAIN_ACCESS_GROUP { get; }

	// Methods

	// RVA: 0x598F148 Offset: 0x598F148 VA: 0x598F148
	public static void Init() { }

	// RVA: 0x598F188 Offset: 0x598F188 VA: 0x598F188
	public static string Read() { }

	// RVA: 0x598F34C Offset: 0x598F34C VA: 0x598F34C
	private static string get_IOS_KEYCHAIN_ACCESS_GROUP() { }

	// RVA: 0x598F3D4 Offset: 0x598F3D4 VA: 0x598F3D4
	private static void CheckKeyChainError(string log, PlatformUtility_iOS.NSError nsError) { }

	// RVA: 0x598F544 Offset: 0x598F544 VA: 0x598F544
	private static void LogKeyChainFailure(string operation, string code, string message) { }

	// RVA: 0x598F63C Offset: 0x598F63C VA: 0x598F63C
	private static void LogKeyChainException(string operation, Exception exception) { }

	// RVA: 0x598F768 Offset: 0x598F768 VA: 0x598F768
	private static string EnsureLocalIOSDeviceIdentifier(string playerPrefsValue) { }

	// RVA: 0x598F9E0 Offset: 0x598F9E0 VA: 0x598F9E0
	private static string iOS_KeyChainUUID() { }

	// RVA: 0x598F844 Offset: 0x598F844 VA: 0x598F844
	private static void SaveIOSDeviceIdentifierToPlayerPrefs(string deviceIdentifier, bool savedToKeychain) { }

	// RVA: 0x598F218 Offset: 0x598F218 VA: 0x598F218
	private static string ReadiOSDeviceIdentifier() { }

	// RVA: 0x5990194 Offset: 0x5990194 VA: 0x5990194
	private static void .cctor() { }
}
