// Dll : mscorlib.dll
// Namespace: System.Diagnostics
[ComVisible(true)]
[MonoTODO("Serialized objects are not compatible with .NET")]
[Serializable]
public class StackTrace // TypeDefIndex: 41294
{

	// Fields
	public const int METHODS_TO_SKIP = 0;
	private const string prefix = "  at ";
	private StackFrame[] frames; // 0x10
	private readonly StackTrace[] captured_traces; // 0x18
	private bool debug_info; // 0x20
	private static bool isAotidSet; // 0x0
	private static string aotid; // 0x8

	// Properties
	public virtual int FrameCount { get; }

	// Methods

	// RVA: 0x8B28CE8 Offset: 0x8B28CE8 VA: 0x8B28CE8
	public void .ctor() { }

	// RVA: 0x8B28F78 Offset: 0x8B28F78 VA: 0x8B28F78
	public void .ctor(bool fNeedFileInfo) { }

	// RVA: 0x8B28FAC Offset: 0x8B28FAC VA: 0x8B28FAC
	public void .ctor(int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x8B28D18 Offset: 0x8B28D18 VA: 0x8B28D18
	private void init_frames(int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x8B28FEC Offset: 0x8B28FEC VA: 0x8B28FEC
	private static StackFrame[] get_trace(Exception e, int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x8B28FF0 Offset: 0x8B28FF0 VA: 0x8B28FF0
	public void .ctor(Exception e, bool fNeedFileInfo) { }

	// RVA: 0x8B28FFC Offset: 0x8B28FFC VA: 0x8B28FFC
	public void .ctor(Exception e, int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x8B2910C Offset: 0x8B2910C VA: 0x8B2910C Slot: 4
	public virtual int get_FrameCount() { }

	// RVA: 0x8B29124 Offset: 0x8B29124 VA: 0x8B29124 Slot: 5
	public virtual StackFrame GetFrame(int index) { }

	[ComVisible(false)]
	// RVA: 0x8B2919C Offset: 0x8B2919C VA: 0x8B2919C Slot: 6
	public virtual StackFrame[] GetFrames() { }

	// RVA: 0x8B29420 Offset: 0x8B29420 VA: 0x8B29420
	private static string GetAotId() { }

	// RVA: 0x8B29518 Offset: 0x8B29518 VA: 0x8B29518
	private bool AddFrames(StringBuilder sb, bool separator, out bool isAsync) { }

	// RVA: 0x8B29A44 Offset: 0x8B29A44 VA: 0x8B29A44
	private void GetFullNameForStackTrace(StringBuilder sb, MethodBase mi, bool needsNewLine, out bool skipped, out bool isAsync) { }

	// RVA: 0x8B2A318 Offset: 0x8B2A318 VA: 0x8B2A318
	private static void ConvertAsyncStateMachineMethod(ref MethodBase method, ref Type declaringType) { }

	// RVA: 0x8B2A7D4 Offset: 0x8B2A7D4 VA: 0x8B2A7D4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B2A9A4 Offset: 0x8B2A9A4 VA: 0x8B2A9A4
	internal string ToString(StackTrace.TraceFormat traceFormat) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal enum TraceFormat // TypeDefIndex: 41293
{

	// Fields
	public int value__; // 0x0
	public const StackTrace.TraceFormat Normal = 0;
	public const StackTrace.TraceFormat TrailingNewLine = 1;
	public const StackTrace.TraceFormat NoResourceLookup = 2;
}
