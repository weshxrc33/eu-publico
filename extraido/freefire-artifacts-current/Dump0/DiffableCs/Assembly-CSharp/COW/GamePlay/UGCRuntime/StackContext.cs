// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class StackContext : IUGCObjectPoolItem // TypeDefIndex: 38265
{

	// Fields
	public ScriptScope scope; // 0x10
	public QuickObjectPoolMap objPoolMgr; // 0x18
	public EUGCFuncState invokeState; // 0x20
	public UGCSimpleValue invokeValue; // 0x28
	public IIterator invokeIter; // 0x30
	public List<UGCSimpleValue> invokeArgs; // 0x38
	public CallStackMem callStacks; // 0x40
	public StackVarsMem variables; // 0x48
	public StackContext upStack; // 0x50
	public uint generation; // 0x58
	public UGCVMDebugger vmDebugger; // 0x60
	private string savedExecCodeID; // 0x68
	private bool hasSavedExecCodeID; // 0x70
	public bool CanRecycle; // 0x71
	public int LoopMax; // 0x74

	// Properties
	public UGCRuntime UGCRuntime { get; }

	// Methods

	// RVA: 0x6F36350 Offset: 0x6F36350 VA: 0x6F36350
	public UGCRuntime get_UGCRuntime() { }

	// RVA: 0x6F363B0 Offset: 0x6F363B0 VA: 0x6F363B0
	public StackContext Create(StackContext upStack, ScriptScope scope) { }

	// RVA: 0x6F36868 Offset: 0x6F36868 VA: 0x6F36868
	public void DetachUpStack() { }

	// RVA: 0x6F3691C Offset: 0x6F3691C VA: 0x6F3691C Slot: 4
	public void Reset() { }

	// RVA: 0x6F36BE0 Offset: 0x6F36BE0 VA: 0x6F36BE0
	public ScriptScope GetScope() { }

	// RVA: 0x6F36C38 Offset: 0x6F36C38 VA: 0x6F36C38
	public UGCVMDebugger GetVMDebugger() { }

	// RVA: 0x6F36C90 Offset: 0x6F36C90 VA: 0x6F36C90
	public void SaveExecCodeID(string codeID) { }

	// RVA: 0x6F36D04 Offset: 0x6F36D04 VA: 0x6F36D04
	public bool HasSavedExecCodeID() { }

	// RVA: 0x6F36D5C Offset: 0x6F36D5C VA: 0x6F36D5C
	public bool TryConsumeSavedExecCodeID(out string codeID) { }

	// RVA: 0x6F36E48 Offset: 0x6F36E48 VA: 0x6F36E48
	public List<UGCSimpleValue> InvokeArgs() { }

	// RVA: 0x6F36EA0 Offset: 0x6F36EA0 VA: 0x6F36EA0
	public void SetInvokeArgsPackedArgs(List<UGCVarValueDataV2> args, StackContext stack) { }

	// RVA: 0x6F37130 Offset: 0x6F37130 VA: 0x6F37130
	public void SetInvokeArgs(List<UGCSimpleValue> args) { }

	// RVA: 0x6F373A8 Offset: 0x6F373A8 VA: 0x6F373A8
	public EUGCFuncState InvokeState() { }

	// RVA: 0x6F37400 Offset: 0x6F37400 VA: 0x6F37400
	public void SetInvokeState(EUGCFuncState state) { }

	// RVA: 0x6F37460 Offset: 0x6F37460 VA: 0x6F37460
	public UGCSimpleValue InvokeValue() { }

	// RVA: 0x6F374B8 Offset: 0x6F374B8 VA: 0x6F374B8
	public void SetInvokeValue(object v) { }

	// RVA: 0x6F37524 Offset: 0x6F37524 VA: 0x6F37524
	public void SetInvokeCoreValue(UGCSimpleValue v) { }

	// RVA: 0x6F3759C Offset: 0x6F3759C VA: 0x6F3759C
	public void SetInvokeValueBool(bool v) { }

	// RVA: 0x6F37608 Offset: 0x6F37608 VA: 0x6F37608
	public void SetInvokeValueInt(int v) { }

	// RVA: 0x6F37674 Offset: 0x6F37674 VA: 0x6F37674
	public void SetInvokeValueFloat(float v) { }

	// RVA: 0x6F376EC Offset: 0x6F376EC VA: 0x6F376EC
	public void SetInvokeIter(IIterator iter) { }

	// RVA: 0x6F378B0 Offset: 0x6F378B0 VA: 0x6F378B0
	public PCaller PushStack(HJOMBGEIKCP target, bool popLayerWhenPop) { }

	// RVA: 0x6F379F8 Offset: 0x6F379F8 VA: 0x6F379F8
	public PCaller PopStack() { }

	// RVA: 0x6F37C34 Offset: 0x6F37C34 VA: 0x6F37C34
	public void PushStackLayer() { }

	// RVA: 0x6F37BD8 Offset: 0x6F37BD8 VA: 0x6F37BD8
	public void PopStackLayer() { }

	// RVA: 0x6F37CC0 Offset: 0x6F37CC0 VA: 0x6F37CC0
	public PCaller GetTopPCaller() { }

	// RVA: 0x6F37D20 Offset: 0x6F37D20 VA: 0x6F37D20
	public StackVar DefUpStackVar(long typeID, string varName, UGCSimpleValue varValue, byte options) { }

	[IDTag(0)]
	// RVA: 0x6F384F0 Offset: 0x6F384F0 VA: 0x6F384F0
	public StackVar DefStackVar(long typeID, string varName, UGCSimpleValue varValue, byte options) { }

	[IDTag(2)]
	// RVA: 0x6F38598 Offset: 0x6F38598 VA: 0x6F38598
	public StackVar DefStackVar(string varName, bool varValue) { }

	[IDTag(1)]
	// RVA: 0x6F3896C Offset: 0x6F3896C VA: 0x6F3896C
	public StackVar DefStackVar(string varName, int varValue) { }

	[IDTag(3)]
	// RVA: 0x6F38D30 Offset: 0x6F38D30 VA: 0x6F38D30
	public StackVar DefStackVar(string varName, long varValue) { }

	[IDTag(4)]
	// RVA: 0x6F39104 Offset: 0x6F39104 VA: 0x6F39104
	public StackVar DefStackVar(string varName, float varValue) { }

	// RVA: 0x6F394D8 Offset: 0x6F394D8 VA: 0x6F394D8
	public StackVar DefStackVariable(string varName, object varValue) { }

	// RVA: 0x6F3967C Offset: 0x6F3967C VA: 0x6F3967C
	public StackVar DefCurStackVariable(long typeID, string varName, object varValue, uint option) { }

	// RVA: 0x6F39724 Offset: 0x6F39724 VA: 0x6F39724
	public Tuple2<UGCSimpleValue, bool> GetStackVar(string varName) { }

	// RVA: 0x6F39AF4 Offset: 0x6F39AF4 VA: 0x6F39AF4
	public Tuple2<UGCSimpleValue, bool> GetStackVarByIndex(int index) { }

	// RVA: 0x6F39E60 Offset: 0x6F39E60 VA: 0x6F39E60
	public object GetStackVariable(string varName) { }

	// RVA: 0x6F39F34 Offset: 0x6F39F34 VA: 0x6F39F34
	public void SetStackVar(string varName, object varValue, byte option) { }

	// RVA: 0x6F3A1C4 Offset: 0x6F3A1C4 VA: 0x6F3A1C4
	public void SetStackVarByIndex(string varName, int varIndex, object varValue) { }

	// RVA: 0x6F3A454 Offset: 0x6F3A454 VA: 0x6F3A454
	public Tuple2<UGCSimpleValue, bool> GetScriptVar(string varName) { }

	// RVA: 0x6F3A520 Offset: 0x6F3A520 VA: 0x6F3A520
	public void SetStackVarBool(string varName, bool varValue) { }

	// RVA: 0x6F3A6E8 Offset: 0x6F3A6E8 VA: 0x6F3A6E8
	public void SetStackVarBoolByIndex(string varName, int varIndex, bool varValue) { }

	// RVA: 0x6F3A8CC Offset: 0x6F3A8CC VA: 0x6F3A8CC
	public void SetStackVarInt(string varName, int varValue) { }

	// RVA: 0x6F3AA94 Offset: 0x6F3AA94 VA: 0x6F3AA94
	public void SetStackVarIntByIndex(string varName, int index, int varValue) { }

	// RVA: 0x6F3AC78 Offset: 0x6F3AC78 VA: 0x6F3AC78
	public int GetStackVarInt(string varName) { }

	// RVA: 0x6F3AD40 Offset: 0x6F3AD40 VA: 0x6F3AD40
	public void SetStackVarInt64(string varName, long varValue) { }

	// RVA: 0x6F3AF08 Offset: 0x6F3AF08 VA: 0x6F3AF08
	public void SetStackVarInt64ByIndex(string varName, int varIndex, long varValue) { }

	// RVA: 0x6F3B0EC Offset: 0x6F3B0EC VA: 0x6F3B0EC
	public void SetStackVarFloat(string varName, float varValue) { }

	// RVA: 0x6F3B2C8 Offset: 0x6F3B2C8 VA: 0x6F3B2C8
	public void SetStackVarFloatByIndex(string varName, int varIndex, float varValue) { }

	// RVA: 0x6F3B4AC Offset: 0x6F3B4AC VA: 0x6F3B4AC
	public void ResetLoopCountInOneFrame() { }

	// RVA: 0x6F3B50C Offset: 0x6F3B50C VA: 0x6F3B50C
	public void SetStackVarVec2(string varName, Vector2 varValue) { }

	// RVA: 0x6F3B6F4 Offset: 0x6F3B6F4 VA: 0x6F3B6F4
	public void SetStackVarVec2ByIndex(string varName, int varIndex, Vector2 varValue) { }

	// RVA: 0x6F3B8E4 Offset: 0x6F3B8E4 VA: 0x6F3B8E4
	public void SetStackVarVec3(string varName, Vector3 varValue) { }

	// RVA: 0x6F3BAEC Offset: 0x6F3BAEC VA: 0x6F3BAEC
	public void SetStackVarVec3ByIndex(string varName, int varIndex, Vector3 varValue) { }

	// RVA: 0x6F3BCFC Offset: 0x6F3BCFC VA: 0x6F3BCFC
	public void SetStackVarQuaternion(string varName, Quaternion varValue) { }

	// RVA: 0x6F3BF10 Offset: 0x6F3BF10 VA: 0x6F3BF10
	public void SetStackVarQuaternionByIndex(string varName, int varIndex, Quaternion varValue) { }

	// RVA: 0x6F3C12C Offset: 0x6F3C12C VA: 0x6F3C12C
	public HJOMBGEIKCP GetFuncTarget(string funcID) { }

	// RVA: 0x6F3C198 Offset: 0x6F3C198 VA: 0x6F3C198
	public string DebugGetStackIDString() { }

	[IDTag(1)]
	// RVA: 0x6F3C398 Offset: 0x6F3C398 VA: 0x6F3C398
	public EUGCFuncState InitFunctionStateWithValue(EUGCFuncState state, object v) { }

	[IDTag(0)]
	// RVA: 0x6F3C424 Offset: 0x6F3C424 VA: 0x6F3C424
	public EUGCFuncState InitFunctionStateWithValue(EUGCFuncState state, bool v) { }

	[IDTag(3)]
	// RVA: 0x6F3C4B0 Offset: 0x6F3C4B0 VA: 0x6F3C4B0
	public EUGCFuncState InitFunctionStateWithValue(EUGCFuncState state, int v) { }

	[IDTag(6)]
	// RVA: 0x6F3C544 Offset: 0x6F3C544 VA: 0x6F3C544
	public EUGCFuncState InitFunctionStateWithValue(EUGCFuncState state, long v) { }

	[IDTag(2)]
	// RVA: 0x6F3C5D8 Offset: 0x6F3C5D8 VA: 0x6F3C5D8
	public EUGCFuncState InitFunctionStateWithValue(EUGCFuncState state, float v) { }

	[IDTag(7)]
	// RVA: 0x6F3C66C Offset: 0x6F3C66C VA: 0x6F3C66C
	public EUGCFuncState InitFunctionStateWithValue(EUGCFuncState state, Vector2 v) { }

	[IDTag(4)]
	// RVA: 0x6F3C70C Offset: 0x6F3C70C VA: 0x6F3C70C
	public EUGCFuncState InitFunctionStateWithValue(EUGCFuncState state, Vector3 v) { }

	[IDTag(5)]
	// RVA: 0x6F3C7C4 Offset: 0x6F3C7C4 VA: 0x6F3C7C4
	public EUGCFuncState InitFunctionStateWithValue(EUGCFuncState state, Quaternion v) { }

	// RVA: 0x6F3C888 Offset: 0x6F3C888 VA: 0x6F3C888
	public EUGCFuncState InitFunctionEndState() { }

	// RVA: 0x6F3C8F8 Offset: 0x6F3C8F8 VA: 0x6F3C8F8
	public IGameBridge BridgingGame() { }

	// RVA: 0x6F3C960 Offset: 0x6F3C960 VA: 0x6F3C960
	public void SetStackVariable(string varName, object varValue, uint option = 0) { }

	// RVA: 0x6F3C9E8 Offset: 0x6F3C9E8 VA: 0x6F3C9E8
	public List<string> DebugGetStackIDArray(string runningCodeID) { }

	// RVA: 0x6F3CCAC Offset: 0x6F3CCAC VA: 0x6F3CCAC
	public void .ctor() { }
}
