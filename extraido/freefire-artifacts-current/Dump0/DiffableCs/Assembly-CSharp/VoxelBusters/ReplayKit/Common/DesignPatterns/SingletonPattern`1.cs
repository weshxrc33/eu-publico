// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit.Common.DesignPatterns
public class SingletonPattern<T> : MonoBehaviour, ISingleton // TypeDefIndex: 1043
{

	// Fields
	protected static T instance; // 0x0
	protected static object instanceLock; // 0x0
	protected static bool destroyedOnApplicationQuit; // 0x0
	private Transform m_transform; // 0x0
	private GameObject m_gameObject; // 0x0
	private bool m_isInitialized; // 0x0
	private bool m_isForcefullyDestroyed; // 0x0

	// Properties
	public static T Instance { get; set; }
	public Transform CachedTransform { get; }
	public GameObject CachedGameObject { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static T get_Instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9D94 Offset: 0x85C9D94 VA: 0x85C9D94
	|-SingletonPattern<object>.get_Instance
	*/

	// RVA: -1 Offset: -1
	private static void set_Instance(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CACA8 Offset: 0x85CACA8 VA: 0x85CACA8
	|-SingletonPattern<object>.set_Instance
	*/

	// RVA: -1 Offset: -1
	public Transform get_CachedTransform() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CAE3C Offset: 0x85CAE3C VA: 0x85CAE3C
	|-SingletonPattern<object>.get_CachedTransform
	*/

	// RVA: -1 Offset: -1
	public GameObject get_CachedGameObject() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CAF10 Offset: 0x85CAF10 VA: 0x85CAF10
	|-SingletonPattern<object>.get_CachedGameObject
	*/

	// RVA: -1 Offset: -1
	private void Awake() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CAFE4 Offset: 0x85CAFE4 VA: 0x85CAFE4
	|-SingletonPattern<object>.Awake
	*/

	// RVA: -1 Offset: -1 Slot: 5
	protected virtual void Start() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CB024 Offset: 0x85CB024 VA: 0x85CB024
	|-SingletonPattern<object>.Start
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected virtual void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CB028 Offset: 0x85CB028 VA: 0x85CB028
	|-SingletonPattern<object>.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 7
	protected virtual void OnEnable() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CB064 Offset: 0x85CB064 VA: 0x85CB064
	|-SingletonPattern<object>.OnEnable
	*/

	// RVA: -1 Offset: -1 Slot: 8
	protected virtual void OnDisable() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CB068 Offset: 0x85CB068 VA: 0x85CB068
	|-SingletonPattern<object>.OnDisable
	*/

	// RVA: -1 Offset: -1 Slot: 9
	protected virtual void OnDestroy() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CB06C Offset: 0x85CB06C VA: 0x85CB06C
	|-SingletonPattern<object>.OnDestroy
	*/

	// RVA: -1 Offset: -1 Slot: 10
	protected virtual void Init() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CB288 Offset: 0x85CB288 VA: 0x85CB288
	|-SingletonPattern<object>.Init
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void ForceDestroy() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CB978 Offset: 0x85CB978 VA: 0x85CB978
	|-SingletonPattern<object>.ForceDestroy
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CBAE8 Offset: 0x85CBAE8 VA: 0x85CBAE8
	|-SingletonPattern<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CBAF0 Offset: 0x85CBAF0 VA: 0x85CBAF0
	|-SingletonPattern<object>..cctor
	*/
}
