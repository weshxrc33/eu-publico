// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public abstract class SingletonModule<T> : ISingletonModule // TypeDefIndex: 38704
{

	// Fields
	private static T _instance; // 0x0
	private bool m_HasInited; // 0x0
	private bool m_HasUnloadPartialMemory; // 0x0

	// Properties
	public static T instance { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static T get_instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C97B0 Offset: 0x85C97B0 VA: 0x85C97B0
	|-SingletonModule<object>.get_instance
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9BE0 Offset: 0x85C9BE0 VA: 0x85C9BE0
	|-SingletonModule<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void Init() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9C80 Offset: 0x85C9C80 VA: 0x85C9C80
	|-SingletonModule<object>.Init
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Cleanup() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9CC8 Offset: 0x85C9CC8 VA: 0x85C9CC8
	|-SingletonModule<object>.Cleanup
	*/

	//  Slot: 7
	protected abstract void OnInit();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-SingletonModule<object>.OnInit
	*/

	//  Slot: 8
	protected abstract void OnCleanup();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-SingletonModule<object>.OnCleanup
	*/

	// RVA: -1 Offset: -1
	public void UnLoadMemoryIfNecessary() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9D00 Offset: 0x85C9D00 VA: 0x85C9D00
	|-SingletonModule<object>.UnLoadMemoryIfNecessary
	*/

	// RVA: -1 Offset: -1
	public void ReloadMemoryIfNecessary() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9D3C Offset: 0x85C9D3C VA: 0x85C9D3C
	|-SingletonModule<object>.ReloadMemoryIfNecessary
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public virtual bool NeedResetCleanup() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9D84 Offset: 0x85C9D84 VA: 0x85C9D84
	|-SingletonModule<object>.NeedResetCleanup
	*/

	// RVA: -1 Offset: -1 Slot: 10
	protected virtual void OnUnloadMemeory() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9D8C Offset: 0x85C9D8C VA: 0x85C9D8C
	|-SingletonModule<object>.OnUnloadMemeory
	*/

	// RVA: -1 Offset: -1 Slot: 11
	protected virtual void OnReloadMemory() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9D90 Offset: 0x85C9D90 VA: 0x85C9D90
	|-SingletonModule<object>.OnReloadMemory
	*/
}
