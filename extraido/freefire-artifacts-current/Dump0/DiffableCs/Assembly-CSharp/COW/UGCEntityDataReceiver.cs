// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UGCEntityDataReceiver // TypeDefIndex: 25093
{

	// Fields
	private UGCEntityDataStore m_DataStore; // 0x10
	private UGCRepDataSmoothSystem m_SmoothSystem; // 0x18
	private UGCDataDataContainerMgr m_DataContainerStore; // 0x20
	private Dictionary<uint, string> m_EntitySyncID2IDCache; // 0x28
	private Dictionary<string, uint> m_EntityID_To_SyncID; // 0x30
	private Dictionary<string, HashSet<long>> m_EntityUnlegalDictCache; // 0x38
	private Dictionary<string, HashSet<long>> m_PropRaiseEventDictCache; // 0x40
	private HashSet<string> m_NewEntityCache; // 0x48
	private HashSet<string> m_DirtyEntityCache; // 0x50
	[CompilerGenerated]
	private uint <LastPacketID>k__BackingField; // 0x58
	private readonly Dictionary<uint, List<byte>> m_CachedUGCLevelDataSegments; // 0x60

	// Properties
	public uint LastPacketID { get; set; }

	// Methods

	// RVA: 0x45A2120 Offset: 0x45A2120 VA: 0x45A2120
	public void .ctor(UGCEntityDataStore board, UGCRepDataSmoothSystem smoothSystem, UGCDataDataContainerMgr dataContainerStore) { }

	// RVA: 0x45A2378 Offset: 0x45A2378 VA: 0x45A2378
	public void Destroy() { }

	[CompilerGenerated]
	// RVA: 0x45A2400 Offset: 0x45A2400 VA: 0x45A2400
	public uint get_LastPacketID() { }

	[CompilerGenerated]
	// RVA: 0x45A2408 Offset: 0x45A2408 VA: 0x45A2408
	private void set_LastPacketID(uint value) { }

	// RVA: 0x45A2410 Offset: 0x45A2410 VA: 0x45A2410
	public void OnSyncData(KNIGGBFCBBI msg) { }

	// RVA: 0x45A443C Offset: 0x45A443C VA: 0x45A443C
	private string GetEntityIDBySyncID(OHBHNINDBNO entitySyncMsg) { }

	// RVA: 0x45A4D00 Offset: 0x45A4D00 VA: 0x45A4D00
	public string SyncIDToEntityID(uint syncID) { }

	// RVA: 0x45A45F8 Offset: 0x45A45F8 VA: 0x45A45F8
	private bool CanSmoothRepItem(JOJOBHEKGJC item) { }

	// RVA: 0x45A4DF4 Offset: 0x45A4DF4 VA: 0x45A4DF4
	public void OnReceiveUGCGameData(uint segmentCount, uint index, List<byte> dataSegment) { }
}
