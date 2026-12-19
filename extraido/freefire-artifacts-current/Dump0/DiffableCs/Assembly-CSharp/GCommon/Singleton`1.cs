// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class Singleton<T> // TypeDefIndex: 39434
{

	// Fields
	private static T s_instance; // 0x0

	// Properties
	public static T instance { get; }

	// Methods

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CBD28 Offset: 0x85CBD28 VA: 0x85CBD28
	|-Singleton<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public static void CreateInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CBD30 Offset: 0x85CBD30 VA: 0x85CBD30
	|-Singleton<object>.CreateInstance
	*/

	// RVA: -1 Offset: -1
	public static void DestroyInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC0C4 Offset: 0x85CC0C4 VA: 0x85CC0C4
	|-Singleton<object>.DestroyInstance
	*/

	// RVA: -1 Offset: -1
	public static T get_instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC388 Offset: 0x85CC388 VA: 0x85CC388
	|-Singleton<object>.get_instance
	*/

	// RVA: -1 Offset: -1
	public static T GetInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC4C8 Offset: 0x85CC4C8 VA: 0x85CC4C8
	|-Singleton<object>.GetInstance
	*/

	// RVA: -1 Offset: -1
	public static bool HasInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC608 Offset: 0x85CC608 VA: 0x85CC608
	|-Singleton<object>.HasInstance
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public virtual void Init() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC68C Offset: 0x85CC68C VA: 0x85CC68C
	|-Singleton<object>.Init
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public virtual void UnInit() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC690 Offset: 0x85CC690 VA: 0x85CC690
	|-Singleton<object>.UnInit
	*/
}
