// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ClassObjPool<T> : IObjectPool // TypeDefIndex: 39433
{

	// Fields
	public static int CLASS_ID; // 0x0
	internal static bool IS_REGISTERED; // 0x0
	protected List<object> pool; // 0x0
	public uint reqSeq; // 0x0
	private RefWrapper<PoolWrapper> Ref; // 0x0
	[CompilerGenerated]
	private int <total>k__BackingField; // 0x0
	[CompilerGenerated]
	private int <RTAllocCnt>k__BackingField; // 0x0

	// Properties
	public int Capacity { get; }
	public int total { get; set; }
	public int RTAllocCnt { get; set; }
	public int Count { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 5
	public void Init(PoolWrapper wrapper) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836F660 Offset: 0x836F660 VA: 0x836F660
	|-ClassObjPool<object>.Init
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public int get_Capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836F700 Offset: 0x836F700 VA: 0x836F700
	|-ClassObjPool<object>.get_Capacity
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1 Slot: 9
	public int get_total() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836F754 Offset: 0x836F754 VA: 0x836F754
	|-ClassObjPool<object>.get_total
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void set_total(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836F75C Offset: 0x836F75C VA: 0x836F75C
	|-ClassObjPool<object>.set_total
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1 Slot: 10
	public int get_RTAllocCnt() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836F764 Offset: 0x836F764 VA: 0x836F764
	|-ClassObjPool<object>.get_RTAllocCnt
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void set_RTAllocCnt(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836F76C Offset: 0x836F76C VA: 0x836F76C
	|-ClassObjPool<object>.set_RTAllocCnt
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836F774 Offset: 0x836F774 VA: 0x836F774
	|-ClassObjPool<object>.get_Count
	*/

	// RVA: -1 Offset: -1
	public static ClassObjPool<T> GetPool() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836F7C0 Offset: 0x836F7C0 VA: 0x836F7C0
	|-ClassObjPool<object>.GetPool
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private object GCommon.IObjectPool.Get(object constructData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836F99C Offset: 0x836F99C VA: 0x836F99C
	|-ClassObjPool<object>.GCommon.IObjectPool.Get
	*/

	// RVA: -1 Offset: -1
	public static T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836FBB0 Offset: 0x836FBB0 VA: 0x836FBB0
	|-ClassObjPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public T GetObject() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836FFAC Offset: 0x836FFAC VA: 0x836FFAC
	|-ClassObjPool<object>.GetObject
	*/

	// RVA: -1 Offset: -1
	private void ClearAllocRecords() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83701D4 Offset: 0x83701D4 VA: 0x83701D4
	|-ClassObjPool<object>.ClearAllocRecords
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public void Release(PooledClassObject obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83702BC Offset: 0x83702BC VA: 0x83702BC
	|-ClassObjPool<object>.Release
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void ClearAll(bool clearRef = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x837048C Offset: 0x837048C VA: 0x837048C
	|-ClassObjPool<object>.ClearAll
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void ClearUnused() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83705A8 Offset: 0x83705A8 VA: 0x83705A8
	|-ClassObjPool<object>.ClearUnused
	*/

	// RVA: -1 Offset: -1
	private void AdjustCapcity(int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8370670 Offset: 0x8370670 VA: 0x8370670
	|-ClassObjPool<object>.AdjustCapcity
	*/

	// RVA: -1 Offset: -1
	public static void ExtendCaptain(int extCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8370834 Offset: 0x8370834 VA: 0x8370834
	|-ClassObjPool<object>.ExtendCaptain
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public Type GetElemType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8370944 Offset: 0x8370944 VA: 0x8370944
	|-ClassObjPool<object>.GetElemType
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83709F8 Offset: 0x83709F8 VA: 0x83709F8
	|-ClassObjPool<object>..ctor
	*/
}
