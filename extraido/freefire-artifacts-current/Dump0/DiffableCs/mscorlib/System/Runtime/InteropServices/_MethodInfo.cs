// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[CLSCompliant(false)]
[InterfaceType]
[Guid(AssemblyDirectory = , _state = , )]
[ComVisible(<>4__this = , VT_SAFEARRAY = , PortalStart = , VT_FILETIME = , Flags_3_Array = , m_lastFOV = , VT_FILETIME = , VT_SAFEARRAY = , VT_RECORD = , VT_VOID = , TrainAnimator = , , value__ = , )]
public interface _MethodInfo // TypeDefIndex: 40874
{

	// Methods

	//  Slot: 0
	public abstract void GetTypeInfoCount(out uint pcTInfo);

	//  Slot: 1
	public abstract void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

	//  Slot: 2
	public abstract void GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

	//  Slot: 3
	public abstract void Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

	//  Slot: 4
	public abstract Type GetType();
}
