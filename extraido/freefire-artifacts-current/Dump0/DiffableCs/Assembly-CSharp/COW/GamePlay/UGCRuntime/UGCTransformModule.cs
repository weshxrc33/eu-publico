// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTransformModule : IUGCModuleTransform, IUGCModule // TypeDefIndex: 38558
{

	// Fields
	private const int INITIAL_NODES_NUM = 50;
	[CompilerGenerated]
	private UGCRuntime <Runtime>k__BackingField; // 0x10
	[CompilerGenerated]
	private UGCEntityDataStore <DataStore>k__BackingField; // 0x18
	private Dictionary<string, UGCTransformNode> m_NodesMap; // 0x20
	private HashSet<string> m_orphans; // 0x28
	public static bool SeparateLogicAndVisual; // 0x0
	internal UGCEntityDataReceiver DSReceiver; // 0x30
	private const int MAX_PACKET_ID_DIFFERENCE = 1000000;
	private const int MAX_ORPHAN_WAIT_PACKET_COUNT = 1000;
	private const int TRS_STATE_POOL_INIT_CAPACITY = 50;
	private ObjectPool<UGCTransformModule.DeserializedTRSState> m_TRSStatePool; // 0x38
	private Dictionary<int, UGCTransformModule.DeserializedTRSState> m_OrphanTRSStates; // 0x40
	private GGJJHAILPOI m_allTrsStatesCache; // 0x48

	// Properties
	public UGCRuntime Runtime { get; set; }
	public UGCEntityDataStore DataStore { get; set; }
	public UGCGameObjectManager GameObjectManager { get; }
	public static float PacketLossRateForEditor { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x707F9EC Offset: 0x707F9EC VA: 0x707F9EC
	public UGCRuntime get_Runtime() { }

	[CompilerGenerated]
	// RVA: 0x707F9F4 Offset: 0x707F9F4 VA: 0x707F9F4
	private void set_Runtime(UGCRuntime value) { }

	[CompilerGenerated]
	// RVA: 0x707F9FC Offset: 0x707F9FC VA: 0x707F9FC
	public UGCEntityDataStore get_DataStore() { }

	[CompilerGenerated]
	// RVA: 0x707FA04 Offset: 0x707FA04 VA: 0x707FA04
	private void set_DataStore(UGCEntityDataStore value) { }

	// RVA: 0x707A864 Offset: 0x707A864 VA: 0x707A864
	public UGCGameObjectManager get_GameObjectManager() { }

	// RVA: 0x707FA0C Offset: 0x707FA0C VA: 0x707FA0C
	public UGCTransformModule Create(UGCRuntime v) { }

	// RVA: 0x707FB20 Offset: 0x707FB20 VA: 0x707FB20 Slot: 23
	public void Init(object[] args) { }

	// RVA: 0x707FB84 Offset: 0x707FB84 VA: 0x707FB84
	private void OnTickEventHandle() { }

	// RVA: 0x707FFF0 Offset: 0x707FFF0 VA: 0x707FFF0 Slot: 25
	public void Destroy() { }

	// RVA: 0x7080300 Offset: 0x7080300 VA: 0x7080300 Slot: 24
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x7080418 Offset: 0x7080418 VA: 0x7080418 Slot: 5
	public bool HasNode(string entityID) { }

	[IDTag(1)]
	// RVA: 0x707D620 Offset: 0x707D620 VA: 0x707D620
	public UGCTransformNode GetNode(EntityIndex index) { }

	[IDTag(0)]
	// RVA: 0x707B444 Offset: 0x707B444 VA: 0x707B444
	public UGCTransformNode GetNode(string entityID) { }

	// RVA: 0x70804C8 Offset: 0x70804C8 VA: 0x70804C8 Slot: 6
	public void AddNode(string entityID) { }

	// RVA: 0x708062C Offset: 0x708062C VA: 0x708062C Slot: 9
	public void RemoveNode(string entityID) { }

	// RVA: 0x7080734 Offset: 0x7080734 VA: 0x7080734 Slot: 11
	public void SetVector3Property(string entityID, long propID, Vector3 v) { }

	// RVA: 0x7080B48 Offset: 0x7080B48 VA: 0x7080B48 Slot: 12
	public Vector3 GetVector3Property(string entityID, long propID) { }

	// RVA: 0x7080D9C Offset: 0x7080D9C VA: 0x7080D9C Slot: 13
	public void SetQuaternionProperty(string entityID, long propID, Quaternion v) { }

	// RVA: 0x7080ECC Offset: 0x7080ECC VA: 0x7080ECC Slot: 14
	public Quaternion GetQuaternionProperty(string entityID, long propID) { }

	// RVA: 0x7081008 Offset: 0x7081008 VA: 0x7081008 Slot: 10
	public void UpdateFromDataStore(EntityIndex index) { }

	// RVA: 0x70813D8 Offset: 0x70813D8 VA: 0x70813D8 Slot: 4
	public string[] GetChildren(EntityIndex index) { }

	// RVA: 0x70815B0 Offset: 0x70815B0 VA: 0x70815B0
	public string GetChildByPrefabName(string entityID, string name) { }

	// RVA: 0x7081848 Offset: 0x7081848 VA: 0x7081848 Slot: 19
	public List<string> GetAllParent(string entityID) { }

	// RVA: 0x7081A54 Offset: 0x7081A54 VA: 0x7081A54 Slot: 20
	public string GetParent(string entityID) { }

	// RVA: 0x7081B50 Offset: 0x7081B50 VA: 0x7081B50 Slot: 18
	public bool SetParent(UGCLogicEntity parent, UGCLogicEntity child, bool keepWorldPos) { }

	// RVA: 0x7081D74 Offset: 0x7081D74 VA: 0x7081D74 Slot: 22
	public void AddToWaitList(string nodeID) { }

	// RVA: 0x7081F2C Offset: 0x7081F2C VA: 0x7081F2C Slot: 21
	public void RemoveFromWaitList(string nodeID) { }

	// RVA: 0x7082008 Offset: 0x7082008 VA: 0x7082008 Slot: 16
	public void OnTransformNodeCreated(string nodeID) { }

	// RVA: 0x7082504 Offset: 0x7082504 VA: 0x7082504 Slot: 17
	public void UpdateUnityTransformOnGameObjectChanged(string entityID, GameObject entityObject) { }

	// RVA: 0x708244C Offset: 0x708244C VA: 0x708244C
	public void SetParentByID(string parentID, string childID, bool keepWorldPos) { }

	// RVA: 0x708260C Offset: 0x708260C VA: 0x708260C
	public static float get_PacketLossRateForEditor() { }

	// RVA: 0x70826B8 Offset: 0x70826B8 VA: 0x70826B8
	public static void set_PacketLossRateForEditor(float value) { }

	// RVA: 0x708277C Offset: 0x708277C VA: 0x708277C
	private void ReceiveOrphanTRSState(UGCTransformModule.DeserializedTRSState state) { }

	// RVA: 0x7082960 Offset: 0x7082960 VA: 0x7082960 Slot: 8
	public void ApplyOrphanTRSState(int syncID, string entityID, uint packetID) { }

	// RVA: 0x708011C Offset: 0x708011C VA: 0x708011C
	private void ClearAllOrphanStates() { }

	// RVA: 0x7083084 Offset: 0x7083084 VA: 0x7083084
	internal void ReceiveTRSData(ANHBIMBJLKP data) { }

	[Obsolete]
	// RVA: 0x7083408 Offset: 0x7083408 VA: 0x7083408
	internal void ReceiveTRSDataPB(HNMJIAFJEPN data) { }

	// RVA: 0x707E974 Offset: 0x707E974 VA: 0x707E974
	public string SyncIDToEntityID(int syncID) { }

	// RVA: 0x7083690 Offset: 0x7083690 VA: 0x7083690 Slot: 7
	public bool TrySetNodePacketID(string entityID, uint newPacketID) { }

	// RVA: 0x707E8C0 Offset: 0x707E8C0 VA: 0x707E8C0
	public static bool IsPacketNewer(uint currentPacketID, uint newPacketID) { }

	// RVA: 0x7082E84 Offset: 0x7082E84 VA: 0x7082E84
	public static int CalculatePacketDifference(uint currentPacketID, uint newPacketID) { }

	// RVA: 0x707FD48 Offset: 0x707FD48 VA: 0x707FD48 Slot: 15
	public void OnTick(float gameTime, float deltaTime) { }

	// RVA: 0x70837D4 Offset: 0x70837D4 VA: 0x70837D4
	public void .ctor() { }

	// RVA: 0x70839A0 Offset: 0x70839A0 VA: 0x70839A0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal class DeserializedTRSState : ObjectPoolCallbackBase // TypeDefIndex: 38557
{

	// Fields
	public uint PacketID; // 0x14
	public int SyncID; // 0x18
	public byte Flags; // 0x1C
	public int ParentSyncID; // 0x20
	public Vector3 Position; // 0x24
	public Quaternion Rotation; // 0x30
	public Vector3 Scale; // 0x40
	public Vector3 LinearVelocity; // 0x4C
	public Vector3 AngularVelocity; // 0x58

	// Methods

	// RVA: 0x70832DC Offset: 0x70832DC VA: 0x70832DC
	public void Initialize(uint packetID, AIJCHJGNAHD state) { }

	// RVA: 0x70839F0 Offset: 0x70839F0 VA: 0x70839F0 Slot: 8
	public override void OnCollected() { }

	// RVA: 0x7083B48 Offset: 0x7083B48 VA: 0x7083B48
	public void .ctor() { }

	// RVA: 0x7083B50 Offset: 0x7083B50 VA: 0x7083B50
	public void <>iFixBaseProxy_OnCollected() { }
}
