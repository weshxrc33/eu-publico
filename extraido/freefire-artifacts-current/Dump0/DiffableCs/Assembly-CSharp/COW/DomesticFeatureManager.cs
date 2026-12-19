// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class DomesticFeatureManager // TypeDefIndex: 24799
{

	// Fields
	private static DomesticFeatureManager _I; // 0x0

	// Properties
	public static DomesticFeatureManager I { get; }

	// Methods

	// RVA: 0x44F865C Offset: 0x44F865C VA: 0x44F865C
	protected void .ctor() { }

	// RVA: 0x44F8664 Offset: 0x44F8664 VA: 0x44F8664
	public static DomesticFeatureManager get_I() { }

	// RVA: 0x44F87A0 Offset: 0x44F87A0 VA: 0x44F87A0
	protected static bool IsOfRegionOrCountry(string region, string country, string accountRegion = "") { }

	// RVA: 0x44F88D0 Offset: 0x44F88D0 VA: 0x44F88D0 Slot: 4
	public virtual string GetAppCalendarName() { }

	// RVA: 0x44F8958 Offset: 0x44F8958 VA: 0x44F8958
	public bool CanUseLocation() { }

	// RVA: 0x44F89B0 Offset: 0x44F89B0 VA: 0x44F89B0
	public string GetAuthRegionForGMSDK() { }

	//  Slot: 5
	public abstract bool CanSwapToPlatform(string swappingRegion, PlatformType platformType);

	//  Slot: 6
	public abstract bool CanGuestBindToPlatform(PlatformType platformType);

	//  Slot: 7
	public abstract bool CanNonGuestBindToPlatform(PlatformType platformType);

	//  Slot: 8
	public abstract bool CanLoginByPlatform(PlatformType platformType);

	//  Slot: 9
	public abstract bool CanUseSocialMediaPlatform(GalleryShow.SocialMediaType snsType);

	//  Slot: 10
	public abstract bool CanUseSocialMediaPlatform(InterAppName appName);

	//  Slot: 11
	protected abstract bool CanUseGooglePlayGamesServices();

	// RVA: 0x44F8A58 Offset: 0x44F8A58 VA: 0x44F8A58
	public bool UsePlayGamesServices() { }

	// RVA: 0x44F8AC0 Offset: 0x44F8AC0 VA: 0x44F8AC0
	public bool UseRecall_PlayGamesServices() { }

	// RVA: 0x44F8B84 Offset: 0x44F8B84 VA: 0x44F8B84
	public bool UseAchievements_PlayGamesServices() { }

	// RVA: 0x44F8C54 Offset: 0x44F8C54 VA: 0x44F8C54
	public bool UseServersideAccess_PlayGamesServices() { }

	//  Slot: 12
	protected abstract bool CanUseRecall_PlayGamesServices();

	//  Slot: 13
	protected abstract bool CanUseAchievements_PlayGamesServices();

	//  Slot: 14
	protected abstract bool CanUseServersideAccess_PlayGamesServices();

	//  Slot: 15
	public abstract string ClientIdForServer_PlayGamesServices();

	//  Slot: 16
	public abstract string ClientIdForAndroidGoogleAuth();

	//  Slot: 17
	public abstract bool CanUseAppleGameCenter();

	//  Slot: 18
	public abstract bool PreferExternalUnityPaymentShop();

	//  Slot: 19
	public abstract bool EmbedPaymentShop();

	//  Slot: 20
	public abstract bool PaymentShopEnabledForCountryCodeFromStore();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_Global : DomesticFeatureManager // TypeDefIndex: 24796
{

	// Methods

	// RVA: 0x44F8D24 Offset: 0x44F8D24 VA: 0x44F8D24
	private bool _CanBindToPlatform(PlatformType platformType) { }

	// RVA: 0x44F8E94 Offset: 0x44F8E94 VA: 0x44F8E94 Slot: 5
	public override bool CanSwapToPlatform(string swappingRegion, PlatformType platformType) { }

	// RVA: 0x44F8FD8 Offset: 0x44F8FD8 VA: 0x44F8FD8 Slot: 6
	public override bool CanGuestBindToPlatform(PlatformType platformType) { }

	// RVA: 0x44F9044 Offset: 0x44F9044 VA: 0x44F9044 Slot: 8
	public override bool CanLoginByPlatform(PlatformType platformType) { }

	// RVA: 0x44F90AC Offset: 0x44F90AC VA: 0x44F90AC Slot: 7
	public override bool CanNonGuestBindToPlatform(PlatformType platformType) { }

	[IDTag(0)]
	// RVA: 0x44F9118 Offset: 0x44F9118 VA: 0x44F9118 Slot: 9
	public override bool CanUseSocialMediaPlatform(GalleryShow.SocialMediaType snsType) { }

	[IDTag(1)]
	// RVA: 0x44F9210 Offset: 0x44F9210 VA: 0x44F9210 Slot: 10
	public override bool CanUseSocialMediaPlatform(InterAppName appName) { }

	// RVA: 0x44F9308 Offset: 0x44F9308 VA: 0x44F9308 Slot: 11
	protected override bool CanUseGooglePlayGamesServices() { }

	// RVA: 0x44F9368 Offset: 0x44F9368 VA: 0x44F9368 Slot: 12
	protected override bool CanUseRecall_PlayGamesServices() { }

	// RVA: 0x44F93C8 Offset: 0x44F93C8 VA: 0x44F93C8 Slot: 13
	protected override bool CanUseAchievements_PlayGamesServices() { }

	// RVA: 0x44F9428 Offset: 0x44F9428 VA: 0x44F9428 Slot: 14
	protected override bool CanUseServersideAccess_PlayGamesServices() { }

	// RVA: 0x44F9488 Offset: 0x44F9488 VA: 0x44F9488 Slot: 15
	public override string ClientIdForServer_PlayGamesServices() { }

	// RVA: 0x44F9570 Offset: 0x44F9570 VA: 0x44F9570 Slot: 16
	public override string ClientIdForAndroidGoogleAuth() { }

	// RVA: 0x44F9600 Offset: 0x44F9600 VA: 0x44F9600 Slot: 17
	public override bool CanUseAppleGameCenter() { }

	// RVA: 0x44F9660 Offset: 0x44F9660 VA: 0x44F9660 Slot: 18
	public override bool PreferExternalUnityPaymentShop() { }

	// RVA: 0x44F9714 Offset: 0x44F9714 VA: 0x44F9714 Slot: 19
	public override bool EmbedPaymentShop() { }

	// RVA: 0x44F97C8 Offset: 0x44F97C8 VA: 0x44F97C8 Slot: 20
	public override bool PaymentShopEnabledForCountryCodeFromStore() { }

	// RVA: 0x44F9A4C Offset: 0x44F9A4C VA: 0x44F9A4C
	private static bool PaymentShopEnabledForCountryCodeFromStore_iOS() { }

	// RVA: 0x44F9B00 Offset: 0x44F9B00 VA: 0x44F9B00
	private static bool PaymentShopEnabledForCountryCodeFromStore_Android() { }

	// RVA: 0x44F8798 Offset: 0x44F8798 VA: 0x44F8798
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_India : DomesticFeatureManager // TypeDefIndex: 24797
{

	// Methods

	// RVA: 0x44F9BB4 Offset: 0x44F9BB4 VA: 0x44F9BB4
	private bool _CanAuthByPlatform(PlatformType platformType) { }

	// RVA: 0x44F9C20 Offset: 0x44F9C20 VA: 0x44F9C20 Slot: 5
	public override bool CanSwapToPlatform(string swappingRegion, PlatformType platformType) { }

	// RVA: 0x44F9CE4 Offset: 0x44F9CE4 VA: 0x44F9CE4 Slot: 6
	public override bool CanGuestBindToPlatform(PlatformType platformType) { }

	// RVA: 0x44F9D84 Offset: 0x44F9D84 VA: 0x44F9D84 Slot: 8
	public override bool CanLoginByPlatform(PlatformType platformType) { }

	// RVA: 0x44F9E24 Offset: 0x44F9E24 VA: 0x44F9E24 Slot: 7
	public override bool CanNonGuestBindToPlatform(PlatformType platformType) { }

	[IDTag(0)]
	// RVA: 0x44F9EC4 Offset: 0x44F9EC4 VA: 0x44F9EC4 Slot: 9
	public override bool CanUseSocialMediaPlatform(GalleryShow.SocialMediaType snsType) { }

	[IDTag(1)]
	// RVA: 0x44F9F34 Offset: 0x44F9F34 VA: 0x44F9F34 Slot: 10
	public override bool CanUseSocialMediaPlatform(InterAppName appName) { }

	// RVA: 0x44F9FA4 Offset: 0x44F9FA4 VA: 0x44F9FA4 Slot: 11
	protected override bool CanUseGooglePlayGamesServices() { }

	// RVA: 0x44FA004 Offset: 0x44FA004 VA: 0x44FA004 Slot: 12
	protected override bool CanUseRecall_PlayGamesServices() { }

	// RVA: 0x44FA060 Offset: 0x44FA060 VA: 0x44FA060 Slot: 13
	protected override bool CanUseAchievements_PlayGamesServices() { }

	// RVA: 0x44FA0C0 Offset: 0x44FA0C0 VA: 0x44FA0C0 Slot: 14
	protected override bool CanUseServersideAccess_PlayGamesServices() { }

	// RVA: 0x44FA120 Offset: 0x44FA120 VA: 0x44FA120 Slot: 15
	public override string ClientIdForServer_PlayGamesServices() { }

	// RVA: 0x44FA208 Offset: 0x44FA208 VA: 0x44FA208 Slot: 16
	public override string ClientIdForAndroidGoogleAuth() { }

	// RVA: 0x44FA298 Offset: 0x44FA298 VA: 0x44FA298 Slot: 17
	public override bool CanUseAppleGameCenter() { }

	// RVA: 0x44FA2F8 Offset: 0x44FA2F8 VA: 0x44FA2F8 Slot: 18
	public override bool PreferExternalUnityPaymentShop() { }

	// RVA: 0x44FA354 Offset: 0x44FA354 VA: 0x44FA354 Slot: 19
	public override bool EmbedPaymentShop() { }

	// RVA: 0x44FA3B0 Offset: 0x44FA3B0 VA: 0x44FA3B0 Slot: 20
	public override bool PaymentShopEnabledForCountryCodeFromStore() { }

	// RVA: 0x44F8790 Offset: 0x44F8790 VA: 0x44F8790
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_Vietnam : DomesticFeatureManager // TypeDefIndex: 24798
{

	// Methods

	// RVA: 0x44FA40C Offset: 0x44FA40C VA: 0x44FA40C Slot: 5
	public override bool CanSwapToPlatform(string swappingRegion, PlatformType platformType) { }

	// RVA: 0x44FA488 Offset: 0x44FA488 VA: 0x44FA488 Slot: 6
	public override bool CanGuestBindToPlatform(PlatformType platformType) { }

	// RVA: 0x44FA4F0 Offset: 0x44FA4F0 VA: 0x44FA4F0 Slot: 8
	public override bool CanLoginByPlatform(PlatformType platformType) { }

	// RVA: 0x44FA558 Offset: 0x44FA558 VA: 0x44FA558 Slot: 7
	public override bool CanNonGuestBindToPlatform(PlatformType platformType) { }

	[IDTag(0)]
	// RVA: 0x44FA5C0 Offset: 0x44FA5C0 VA: 0x44FA5C0 Slot: 9
	public override bool CanUseSocialMediaPlatform(GalleryShow.SocialMediaType snsType) { }

	[IDTag(1)]
	// RVA: 0x44FA628 Offset: 0x44FA628 VA: 0x44FA628 Slot: 10
	public override bool CanUseSocialMediaPlatform(InterAppName appName) { }

	// RVA: 0x44FA690 Offset: 0x44FA690 VA: 0x44FA690 Slot: 11
	protected override bool CanUseGooglePlayGamesServices() { }

	// RVA: 0x44FA6F0 Offset: 0x44FA6F0 VA: 0x44FA6F0 Slot: 12
	protected override bool CanUseRecall_PlayGamesServices() { }

	// RVA: 0x44FA74C Offset: 0x44FA74C VA: 0x44FA74C Slot: 13
	protected override bool CanUseAchievements_PlayGamesServices() { }

	// RVA: 0x44FA7AC Offset: 0x44FA7AC VA: 0x44FA7AC Slot: 14
	protected override bool CanUseServersideAccess_PlayGamesServices() { }

	// RVA: 0x44FA80C Offset: 0x44FA80C VA: 0x44FA80C Slot: 15
	public override string ClientIdForServer_PlayGamesServices() { }

	// RVA: 0x44FA8F4 Offset: 0x44FA8F4 VA: 0x44FA8F4 Slot: 16
	public override string ClientIdForAndroidGoogleAuth() { }

	// RVA: 0x44FA984 Offset: 0x44FA984 VA: 0x44FA984 Slot: 17
	public override bool CanUseAppleGameCenter() { }

	// RVA: 0x44FA9E4 Offset: 0x44FA9E4 VA: 0x44FA9E4 Slot: 18
	public override bool PreferExternalUnityPaymentShop() { }

	// RVA: 0x44FAA40 Offset: 0x44FAA40 VA: 0x44FAA40 Slot: 19
	public override bool EmbedPaymentShop() { }

	// RVA: 0x44FAA9C Offset: 0x44FAA9C VA: 0x44FAA9C Slot: 20
	public override bool PaymentShopEnabledForCountryCodeFromStore() { }

	// RVA: 0x44F8788 Offset: 0x44F8788 VA: 0x44F8788
	public void .ctor() { }
}
