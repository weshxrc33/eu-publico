// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class PlayerGameStateDataManager : SingletonModule<PlayerGameStateDataManager> // TypeDefIndex: 27594
{

	// Fields
	private Dictionary<uint, PlayerGameStateData> m_Data; // 0x18

	// Methods

	// RVA: 0x4E6DF60 Offset: 0x4E6DF60 VA: 0x4E6DF60 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E6E07C Offset: 0x4E6E07C VA: 0x4E6E07C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E6E0D8 Offset: 0x4E6E0D8 VA: 0x4E6E0D8
	public PlayerGameStateData GetPlayerGameStateData(uint id) { }

	// RVA: 0x4E6E194 Offset: 0x4E6E194 VA: 0x4E6E194
	public void .ctor() { }
}
