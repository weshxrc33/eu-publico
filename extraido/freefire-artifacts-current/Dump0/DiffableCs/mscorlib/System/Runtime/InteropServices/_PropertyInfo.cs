// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[ComVisible(true)]
[CLSCompliant(false)]
[InterfaceType]
[Guid(AssemblyDirectory = , _state = , )]
public interface _PropertyInfo // TypeDefIndex: 40877
{

	// Methods

	//  Slot: 0
	public abstract void GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

	//  Slot: 1
	public abstract void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

	//  Slot: 2
	public abstract void GetTypeInfoCount(out uint pcTInfo);

	//  Slot: 3
	public abstract void Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

	//  Slot: 4
	public abstract Type GetType();
}
