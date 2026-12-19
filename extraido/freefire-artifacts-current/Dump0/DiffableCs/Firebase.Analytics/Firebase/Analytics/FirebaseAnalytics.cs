// Dll : Firebase.Analytics.dll
// Namespace: Firebase.Analytics
public sealed class FirebaseAnalytics // TypeDefIndex: 44468
{

	// Fields
	private static FirebaseApp app; // 0x0

	// Properties
	public static string UserPropertyAllowAdPersonalizationSignals { get; }

	// Methods

	// RVA: 0x781E6BC Offset: 0x781E6BC VA: 0x781E6BC
	private static void .cctor() { }

	// RVA: 0x781E738 Offset: 0x781E738 VA: 0x781E738
	public static string get_UserPropertyAllowAdPersonalizationSignals() { }

	// RVA: 0x781E810 Offset: 0x781E810 VA: 0x781E810
	public static void SetAnalyticsCollectionEnabled(bool enabled) { }

	// RVA: 0x781E90C Offset: 0x781E90C VA: 0x781E90C
	public static void LogEvent(string name) { }

	// RVA: 0x781E9E4 Offset: 0x781E9E4 VA: 0x781E9E4
	public static void LogEvent(string name, Parameter[] parameters) { }

	// RVA: 0x781EBCC Offset: 0x781EBCC VA: 0x781EBCC
	public static void SetUserProperty(string name, string property) { }

	// RVA: 0x781ECC4 Offset: 0x781ECC4 VA: 0x781ECC4
	public static void SetUserId(string userId) { }

	// RVA: 0x781ED9C Offset: 0x781ED9C VA: 0x781ED9C
	internal static void SetConsentInternal(ConsentMap ptr) { }

	// RVA: 0x781EEB4 Offset: 0x781EEB4 VA: 0x781EEB4
	public static void SetConsent(IDictionary<ConsentType, ConsentStatus> consentSettings) { }
}
