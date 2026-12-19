// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[Guid("f7102fa9-cabb-3a74-a6da-b4567ef1b079")]
[InterfaceType]
[CLSCompliant(m_value = , , )]
public interface _MemberInfo // TypeDefIndex: 40872
{

	// Methods

	//  Slot: 0
	public abstract Type GetType();

	//  Slot: 1
	public abstract void GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

	//  Slot: 2
	public abstract void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

	//  Slot: 3
	public abstract void GetTypeInfoCount(out uint pcTInfo);

	//  Slot: 4
	public abstract void Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
}
