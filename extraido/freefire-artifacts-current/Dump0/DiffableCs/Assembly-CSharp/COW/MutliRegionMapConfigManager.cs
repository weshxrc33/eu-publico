// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MutliRegionMapConfigManager : SingletonModule<MutliRegionMapConfigManager> // TypeDefIndex: 32101
{

	// Fields
	private string MutliRegionStr; // 0x18
	private CSVAsyncDataMap<uint, MutliRegionMapConfigDownload> m_OB52MutliRegionMapConfigDict; // 0x20
	private Dictionary<uint, List<MutliRegionMapConfigDownload>> m_MutliRegionMapDownloadDict; // 0x28
	private string m_ClientResolvedRegion; // 0x30

	// Properties
	private Dictionary<uint, List<MutliRegionMapConfigDownload>> MutliRegionMapDownloadDict { get; }
	public string ClientResolvedRegion { get; }

	// Methods

	// RVA: 0x551BC44 Offset: 0x551BC44 VA: 0x551BC44
	private Dictionary<uint, List<MutliRegionMapConfigDownload>> get_MutliRegionMapDownloadDict() { }

	// RVA: 0x551C0C0 Offset: 0x551C0C0 VA: 0x551C0C0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x551C160 Offset: 0x551C160 VA: 0x551C160 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x551C1BC Offset: 0x551C1BC VA: 0x551C1BC
	public string get_ClientResolvedRegion() { }

	// RVA: 0x551C21C Offset: 0x551C21C VA: 0x551C21C
	public void SetClientResolvedRegion(string region) { }

	// RVA: 0x551C284 Offset: 0x551C284 VA: 0x551C284
	public void EnsureMapConfigLoaded() { }

	// RVA: 0x551C3F0 Offset: 0x551C3F0 VA: 0x551C3F0
	public void CopyMapConfigRows(List<MutliRegionMapConfigDownload> rows) { }

	// RVA: 0x551C6F8 Offset: 0x551C6F8 VA: 0x551C6F8
	public bool InitMutliRegionStr(string regionInfo) { }

	// RVA: 0x551C2F0 Offset: 0x551C2F0 VA: 0x551C2F0
	public void InitMutliRegionMapConfigCSV() { }

	// RVA: 0x551C7D8 Offset: 0x551C7D8 VA: 0x551C7D8
	public bool IsApplicableRegion(string configRegion, string playerRegion) { }

	// RVA: 0x551BCB8 Offset: 0x551BCB8 VA: 0x551BCB8
	public void LoadMapconfigLoadInfo() { }

	// RVA: 0x551C8D0 Offset: 0x551C8D0 VA: 0x551C8D0
	public List<MutliRegionMapConfigDownload> GetMapRegionDownloadInfoList(uint mapID) { }

	// RVA: 0x551CA2C Offset: 0x551CA2C VA: 0x551CA2C
	public bool IsInCheckPeriod(MutliRegionMapConfigDownload data) { }

	// RVA: 0x551CBB0 Offset: 0x551CBB0 VA: 0x551CBB0
	private static bool TryParseChinaStandardTime(string timeText, out DateTime time) { }

	// RVA: 0x551CD6C Offset: 0x551CD6C VA: 0x551CD6C
	public bool NeedDownloadMutliRegionRes(uint mapid) { }

	// RVA: 0x551CF94 Offset: 0x551CF94 VA: 0x551CF94
	public void .ctor() { }
}
