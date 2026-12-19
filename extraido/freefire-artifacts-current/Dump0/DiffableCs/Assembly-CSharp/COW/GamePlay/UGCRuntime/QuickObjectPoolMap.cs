// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class QuickObjectPoolMap // TypeDefIndex: 38304
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private UGCObjectPool<UGCArchTypeFilter> archTypeFilterPool; // 0x18
	private UGCObjectPool<UGCSimpleValue> ugcValuePool; // 0x20
	private UGCObjectPool<UGCEntityRepData> entityRepDataPool; // 0x28
	private UGCObjectPool<UGCEntityRepDataItem> entityRepDataItemPool; // 0x30
	private UGCObjectPool<StackVar> stackVarPool; // 0x38
	private UGCObjectPool<PCaller> pCallerPool; // 0x40
	private UGCObjectPool<StackVarsMem> stackVarsMemPool; // 0x48
	private UGCObjectPool<CallStackMem> callStackMemPool; // 0x50
	private UGCObjectPool<StackContext> stackContextInterpreterPool; // 0x58
	private UGCObjectPool<UGCCoroutine> coroutinePool; // 0x60
	private UGCObjectPool<WaitForNextFrame> waitForNextFrameAdapterPool; // 0x68
	private UGCObjectPool<UGCWaitForSecondsV2> waitForSecondsAdapterPool; // 0x70
	private UGCObjectPool<WaitForCondition> waitForConditionAdapterPool; // 0x78
	private Dictionary<int, List<List<UGCSimpleValue>>> paramListPool; // 0x80
	private Dictionary<int, List<List<UGCSimpleValue>>> runtimeArgListPool; // 0x88
	private SimplePool entityListPool; // 0x90
	private int lastListCapcity; // 0x98
	private List<List<UGCSimpleValue>> lastList; // 0xA0

	// Methods

	// RVA: 0x6F5027C Offset: 0x6F5027C VA: 0x6F5027C
	public QuickObjectPoolMap Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6F50A74 Offset: 0x6F50A74 VA: 0x6F50A74
	public void AddInitItemOnTick() { }

	// RVA: 0x6F50C14 Offset: 0x6F50C14 VA: 0x6F50C14
	public void StartWarmUp(KLKGABNDALD gameData) { }

	// RVA: 0x6F50FD0 Offset: 0x6F50FD0 VA: 0x6F50FD0
	private float CalculateInitRatio(int entityCount) { }

	// RVA: 0x6F51198 Offset: 0x6F51198 VA: 0x6F51198
	public void StopWarmUp() { }

	// RVA: 0x6F512C4 Offset: 0x6F512C4 VA: 0x6F512C4
	public UGCArchTypeFilter GetArchTypeFilterObjFromPool() { }

	// RVA: 0x6F5134C Offset: 0x6F5134C VA: 0x6F5134C
	public void PutArchTypeFilterObjToPool(IUGCObjectPoolItem item) { }

	// RVA: 0x6F513EC Offset: 0x6F513EC VA: 0x6F513EC
	public UGCSimpleValue GetUGCValueFromPool() { }

	// RVA: 0x6F51474 Offset: 0x6F51474 VA: 0x6F51474
	public void PutUGCValueToPool(IUGCValue item) { }

	// RVA: 0x6F5156C Offset: 0x6F5156C VA: 0x6F5156C
	public UGCEntityRepData GetEntityRepData() { }

	// RVA: 0x6F515F4 Offset: 0x6F515F4 VA: 0x6F515F4
	public void ResetPutEntityRepData(UGCEntityRepData obj) { }

	// RVA: 0x6F51694 Offset: 0x6F51694 VA: 0x6F51694
	public UGCEntityRepDataItem GetEntityRepDataItem() { }

	// RVA: 0x6F5171C Offset: 0x6F5171C VA: 0x6F5171C
	public void ResetPutEntityRepDataItem(UGCEntityRepDataItem obj) { }

	// RVA: 0x6F517BC Offset: 0x6F517BC VA: 0x6F517BC
	public UGCSimpleValue GetCoreValue() { }

	// RVA: 0x6F51844 Offset: 0x6F51844 VA: 0x6F51844
	public void PutCoreValue(UGCSimpleValue item) { }

	// RVA: 0x6F5193C Offset: 0x6F5193C VA: 0x6F5193C
	public StackVar GetStackVar() { }

	// RVA: 0x6F519C4 Offset: 0x6F519C4 VA: 0x6F519C4
	public void PutStackVar(StackVar item) { }

	// RVA: 0x6F51A84 Offset: 0x6F51A84 VA: 0x6F51A84
	public PCaller GetPCaller() { }

	// RVA: 0x6F51B0C Offset: 0x6F51B0C VA: 0x6F51B0C
	public void PutPCaller(PCaller item) { }

	// RVA: 0x6F51BC0 Offset: 0x6F51BC0 VA: 0x6F51BC0
	public StackVarsMem GetStackVarsMem() { }

	// RVA: 0x6F51C48 Offset: 0x6F51C48 VA: 0x6F51C48
	public void PutStackVarsMem(StackVarsMem item) { }

	// RVA: 0x6F51D04 Offset: 0x6F51D04 VA: 0x6F51D04
	public CallStackMem GetCallStackMem() { }

	// RVA: 0x6F51D8C Offset: 0x6F51D8C VA: 0x6F51D8C
	public void PutCallStackMem(CallStackMem item) { }

	// RVA: 0x6F51E48 Offset: 0x6F51E48 VA: 0x6F51E48
	public StackContext GetStackContext() { }

	// RVA: 0x6F51ED0 Offset: 0x6F51ED0 VA: 0x6F51ED0
	public void PutStackContext(StackContext item) { }

	// RVA: 0x6F51F90 Offset: 0x6F51F90 VA: 0x6F51F90
	public UGCCoroutine GetCoroutine() { }

	// RVA: 0x6F52018 Offset: 0x6F52018 VA: 0x6F52018
	public void PutCoroutine(UGCCoroutine item) { }

	// RVA: 0x6F520CC Offset: 0x6F520CC VA: 0x6F520CC
	public WaitForNextFrame GetWaitForNextFrame() { }

	// RVA: 0x6F52154 Offset: 0x6F52154 VA: 0x6F52154
	public void PutWaitForNextFrame(IUGCObjectPoolItem item) { }

	// RVA: 0x6F52208 Offset: 0x6F52208 VA: 0x6F52208
	public UGCWaitForSecondsV2 GetWaitForSeconds() { }

	// RVA: 0x6F52290 Offset: 0x6F52290 VA: 0x6F52290
	public void PutWaitForSeconds(IUGCObjectPoolItem item) { }

	// RVA: 0x6F52344 Offset: 0x6F52344 VA: 0x6F52344
	public WaitForCondition GetWaitForCondition() { }

	// RVA: 0x6F523D4 Offset: 0x6F523D4 VA: 0x6F523D4
	public void PutWaitForCondition(IUGCObjectPoolItem item) { }

	// RVA: 0x6F52488 Offset: 0x6F52488 VA: 0x6F52488
	public List<UGCSimpleValue> GetListUGCValue(int capacity) { }

	// RVA: 0x6F527C0 Offset: 0x6F527C0 VA: 0x6F527C0
	public void PutListUGCValue(List<UGCSimpleValue> item) { }

	// RVA: 0x6F52A4C Offset: 0x6F52A4C VA: 0x6F52A4C
	public List<UGCSimpleValue> GetRuntimeArgList(int capacity) { }

	// RVA: 0x6F52C3C Offset: 0x6F52C3C VA: 0x6F52C3C
	public void PutRuntimeArgList(List<UGCSimpleValue> item) { }

	// RVA: 0x6F52E54 Offset: 0x6F52E54 VA: 0x6F52E54
	public List<UGCLogicEntity> GetEntityList() { }

	// RVA: 0x6F52F20 Offset: 0x6F52F20 VA: 0x6F52F20
	public void PutEntityList(List<UGCLogicEntity> item) { }

	// RVA: 0x6F52FF0 Offset: 0x6F52FF0 VA: 0x6F52FF0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38303
{

	// Fields
	public static readonly QuickObjectPoolMap.<>c <>9; // 0x0
	public static Func<object> <>9__17_0; // 0x8

	// Methods

	// RVA: 0x6F52FF8 Offset: 0x6F52FF8 VA: 0x6F52FF8
	private static void .cctor() { }

	// RVA: 0x6F5305C Offset: 0x6F5305C VA: 0x6F5305C
	public void .ctor() { }

	// RVA: 0x6F53064 Offset: 0x6F53064 VA: 0x6F53064
	internal object <Create>b__17_0() { }
}
