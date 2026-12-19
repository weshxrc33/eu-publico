// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class ScriptScope : IUGCGraph // TypeDefIndex: 38264
{

	// Fields
	private BKLCNOOFKHN scriptData; // 0x10
	public QuickObjectPoolMap objPoolMgr; // 0x18
	private int concurrencyMax; // 0x20
	private Dictionary<string, UGCSimpleValue> scriptVars; // 0x28
	private Dictionary<string, int> scriptVarIndexes; // 0x30
	private UGCSimpleValue[] scriptVarSlots; // 0x38
	private Dictionary<string, HJOMBGEIKCP> functions; // 0x40
	private List<UGCEventRecord> eventRecords; // 0x48
	private List<UGCCoroutine> coroutines; // 0x50
	private int coroutineCnt; // 0x58
	private ulong lastCoroutineErrorTick; // 0x60
	private ulong tickCount; // 0x68
	private bool isDone; // 0x70
	public UGCLogicEntity owner; // 0x78
	public UGCRuntime runtime; // 0x80

	// Methods

	// RVA: 0x6EF7CF8 Offset: 0x6EF7CF8 VA: 0x6EF7CF8 Slot: 5
	public void UnloadGraph(bool dispatchEvent) { }

	// RVA: 0x6EF827C Offset: 0x6EF827C VA: 0x6EF827C Slot: 7
	public BKLCNOOFKHN GraphData() { }

	// RVA: 0x6EF82D4 Offset: 0x6EF82D4 VA: 0x6EF82D4
	public ScriptScope Create(BKLCNOOFKHN scriptData, UGCLogicEntity owner, UGCRuntime runtime, int concurrencyMax) { }

	// RVA: 0x6EF83B0 Offset: 0x6EF83B0 VA: 0x6EF83B0 Slot: 9
	public UGCLogicEntity OwnerEntity() { }

	// RVA: 0x6EF8408 Offset: 0x6EF8408 VA: 0x6EF8408
	public QuickObjectPoolMap ObjectPool() { }

	// RVA: 0x6EF8468 Offset: 0x6EF8468 VA: 0x6EF8468 Slot: 4
	public void LoadGraph(BKLCNOOFKHN graph) { }

	// RVA: 0x6EF94A4 Offset: 0x6EF94A4 VA: 0x6EF94A4 Slot: 10
	public long GetPropertyType(string propertyID) { }

	// RVA: 0x6EF952C Offset: 0x6EF952C VA: 0x6EF952C
	public bool TryGetPropertyType(string propertyID, out long propertyType) { }

	// RVA: 0x6EF901C Offset: 0x6EF901C VA: 0x6EF901C
	private void InitScriptVarSlots(BKLCNOOFKHN graph) { }

	[IDTag(0)]
	// RVA: 0x6EF97DC Offset: 0x6EF97DC VA: 0x6EF97DC
	public void SetScriptVar(string varName, UGCSimpleValue varValue) { }

	[IDTag(1)]
	// RVA: 0x6EF9F38 Offset: 0x6EF9F38 VA: 0x6EF9F38
	internal void SetScriptVar(int varIndex, string varName, UGCSimpleValue varValue) { }

	// RVA: 0x6EF9870 Offset: 0x6EF9870 VA: 0x6EF9870
	private UGCSimpleValue GetOrCreateScriptVar(int varIndex, string varName, bool logMissing) { }

	// RVA: 0x6EF9ADC Offset: 0x6EF9ADC VA: 0x6EF9ADC
	private void AssignScriptVarValue(string varName, UGCSimpleValue scriptV, UGCSimpleValue varValue) { }

	[IDTag(0)]
	// RVA: 0x6EFA0D0 Offset: 0x6EFA0D0 VA: 0x6EFA0D0
	public UGCSimpleValue GetScriptVar(string varName) { }

	[IDTag(1)]
	// RVA: 0x6EF9FD4 Offset: 0x6EF9FD4 VA: 0x6EF9FD4
	internal UGCSimpleValue GetScriptVar(int varIndex, string varName) { }

	// RVA: 0x6EFA18C Offset: 0x6EFA18C VA: 0x6EFA18C
	internal UGCSimpleValue GetScriptVarByIndex(int varIndex) { }

	// RVA: 0x6EFA218 Offset: 0x6EFA218 VA: 0x6EFA218
	internal bool TryGetPropertyIndex(string propertyID, out int propertyIndex) { }

	// RVA: 0x6EFA2F0 Offset: 0x6EFA2F0 VA: 0x6EFA2F0 Slot: 8
	public HJOMBGEIKCP GetFunction(string funcID) { }

	// RVA: 0x6EF9228 Offset: 0x6EF9228 VA: 0x6EF9228
	private void CompileRuntimeBytecode(BKLCNOOFKHN graph) { }

	// RVA: 0x6EFA3AC Offset: 0x6EFA3AC VA: 0x6EFA3AC
	private void CompileRuntimeBytecodeFunc(HJOMBGEIKCP target) { }

	// RVA: 0x6EFA5BC Offset: 0x6EFA5BC VA: 0x6EFA5BC
	internal bool TryResolvePropertyType(string graphID, string propertyID, out long propertyType) { }

	// RVA: 0x6EFA808 Offset: 0x6EFA808 VA: 0x6EFA808
	internal bool TryResolvePropertyIndex(string graphID, string propertyID, out int propertyIndex) { }

	// RVA: 0x6EFAA9C Offset: 0x6EFAA9C VA: 0x6EFAA9C
	internal bool TryResolveFunction(string graphID, string funcID, out HJOMBGEIKCP target, out ScriptScope targetScope) { }

	// RVA: 0x6EFA6F4 Offset: 0x6EFA6F4 VA: 0x6EFA6F4
	private BKLCNOOFKHN FindGraphDataForCompile(string graphID) { }

	// RVA: 0x6EF95F0 Offset: 0x6EF95F0 VA: 0x6EF95F0
	private static bool TryGetPropertyTypeFromGraph(BKLCNOOFKHN graphData, string propertyID, out long propertyType) { }

	// RVA: 0x6EFA944 Offset: 0x6EFA944 VA: 0x6EFA944
	private static bool TryGetPropertyIndexFromGraph(BKLCNOOFKHN graphData, string propertyID, out int propertyIndex) { }

	// RVA: 0x6EFAC6C Offset: 0x6EFAC6C VA: 0x6EFAC6C
	private static HJOMBGEIKCP GetFunctionFromGraph(BKLCNOOFKHN graphData, string funcID) { }

	// RVA: 0x6EFAE90 Offset: 0x6EFAE90 VA: 0x6EFAE90
	public HJOMBGEIKCP GetFunctionByIndex(int funcIndex) { }

	// RVA: 0x6EFAF68 Offset: 0x6EFAF68 VA: 0x6EFAF68
	public void Reset() { }

	// RVA: 0x6EFB03C Offset: 0x6EFB03C VA: 0x6EFB03C Slot: 6
	public void OnTick() { }

	// RVA: 0x6EFB1E4 Offset: 0x6EFB1E4 VA: 0x6EFB1E4
	public bool IsDone() { }

	// RVA: 0x6EFB244 Offset: 0x6EFB244 VA: 0x6EFB244
	public bool CheckCoroutineConcurrencyMax() { }

	// RVA: 0x6EF7BF0 Offset: 0x6EF7BF0 VA: 0x6EF7BF0
	public IIterator StartCoroutineArgs(HJOMBGEIKCP target, List<UGCSimpleValue> args, StackContext upStack, bool recordGraphExecution = false) { }

	// RVA: 0x6EFB7B0 Offset: 0x6EFB7B0 VA: 0x6EFB7B0
	public IIterator StartCoroutinePackedArgs(HJOMBGEIKCP target, List<UGCVarValueDataV2> args, StackContext upStack) { }

	// RVA: 0x6EFB4DC Offset: 0x6EFB4DC VA: 0x6EFB4DC
	private IIterator StartCoroutineInternal(HJOMBGEIKCP target, StackContext invokeStack, StackContext upStack) { }

	// RVA: 0x6EFB8AC Offset: 0x6EFB8AC VA: 0x6EFB8AC
	private HJOMBGEIKCP ResolveRuntimeBytecodeTarget(HJOMBGEIKCP target) { }

	// RVA: 0x6EFB9A8 Offset: 0x6EFB9A8 VA: 0x6EFB9A8
	private bool ShouldUseRuntimeBytecode(HJOMBGEIKCP target) { }

	// RVA: 0x6EFBA30 Offset: 0x6EFBA30 VA: 0x6EFBA30 Slot: 11
	public bool GetPropertyBool(string propertyID) { }

	// RVA: 0x6EFBAB4 Offset: 0x6EFBAB4 VA: 0x6EFBAB4 Slot: 12
	public int GetPropertyInt(string propertyID) { }

	// RVA: 0x6EFBB38 Offset: 0x6EFBB38 VA: 0x6EFBB38 Slot: 13
	public long GetPropertyInt64(string propertyID) { }

	// RVA: 0x6EFBBBC Offset: 0x6EFBBBC VA: 0x6EFBBBC Slot: 14
	public float GetPropertyFloat(string propertyID) { }

	// RVA: 0x6EFBC44 Offset: 0x6EFBC44 VA: 0x6EFBC44 Slot: 15
	public Vector2 GetPropertyVector2(string propertyID) { }

	// RVA: 0x6EFBD04 Offset: 0x6EFBD04 VA: 0x6EFBD04 Slot: 16
	public Vector3 GetPropertyVector3(string propertyID) { }

	// RVA: 0x6EFBDBC Offset: 0x6EFBDBC VA: 0x6EFBDBC Slot: 17
	public void SetProperty(string propertyID, object value) { }

	// RVA: 0x6EFBF30 Offset: 0x6EFBF30 VA: 0x6EFBF30 Slot: 18
	public void SetPropertyBool(string propertyID, bool value) { }

	[IDTag(0)]
	// RVA: 0x6EFC104 Offset: 0x6EFC104 VA: 0x6EFC104 Slot: 19
	public void SetPropertyInt(string propertyID, int value) { }

	[IDTag(1)]
	// RVA: 0x6EFC2D0 Offset: 0x6EFC2D0 VA: 0x6EFC2D0
	internal void SetPropertyInt(int propertyIndex, string propertyID, int value) { }

	// RVA: 0x6EFC3BC Offset: 0x6EFC3BC VA: 0x6EFC3BC Slot: 20
	public void SetPropertyInt64(string propertyID, long value) { }

	[IDTag(0)]
	// RVA: 0x6EFC590 Offset: 0x6EFC590 VA: 0x6EFC590 Slot: 21
	public void SetPropertyFloat(string propertyID, float value) { }

	[IDTag(1)]
	// RVA: 0x6EFC75C Offset: 0x6EFC75C VA: 0x6EFC75C
	internal void SetPropertyFloat(int propertyIndex, string propertyID, float value) { }

	// RVA: 0x6EFC85C Offset: 0x6EFC85C VA: 0x6EFC85C Slot: 22
	public void SetPropertyVector2(string propertyID, Vector2 value) { }

	// RVA: 0x6EFC9F0 Offset: 0x6EFC9F0 VA: 0x6EFC9F0 Slot: 23
	public void SetPropertyVector3(string propertyID, Vector3 value) { }

	// RVA: 0x6EFCBA0 Offset: 0x6EFCBA0 VA: 0x6EFCBA0
	public void SetPropertyQuaternion(string propertyID, Quaternion value) { }

	// RVA: 0x6EFCD5C Offset: 0x6EFCD5C VA: 0x6EFCD5C
	public void .ctor() { }
}
