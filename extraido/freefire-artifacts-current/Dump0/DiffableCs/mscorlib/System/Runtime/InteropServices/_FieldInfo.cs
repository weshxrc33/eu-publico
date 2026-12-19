// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[ComVisible(true)]
[Guid("8A7C1442-A9FB-366B-80D8-4939FFA6DBE0")]
[CLSCompliant(false)]
[InterfaceType]
public interface _FieldInfo // TypeDefIndex: 40871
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
