// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class PCServerConfigDataManager : SingletonModule<PCServerConfigDataManager> // TypeDefIndex: 24961
{

	// Fields
	private const string overrideFileName = "serverList.json";
	private ServerListConfig m_ServerListConfig; // 0x18

	// Properties
	public ServerListConfig ServerListConfig { get; }

	// Methods

	// RVA: 0x456FA20 Offset: 0x456FA20 VA: 0x456FA20
	public ServerListConfig get_ServerListConfig() { }

	// RVA: 0x456FA78 Offset: 0x456FA78 VA: 0x456FA78 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x456FDA4 Offset: 0x456FDA4 VA: 0x456FDA4
	public void OverrideGameConfig(object data) { }

	// RVA: 0x456FF64 Offset: 0x456FF64 VA: 0x456FF64 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x456FFC0 Offset: 0x456FFC0 VA: 0x456FFC0
	public void .ctor() { }
}
