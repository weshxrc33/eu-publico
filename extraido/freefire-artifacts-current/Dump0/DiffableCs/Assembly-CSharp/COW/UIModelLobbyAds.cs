// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLobbyAds : UIBaseModel // TypeDefIndex: 26420
{

	// Fields
	private List<UIModelLobbyAds.AdInfo> m_AnnouncementAdList; // 0x20
	private List<UIModelLobbyAds.AdInfo> m_EventAdList; // 0x28
	private List<UIModelLobbyAds.AdInfo> m_CDNAdList; // 0x30
	private List<UIModelLobbyAds.AdInfo> m_AllAdList; // 0x38
	private List<OptCdnDesc> m_HideoutAdList; // 0x40
	public bool AlreadyRequestHideOutData; // 0x48
	[CompilerGenerated]
	private bool <HasResolvedHideoutData>k__BackingField; // 0x49
	public const int PropID_UpdateLobbyAds = 2;
	public const int PropID_UpdateHideoutAds = 4;
	private const string LOBBYEXTRAADS_ID_NEW = "LobbyExtraAds{0}";
	private const string LOBBYEXTRAADS_CLICKED = "LobbyExtraAdsClicked{0}";
	private const string LOBBYEXTRAADS_ACCOUNT_CLICKED = "LobbyExtraAdsClicked{0}{1}";

	// Properties
	public bool HasResolvedHideoutData { get; set; }
	public List<UIModelLobbyAds.AdInfo> AdList { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4A03AA8 Offset: 0x4A03AA8 VA: 0x4A03AA8
	public bool get_HasResolvedHideoutData() { }

	[CompilerGenerated]
	// RVA: 0x4A03AB0 Offset: 0x4A03AB0 VA: 0x4A03AB0
	private void set_HasResolvedHideoutData(bool value) { }

	// RVA: 0x4A03AB8 Offset: 0x4A03AB8 VA: 0x4A03AB8 Slot: 4
	public override void Init() { }

	// RVA: 0x4A03BD8 Offset: 0x4A03BD8 VA: 0x4A03BD8 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4A03CEC Offset: 0x4A03CEC VA: 0x4A03CEC
	public List<UIModelLobbyAds.AdInfo> get_AdList() { }

	// RVA: 0x4A03EE0 Offset: 0x4A03EE0 VA: 0x4A03EE0
	public void UpdateAnnouncementAdList() { }

	// RVA: 0x4A042D0 Offset: 0x4A042D0 VA: 0x4A042D0
	public void UpdateEventAdList() { }

	// RVA: 0x4A048AC Offset: 0x4A048AC VA: 0x4A048AC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A0490C Offset: 0x4A0490C VA: 0x4A0490C
	public List<AdvertDesc> GetLobbyShoppingMallBannerAdRes() { }

	// RVA: 0x4A04E64 Offset: 0x4A04E64 VA: 0x4A04E64
	public OptCdnDesc GetLobbyHideoutAd() { }

	// RVA: 0x4A04F20 Offset: 0x4A04F20 VA: 0x4A04F20 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A04FE0 Offset: 0x4A04FE0 VA: 0x4A04FE0
	public void RequestHideoutData(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A052B4 Offset: 0x4A052B4 VA: 0x4A052B4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4A05400 Offset: 0x4A05400 VA: 0x4A05400
	private void <RequestHideoutData>b__26_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4A054EC Offset: 0x4A054EC VA: 0x4A054EC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4A054F4 Offset: 0x4A054F4 VA: 0x4A054F4
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4A054FC Offset: 0x4A054FC VA: 0x4A054FC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AdInfo : IComparable<UIModelLobbyAds.AdInfo> // TypeDefIndex: 26418
{

	// Fields
	public string url; // 0x10
	public uint goPos; // 0x18
	public string goSubPos; // 0x20
	public uint sortId; // 0x28
	public uint optGroupId; // 0x2C
	public uint optActivityId; // 0x30
	public uint optAnnouncementId; // 0x34
	public uint optCountdownStyle; // 0x38
	public ulong optStartTime; // 0x40
	public ulong optEndTime; // 0x48
	public string lastNum; // 0x50
	public object source; // 0x58

	// Properties
	public uint ID { get; }

	// Methods

	// RVA: 0x4A05504 Offset: 0x4A05504 VA: 0x4A05504
	public uint get_ID() { }

	// RVA: 0x4A05568 Offset: 0x4A05568 VA: 0x4A05568 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x4A056D0 Offset: 0x4A056D0 VA: 0x4A056D0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x4A05770 Offset: 0x4A05770 VA: 0x4A05770 Slot: 4
	public int CompareTo(UIModelLobbyAds.AdInfo other) { }

	// RVA: 0x4A041B0 Offset: 0x4A041B0 VA: 0x4A041B0
	public void .ctor(AnnoucementInfo info, bool IsNewAnnouncement = false) { }

	// RVA: 0x4A047C0 Offset: 0x4A047C0 VA: 0x4A047C0
	public void .ctor(ActivityGroupDesc group) { }

	// RVA: 0x4A05878 Offset: 0x4A05878 VA: 0x4A05878
	public void .ctor(AdvertDesc advert) { }

	// RVA: 0x4A05944 Offset: 0x4A05944 VA: 0x4A05944
	public void .ctor(string cdnUrl, uint inGoPos, string inGoPosParam, uint inSortId) { }

	// RVA: 0x4A05A04 Offset: 0x4A05A04 VA: 0x4A05A04
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x4A05A0C Offset: 0x4A05A0C VA: 0x4A05A0C
	public int <>iFixBaseProxy_GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26419
{

	// Fields
	public static readonly UIModelLobbyAds.<>c <>9; // 0x0
	public static Comparison<UIModelLobbyAds.AdInfo> <>9__16_0; // 0x8
	public static Comparison<AdvertDesc> <>9__20_0; // 0x10

	// Methods

	// RVA: 0x4A05A14 Offset: 0x4A05A14 VA: 0x4A05A14
	private static void .cctor() { }

	// RVA: 0x4A05A78 Offset: 0x4A05A78 VA: 0x4A05A78
	public void .ctor() { }

	// RVA: 0x4A05A80 Offset: 0x4A05A80 VA: 0x4A05A80
	internal int <get_AdList>b__16_0(UIModelLobbyAds.AdInfo x, UIModelLobbyAds.AdInfo y) { }

	// RVA: 0x4A05AAC Offset: 0x4A05AAC VA: 0x4A05AAC
	internal int <GetLobbyShoppingMallBannerAdRes>b__20_0(AdvertDesc a, AdvertDesc b) { }
}
