// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SDKManager : MonoBehaviour // TypeDefIndex: 14485
{

	// Fields
	private static SDKManager _instance; // 0x0
	private PlatformType m_PlatformType; // 0x20
	private string openID; // 0x28
	private string token; // 0x30
	private static readonly Dictionary<int, string> _AppsFlyerAccountTypes; // 0x8
	private const string PLAYER_PREF_KEY_PLATFORM_TYPE = "SDKPlatformType";

	// Properties
	public static SDKManager Instance { get; }
	public PlatformType PlatformType { get; set; }
	public string OpenID { get; set; }
	public string Token { get; set; }

	// Methods

	// RVA: 0x16306B0 Offset: 0x16306B0 VA: 0x16306B0
	public static SDKManager get_Instance() { }

	// RVA: 0x1630754 Offset: 0x1630754 VA: 0x1630754
	public PlatformType get_PlatformType() { }

	// RVA: 0x16307AC Offset: 0x16307AC VA: 0x16307AC
	public void set_PlatformType(PlatformType value) { }

	// RVA: 0x16308D8 Offset: 0x16308D8 VA: 0x16308D8
	public string get_OpenID() { }

	// RVA: 0x16309CC Offset: 0x16309CC VA: 0x16309CC
	public void set_OpenID(string value) { }

	// RVA: 0x1630A34 Offset: 0x1630A34 VA: 0x1630A34
	public string get_Token() { }

	// RVA: 0x1630AFC Offset: 0x1630AFC VA: 0x1630AFC
	public void set_Token(string value) { }

	// RVA: 0x1630B64 Offset: 0x1630B64 VA: 0x1630B64
	private void Awake() { }

	// RVA: 0x1630C64 Offset: 0x1630C64 VA: 0x1630C64
	private void Start() { }

	// RVA: 0x1630CB8 Offset: 0x1630CB8 VA: 0x1630CB8
	private void Update() { }

	// RVA: 0x1630D0C Offset: 0x1630D0C VA: 0x1630D0C
	public bool IsSupported(PlatformType platform) { }

	// RVA: 0x1630ED0 Offset: 0x1630ED0 VA: 0x1630ED0
	public bool CanAuthorizePlatform(PlatformType platform) { }

	// RVA: 0x16310C4 Offset: 0x16310C4 VA: 0x16310C4
	public void InitSDK(PlatformType platform, bool force = false) { }

	// RVA: 0x1631744 Offset: 0x1631744 VA: 0x1631744
	public void SetupGarenaMSDKPlatformAuthStrategies() { }

	// RVA: 0x1631838 Offset: 0x1631838 VA: 0x1631838
	private void ApplyGMSDKSettings() { }

	// RVA: 0x1631B54 Offset: 0x1631B54 VA: 0x1631B54
	private void ApplyCustomTabsReturnDelay() { }

	// RVA: 0x16312EC Offset: 0x16312EC VA: 0x16312EC
	public void InitGMSDK(bool force = false) { }

	// RVA: 0x1631BA8 Offset: 0x1631BA8 VA: 0x1631BA8
	public void PCForceInitSDK(PlatformType platform) { }

	// RVA: 0x1631C10 Offset: 0x1631C10 VA: 0x1631C10
	public void InitBindSDK(PlatformType platform) { }

	// RVA: 0x1631F44 Offset: 0x1631F44 VA: 0x1631F44
	public void LogoutSDK() { }

	// RVA: 0x16320B8 Offset: 0x16320B8 VA: 0x16320B8
	public static string AppsFlyerAccountType(PlatformType platform) { }

	// RVA: 0x1630E58 Offset: 0x1630E58 VA: 0x1630E58
	public static SDKType GetSDKType(PlatformType platform) { }

	// RVA: 0x16311AC Offset: 0x16311AC VA: 0x16311AC
	public SDKType GetCurrentSDKType() { }

	// RVA: 0x16321C0 Offset: 0x16321C0 VA: 0x16321C0
	public PlatformType GetCachePlatformType() { }

	// RVA: 0x16322C8 Offset: 0x16322C8 VA: 0x16322C8
	public SDKType GetCacheSDKType() { }

	// RVA: 0x1630814 Offset: 0x1630814 VA: 0x1630814
	private void SavePlatformType(PlatformType platformType) { }

	// RVA: 0x1632218 Offset: 0x1632218 VA: 0x1632218
	private PlatformType LoadPlatformType() { }

	// RVA: 0x1632410 Offset: 0x1632410 VA: 0x1632410
	public bool CurrentPlatformTypeHasPlatformFriend() { }

	// RVA: 0x1632500 Offset: 0x1632500 VA: 0x1632500
	public void .ctor() { }

	// RVA: 0x1632574 Offset: 0x1632574 VA: 0x1632574
	private static void .cctor() { }
}
