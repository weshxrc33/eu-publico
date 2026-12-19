// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[ComVisible(true)]
[InterfaceType]
[CLSCompliant(m_value = , , )]
[Guid(value__ = , minYChange = , value__ = , _state = , m_AnimPrefab = , m_lastFOV = , LevelPlayerStartPoints = , OpenRoot = , _revision = , m_AnimChangeDuration = , _revision = , _revision = , FastCall = )]
public interface _MethodBase // TypeDefIndex: 40873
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
