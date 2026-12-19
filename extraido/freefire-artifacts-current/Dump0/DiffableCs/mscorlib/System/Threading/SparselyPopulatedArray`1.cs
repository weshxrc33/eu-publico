// Dll : mscorlib.dll
// Namespace: System.Threading
internal class SparselyPopulatedArray<T> // TypeDefIndex: 40280
{

	// Fields
	private readonly SparselyPopulatedArrayFragment<T> _head; // 0x0
	private SparselyPopulatedArrayFragment<T> _tail; // 0x0

	// Properties
	internal SparselyPopulatedArrayFragment<T> Tail { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(int initialSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8604848 Offset: 0x8604848 VA: 0x8604848
	|-SparselyPopulatedArray<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal SparselyPopulatedArrayFragment<T> get_Tail() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8604954 Offset: 0x8604954 VA: 0x8604954
	|-SparselyPopulatedArray<object>.get_Tail
	*/

	// RVA: -1 Offset: -1
	internal SparselyPopulatedArrayAddInfo<T> Add(T element) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8604978 Offset: 0x8604978 VA: 0x8604978
	|-SparselyPopulatedArray<object>.Add
	*/
}
