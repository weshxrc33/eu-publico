// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ServerSettingsDataManager : SingletonModule<ServerSettingsDataManager> // TypeDefIndex: 11877
{

	// Fields
	private static ServerSettingsData m_Default; // 0x0
	private Dictionary<int, ServerSettingsData> m_Datas; // 0x18

	// Methods

	// RVA: 0x50134E8 Offset: 0x50134E8 VA: 0x50134E8
	public List<ServerSettingsData> GetDataList() { }

	// RVA: 0x501358C Offset: 0x501358C VA: 0x501358C
	public ServerSettingsData GetDataByServer(string server) { }

	// RVA: 0x5013614 Offset: 0x5013614 VA: 0x5013614
	public ServerSettingsData GetDataByIndex(int index) { }

	// RVA: 0x5013718 Offset: 0x5013718 VA: 0x5013718 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x501376C Offset: 0x501376C VA: 0x501376C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x50137F4 Offset: 0x50137F4 VA: 0x50137F4
	public void .ctor() { }

	// RVA: 0x501389C Offset: 0x501389C VA: 0x501389C
	private static void .cctor() { }
}
