// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoginQualityBgDataManager : SingletonModule<LoginQualityBgDataManager> // TypeDefIndex: 11656
{

	// Fields
	private CSVAsyncDataMap<uint, LoginBgData> m_LoginBgAndMusicDataDict; // 0x18
	public ResourceID ConfigDefaultRes; // 0x20
	public ResourceID ConfigDefaultEqualTimeRes; // 0x24
	public const string DefultRegion = "default";

	// Methods

	// RVA: 0x4CB79B8 Offset: 0x4CB79B8 VA: 0x4CB79B8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4CB7AB8 Offset: 0x4CB7AB8 VA: 0x4CB7AB8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4CB7B40 Offset: 0x4CB7B40 VA: 0x4CB7B40
	public ResourceID GetNowShowResID(string countryCode, LoginShowResIDType type = 0) { }

	// RVA: 0x4CB8018 Offset: 0x4CB8018 VA: 0x4CB8018
	public Dictionary<string, List<string>> GetLoginBgGroupedByRegion(LoginShowResIDType type = 0) { }

	// RVA: 0x4CB86EC Offset: 0x4CB86EC VA: 0x4CB86EC
	public ResourceID GetLoginBgResIDByName(string bgName, LoginShowResIDType type = 0) { }

	// RVA: 0x4CB8638 Offset: 0x4CB8638 VA: 0x4CB8638
	private string GetBgDisplayName(LoginBgData data) { }

	// RVA: 0x4CB8A1C Offset: 0x4CB8A1C VA: 0x4CB8A1C
	private string SimplifyResourceName(string fullName) { }

	// RVA: 0x4CB8960 Offset: 0x4CB8960 VA: 0x4CB8960
	private string GetResourceDisplayName(ResourceID resId) { }

	// RVA: 0x4CB8B3C Offset: 0x4CB8B3C VA: 0x4CB8B3C
	public void .ctor() { }
}
