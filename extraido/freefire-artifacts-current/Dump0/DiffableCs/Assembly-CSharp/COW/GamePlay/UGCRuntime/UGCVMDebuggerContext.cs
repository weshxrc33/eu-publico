// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCVMDebuggerContext // TypeDefIndex: 38337
{

	// Fields
	internal object BytecodeExecution; // 0x10
	internal int BytecodeDepth; // 0x18
	internal bool BytecodeStepInto; // 0x1C
	[CompilerGenerated]
	private UGCDebugStepMode <StepMode>k__BackingField; // 0x1D
	internal List<UGCDebugCaller> StepCallers; // 0x20
	[CompilerGenerated]
	private StackContext <CurStack>k__BackingField; // 0x28
	[CompilerGenerated]
	private uint <CurStackGen>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <CurBreakpointCodeID>k__BackingField; // 0x38
	[CompilerGenerated]
	private HJOMBGEIKCP <CurCode>k__BackingField; // 0x40
	[CompilerGenerated]
	private UGCVMDebuggerClient <Client>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <IsNextCodeBreak>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <IsContinueRun>k__BackingField; // 0x51
	[CompilerGenerated]
	private int <ID>k__BackingField; // 0x54
	[CompilerGenerated]
	private Dictionary<int, UGCDebugVariableReference> <VariableReferences>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <NextVariableReference>k__BackingField; // 0x60

	// Properties
	public UGCDebugStepMode StepMode { get; set; }
	public StackContext CurStack { get; set; }
	public uint CurStackGen { get; set; }
	public string CurBreakpointCodeID { get; set; }
	public HJOMBGEIKCP CurCode { get; set; }
	public UGCVMDebuggerClient Client { get; set; }
	public bool IsNextCodeBreak { get; set; }
	public bool IsContinueRun { get; set; }
	public int ID { get; set; }
	public Dictionary<int, UGCDebugVariableReference> VariableReferences { get; set; }
	public int NextVariableReference { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6F78854 Offset: 0x6F78854 VA: 0x6F78854
	public UGCDebugStepMode get_StepMode() { }

	[CompilerGenerated]
	// RVA: 0x6F7885C Offset: 0x6F7885C VA: 0x6F7885C
	public void set_StepMode(UGCDebugStepMode value) { }

	[CompilerGenerated]
	// RVA: 0x6F78864 Offset: 0x6F78864 VA: 0x6F78864
	public StackContext get_CurStack() { }

	[CompilerGenerated]
	// RVA: 0x6F7886C Offset: 0x6F7886C VA: 0x6F7886C
	public void set_CurStack(StackContext value) { }

	[CompilerGenerated]
	// RVA: 0x6F78874 Offset: 0x6F78874 VA: 0x6F78874
	public uint get_CurStackGen() { }

	[CompilerGenerated]
	// RVA: 0x6F7887C Offset: 0x6F7887C VA: 0x6F7887C
	public void set_CurStackGen(uint value) { }

	[CompilerGenerated]
	// RVA: 0x6F78884 Offset: 0x6F78884 VA: 0x6F78884
	public string get_CurBreakpointCodeID() { }

	[CompilerGenerated]
	// RVA: 0x6F7888C Offset: 0x6F7888C VA: 0x6F7888C
	public void set_CurBreakpointCodeID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6F78894 Offset: 0x6F78894 VA: 0x6F78894
	public HJOMBGEIKCP get_CurCode() { }

	[CompilerGenerated]
	// RVA: 0x6F7889C Offset: 0x6F7889C VA: 0x6F7889C
	public void set_CurCode(HJOMBGEIKCP value) { }

	[CompilerGenerated]
	// RVA: 0x6F788A4 Offset: 0x6F788A4 VA: 0x6F788A4
	public UGCVMDebuggerClient get_Client() { }

	[CompilerGenerated]
	// RVA: 0x6F788AC Offset: 0x6F788AC VA: 0x6F788AC
	public void set_Client(UGCVMDebuggerClient value) { }

	[CompilerGenerated]
	// RVA: 0x6F788B4 Offset: 0x6F788B4 VA: 0x6F788B4
	public bool get_IsNextCodeBreak() { }

	[CompilerGenerated]
	// RVA: 0x6F788BC Offset: 0x6F788BC VA: 0x6F788BC
	public void set_IsNextCodeBreak(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6F788C4 Offset: 0x6F788C4 VA: 0x6F788C4
	public bool get_IsContinueRun() { }

	[CompilerGenerated]
	// RVA: 0x6F788CC Offset: 0x6F788CC VA: 0x6F788CC
	public void set_IsContinueRun(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6F788D4 Offset: 0x6F788D4 VA: 0x6F788D4
	public int get_ID() { }

	[CompilerGenerated]
	// RVA: 0x6F788DC Offset: 0x6F788DC VA: 0x6F788DC
	public void set_ID(int value) { }

	[CompilerGenerated]
	// RVA: 0x6F788E4 Offset: 0x6F788E4 VA: 0x6F788E4
	public Dictionary<int, UGCDebugVariableReference> get_VariableReferences() { }

	[CompilerGenerated]
	// RVA: 0x6F788EC Offset: 0x6F788EC VA: 0x6F788EC
	public void set_VariableReferences(Dictionary<int, UGCDebugVariableReference> value) { }

	[CompilerGenerated]
	// RVA: 0x6F788F4 Offset: 0x6F788F4 VA: 0x6F788F4
	public int get_NextVariableReference() { }

	[CompilerGenerated]
	// RVA: 0x6F788FC Offset: 0x6F788FC VA: 0x6F788FC
	public void set_NextVariableReference(int value) { }

	// RVA: 0x6F78904 Offset: 0x6F78904 VA: 0x6F78904
	public void ClearVariableReferences() { }

	// RVA: 0x6F789C0 Offset: 0x6F789C0 VA: 0x6F789C0
	public int RegisterVariableReference(sbyte kind, object value) { }

	// RVA: 0x6F78A40 Offset: 0x6F78A40 VA: 0x6F78A40
	public int RegisterVariableReferenceWithElementTypes(sbyte kind, object value, long[] elementTypes) { }

	// RVA: 0x6F78BD4 Offset: 0x6F78BD4 VA: 0x6F78BD4
	public bool IsBreakByStep(string codeID) { }

	// RVA: 0x6F78C60 Offset: 0x6F78C60 VA: 0x6F78C60
	public void StepOver() { }

	// RVA: 0x6F78CD4 Offset: 0x6F78CD4 VA: 0x6F78CD4
	public void Continue() { }

	// RVA: 0x6F78D58 Offset: 0x6F78D58 VA: 0x6F78D58
	public void .ctor() { }
}
