// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class UserPrivacyManager // TypeDefIndex: 32062
{

	// Fields
	private const string PLAYER_PREFS_KEY_TRACKABILITY = "UserPrivacy_Trackability";

	// Properties
	public static bool IsTrackable { get; }

	// Methods

	// RVA: 0x54C6940 Offset: 0x54C6940 VA: 0x54C6940
	public static bool get_IsTrackable() { }

	// RVA: 0x54C69FC Offset: 0x54C69FC VA: 0x54C69FC
	public static void SetForNontrackableUser() { }

	// RVA: 0x54C6C08 Offset: 0x54C6C08 VA: 0x54C6C08
	public static void SetForTrackableUser() { }

	// RVA: 0x54C6AB0 Offset: 0x54C6AB0 VA: 0x54C6AB0
	private static void ApplyEffectiveSDKPrivacySettings() { }

	// RVA: 0x54C6CBC Offset: 0x54C6CBC VA: 0x54C6CBC
	public static void SetFirebaseAnalyticsEnabledForUser(bool enabled) { }

	// RVA: 0x54C6D6C Offset: 0x54C6D6C VA: 0x54C6D6C
	public static void SetAppsFlyerEnabledForUser(bool enabled) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Trackability // TypeDefIndex: 32058
{

	// Fields
	public int value__; // 0x0
	public const UserPrivacyManager.Trackability Trackable = 0;
	public const UserPrivacyManager.Trackability Nontrackable = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class GoogleConsentMode // TypeDefIndex: 32061
{

	// Fields
	private const string PLAYER_PREFS_KEY_CONSENTS_EU = "Consents_EU";

	// Properties
	public static UserPrivacyManager.GoogleConsentMode.UserConsents LocalSaved { get; set; }
	internal static bool AllowsAdPersonalization { get; }

	// Methods

	// RVA: 0x54C6F6C Offset: 0x54C6F6C VA: 0x54C6F6C
	public static UserPrivacyManager.GoogleConsentMode.UserConsents get_LocalSaved() { }

	// RVA: 0x54C7580 Offset: 0x54C7580 VA: 0x54C7580
	private static void set_LocalSaved(UserPrivacyManager.GoogleConsentMode.UserConsents value) { }

	// RVA: 0x54C7B28 Offset: 0x54C7B28 VA: 0x54C7B28
	internal static bool get_AllowsAdPersonalization() { }

	// RVA: 0x54C7B98 Offset: 0x54C7B98 VA: 0x54C7B98
	public static bool PerhapsApplyLocalRecord(Action callback) { }

	// RVA: 0x54C8024 Offset: 0x54C8024 VA: 0x54C8024
	public static void SetForInapplicableUser(Action callback) { }

	// RVA: 0x54C7C5C Offset: 0x54C7C5C VA: 0x54C7C5C
	public static void SetForApplicableUser(UserPrivacyManager.GoogleConsentMode.UserConsents consents, Action callback) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UserApplicability // TypeDefIndex: 32059
{

	// Fields
	public int value__; // 0x0
	public const UserPrivacyManager.GoogleConsentMode.UserApplicability None = 0;
	public const UserPrivacyManager.GoogleConsentMode.UserApplicability Optional = 1;
	public const UserPrivacyManager.GoogleConsentMode.UserApplicability Enforced = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class UserConsents // TypeDefIndex: 32060
{

	// Fields
	[SerializeField]
	public UserPrivacyManager.GoogleConsentMode.UserApplicability Applicability; // 0x10
	[SerializeField]
	public bool Analytics_Storage; // 0x14
	[SerializeField]
	public bool Ad_Storage; // 0x15
	[SerializeField]
	public bool Ad_UserData; // 0x16
	[SerializeField]
	public bool Ad_Personalization; // 0x17

	// Methods

	// RVA: 0x54C827C Offset: 0x54C827C VA: 0x54C827C
	private void .ctor() { }

	// RVA: 0x54C81BC Offset: 0x54C81BC VA: 0x54C81BC
	internal static UserPrivacyManager.GoogleConsentMode.UserConsents Instance(UserPrivacyManager.GoogleConsentMode.UserApplicability applicability, bool initConsent) { }
}
