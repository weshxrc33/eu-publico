// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion
public abstract class LazySingleton<T> : MonoBehaviour // TypeDefIndex: 42045
{

	// Fields
	private static T sInstance; // 0x0

	// Properties
	public static bool hasInstance { get; }
	public static T instance { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static bool get_hasInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8214664 Offset: 0x8214664 VA: 0x8214664
	|-LazySingleton<object>.get_hasInstance
	*/

	// RVA: -1 Offset: -1
	public static T get_instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8214768 Offset: 0x8214768 VA: 0x8214768
	|-LazySingleton<object>.get_instance
	*/

	// RVA: -1 Offset: -1 Slot: 4
	protected virtual void Awake() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8214B08 Offset: 0x8214B08 VA: 0x8214B08
	|-LazySingleton<object>.Awake
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8214CE8 Offset: 0x8214CE8 VA: 0x8214CE8
	|-LazySingleton<object>..ctor
	*/
}
