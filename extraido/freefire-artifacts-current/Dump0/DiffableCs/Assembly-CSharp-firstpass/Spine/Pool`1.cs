// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class Pool<T> // TypeDefIndex: 41869
{

	// Fields
	public readonly int max; // 0x0
	private readonly Stack<T> freeObjects; // 0x0
	[CompilerGenerated]
	private int <Peak>k__BackingField; // 0x0

	// Properties
	public int Count { get; }
	public int Peak { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3784 Offset: 0x84B3784 VA: 0x84B3784
	|-Pool<object>.get_Count
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public int get_Peak() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B37C4 Offset: 0x84B37C4 VA: 0x84B37C4
	|-Pool<object>.get_Peak
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void set_Peak(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B37CC Offset: 0x84B37CC VA: 0x84B37CC
	|-Pool<object>.set_Peak
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int initialCapacity = 16, int max = 251658498) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B37D4 Offset: 0x84B37D4 VA: 0x84B37D4
	|-Pool<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public T Obtain() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B38B0 Offset: 0x84B38B0 VA: 0x84B38B0
	|-Pool<object>.Obtain
	*/

	// RVA: -1 Offset: -1
	public void Free(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3958 Offset: 0x84B3958 VA: 0x84B3958
	|-Pool<object>.Free
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3B10 Offset: 0x84B3B10 VA: 0x84B3B10
	|-Pool<object>.Clear
	*/

	// RVA: -1 Offset: -1
	protected void Reset(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3B54 Offset: 0x84B3B54 VA: 0x84B3B54
	|-Pool<object>.Reset
	*/
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public interface IPoolable<T> // TypeDefIndex: 41868
{

	// Methods

	//  Slot: 0
	public abstract void Reset();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-Pool.IPoolable<object>.Reset
	*/
}
