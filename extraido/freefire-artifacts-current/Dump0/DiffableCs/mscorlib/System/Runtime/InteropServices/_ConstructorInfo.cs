// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[InterfaceType]
[CLSCompliant(m_value = , , )]
[Guid(m_AnimStableDuration = , value__ = , TrainAnimator = , _revision = , AirDropSpawnPoint = , m_orginalFOV = , FastCall = , _major = , value__ = , m_IsHideHUD = , m_BlackMaskUI = , handle = , <>2__current = , _val = , value__ = , )]
public interface _ConstructorInfo // TypeDefIndex: 40869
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

	//  Slot: 5
	public abstract object Invoke_5(object[] parameters);

	//  Slot: 6
	public abstract object Invoke_3(object obj, object[] parameters);

	//  Slot: 7
	public abstract object Invoke_4(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

	//  Slot: 8
	public abstract object Invoke_2(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);
}
