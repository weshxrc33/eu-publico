// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public class AppsFlyerConsent // TypeDefIndex: 1525
{

	// Fields
	[CompilerGenerated]
	private bool <isUserSubjectToGDPR>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <hasConsentForDataUsage>k__BackingField; // 0x11
	[CompilerGenerated]
	private bool <hasConsentForAdsPersonalization>k__BackingField; // 0x12

	// Properties
	public bool isUserSubjectToGDPR { get; set; }
	public bool hasConsentForDataUsage { get; set; }
	public bool hasConsentForAdsPersonalization { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2108FE4 Offset: 0x2108FE4 VA: 0x2108FE4
	public bool get_isUserSubjectToGDPR() { }

	[CompilerGenerated]
	// RVA: 0x2108FEC Offset: 0x2108FEC VA: 0x2108FEC
	private void set_isUserSubjectToGDPR(bool value) { }

	[CompilerGenerated]
	// RVA: 0x2108FF4 Offset: 0x2108FF4 VA: 0x2108FF4
	public bool get_hasConsentForDataUsage() { }

	[CompilerGenerated]
	// RVA: 0x2108FFC Offset: 0x2108FFC VA: 0x2108FFC
	private void set_hasConsentForDataUsage(bool value) { }

	[CompilerGenerated]
	// RVA: 0x2109004 Offset: 0x2109004 VA: 0x2109004
	public bool get_hasConsentForAdsPersonalization() { }

	[CompilerGenerated]
	// RVA: 0x210900C Offset: 0x210900C VA: 0x210900C
	private void set_hasConsentForAdsPersonalization(bool value) { }

	// RVA: 0x2109014 Offset: 0x2109014 VA: 0x2109014
	private void .ctor(bool isGDPR, bool hasForDataUsage, bool hasForAdsPersonalization) { }

	// RVA: 0x2109058 Offset: 0x2109058 VA: 0x2109058
	public static AppsFlyerConsent ForGDPRUser(bool hasConsentForDataUsage, bool hasConsentForAdsPersonalization) { }

	// RVA: 0x21090D0 Offset: 0x21090D0 VA: 0x21090D0
	public static AppsFlyerConsent ForNonGDPRUser() { }
}
