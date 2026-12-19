// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCVMDebugger // TypeDefIndex: 38343
{

	// Fields
	[CompilerGenerated]
	private UGCVMDebuggerClient <CurrentClient>k__BackingField; // 0x10
	[CompilerGenerated]
	private IUGCVMDebuggerClientNotify <DefaultClientNotify>k__BackingField; // 0x18
	[CompilerGenerated]
	private ulong <InitTime>k__BackingField; // 0x20
	[CompilerGenerated]
	private bool <isDebugSettingApplyed>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <applyDebugSettingTimeout>k__BackingField; // 0x2C
	[CompilerGenerated]
	private KLNCPLBIKCL <debugSettings>k__BackingField; // 0x30
	[CompilerGenerated]
	private long <startDebugTimeSecond>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <debugUserQuited>k__BackingField; // 0x40
	[CompilerGenerated]
	private IGameBridge <gamecore>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <isPaused>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <currentExecCodeID>k__BackingField; // 0x58
	[CompilerGenerated]
	private ulong <guessPlayerGroupID>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <isBotLoaded>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <log2ClientMaxLength>k__BackingField; // 0x6C
	private readonly Dictionary<StackContext, UGCVMDebugger.BytecodeLocation> bytecodeStacks; // 0x70

	// Properties
	public UGCVMDebuggerClient CurrentClient { get; set; }
	public IUGCVMDebuggerClientNotify DefaultClientNotify { get; set; }
	public ulong InitTime { get; set; }
	public bool isDebugSettingApplyed { get; set; }
	public int applyDebugSettingTimeout { get; set; }
	public KLNCPLBIKCL debugSettings { get; set; }
	public long startDebugTimeSecond { get; set; }
	public bool debugUserQuited { get; set; }
	public IGameBridge gamecore { get; set; }
	public bool isPaused { get; set; }
	public string currentExecCodeID { get; set; }
	public ulong guessPlayerGroupID { get; set; }
	public bool isBotLoaded { get; set; }
	public int log2ClientMaxLength { get; set; }
	internal bool IsBytecodeDebugEnabled { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6F7ADF0 Offset: 0x6F7ADF0 VA: 0x6F7ADF0
	public UGCVMDebuggerClient get_CurrentClient() { }

	[CompilerGenerated]
	// RVA: 0x6F7ADF8 Offset: 0x6F7ADF8 VA: 0x6F7ADF8
	private void set_CurrentClient(UGCVMDebuggerClient value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE00 Offset: 0x6F7AE00 VA: 0x6F7AE00
	public IUGCVMDebuggerClientNotify get_DefaultClientNotify() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE08 Offset: 0x6F7AE08 VA: 0x6F7AE08
	private void set_DefaultClientNotify(IUGCVMDebuggerClientNotify value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE10 Offset: 0x6F7AE10 VA: 0x6F7AE10
	public ulong get_InitTime() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE18 Offset: 0x6F7AE18 VA: 0x6F7AE18
	private void set_InitTime(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE20 Offset: 0x6F7AE20 VA: 0x6F7AE20
	public bool get_isDebugSettingApplyed() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE28 Offset: 0x6F7AE28 VA: 0x6F7AE28
	private void set_isDebugSettingApplyed(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE30 Offset: 0x6F7AE30 VA: 0x6F7AE30
	public int get_applyDebugSettingTimeout() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE38 Offset: 0x6F7AE38 VA: 0x6F7AE38
	private void set_applyDebugSettingTimeout(int value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE40 Offset: 0x6F7AE40 VA: 0x6F7AE40
	public KLNCPLBIKCL get_debugSettings() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE48 Offset: 0x6F7AE48 VA: 0x6F7AE48
	private void set_debugSettings(KLNCPLBIKCL value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE50 Offset: 0x6F7AE50 VA: 0x6F7AE50
	public long get_startDebugTimeSecond() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE58 Offset: 0x6F7AE58 VA: 0x6F7AE58
	private void set_startDebugTimeSecond(long value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE60 Offset: 0x6F7AE60 VA: 0x6F7AE60
	public bool get_debugUserQuited() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE68 Offset: 0x6F7AE68 VA: 0x6F7AE68
	private void set_debugUserQuited(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE70 Offset: 0x6F7AE70 VA: 0x6F7AE70
	public IGameBridge get_gamecore() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE78 Offset: 0x6F7AE78 VA: 0x6F7AE78
	private void set_gamecore(IGameBridge value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE80 Offset: 0x6F7AE80 VA: 0x6F7AE80
	public bool get_isPaused() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE88 Offset: 0x6F7AE88 VA: 0x6F7AE88
	private void set_isPaused(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AE90 Offset: 0x6F7AE90 VA: 0x6F7AE90
	public string get_currentExecCodeID() { }

	[CompilerGenerated]
	// RVA: 0x6F7AE98 Offset: 0x6F7AE98 VA: 0x6F7AE98
	private void set_currentExecCodeID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AEA0 Offset: 0x6F7AEA0 VA: 0x6F7AEA0
	public ulong get_guessPlayerGroupID() { }

	[CompilerGenerated]
	// RVA: 0x6F7AEA8 Offset: 0x6F7AEA8 VA: 0x6F7AEA8
	private void set_guessPlayerGroupID(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AEB0 Offset: 0x6F7AEB0 VA: 0x6F7AEB0
	public bool get_isBotLoaded() { }

	[CompilerGenerated]
	// RVA: 0x6F7AEB8 Offset: 0x6F7AEB8 VA: 0x6F7AEB8
	private void set_isBotLoaded(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6F7AEC0 Offset: 0x6F7AEC0 VA: 0x6F7AEC0
	public int get_log2ClientMaxLength() { }

	[CompilerGenerated]
	// RVA: 0x6F7AEC8 Offset: 0x6F7AEC8 VA: 0x6F7AEC8
	private void set_log2ClientMaxLength(int value) { }

	// RVA: 0x6F7AED0 Offset: 0x6F7AED0 VA: 0x6F7AED0
	public void .ctor(IGameBridge gamecore) { }

	// RVA: 0x6F7B130 Offset: 0x6F7B130 VA: 0x6F7B130
	public UGCVMDebuggerClient InitClient(ulong userID, IUGCVMDebuggerClientNotify clientNotify) { }

	// RVA: 0x6F7B260 Offset: 0x6F7B260 VA: 0x6F7B260
	public UGCVMDebuggerClient GetClientByID(ulong userID) { }

	// RVA: 0x6F7B2C0 Offset: 0x6F7B2C0 VA: 0x6F7B2C0
	public Tuple2<bool, ulong> IsNeedBreak(StackContext stack, string codeID) { }

	// RVA: 0x6F7B7FC Offset: 0x6F7B7FC VA: 0x6F7B7FC
	public void OnCodeBreaked(ulong userID, StackContext breakedStack, HJOMBGEIKCP code) { }

	// RVA: 0x6F7C6A4 Offset: 0x6F7C6A4 VA: 0x6F7C6A4
	public Tuple2<string, int> VariableValue2String(object valueInteface) { }

	// RVA: 0x6F7D0F4 Offset: 0x6F7D0F4 VA: 0x6F7D0F4
	private static string FormatFCFloat(float value) { }

	// RVA: 0x6F7D1CC Offset: 0x6F7D1CC VA: 0x6F7D1CC
	private static string QuoteFCString(string value) { }

	// RVA: 0x6F7C70C Offset: 0x6F7C70C VA: 0x6F7C70C
	public Tuple2<string, int> VariableValue2StringWithType(object valueInteface, long valueType) { }

	// RVA: 0x6F7D4EC Offset: 0x6F7D4EC VA: 0x6F7D4EC
	public PCLJHDFDPKE BuildDebugVariable(UGCVMDebuggerContext debugCtx, string name, string codeID, object value) { }

	// RVA: 0x6F7D59C Offset: 0x6F7D59C VA: 0x6F7D59C
	public PCLJHDFDPKE BuildDebugVariableWithType(UGCVMDebuggerContext debugCtx, string name, string codeID, object value, long valueType, long[] elementTypes) { }

	// RVA: 0x6F7D950 Offset: 0x6F7D950 VA: 0x6F7D950
	public string DebugMapKeyToName(object key) { }

	// RVA: 0x6F7DB14 Offset: 0x6F7DB14 VA: 0x6F7DB14
	public void ProcessClientCmd(ulong clientID, uint cmdID, int debuggerCtxID) { }

	// RVA: 0x6F7E344 Offset: 0x6F7E344 VA: 0x6F7E344
	public bool ProcessQueryVariable(ulong clientID, int debuggerCtxID, List<string> variableNameList, out UGCVMDebugVariableQueryResult result) { }

	// RVA: 0x6F7C008 Offset: 0x6F7C008 VA: 0x6F7C008
	public bool ProcessQueryCodeParamVariable(ulong clientID, int debuggerCtxID, out UGCVMDebugCodeParamQueryResult result) { }

	// RVA: 0x6F7F80C Offset: 0x6F7F80C VA: 0x6F7F80C
	public bool ProcessExpandVariable(ulong clientID, int debuggerCtxID, int parentReference, int start, int count, out List<PCLJHDFDPKE> variables) { }

	// RVA: 0x6F7ED0C Offset: 0x6F7ED0C VA: 0x6F7ED0C
	private long[] ResolveCalleeParamTypes(HJOMBGEIKCP code, StackContext stack) { }

	// RVA: 0x6F7E89C Offset: 0x6F7E89C VA: 0x6F7E89C
	private List<int> GetInvokeArgsIndex(HJOMBGEIKCP code) { }

	// RVA: 0x6F7E05C Offset: 0x6F7E05C VA: 0x6F7E05C
	public void Pause() { }

	// RVA: 0x6F7E1FC Offset: 0x6F7E1FC VA: 0x6F7E1FC
	public void Continue(ulong clientID, int debuggerCtxID) { }

	// RVA: 0x6F7FCEC Offset: 0x6F7FCEC VA: 0x6F7FCEC
	public void AddBreakpoint(ulong clientID, string codeID) { }

	// RVA: 0x6F7FDB4 Offset: 0x6F7FDB4 VA: 0x6F7FDB4
	public void SetBreakpoints(ulong clientID, List<string> codeIDList) { }

	// RVA: 0x6F7FF14 Offset: 0x6F7FF14 VA: 0x6F7FF14
	public void RemoveBreakpoint(ulong clientID, string codeID) { }

	// RVA: 0x6F7FFDC Offset: 0x6F7FFDC VA: 0x6F7FFDC
	public void StepOver(ulong clientID, int debuggerCtxID) { }

	// RVA: 0x6F7DC40 Offset: 0x6F7DC40 VA: 0x6F7DC40
	public bool StartStep(ulong clientID, int debuggerCtxID, UGCDebugStepMode mode) { }

	// RVA: 0x6F7A1C4 Offset: 0x6F7A1C4 VA: 0x6F7A1C4
	internal static bool DebugIsSyncCall(HJOMBGEIKCP code) { }

	// RVA: 0x6F7A258 Offset: 0x6F7A258 VA: 0x6F7A258
	internal static bool DebugHasAsyncCall(HJOMBGEIKCP code) { }

	// RVA: 0x6F80148 Offset: 0x6F80148 VA: 0x6F80148
	private static bool DebugValueHasAsyncCall(UGCVarValueDataV2 value) { }

	// RVA: 0x6F78688 Offset: 0x6F78688 VA: 0x6F78688
	public void PreExecCode(StackContext stack, string codeID) { }

	// RVA: 0x6F802F4 Offset: 0x6F802F4 VA: 0x6F802F4
	public void PostExecCode(StackContext stack) { }

	// RVA: 0x6F80388 Offset: 0x6F80388 VA: 0x6F80388
	public string GetCurExecCodeID() { }

	// RVA: 0x6F7BD20 Offset: 0x6F7BD20 VA: 0x6F7BD20
	private void ApplyLocalDebugPause(bool isPaused) { }

	// RVA: 0x6F7B44C Offset: 0x6F7B44C VA: 0x6F7B44C
	internal UGCVMDebugger.BytecodeLocation FindBytecodeLocation(StackContext stack) { }

	// RVA: 0x6F803E0 Offset: 0x6F803E0 VA: 0x6F803E0
	internal StackContext ResolveBytecodeStack(StackContext stack) { }

	// RVA: 0x6F804C0 Offset: 0x6F804C0 VA: 0x6F804C0
	internal void RegisterBytecodeStack(StackContext stack, object execution, int depth, StackContext snapshot) { }

	// RVA: 0x6F805E8 Offset: 0x6F805E8 VA: 0x6F805E8
	internal void UnregisterBytecodeStack(StackContext stack) { }

	// RVA: 0x6F80688 Offset: 0x6F80688 VA: 0x6F80688
	internal void DetachBytecodeStack(StackContext stack) { }

	// RVA: 0x6F8078C Offset: 0x6F8078C VA: 0x6F8078C
	internal void ReleaseBytecodeFrame(StackContext stack, StackContext parent) { }

	// RVA: 0x6F7F5A8 Offset: 0x6F7F5A8 VA: 0x6F7F5A8
	private List<string> BytecodeCallStack(StackContext stack, string codeID) { }

	// RVA: 0x6F809AC Offset: 0x6F809AC VA: 0x6F809AC
	internal bool get_IsBytecodeDebugEnabled() { }

	// RVA: 0x6F7F074 Offset: 0x6F7F074 VA: 0x6F7F074
	private static bool TryReadBytecodeDebugValue(UGCVarValueDataV2 data, StackContext stack, out object value) { }

	// RVA: 0x6F80A00 Offset: 0x6F80A00 VA: 0x6F80A00
	internal bool IsBytecodeContextAttached(UGCVMDebuggerContext context) { }

	// RVA: 0x6F80ABC Offset: 0x6F80ABC VA: 0x6F80ABC
	internal UGCBreakPointWait BreakBytecode(object execution, int depth, StackContext stack, HJOMBGEIKCP code) { }

	// RVA: 0x6F7B5A4 Offset: 0x6F7B5A4 VA: 0x6F7B5A4
	private bool NeedBytecodeBreak(object execution, int depth, string codeID) { }

	// RVA: 0x6F7BB40 Offset: 0x6F7BB40 VA: 0x6F7BB40
	internal void ReleaseBytecodeContexts(object execution) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class BytecodeLocation // TypeDefIndex: 38341
{

	// Fields
	internal object Execution; // 0x10
	internal int Depth; // 0x18
	internal StackContext Snapshot; // 0x20
	internal uint Generation; // 0x28

	// Methods

	// RVA: 0x6F80D94 Offset: 0x6F80D94 VA: 0x6F80D94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 38342
{

	// Fields
	public UGCVMDebugger <>4__this; // 0x10
	public UGCVMDebuggerContext debugCtx; // 0x18
	public List<PCLJHDFDPKE> variables; // 0x20

	// Methods

	// RVA: 0x6F80D9C Offset: 0x6F80D9C VA: 0x6F80D9C
	public void .ctor() { }

	// RVA: 0x6F80DA4 Offset: 0x6F80DA4 VA: 0x6F80DA4
	internal IteratorResultType <ProcessQueryCodeParamVariable>b__0(int index, StackVar stackVar) { }
}
