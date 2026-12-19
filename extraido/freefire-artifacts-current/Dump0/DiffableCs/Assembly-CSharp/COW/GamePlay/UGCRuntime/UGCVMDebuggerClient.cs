// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCVMDebuggerClient // TypeDefIndex: 38340
{

	// Fields
	[CompilerGenerated]
	private ulong <UserID>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <NextContextID>k__BackingField; // 0x18
	[CompilerGenerated]
	private Dictionary<string, UGCVMDebuggerBreakPointStatus> <CurrentBreakpoints>k__BackingField; // 0x20
	[CompilerGenerated]
	private List<UGCVMDebuggerContext> <ActiveDebuggerContext>k__BackingField; // 0x28
	[CompilerGenerated]
	private IUGCVMDebuggerClientNotify <Notify>k__BackingField; // 0x30
	private UGCVMDebuggerContext stepMatch; // 0x38
	private StackContext stepMatchStack; // 0x40
	private uint stepMatchGeneration; // 0x48
	[CompilerGenerated]
	private uint <AutoHealingTime>k__BackingField; // 0x4C
	[CompilerGenerated]
	private ulong <AutoHealingUserID>k__BackingField; // 0x50

	// Properties
	public ulong UserID { get; set; }
	public int NextContextID { get; set; }
	public Dictionary<string, UGCVMDebuggerBreakPointStatus> CurrentBreakpoints { get; set; }
	public List<UGCVMDebuggerContext> ActiveDebuggerContext { get; set; }
	public IUGCVMDebuggerClientNotify Notify { get; set; }
	public uint AutoHealingTime { get; set; }
	public ulong AutoHealingUserID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6F79218 Offset: 0x6F79218 VA: 0x6F79218
	public ulong get_UserID() { }

	[CompilerGenerated]
	// RVA: 0x6F79220 Offset: 0x6F79220 VA: 0x6F79220
	public void set_UserID(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x6F79228 Offset: 0x6F79228 VA: 0x6F79228
	public int get_NextContextID() { }

	[CompilerGenerated]
	// RVA: 0x6F79230 Offset: 0x6F79230 VA: 0x6F79230
	public void set_NextContextID(int value) { }

	[CompilerGenerated]
	// RVA: 0x6F79238 Offset: 0x6F79238 VA: 0x6F79238
	public Dictionary<string, UGCVMDebuggerBreakPointStatus> get_CurrentBreakpoints() { }

	[CompilerGenerated]
	// RVA: 0x6F79240 Offset: 0x6F79240 VA: 0x6F79240
	public void set_CurrentBreakpoints(Dictionary<string, UGCVMDebuggerBreakPointStatus> value) { }

	[CompilerGenerated]
	// RVA: 0x6F79248 Offset: 0x6F79248 VA: 0x6F79248
	public List<UGCVMDebuggerContext> get_ActiveDebuggerContext() { }

	[CompilerGenerated]
	// RVA: 0x6F79250 Offset: 0x6F79250 VA: 0x6F79250
	public void set_ActiveDebuggerContext(List<UGCVMDebuggerContext> value) { }

	[CompilerGenerated]
	// RVA: 0x6F79258 Offset: 0x6F79258 VA: 0x6F79258
	public IUGCVMDebuggerClientNotify get_Notify() { }

	[CompilerGenerated]
	// RVA: 0x6F79260 Offset: 0x6F79260 VA: 0x6F79260
	public void set_Notify(IUGCVMDebuggerClientNotify value) { }

	[CompilerGenerated]
	// RVA: 0x6F79268 Offset: 0x6F79268 VA: 0x6F79268
	public uint get_AutoHealingTime() { }

	[CompilerGenerated]
	// RVA: 0x6F79270 Offset: 0x6F79270 VA: 0x6F79270
	public void set_AutoHealingTime(uint value) { }

	[CompilerGenerated]
	// RVA: 0x6F79278 Offset: 0x6F79278 VA: 0x6F79278
	public ulong get_AutoHealingUserID() { }

	[CompilerGenerated]
	// RVA: 0x6F79280 Offset: 0x6F79280 VA: 0x6F79280
	public void set_AutoHealingUserID(ulong value) { }

	// RVA: 0x6F79288 Offset: 0x6F79288 VA: 0x6F79288
	public UGCVMDebuggerClient Init() { }

	// RVA: 0x6F793BC Offset: 0x6F793BC VA: 0x6F793BC
	public UGCVMDebuggerContext AddDebugContext(StackContext attachStackContext, HJOMBGEIKCP code) { }

	// RVA: 0x6F79854 Offset: 0x6F79854 VA: 0x6F79854
	public bool IsNeedBreakByStep(StackContext stack, string codeID) { }

	// RVA: 0x6F79D28 Offset: 0x6F79D28 VA: 0x6F79D28
	public bool IsNeedBreak(StackContext stack, string codeID) { }

	// RVA: 0x6F79E7C Offset: 0x6F79E7C VA: 0x6F79E7C
	private void MatchStepAtBreakpoint(StackContext stack) { }

	// RVA: 0x6F7A428 Offset: 0x6F7A428 VA: 0x6F7A428
	public UGCVMDebuggerContext GetDebuggerContext(int debuggerCtxID) { }

	// RVA: 0x6F7A5D8 Offset: 0x6F7A5D8 VA: 0x6F7A5D8
	public void StepOver(int debuggerCtxID) { }

	// RVA: 0x6F7A7D8 Offset: 0x6F7A7D8 VA: 0x6F7A7D8
	public Tuple<string, uint, StackContext> Continue(int debuggerCtxID) { }

	// RVA: 0x6F7AB44 Offset: 0x6F7AB44 VA: 0x6F7AB44
	public void AddBreakpoint(string codeID) { }

	// RVA: 0x6F7AC28 Offset: 0x6F7AC28 VA: 0x6F7AC28
	public void RemoveBreakpoint(string codeID) { }

	// RVA: 0x6F7ACD0 Offset: 0x6F7ACD0 VA: 0x6F7ACD0
	public void ContinueBreakpoint(string codeID, uint stackGen, StackContext stack, bool isContinue) { }

	// RVA: 0x6F78568 Offset: 0x6F78568 VA: 0x6F78568
	public void RemoveDebugContext(UGCVMDebuggerContext debuggerContext) { }

	// RVA: 0x6F7ADE8 Offset: 0x6F7ADE8 VA: 0x6F7ADE8
	public void .ctor() { }
}
