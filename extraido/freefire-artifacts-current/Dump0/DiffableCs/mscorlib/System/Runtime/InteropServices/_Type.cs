// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[CLSCompliant(false)]
[InterfaceType]
[Guid(AssemblyDirectory = , FastCall = , )]
[ComVisible(booyahCamera = , VT_PTR = , UsedOut = , VT_PTR = , VT_SAFEARRAY = , VT_RECORD = , curBlackMaskIndex = , AnimType_LigthThenToFade = , VT_BLOB = , VT_BLOB = , VT_FILETIME = , VT_VOID = , _val = , value__ = , )]
public interface _Type // TypeDefIndex: 40878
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
}
