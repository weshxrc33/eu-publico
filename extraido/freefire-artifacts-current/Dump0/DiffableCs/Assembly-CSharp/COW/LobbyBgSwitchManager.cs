// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LobbyBgSwitchManager : SingletonModule<LobbyBgSwitchManager> // TypeDefIndex: 11648
{

	// Fields
	private CSVAsyncDataMap<uint, LobbyBgSwitchData> m_Data; // 0x18
	private LobbyBgSwitchData m_DefaultData; // 0x20

	// Properties
	private LobbyBgSwitchData DefaultData { get; }

	// Methods

	// RVA: 0x4CB4FC0 Offset: 0x4CB4FC0 VA: 0x4CB4FC0
	private LobbyBgSwitchData get_DefaultData() { }

	// RVA: 0x4CB51FC Offset: 0x4CB51FC VA: 0x4CB51FC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4CB52FC Offset: 0x4CB52FC VA: 0x4CB52FC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4CB5390 Offset: 0x4CB5390 VA: 0x4CB5390
	public ResourceID GetLobbyBgByRegion(string region) { }

	// RVA: 0x4CB55E4 Offset: 0x4CB55E4 VA: 0x4CB55E4
	public void .ctor() { }
}
