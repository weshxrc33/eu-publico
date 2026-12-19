// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCPhysicsManager : IUGCRunner<GOMNMIEHAGH> // TypeDefIndex: 33454
{

	// Fields
	public const uint NUM_UGC_LAYERS = 32;
	public const int DEFAULT_LAYER_INDEX = 0;
	public readonly uint DEFAULT_LAYER; // 0x10
	private readonly uint[] m_collisionMatrix; // 0x18
	[CompilerGenerated]
	private float <CCTCollisionThreshold>k__BackingField; // 0x20
	private const float DEFAULT_CCT_COLLISION_THRESHOLD = 200;
	private Vector3 m_OriginalGravity; // 0x24
	public static bool EnableTrsSync; // 0x0
	public static uint TrsSyncSmoothingMethod; // 0x4
	public static float TrsSyncMaxErrorAccumulationSeconds; // 0x8
	public static float TrsSyncMinError; // 0xC
	public static float TrsSyncMaxPositionError; // 0x10
	public static float TrsSyncPredictRatio; // 0x14
	public static float TrsSyncPredictBlendRatio; // 0x18
	private UGCPhysicsModule m_ClientModule; // 0x30

	// Properties
	public float CCTCollisionThreshold { get; set; }
	private UGCPhysicsModule ClientModule { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x595CBA4 Offset: 0x595CBA4 VA: 0x595CBA4
	public float get_CCTCollisionThreshold() { }

	[CompilerGenerated]
	// RVA: 0x595CBAC Offset: 0x595CBAC VA: 0x595CBAC
	private void set_CCTCollisionThreshold(float value) { }

	// RVA: 0x595CBB4 Offset: 0x595CBB4 VA: 0x595CBB4
	private UGCPhysicsModule get_ClientModule() { }

	// RVA: 0x595CD38 Offset: 0x595CD38 VA: 0x595CD38 Slot: 4
	public bool LoadRuntimeData(GOMNMIEHAGH runtimeData) { }

	// RVA: 0x595E388 Offset: 0x595E388 VA: 0x595E388 Slot: 5
	public bool UnloadRuntimeData() { }

	// RVA: 0x595E4EC Offset: 0x595E4EC VA: 0x595E4EC
	public NPGKLIBNPJI GetPlayerCCTConfig() { }

	// RVA: 0x595E58C Offset: 0x595E58C VA: 0x595E58C
	public int GetPlayerPhysicalLayerIndex() { }

	// RVA: 0x595E5FC Offset: 0x595E5FC VA: 0x595E5FC
	public uint GetPlayerExtraLayerCollisionMask() { }

	// RVA: 0x595E778 Offset: 0x595E778 VA: 0x595E778
	public bool UsePhysicalCCTForPlayer() { }

	// RVA: 0x595E824 Offset: 0x595E824 VA: 0x595E824
	public NPGKLIBNPJI GetCCTConfig(string entityID) { }

	// RVA: 0x595EC34 Offset: 0x595EC34 VA: 0x595EC34
	public uint LayerIndexToLayer(int layerIndex) { }

	// RVA: 0x595E6DC Offset: 0x595E6DC VA: 0x595E6DC
	public static int ConvertGSLayer2ClientExtraLayer(int layerIndex) { }

	// RVA: 0x595EC98 Offset: 0x595EC98 VA: 0x595EC98
	public uint ConvertToClientPhysicalLayer(int physicalLayerIndex) { }

	// RVA: 0x595ED9C Offset: 0x595ED9C VA: 0x595ED9C
	public void .ctor() { }

	// RVA: 0x595EE14 Offset: 0x595EE14 VA: 0x595EE14
	private static void .cctor() { }
}
