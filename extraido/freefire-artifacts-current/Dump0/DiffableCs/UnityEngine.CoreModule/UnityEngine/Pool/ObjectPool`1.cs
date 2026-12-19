// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Pool
public class ObjectPool<T> : IDisposable // TypeDefIndex: 42692
{

	// Fields
	internal readonly List<T> m_List; // 0x0
	private readonly Func<T> m_CreateFunc; // 0x0
	private readonly Action<T> m_ActionOnGet; // 0x0
	private readonly Action<T> m_ActionOnRelease; // 0x0
	private readonly Action<T> m_ActionOnDestroy; // 0x0
	private readonly int m_MaxSize; // 0x0
	internal bool m_CollectionCheck; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private int <CountAll>k__BackingField; // 0x0

	// Properties
	public int CountAll { get; set; }
	public int CountInactive { get; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public int get_CountAll() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A1FC8 Offset: 0x84A1FC8 VA: 0x84A1FC8
	|-ObjectPool<object>.get_CountAll
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void set_CountAll(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A1FD0 Offset: 0x84A1FD0 VA: 0x84A1FD0
	|-ObjectPool<object>.set_CountAll
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public int get_CountInactive() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A1FD8 Offset: 0x84A1FD8 VA: 0x84A1FD8
	|-ObjectPool<object>.get_CountInactive
	*/

	// RVA: -1 Offset: -1
	public void .ctor(Func<T> createFunc, Action<T> actionOnGet, Action<T> actionOnRelease, Action<T> actionOnDestroy, bool collectionCheck = true, int defaultCapacity = 10, int maxSize = 10000) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2018 Offset: 0x84A2018 VA: 0x84A2018
	|-ObjectPool<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A21F4 Offset: 0x84A21F4 VA: 0x84A21F4
	|-ObjectPool<object>.Get
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Release(T element) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A23A8 Offset: 0x84A23A8 VA: 0x84A23A8
	|-ObjectPool<object>.Release
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2590 Offset: 0x84A2590 VA: 0x84A2590
	|-ObjectPool<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A282C Offset: 0x84A282C VA: 0x84A282C
	|-ObjectPool<object>.Dispose
	*/
}
