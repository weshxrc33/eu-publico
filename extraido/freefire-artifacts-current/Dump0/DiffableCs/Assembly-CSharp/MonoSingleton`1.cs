// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class MonoSingleton<T> : MonoBehaviour // TypeDefIndex: 809
{

	// Fields
	private static T m_Instance; // 0x0

	// Properties
	public static T instance { get; }
	public static bool hasInstance { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static T get_instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8424E7C Offset: 0x8424E7C VA: 0x8424E7C
	|-MonoSingleton<object>.get_instance
	*/

	// RVA: -1 Offset: -1
	public static bool get_hasInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84257C0 Offset: 0x84257C0 VA: 0x84257C0
	|-MonoSingleton<object>.get_hasInstance
	*/

	// RVA: -1 Offset: -1 Slot: 4
	protected virtual void Awake() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84258C4 Offset: 0x84258C4 VA: 0x84258C4
	|-MonoSingleton<object>.Awake
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public virtual void Init() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8425C2C Offset: 0x8425C2C VA: 0x8425C2C
	|-MonoSingleton<object>.Init
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected virtual void OnDestroy() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8425C30 Offset: 0x8425C30 VA: 0x8425C30
	|-MonoSingleton<object>.OnDestroy
	*/

	// RVA: -1 Offset: -1
	private void OnApplicationQuit() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8425D70 Offset: 0x8425D70 VA: 0x8425D70
	|-MonoSingleton<object>.OnApplicationQuit
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8425DE0 Offset: 0x8425DE0 VA: 0x8425DE0
	|-MonoSingleton<object>..ctor
	*/
}
