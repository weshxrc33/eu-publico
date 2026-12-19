// Dll : mscorlib.dll
// Namespace: System.Diagnostics
[ComVisible(true)]
[MonoTODO("Serialized objects are not compatible with MS.NET")]
[Serializable]
public class StackFrame // TypeDefIndex: 41292
{

	// Fields
	public const int OFFSET_UNKNOWN = -1;
	private int ilOffset; // 0x10
	private int nativeOffset; // 0x14
	private long methodAddress; // 0x18
	private uint methodIndex; // 0x20
	private MethodBase methodBase; // 0x28
	private string fileName; // 0x30
	private int lineNumber; // 0x38
	private int columnNumber; // 0x3C
	private string internalMethodName; // 0x40

	// Methods

	// RVA: 0x8B28898 Offset: 0x8B28898 VA: 0x8B28898
	private static bool get_frame_info(int skip, bool needFileInfo, out MethodBase method, out int iloffset, out int native_offset, out string file, out int line, out int column) { }

	// RVA: 0x8B2889C Offset: 0x8B2889C VA: 0x8B2889C
	public void .ctor() { }

	// RVA: 0x8B288EC Offset: 0x8B288EC VA: 0x8B288EC
	public void .ctor(int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x8B2894C Offset: 0x8B2894C VA: 0x8B2894C Slot: 4
	public virtual int GetFileLineNumber() { }

	// RVA: 0x8B28954 Offset: 0x8B28954 VA: 0x8B28954 Slot: 5
	public virtual string GetFileName() { }

	// RVA: 0x8B2895C Offset: 0x8B2895C VA: 0x8B2895C
	internal string GetSecureFileName() { }

	// RVA: 0x8B28A54 Offset: 0x8B28A54 VA: 0x8B28A54 Slot: 6
	public virtual int GetILOffset() { }

	// RVA: 0x8B28A5C Offset: 0x8B28A5C VA: 0x8B28A5C Slot: 7
	public virtual MethodBase GetMethod() { }

	// RVA: 0x8B28A64 Offset: 0x8B28A64 VA: 0x8B28A64 Slot: 8
	public virtual int GetNativeOffset() { }

	// RVA: 0x8B28A6C Offset: 0x8B28A6C VA: 0x8B28A6C
	internal long GetMethodAddress() { }

	// RVA: 0x8B28A74 Offset: 0x8B28A74 VA: 0x8B28A74
	internal uint GetMethodIndex() { }

	// RVA: 0x8B28A7C Offset: 0x8B28A7C VA: 0x8B28A7C
	internal string GetInternalMethodName() { }

	// RVA: 0x8B28A84 Offset: 0x8B28A84 VA: 0x8B28A84 Slot: 3
	public override string ToString() { }
}
