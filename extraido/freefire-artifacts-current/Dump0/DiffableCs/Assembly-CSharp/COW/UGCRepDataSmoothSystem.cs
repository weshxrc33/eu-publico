// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UGCRepDataSmoothSystem // TypeDefIndex: 25107
{

	// Fields
	private UGCEntityDataStore m_DataStore; // 0x10
	private const float C_DEFAULT_INTERNAL_30FPS = 0.033;
	private const float C_DEFAULT_INTERNAL_15FPS = 0.066;
	public static float ServerInterval; // 0x0
	private float RealDeltaRatio; // 0x18
	private float ClientInterval; // 0x1C
	private List<UGCRepDataSmoothSystem.Handle> m_HandleList; // 0x20
	private Dictionary<string, Dictionary<long, int>> m_HandleMap; // 0x28

	// Methods

	// RVA: 0x45ACC28 Offset: 0x45ACC28 VA: 0x45ACC28
	public void .ctor(UGCEntityDataStore ds) { }

	// RVA: 0x45ACDF0 Offset: 0x45ACDF0 VA: 0x45ACDF0
	public void Destroy() { }

	// RVA: 0x45ACD2C Offset: 0x45ACD2C VA: 0x45ACD2C
	private void CalculateInterval() { }

	// RVA: 0x45A4A4C Offset: 0x45A4A4C VA: 0x45A4A4C
	public bool ContainsHandle(string entityID, long propId) { }

	// RVA: 0x45ACE58 Offset: 0x45ACE58 VA: 0x45ACE58
	private bool TryGetNewHandle(string entityID, long propId, out UGCRepDataSmoothSystem.Handle handle) { }

	// RVA: 0x45AD444 Offset: 0x45AD444 VA: 0x45AD444
	private bool TryGetExistingHandle(string entityID, long propId, out UGCRepDataSmoothSystem.Handle handle) { }

	// RVA: 0x45A4B54 Offset: 0x45A4B54 VA: 0x45A4B54
	public void ReleaseHandle(string entityID, long propId) { }

	// RVA: 0x45AD5F4 Offset: 0x45AD5F4 VA: 0x45AD5F4
	public void SetEnergySavingMode(bool enable) { }

	// RVA: 0x45AD6D8 Offset: 0x45AD6D8 VA: 0x45AD6D8
	public void Update() { }

	// RVA: 0x45ADA24 Offset: 0x45ADA24 VA: 0x45ADA24
	private void NotifyDataStore(UGCRepDataSmoothSystem.Handle handle) { }

	// RVA: 0x45A46A8 Offset: 0x45A46A8 VA: 0x45A46A8
	public void ReceiveTargetValueFromServer(string entityID, long propID, MHDKAEGNGCO targetValue) { }

	// RVA: 0x45AE268 Offset: 0x45AE268 VA: 0x45AE268
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DefaultMember("Item")]
public class Vector4Queue // TypeDefIndex: 25105
{

	// Fields
	private List<Vector4> m_List; // 0x10

	// Properties
	public int Count { get; }
	public Vector4 Item { get; }

	// Methods

	// RVA: 0x45AE2BC Offset: 0x45AE2BC VA: 0x45AE2BC
	public void EnqueueVector(Vector4 value) { }

	// RVA: 0x45AE3F8 Offset: 0x45AE3F8 VA: 0x45AE3F8
	public Vector4 Dequeue() { }

	// RVA: 0x45AE57C Offset: 0x45AE57C VA: 0x45AE57C
	public int get_Count() { }

	// RVA: 0x45AD2D8 Offset: 0x45AD2D8 VA: 0x45AD2D8
	public void Clear() { }

	// RVA: 0x45AE5FC Offset: 0x45AE5FC VA: 0x45AE5FC
	public Vector4 get_Item(int index) { }

	// RVA: 0x45AE69C Offset: 0x45AE69C VA: 0x45AE69C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Handle // TypeDefIndex: 25106
{

	// Fields
	public bool IsAllocated; // 0x10
	public bool IsRunning; // 0x11
	public string EntityID; // 0x18
	public long PropID; // 0x20
	public long PropType; // 0x28
	public float ElapsedRatio; // 0x30
	public Vector4 StartValue; // 0x34
	private Vector4 m_TargetValue; // 0x44
	private UGCRepDataSmoothSystem.Vector4Queue m_PendingTargetQueue; // 0x58
	public Vector4 LerpedValue; // 0x60
	private const int SKIPSTEPTHRESHOLD = 10;
	private const int MAXSKIPSTEPS = 5;

	// Properties
	public Vector4 TargetValue { get; set; }
	public UGCRepDataSmoothSystem.Vector4Queue PendingTargetQueue { get; }

	// Methods

	// RVA: 0x45AD9C4 Offset: 0x45AD9C4 VA: 0x45AD9C4
	public Vector4 get_TargetValue() { }

	// RVA: 0x45AE728 Offset: 0x45AE728 VA: 0x45AE728
	public void set_TargetValue(Vector4 value) { }

	// RVA: 0x45AD280 Offset: 0x45AD280 VA: 0x45AD280
	public UGCRepDataSmoothSystem.Vector4Queue get_PendingTargetQueue() { }

	// RVA: 0x45ADC08 Offset: 0x45ADC08 VA: 0x45ADC08
	public bool RefreshNextTarget() { }

	// RVA: 0x45AE7C4 Offset: 0x45AE7C4 VA: 0x45AE7C4
	private int GetSkipStep() { }

	// RVA: 0x45ADDB0 Offset: 0x45ADDB0 VA: 0x45ADDB0
	public void Finished() { }

	// RVA: 0x45ADE68 Offset: 0x45ADE68 VA: 0x45ADE68
	public void AddTargetValue(MHDKAEGNGCO newval) { }

	// RVA: 0x45AE050 Offset: 0x45AE050 VA: 0x45AE050
	public Vector4 GetTailValue() { }

	// RVA: 0x45AE1E4 Offset: 0x45AE1E4 VA: 0x45AE1E4
	public void CheckShouldStart() { }

	// RVA: 0x45AD360 Offset: 0x45AD360 VA: 0x45AD360
	public void .ctor() { }
}
