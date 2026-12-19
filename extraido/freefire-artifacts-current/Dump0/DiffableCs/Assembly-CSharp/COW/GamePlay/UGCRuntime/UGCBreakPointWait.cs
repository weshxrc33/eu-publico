// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCBreakPointWait : BaseWaitFor, IIterator, IUGCObjectPoolItem // TypeDefIndex: 38329
{

	// Fields
	private UGCVMDebuggerContext debuggerContext; // 0x18
	private StackContext stack; // 0x20
	private uint stackGeneration; // 0x28
	private HJOMBGEIKCP code; // 0x30
	[CompilerGenerated]
	private bool <ResumeBytecode>k__BackingField; // 0x38

	// Properties
	public UGCVMDebuggerContext DebuggerContext { get; set; }
	public bool ResumeBytecode { get; set; }

	// Methods

	// RVA: 0x6F78040 Offset: 0x6F78040 VA: 0x6F78040
	public UGCVMDebuggerContext get_DebuggerContext() { }

	// RVA: 0x6F78098 Offset: 0x6F78098 VA: 0x6F78098
	public void set_DebuggerContext(UGCVMDebuggerContext value) { }

	[CompilerGenerated]
	// RVA: 0x6F7815C Offset: 0x6F7815C VA: 0x6F7815C
	public bool get_ResumeBytecode() { }

	[CompilerGenerated]
	// RVA: 0x6F78164 Offset: 0x6F78164 VA: 0x6F78164
	public void set_ResumeBytecode(bool value) { }

	// RVA: 0x6F7816C Offset: 0x6F7816C VA: 0x6F7816C Slot: 4
	public override void Reset() { }

	// RVA: 0x6F781E0 Offset: 0x6F781E0 VA: 0x6F781E0 Slot: 5
	public override bool IsDone() { }

	// RVA: 0x6F78240 Offset: 0x6F78240 VA: 0x6F78240 Slot: 6
	public bool Next() { }

	// RVA: 0x6F7873C Offset: 0x6F7873C VA: 0x6F7873C
	public void .ctor() { }

	// RVA: 0x6F78744 Offset: 0x6F78744 VA: 0x6F78744
	public void <>iFixBaseProxy_Reset() { }

	// RVA: 0x6F7874C Offset: 0x6F7874C VA: 0x6F7874C
	public bool <>iFixBaseProxy_IsDone() { }
}
