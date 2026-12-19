// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSplashBanner : UIBaseModel // TypeDefIndex: 27216
{

	// Fields
	public const uint PropID_SplashBannerRetOK = 2;
	public const uint PropID_SplashBannerRetFail = 4;
	public const uint PropID_SplashBannerRetEmpty = 4;
	public const uint PropID_SplashBannerGetInfo = 8;
	public static string FULLSCREENCDNDONTSHOWKEY; // 0x0
	public static string NORMALCDNDONTSHOWKEY; // 0x8
	public static string PlayerPrefls_SplashPopUpTime; // 0x10
	private List<SplashBannerInfo> m_SplashBannerDataList; // 0x20
	[CompilerGenerated]
	private bool <IsSplanBannerShowed>k__BackingField; // 0x28

	// Properties
	public List<SplashBannerInfo> SplashBannerDataList { get; }
	public bool IsSplanBannerShowed { get; set; }

	// Methods

	// RVA: 0x4D36434 Offset: 0x4D36434 VA: 0x4D36434 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D36494 Offset: 0x4D36494 VA: 0x4D36494
	public List<SplashBannerInfo> get_SplashBannerDataList() { }

	[CompilerGenerated]
	// RVA: 0x4D364F4 Offset: 0x4D364F4 VA: 0x4D364F4
	public bool get_IsSplanBannerShowed() { }

	[CompilerGenerated]
	// RVA: 0x4D364FC Offset: 0x4D364FC VA: 0x4D364FC
	public void set_IsSplanBannerShowed(bool value) { }

	// RVA: 0x4D36504 Offset: 0x4D36504 VA: 0x4D36504 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D3657C Offset: 0x4D3657C VA: 0x4D3657C
	public void SetSplashBannerData(HttpErrorCode errorCode, SplashBannerDescList res) { }

	// RVA: 0x4D36EFC Offset: 0x4D36EFC VA: 0x4D36EFC
	private List<SplashBannerDesc> BeforeProcessSplashCDN(List<SplashBannerDesc> splashCDNs) { }

	// RVA: 0x4D37808 Offset: 0x4D37808 VA: 0x4D37808
	private void PreDownloadSplashCdn(List<SplashBannerDesc> descList) { }

	// RVA: 0x4D3769C Offset: 0x4D3769C VA: 0x4D3769C
	private bool CheckThisSplashCanShowByPopupTime(SplashBannerDesc des) { }

	// RVA: 0x4D383F8 Offset: 0x4D383F8 VA: 0x4D383F8
	public void RecordSplashPopup(uint splashBannerID) { }

	// RVA: 0x4D37BA8 Offset: 0x4D37BA8 VA: 0x4D37BA8
	private void RandomPickSplashBannerByWeight(int maxCount, List<SplashBannerDesc> splashBanners) { }

	// RVA: 0x4D38504 Offset: 0x4D38504 VA: 0x4D38504
	public SplashBannerInfo GetUnShowedSplash() { }

	// RVA: 0x4D386EC Offset: 0x4D386EC VA: 0x4D386EC
	public bool CheckSplashBannerCdnDownloaded(SplashBannerInfo info) { }

	// RVA: 0x4D38208 Offset: 0x4D38208 VA: 0x4D38208
	public string GetSplashShowUrlBySplashDesc(SplashBannerDesc infoDesc) { }

	// RVA: 0x4D389C8 Offset: 0x4D389C8 VA: 0x4D389C8
	public bool CheckCdnCanShow(SplashBannerInfo info) { }

	// RVA: 0x4D36D18 Offset: 0x4D36D18 VA: 0x4D36D18
	public bool HaveShowedWebViewBannerToday() { }

	// RVA: 0x4D38ADC Offset: 0x4D38ADC VA: 0x4D38ADC
	public void SetShowWebViewSplashBannerTime() { }

	// RVA: 0x4D374CC Offset: 0x4D374CC VA: 0x4D374CC
	public bool CheckCanShowByAccountID(string lastNums) { }

	// RVA: 0x4D38C70 Offset: 0x4D38C70 VA: 0x4D38C70
	public static bool LobbyShowWaitSplashData() { }

	// RVA: 0x4D38DA0 Offset: 0x4D38DA0 VA: 0x4D38DA0
	public void .ctor() { }

	// RVA: 0x4D38E2C Offset: 0x4D38E2C VA: 0x4D38E2C
	private static void .cctor() { }

	// RVA: 0x4D38EF0 Offset: 0x4D38EF0 VA: 0x4D38EF0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27215
{

	// Fields
	public static readonly UIModelSplashBanner.<>c <>9; // 0x0
	public static Comparison<SplashBannerInfo> <>9__16_0; // 0x8

	// Methods

	// RVA: 0x4D38EF8 Offset: 0x4D38EF8 VA: 0x4D38EF8
	private static void .cctor() { }

	// RVA: 0x4D38F5C Offset: 0x4D38F5C VA: 0x4D38F5C
	public void .ctor() { }

	// RVA: 0x4D38F64 Offset: 0x4D38F64 VA: 0x4D38F64
	internal int <SetSplashBannerData>b__16_0(SplashBannerInfo a, SplashBannerInfo b) { }
}
