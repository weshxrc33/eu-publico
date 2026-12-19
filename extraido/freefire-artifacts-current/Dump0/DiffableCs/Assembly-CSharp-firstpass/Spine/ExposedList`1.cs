// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
[DebuggerDisplay("Count={Count}")]
public class ExposedList<T> : IEnumerable<T>, IEnumerable // TypeDefIndex: 41900
{

	// Fields
	public T[] Items; // 0x0
	public int Count; // 0x0
	private const int DefaultCapacity = 4;
	private static readonly T[] EmptyArray; // 0x0
	private int version; // 0x0

	// Properties
	public int Capacity { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80766E4 Offset: 0x80766E4 VA: 0x80766E4
	|-ExposedList<bool>..ctor
	|
	|-RVA: 0x807AEF4 Offset: 0x807AEF4 VA: 0x807AEF4
	|-ExposedList<Color32>..ctor
	|
	|-RVA: 0x807F6A8 Offset: 0x807F6A8 VA: 0x807F6A8
	|-ExposedList<int>..ctor
	|
	|-RVA: 0x8083EB4 Offset: 0x8083EB4 VA: 0x8083EB4
	|-ExposedList<object>..ctor
	|
	|-RVA: 0x8088690 Offset: 0x8088690 VA: 0x8088690
	|-ExposedList<float>..ctor
	|
	|-RVA: 0x808CEE0 Offset: 0x808CEE0 VA: 0x808CEE0
	|-ExposedList<SubmeshInstruction>..ctor
	|
	|-RVA: 0x8091A3C Offset: 0x8091A3C VA: 0x8091A3C
	|-ExposedList<Vector2>..ctor
	|
	|-RVA: 0x809636C Offset: 0x809636C VA: 0x809636C
	|-ExposedList<Vector3>..ctor
	|
	|-RVA: 0x809AE40 Offset: 0x809AE40 VA: 0x809AE40
	|-ExposedList<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80767C4 Offset: 0x80767C4 VA: 0x80767C4
	|-ExposedList<bool>..ctor
	|
	|-RVA: 0x807AFD4 Offset: 0x807AFD4 VA: 0x807AFD4
	|-ExposedList<Color32>..ctor
	|
	|-RVA: 0x807F788 Offset: 0x807F788 VA: 0x807F788
	|-ExposedList<int>..ctor
	|
	|-RVA: 0x8083F94 Offset: 0x8083F94 VA: 0x8083F94
	|-ExposedList<object>..ctor
	|
	|-RVA: 0x8088770 Offset: 0x8088770 VA: 0x8088770
	|-ExposedList<float>..ctor
	|
	|-RVA: 0x808CFC0 Offset: 0x808CFC0 VA: 0x808CFC0
	|-ExposedList<SubmeshInstruction>..ctor
	|
	|-RVA: 0x8091B1C Offset: 0x8091B1C VA: 0x8091B1C
	|-ExposedList<Vector2>..ctor
	|
	|-RVA: 0x809644C Offset: 0x809644C VA: 0x809644C
	|-ExposedList<Vector3>..ctor
	|
	|-RVA: 0x809AF20 Offset: 0x809AF20 VA: 0x809AF20
	|-ExposedList<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8076ADC Offset: 0x8076ADC VA: 0x8076ADC
	|-ExposedList<bool>..ctor
	|
	|-RVA: 0x807B2EC Offset: 0x807B2EC VA: 0x807B2EC
	|-ExposedList<Color32>..ctor
	|
	|-RVA: 0x807FAA0 Offset: 0x807FAA0 VA: 0x807FAA0
	|-ExposedList<int>..ctor
	|
	|-RVA: 0x80842AC Offset: 0x80842AC VA: 0x80842AC
	|-ExposedList<object>..ctor
	|
	|-RVA: 0x8088A88 Offset: 0x8088A88 VA: 0x8088A88
	|-ExposedList<float>..ctor
	|
	|-RVA: 0x808D2D8 Offset: 0x808D2D8 VA: 0x808D2D8
	|-ExposedList<SubmeshInstruction>..ctor
	|
	|-RVA: 0x8091E34 Offset: 0x8091E34 VA: 0x8091E34
	|-ExposedList<Vector2>..ctor
	|
	|-RVA: 0x8096764 Offset: 0x8096764 VA: 0x8096764
	|-ExposedList<Vector3>..ctor
	|
	|-RVA: 0x809B29C Offset: 0x809B29C VA: 0x809B29C
	|-ExposedList<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(T[] data, int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8076B94 Offset: 0x8076B94 VA: 0x8076B94
	|-ExposedList<bool>..ctor
	|
	|-RVA: 0x807B3A4 Offset: 0x807B3A4 VA: 0x807B3A4
	|-ExposedList<Color32>..ctor
	|
	|-RVA: 0x807FB58 Offset: 0x807FB58 VA: 0x807FB58
	|-ExposedList<int>..ctor
	|
	|-RVA: 0x8084364 Offset: 0x8084364 VA: 0x8084364
	|-ExposedList<object>..ctor
	|
	|-RVA: 0x8088B40 Offset: 0x8088B40 VA: 0x8088B40
	|-ExposedList<float>..ctor
	|
	|-RVA: 0x808D390 Offset: 0x808D390 VA: 0x808D390
	|-ExposedList<SubmeshInstruction>..ctor
	|
	|-RVA: 0x8091EEC Offset: 0x8091EEC VA: 0x8091EEC
	|-ExposedList<Vector2>..ctor
	|
	|-RVA: 0x809681C Offset: 0x809681C VA: 0x809681C
	|-ExposedList<Vector3>..ctor
	|
	|-RVA: 0x809B354 Offset: 0x809B354 VA: 0x809B354
	|-ExposedList<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8076BDC Offset: 0x8076BDC VA: 0x8076BDC
	|-ExposedList<bool>.Add
	|
	|-RVA: 0x807B3EC Offset: 0x807B3EC VA: 0x807B3EC
	|-ExposedList<Color32>.Add
	|
	|-RVA: 0x807FBA0 Offset: 0x807FBA0 VA: 0x807FBA0
	|-ExposedList<int>.Add
	|
	|-RVA: 0x80843AC Offset: 0x80843AC VA: 0x80843AC
	|-ExposedList<object>.Add
	|
	|-RVA: 0x8088B88 Offset: 0x8088B88 VA: 0x8088B88
	|-ExposedList<float>.Add
	|
	|-RVA: 0x808D3D8 Offset: 0x808D3D8 VA: 0x808D3D8
	|-ExposedList<SubmeshInstruction>.Add
	|
	|-RVA: 0x8091F34 Offset: 0x8091F34 VA: 0x8091F34
	|-ExposedList<Vector2>.Add
	|
	|-RVA: 0x8096864 Offset: 0x8096864 VA: 0x8096864
	|-ExposedList<Vector3>.Add
	|
	|-RVA: 0x809B39C Offset: 0x809B39C VA: 0x809B39C
	|-ExposedList<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	public void GrowIfNeeded(int addedCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8076C80 Offset: 0x8076C80 VA: 0x8076C80
	|-ExposedList<bool>.GrowIfNeeded
	|
	|-RVA: 0x807B490 Offset: 0x807B490 VA: 0x807B490
	|-ExposedList<Color32>.GrowIfNeeded
	|
	|-RVA: 0x807FC44 Offset: 0x807FC44 VA: 0x807FC44
	|-ExposedList<int>.GrowIfNeeded
	|
	|-RVA: 0x808445C Offset: 0x808445C VA: 0x808445C
	|-ExposedList<object>.GrowIfNeeded
	|
	|-RVA: 0x8088C34 Offset: 0x8088C34 VA: 0x8088C34
	|-ExposedList<float>.GrowIfNeeded
	|
	|-RVA: 0x808D4C0 Offset: 0x808D4C0 VA: 0x808D4C0
	|-ExposedList<SubmeshInstruction>.GrowIfNeeded
	|
	|-RVA: 0x8091FE4 Offset: 0x8091FE4 VA: 0x8091FE4
	|-ExposedList<Vector2>.GrowIfNeeded
	|
	|-RVA: 0x8096928 Offset: 0x8096928 VA: 0x8096928
	|-ExposedList<Vector3>.GrowIfNeeded
	|
	|-RVA: 0x809B5B8 Offset: 0x809B5B8 VA: 0x809B5B8
	|-ExposedList<__Il2CppFullySharedGenericType>.GrowIfNeeded
	*/

	// RVA: -1 Offset: -1
	public ExposedList<T> Resize(int newSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8076DE4 Offset: 0x8076DE4 VA: 0x8076DE4
	|-ExposedList<bool>.Resize
	|
	|-RVA: 0x807B5F4 Offset: 0x807B5F4 VA: 0x807B5F4
	|-ExposedList<Color32>.Resize
	|
	|-RVA: 0x807FDA8 Offset: 0x807FDA8 VA: 0x807FDA8
	|-ExposedList<int>.Resize
	|
	|-RVA: 0x80845C0 Offset: 0x80845C0 VA: 0x80845C0
	|-ExposedList<object>.Resize
	|
	|-RVA: 0x8088D98 Offset: 0x8088D98 VA: 0x8088D98
	|-ExposedList<float>.Resize
	|
	|-RVA: 0x808D624 Offset: 0x808D624 VA: 0x808D624
	|-ExposedList<SubmeshInstruction>.Resize
	|
	|-RVA: 0x8092148 Offset: 0x8092148 VA: 0x8092148
	|-ExposedList<Vector2>.Resize
	|
	|-RVA: 0x8096A8C Offset: 0x8096A8C VA: 0x8096A8C
	|-ExposedList<Vector3>.Resize
	|
	|-RVA: 0x809B724 Offset: 0x809B724 VA: 0x809B724
	|-ExposedList<__Il2CppFullySharedGenericType>.Resize
	*/

	// RVA: -1 Offset: -1
	public void EnsureCapacity(int min) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8076F00 Offset: 0x8076F00 VA: 0x8076F00
	|-ExposedList<bool>.EnsureCapacity
	|
	|-RVA: 0x807B6B4 Offset: 0x807B6B4 VA: 0x807B6B4
	|-ExposedList<Color32>.EnsureCapacity
	|
	|-RVA: 0x807FEC4 Offset: 0x807FEC4 VA: 0x807FEC4
	|-ExposedList<int>.EnsureCapacity
	|
	|-RVA: 0x8084688 Offset: 0x8084688 VA: 0x8084688
	|-ExposedList<object>.EnsureCapacity
	|
	|-RVA: 0x8088EB4 Offset: 0x8088EB4 VA: 0x8088EB4
	|-ExposedList<float>.EnsureCapacity
	|
	|-RVA: 0x808D6F8 Offset: 0x808D6F8 VA: 0x808D6F8
	|-ExposedList<SubmeshInstruction>.EnsureCapacity
	|
	|-RVA: 0x8092264 Offset: 0x8092264 VA: 0x8092264
	|-ExposedList<Vector2>.EnsureCapacity
	|
	|-RVA: 0x8096BBC Offset: 0x8096BBC VA: 0x8096BBC
	|-ExposedList<Vector3>.EnsureCapacity
	|
	|-RVA: 0x809B908 Offset: 0x809B908 VA: 0x809B908
	|-ExposedList<__Il2CppFullySharedGenericType>.EnsureCapacity
	*/

	// RVA: -1 Offset: -1
	private void CheckRange(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8076FE8 Offset: 0x8076FE8 VA: 0x8076FE8
	|-ExposedList<bool>.CheckRange
	|
	|-RVA: 0x807B79C Offset: 0x807B79C VA: 0x807B79C
	|-ExposedList<Color32>.CheckRange
	|
	|-RVA: 0x807FFAC Offset: 0x807FFAC VA: 0x807FFAC
	|-ExposedList<int>.CheckRange
	|
	|-RVA: 0x8084770 Offset: 0x8084770 VA: 0x8084770
	|-ExposedList<object>.CheckRange
	|
	|-RVA: 0x8088F9C Offset: 0x8088F9C VA: 0x8088F9C
	|-ExposedList<float>.CheckRange
	|
	|-RVA: 0x808D7E0 Offset: 0x808D7E0 VA: 0x808D7E0
	|-ExposedList<SubmeshInstruction>.CheckRange
	|
	|-RVA: 0x809234C Offset: 0x809234C VA: 0x809234C
	|-ExposedList<Vector2>.CheckRange
	|
	|-RVA: 0x8096CA4 Offset: 0x8096CA4 VA: 0x8096CA4
	|-ExposedList<Vector3>.CheckRange
	|
	|-RVA: 0x809B9DC Offset: 0x809B9DC VA: 0x809B9DC
	|-ExposedList<__Il2CppFullySharedGenericType>.CheckRange
	*/

	// RVA: -1 Offset: -1
	private void AddCollection(ICollection<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80770BC Offset: 0x80770BC VA: 0x80770BC
	|-ExposedList<bool>.AddCollection
	|
	|-RVA: 0x807B870 Offset: 0x807B870 VA: 0x807B870
	|-ExposedList<Color32>.AddCollection
	|
	|-RVA: 0x8080080 Offset: 0x8080080 VA: 0x8080080
	|-ExposedList<int>.AddCollection
	|
	|-RVA: 0x8084844 Offset: 0x8084844 VA: 0x8084844
	|-ExposedList<object>.AddCollection
	|
	|-RVA: 0x8089070 Offset: 0x8089070 VA: 0x8089070
	|-ExposedList<float>.AddCollection
	|
	|-RVA: 0x808D8B4 Offset: 0x808D8B4 VA: 0x808D8B4
	|-ExposedList<SubmeshInstruction>.AddCollection
	|
	|-RVA: 0x8092420 Offset: 0x8092420 VA: 0x8092420
	|-ExposedList<Vector2>.AddCollection
	|
	|-RVA: 0x8096D78 Offset: 0x8096D78 VA: 0x8096D78
	|-ExposedList<Vector3>.AddCollection
	|
	|-RVA: 0x809BAB0 Offset: 0x809BAB0 VA: 0x809BAB0
	|-ExposedList<__Il2CppFullySharedGenericType>.AddCollection
	*/

	// RVA: -1 Offset: -1
	private void AddEnumerable(IEnumerable<T> enumerable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80772EC Offset: 0x80772EC VA: 0x80772EC
	|-ExposedList<bool>.AddEnumerable
	|
	|-RVA: 0x807BAA0 Offset: 0x807BAA0 VA: 0x807BAA0
	|-ExposedList<Color32>.AddEnumerable
	|
	|-RVA: 0x80802B0 Offset: 0x80802B0 VA: 0x80802B0
	|-ExposedList<int>.AddEnumerable
	|
	|-RVA: 0x8084A74 Offset: 0x8084A74 VA: 0x8084A74
	|-ExposedList<object>.AddEnumerable
	|
	|-RVA: 0x80892A0 Offset: 0x80892A0 VA: 0x80892A0
	|-ExposedList<float>.AddEnumerable
	|
	|-RVA: 0x808DAE4 Offset: 0x808DAE4 VA: 0x808DAE4
	|-ExposedList<SubmeshInstruction>.AddEnumerable
	|
	|-RVA: 0x8092650 Offset: 0x8092650 VA: 0x8092650
	|-ExposedList<Vector2>.AddEnumerable
	|
	|-RVA: 0x8096FA8 Offset: 0x8096FA8 VA: 0x8096FA8
	|-ExposedList<Vector3>.AddEnumerable
	|
	|-RVA: 0x809BD0C Offset: 0x809BD0C VA: 0x809BD0C
	|-ExposedList<__Il2CppFullySharedGenericType>.AddEnumerable
	*/

	// RVA: -1 Offset: -1
	public void AddRange(ExposedList<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807764C Offset: 0x807764C VA: 0x807764C
	|-ExposedList<bool>.AddRange
	|
	|-RVA: 0x807BE00 Offset: 0x807BE00 VA: 0x807BE00
	|-ExposedList<Color32>.AddRange
	|
	|-RVA: 0x8080610 Offset: 0x8080610 VA: 0x8080610
	|-ExposedList<int>.AddRange
	|
	|-RVA: 0x8084DD4 Offset: 0x8084DD4 VA: 0x8084DD4
	|-ExposedList<object>.AddRange
	|
	|-RVA: 0x8089608 Offset: 0x8089608 VA: 0x8089608
	|-ExposedList<float>.AddRange
	|
	|-RVA: 0x808DE68 Offset: 0x808DE68 VA: 0x808DE68
	|-ExposedList<SubmeshInstruction>.AddRange
	|
	|-RVA: 0x80929C0 Offset: 0x80929C0 VA: 0x80929C0
	|-ExposedList<Vector2>.AddRange
	|
	|-RVA: 0x8097328 Offset: 0x8097328 VA: 0x8097328
	|-ExposedList<Vector3>.AddRange
	|
	|-RVA: 0x809C19C Offset: 0x809C19C VA: 0x809C19C
	|-ExposedList<__Il2CppFullySharedGenericType>.AddRange
	*/

	// RVA: -1 Offset: -1
	public void AddRange(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077764 Offset: 0x8077764 VA: 0x8077764
	|-ExposedList<bool>.AddRange
	|
	|-RVA: 0x807BF18 Offset: 0x807BF18 VA: 0x807BF18
	|-ExposedList<Color32>.AddRange
	|
	|-RVA: 0x8080728 Offset: 0x8080728 VA: 0x8080728
	|-ExposedList<int>.AddRange
	|
	|-RVA: 0x8084EEC Offset: 0x8084EEC VA: 0x8084EEC
	|-ExposedList<object>.AddRange
	|
	|-RVA: 0x8089720 Offset: 0x8089720 VA: 0x8089720
	|-ExposedList<float>.AddRange
	|
	|-RVA: 0x808DF80 Offset: 0x808DF80 VA: 0x808DF80
	|-ExposedList<SubmeshInstruction>.AddRange
	|
	|-RVA: 0x8092AD8 Offset: 0x8092AD8 VA: 0x8092AD8
	|-ExposedList<Vector2>.AddRange
	|
	|-RVA: 0x8097440 Offset: 0x8097440 VA: 0x8097440
	|-ExposedList<Vector3>.AddRange
	|
	|-RVA: 0x809C2FC Offset: 0x809C2FC VA: 0x809C2FC
	|-ExposedList<__Il2CppFullySharedGenericType>.AddRange
	*/

	// RVA: -1 Offset: -1
	public int BinarySearch(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80778B8 Offset: 0x80778B8 VA: 0x80778B8
	|-ExposedList<bool>.BinarySearch
	|
	|-RVA: 0x807C06C Offset: 0x807C06C VA: 0x807C06C
	|-ExposedList<Color32>.BinarySearch
	|
	|-RVA: 0x808087C Offset: 0x808087C VA: 0x808087C
	|-ExposedList<int>.BinarySearch
	|
	|-RVA: 0x8085040 Offset: 0x8085040 VA: 0x8085040
	|-ExposedList<object>.BinarySearch
	|
	|-RVA: 0x8089874 Offset: 0x8089874 VA: 0x8089874
	|-ExposedList<float>.BinarySearch
	|
	|-RVA: 0x808E0D4 Offset: 0x808E0D4 VA: 0x808E0D4
	|-ExposedList<SubmeshInstruction>.BinarySearch
	|
	|-RVA: 0x8092C2C Offset: 0x8092C2C VA: 0x8092C2C
	|-ExposedList<Vector2>.BinarySearch
	|
	|-RVA: 0x8097594 Offset: 0x8097594 VA: 0x8097594
	|-ExposedList<Vector3>.BinarySearch
	|
	|-RVA: 0x809C498 Offset: 0x809C498 VA: 0x809C498
	|-ExposedList<__Il2CppFullySharedGenericType>.BinarySearch
	*/

	// RVA: -1 Offset: -1
	public int BinarySearch(T item, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077910 Offset: 0x8077910 VA: 0x8077910
	|-ExposedList<bool>.BinarySearch
	|
	|-RVA: 0x807C0C4 Offset: 0x807C0C4 VA: 0x807C0C4
	|-ExposedList<Color32>.BinarySearch
	|
	|-RVA: 0x80808D4 Offset: 0x80808D4 VA: 0x80808D4
	|-ExposedList<int>.BinarySearch
	|
	|-RVA: 0x8085098 Offset: 0x8085098 VA: 0x8085098
	|-ExposedList<object>.BinarySearch
	|
	|-RVA: 0x80898CC Offset: 0x80898CC VA: 0x80898CC
	|-ExposedList<float>.BinarySearch
	|
	|-RVA: 0x808E14C Offset: 0x808E14C VA: 0x808E14C
	|-ExposedList<SubmeshInstruction>.BinarySearch
	|
	|-RVA: 0x8092C8C Offset: 0x8092C8C VA: 0x8092C8C
	|-ExposedList<Vector2>.BinarySearch
	|
	|-RVA: 0x8097604 Offset: 0x8097604 VA: 0x8097604
	|-ExposedList<Vector3>.BinarySearch
	|
	|-RVA: 0x809C664 Offset: 0x809C664 VA: 0x809C664
	|-ExposedList<__Il2CppFullySharedGenericType>.BinarySearch
	*/

	// RVA: -1 Offset: -1
	public int BinarySearch(int index, int count, T item, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077970 Offset: 0x8077970 VA: 0x8077970
	|-ExposedList<bool>.BinarySearch
	|
	|-RVA: 0x807C124 Offset: 0x807C124 VA: 0x807C124
	|-ExposedList<Color32>.BinarySearch
	|
	|-RVA: 0x8080934 Offset: 0x8080934 VA: 0x8080934
	|-ExposedList<int>.BinarySearch
	|
	|-RVA: 0x80850F8 Offset: 0x80850F8 VA: 0x80850F8
	|-ExposedList<object>.BinarySearch
	|
	|-RVA: 0x8089934 Offset: 0x8089934 VA: 0x8089934
	|-ExposedList<float>.BinarySearch
	|
	|-RVA: 0x808E1D4 Offset: 0x808E1D4 VA: 0x808E1D4
	|-ExposedList<SubmeshInstruction>.BinarySearch
	|
	|-RVA: 0x8092CFC Offset: 0x8092CFC VA: 0x8092CFC
	|-ExposedList<Vector2>.BinarySearch
	|
	|-RVA: 0x8097684 Offset: 0x8097684 VA: 0x8097684
	|-ExposedList<Vector3>.BinarySearch
	|
	|-RVA: 0x809C840 Offset: 0x809C840 VA: 0x809C840
	|-ExposedList<__Il2CppFullySharedGenericType>.BinarySearch
	*/

	// RVA: -1 Offset: -1
	public void Clear(bool clearArray = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077A10 Offset: 0x8077A10 VA: 0x8077A10
	|-ExposedList<bool>.Clear
	|
	|-RVA: 0x807C1C4 Offset: 0x807C1C4 VA: 0x807C1C4
	|-ExposedList<Color32>.Clear
	|
	|-RVA: 0x80809D4 Offset: 0x80809D4 VA: 0x80809D4
	|-ExposedList<int>.Clear
	|
	|-RVA: 0x8085198 Offset: 0x8085198 VA: 0x8085198
	|-ExposedList<object>.Clear
	|
	|-RVA: 0x80899DC Offset: 0x80899DC VA: 0x80899DC
	|-ExposedList<float>.Clear
	|
	|-RVA: 0x808E2A0 Offset: 0x808E2A0 VA: 0x808E2A0
	|-ExposedList<SubmeshInstruction>.Clear
	|
	|-RVA: 0x8092DAC Offset: 0x8092DAC VA: 0x8092DAC
	|-ExposedList<Vector2>.Clear
	|
	|-RVA: 0x8097744 Offset: 0x8097744 VA: 0x8097744
	|-ExposedList<Vector3>.Clear
	|
	|-RVA: 0x809CA54 Offset: 0x809CA54 VA: 0x809CA54
	|-ExposedList<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077A58 Offset: 0x8077A58 VA: 0x8077A58
	|-ExposedList<bool>.Contains
	|
	|-RVA: 0x807C20C Offset: 0x807C20C VA: 0x807C20C
	|-ExposedList<Color32>.Contains
	|
	|-RVA: 0x8080A1C Offset: 0x8080A1C VA: 0x8080A1C
	|-ExposedList<int>.Contains
	|
	|-RVA: 0x80851E0 Offset: 0x80851E0 VA: 0x80851E0
	|-ExposedList<object>.Contains
	|
	|-RVA: 0x8089A24 Offset: 0x8089A24 VA: 0x8089A24
	|-ExposedList<float>.Contains
	|
	|-RVA: 0x808E2E8 Offset: 0x808E2E8 VA: 0x808E2E8
	|-ExposedList<SubmeshInstruction>.Contains
	|
	|-RVA: 0x8092DF4 Offset: 0x8092DF4 VA: 0x8092DF4
	|-ExposedList<Vector2>.Contains
	|
	|-RVA: 0x809778C Offset: 0x809778C VA: 0x809778C
	|-ExposedList<Vector3>.Contains
	|
	|-RVA: 0x809CA9C Offset: 0x809CA9C VA: 0x809CA9C
	|-ExposedList<__Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1
	public ExposedList<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7849560 Offset: 0x7849560 VA: 0x7849560
	|-ExposedList<__Il2CppFullySharedGenericType>.ConvertAll<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077ABC Offset: 0x8077ABC VA: 0x8077ABC
	|-ExposedList<bool>.CopyTo
	|
	|-RVA: 0x807C270 Offset: 0x807C270 VA: 0x807C270
	|-ExposedList<Color32>.CopyTo
	|
	|-RVA: 0x8080A80 Offset: 0x8080A80 VA: 0x8080A80
	|-ExposedList<int>.CopyTo
	|
	|-RVA: 0x8085244 Offset: 0x8085244 VA: 0x8085244
	|-ExposedList<object>.CopyTo
	|
	|-RVA: 0x8089A88 Offset: 0x8089A88 VA: 0x8089A88
	|-ExposedList<float>.CopyTo
	|
	|-RVA: 0x808E368 Offset: 0x808E368 VA: 0x808E368
	|-ExposedList<SubmeshInstruction>.CopyTo
	|
	|-RVA: 0x8092E60 Offset: 0x8092E60 VA: 0x8092E60
	|-ExposedList<Vector2>.CopyTo
	|
	|-RVA: 0x8097808 Offset: 0x8097808 VA: 0x8097808
	|-ExposedList<Vector3>.CopyTo
	|
	|-RVA: 0x809CC6C Offset: 0x809CC6C VA: 0x809CC6C
	|-ExposedList<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077ADC Offset: 0x8077ADC VA: 0x8077ADC
	|-ExposedList<bool>.CopyTo
	|
	|-RVA: 0x807C290 Offset: 0x807C290 VA: 0x807C290
	|-ExposedList<Color32>.CopyTo
	|
	|-RVA: 0x8080AA0 Offset: 0x8080AA0 VA: 0x8080AA0
	|-ExposedList<int>.CopyTo
	|
	|-RVA: 0x8085264 Offset: 0x8085264 VA: 0x8085264
	|-ExposedList<object>.CopyTo
	|
	|-RVA: 0x8089AA8 Offset: 0x8089AA8 VA: 0x8089AA8
	|-ExposedList<float>.CopyTo
	|
	|-RVA: 0x808E388 Offset: 0x808E388 VA: 0x808E388
	|-ExposedList<SubmeshInstruction>.CopyTo
	|
	|-RVA: 0x8092E80 Offset: 0x8092E80 VA: 0x8092E80
	|-ExposedList<Vector2>.CopyTo
	|
	|-RVA: 0x8097828 Offset: 0x8097828 VA: 0x8097828
	|-ExposedList<Vector3>.CopyTo
	|
	|-RVA: 0x809CC8C Offset: 0x809CC8C VA: 0x809CC8C
	|-ExposedList<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(int index, T[] array, int arrayIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077AFC Offset: 0x8077AFC VA: 0x8077AFC
	|-ExposedList<bool>.CopyTo
	|
	|-RVA: 0x807C2B0 Offset: 0x807C2B0 VA: 0x807C2B0
	|-ExposedList<Color32>.CopyTo
	|
	|-RVA: 0x8080AC0 Offset: 0x8080AC0 VA: 0x8080AC0
	|-ExposedList<int>.CopyTo
	|
	|-RVA: 0x8085284 Offset: 0x8085284 VA: 0x8085284
	|-ExposedList<object>.CopyTo
	|
	|-RVA: 0x8089AC8 Offset: 0x8089AC8 VA: 0x8089AC8
	|-ExposedList<float>.CopyTo
	|
	|-RVA: 0x808E3A8 Offset: 0x808E3A8 VA: 0x808E3A8
	|-ExposedList<SubmeshInstruction>.CopyTo
	|
	|-RVA: 0x8092EA0 Offset: 0x8092EA0 VA: 0x8092EA0
	|-ExposedList<Vector2>.CopyTo
	|
	|-RVA: 0x8097848 Offset: 0x8097848 VA: 0x8097848
	|-ExposedList<Vector3>.CopyTo
	|
	|-RVA: 0x809CCAC Offset: 0x809CCAC VA: 0x809CCAC
	|-ExposedList<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public bool Exists(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077B7C Offset: 0x8077B7C VA: 0x8077B7C
	|-ExposedList<bool>.Exists
	|
	|-RVA: 0x807C330 Offset: 0x807C330 VA: 0x807C330
	|-ExposedList<Color32>.Exists
	|
	|-RVA: 0x8080B40 Offset: 0x8080B40 VA: 0x8080B40
	|-ExposedList<int>.Exists
	|
	|-RVA: 0x8085304 Offset: 0x8085304 VA: 0x8085304
	|-ExposedList<object>.Exists
	|
	|-RVA: 0x8089B48 Offset: 0x8089B48 VA: 0x8089B48
	|-ExposedList<float>.Exists
	|
	|-RVA: 0x808E428 Offset: 0x808E428 VA: 0x808E428
	|-ExposedList<SubmeshInstruction>.Exists
	|
	|-RVA: 0x8092F20 Offset: 0x8092F20 VA: 0x8092F20
	|-ExposedList<Vector2>.Exists
	|
	|-RVA: 0x80978C8 Offset: 0x80978C8 VA: 0x80978C8
	|-ExposedList<Vector3>.Exists
	|
	|-RVA: 0x809CD5C Offset: 0x809CD5C VA: 0x809CD5C
	|-ExposedList<__Il2CppFullySharedGenericType>.Exists
	*/

	// RVA: -1 Offset: -1
	public T Find(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077CAC Offset: 0x8077CAC VA: 0x8077CAC
	|-ExposedList<bool>.Find
	|
	|-RVA: 0x807C460 Offset: 0x807C460 VA: 0x807C460
	|-ExposedList<Color32>.Find
	|
	|-RVA: 0x8080C70 Offset: 0x8080C70 VA: 0x8080C70
	|-ExposedList<int>.Find
	|
	|-RVA: 0x8085434 Offset: 0x8085434 VA: 0x8085434
	|-ExposedList<object>.Find
	|
	|-RVA: 0x8089C78 Offset: 0x8089C78 VA: 0x8089C78
	|-ExposedList<float>.Find
	|
	|-RVA: 0x808E558 Offset: 0x808E558 VA: 0x808E558
	|-ExposedList<SubmeshInstruction>.Find
	|
	|-RVA: 0x8093050 Offset: 0x8093050 VA: 0x8093050
	|-ExposedList<Vector2>.Find
	|
	|-RVA: 0x80979F8 Offset: 0x80979F8 VA: 0x80979F8
	|-ExposedList<Vector3>.Find
	|
	|-RVA: 0x809CEA0 Offset: 0x809CEA0 VA: 0x809CEA0
	|-ExposedList<__Il2CppFullySharedGenericType>.Find
	*/

	// RVA: -1 Offset: -1
	private static void CheckMatch(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077E1C Offset: 0x8077E1C VA: 0x8077E1C
	|-ExposedList<bool>.CheckMatch
	|
	|-RVA: 0x807C5C8 Offset: 0x807C5C8 VA: 0x807C5C8
	|-ExposedList<Color32>.CheckMatch
	|
	|-RVA: 0x8080DD8 Offset: 0x8080DD8 VA: 0x8080DD8
	|-ExposedList<int>.CheckMatch
	|
	|-RVA: 0x808559C Offset: 0x808559C VA: 0x808559C
	|-ExposedList<object>.CheckMatch
	|
	|-RVA: 0x8089DE0 Offset: 0x8089DE0 VA: 0x8089DE0
	|-ExposedList<float>.CheckMatch
	|
	|-RVA: 0x808E6E8 Offset: 0x808E6E8 VA: 0x808E6E8
	|-ExposedList<SubmeshInstruction>.CheckMatch
	|
	|-RVA: 0x80931BC Offset: 0x80931BC VA: 0x80931BC
	|-ExposedList<Vector2>.CheckMatch
	|
	|-RVA: 0x8097B70 Offset: 0x8097B70 VA: 0x8097B70
	|-ExposedList<Vector3>.CheckMatch
	|
	|-RVA: 0x809D074 Offset: 0x809D074 VA: 0x809D074
	|-ExposedList<__Il2CppFullySharedGenericType>.CheckMatch
	*/

	// RVA: -1 Offset: -1
	public ExposedList<T> FindAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077E70 Offset: 0x8077E70 VA: 0x8077E70
	|-ExposedList<bool>.FindAll
	|
	|-RVA: 0x807C61C Offset: 0x807C61C VA: 0x807C61C
	|-ExposedList<Color32>.FindAll
	|
	|-RVA: 0x8080E2C Offset: 0x8080E2C VA: 0x8080E2C
	|-ExposedList<int>.FindAll
	|
	|-RVA: 0x80855F0 Offset: 0x80855F0 VA: 0x80855F0
	|-ExposedList<object>.FindAll
	|
	|-RVA: 0x8089E34 Offset: 0x8089E34 VA: 0x8089E34
	|-ExposedList<float>.FindAll
	|
	|-RVA: 0x808E73C Offset: 0x808E73C VA: 0x808E73C
	|-ExposedList<SubmeshInstruction>.FindAll
	|
	|-RVA: 0x8093210 Offset: 0x8093210 VA: 0x8093210
	|-ExposedList<Vector2>.FindAll
	|
	|-RVA: 0x8097BC4 Offset: 0x8097BC4 VA: 0x8097BC4
	|-ExposedList<Vector3>.FindAll
	|
	|-RVA: 0x809D0C8 Offset: 0x809D0C8 VA: 0x809D0C8
	|-ExposedList<__Il2CppFullySharedGenericType>.FindAll
	*/

	// RVA: -1 Offset: -1
	private ExposedList<T> FindAllList(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8077F88 Offset: 0x8077F88 VA: 0x8077F88
	|-ExposedList<bool>.FindAllList
	|
	|-RVA: 0x807C734 Offset: 0x807C734 VA: 0x807C734
	|-ExposedList<Color32>.FindAllList
	|
	|-RVA: 0x8080F44 Offset: 0x8080F44 VA: 0x8080F44
	|-ExposedList<int>.FindAllList
	|
	|-RVA: 0x8085708 Offset: 0x8085708 VA: 0x8085708
	|-ExposedList<object>.FindAllList
	|
	|-RVA: 0x8089F4C Offset: 0x8089F4C VA: 0x8089F4C
	|-ExposedList<float>.FindAllList
	|
	|-RVA: 0x808E854 Offset: 0x808E854 VA: 0x808E854
	|-ExposedList<SubmeshInstruction>.FindAllList
	|
	|-RVA: 0x8093328 Offset: 0x8093328 VA: 0x8093328
	|-ExposedList<Vector2>.FindAllList
	|
	|-RVA: 0x8097CDC Offset: 0x8097CDC VA: 0x8097CDC
	|-ExposedList<Vector3>.FindAllList
	|
	|-RVA: 0x809D204 Offset: 0x809D204 VA: 0x809D204
	|-ExposedList<__Il2CppFullySharedGenericType>.FindAllList
	*/

	// RVA: -1 Offset: -1
	public int FindIndex(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80781AC Offset: 0x80781AC VA: 0x80781AC
	|-ExposedList<bool>.FindIndex
	|
	|-RVA: 0x807C958 Offset: 0x807C958 VA: 0x807C958
	|-ExposedList<Color32>.FindIndex
	|
	|-RVA: 0x8081168 Offset: 0x8081168 VA: 0x8081168
	|-ExposedList<int>.FindIndex
	|
	|-RVA: 0x808592C Offset: 0x808592C VA: 0x808592C
	|-ExposedList<object>.FindIndex
	|
	|-RVA: 0x808A170 Offset: 0x808A170 VA: 0x808A170
	|-ExposedList<float>.FindIndex
	|
	|-RVA: 0x808EA44 Offset: 0x808EA44 VA: 0x808EA44
	|-ExposedList<SubmeshInstruction>.FindIndex
	|
	|-RVA: 0x8093568 Offset: 0x8093568 VA: 0x8093568
	|-ExposedList<Vector2>.FindIndex
	|
	|-RVA: 0x8097F3C Offset: 0x8097F3C VA: 0x8097F3C
	|-ExposedList<Vector3>.FindIndex
	|
	|-RVA: 0x809D564 Offset: 0x809D564 VA: 0x809D564
	|-ExposedList<__Il2CppFullySharedGenericType>.FindIndex
	*/

	// RVA: -1 Offset: -1
	public int FindIndex(int startIndex, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80782D0 Offset: 0x80782D0 VA: 0x80782D0
	|-ExposedList<bool>.FindIndex
	|
	|-RVA: 0x807CA7C Offset: 0x807CA7C VA: 0x807CA7C
	|-ExposedList<Color32>.FindIndex
	|
	|-RVA: 0x808128C Offset: 0x808128C VA: 0x808128C
	|-ExposedList<int>.FindIndex
	|
	|-RVA: 0x8085A50 Offset: 0x8085A50 VA: 0x8085A50
	|-ExposedList<object>.FindIndex
	|
	|-RVA: 0x808A294 Offset: 0x808A294 VA: 0x808A294
	|-ExposedList<float>.FindIndex
	|
	|-RVA: 0x808EB68 Offset: 0x808EB68 VA: 0x808EB68
	|-ExposedList<SubmeshInstruction>.FindIndex
	|
	|-RVA: 0x809368C Offset: 0x809368C VA: 0x809368C
	|-ExposedList<Vector2>.FindIndex
	|
	|-RVA: 0x8098060 Offset: 0x8098060 VA: 0x8098060
	|-ExposedList<Vector3>.FindIndex
	|
	|-RVA: 0x809D6AC Offset: 0x809D6AC VA: 0x809D6AC
	|-ExposedList<__Il2CppFullySharedGenericType>.FindIndex
	*/

	// RVA: -1 Offset: -1
	public int FindIndex(int startIndex, int count, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807846C Offset: 0x807846C VA: 0x807846C
	|-ExposedList<bool>.FindIndex
	|
	|-RVA: 0x807CC18 Offset: 0x807CC18 VA: 0x807CC18
	|-ExposedList<Color32>.FindIndex
	|
	|-RVA: 0x8081428 Offset: 0x8081428 VA: 0x8081428
	|-ExposedList<int>.FindIndex
	|
	|-RVA: 0x8085BEC Offset: 0x8085BEC VA: 0x8085BEC
	|-ExposedList<object>.FindIndex
	|
	|-RVA: 0x808A430 Offset: 0x808A430 VA: 0x808A430
	|-ExposedList<float>.FindIndex
	|
	|-RVA: 0x808ED04 Offset: 0x808ED04 VA: 0x808ED04
	|-ExposedList<SubmeshInstruction>.FindIndex
	|
	|-RVA: 0x8093828 Offset: 0x8093828 VA: 0x8093828
	|-ExposedList<Vector2>.FindIndex
	|
	|-RVA: 0x80981FC Offset: 0x80981FC VA: 0x80981FC
	|-ExposedList<Vector3>.FindIndex
	|
	|-RVA: 0x809D854 Offset: 0x809D854 VA: 0x809D854
	|-ExposedList<__Il2CppFullySharedGenericType>.FindIndex
	*/

	// RVA: -1 Offset: -1
	private int GetIndex(int startIndex, int count, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80785C8 Offset: 0x80785C8 VA: 0x80785C8
	|-ExposedList<bool>.GetIndex
	|
	|-RVA: 0x807CD74 Offset: 0x807CD74 VA: 0x807CD74
	|-ExposedList<Color32>.GetIndex
	|
	|-RVA: 0x8081584 Offset: 0x8081584 VA: 0x8081584
	|-ExposedList<int>.GetIndex
	|
	|-RVA: 0x8085D48 Offset: 0x8085D48 VA: 0x8085D48
	|-ExposedList<object>.GetIndex
	|
	|-RVA: 0x808A58C Offset: 0x808A58C VA: 0x808A58C
	|-ExposedList<float>.GetIndex
	|
	|-RVA: 0x808EE60 Offset: 0x808EE60 VA: 0x808EE60
	|-ExposedList<SubmeshInstruction>.GetIndex
	|
	|-RVA: 0x8093984 Offset: 0x8093984 VA: 0x8093984
	|-ExposedList<Vector2>.GetIndex
	|
	|-RVA: 0x8098358 Offset: 0x8098358 VA: 0x8098358
	|-ExposedList<Vector3>.GetIndex
	|
	|-RVA: 0x809DA00 Offset: 0x809DA00 VA: 0x809DA00
	|-ExposedList<__Il2CppFullySharedGenericType>.GetIndex
	*/

	// RVA: -1 Offset: -1
	public T FindLast(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80786A4 Offset: 0x80786A4 VA: 0x80786A4
	|-ExposedList<bool>.FindLast
	|
	|-RVA: 0x807CE54 Offset: 0x807CE54 VA: 0x807CE54
	|-ExposedList<Color32>.FindLast
	|
	|-RVA: 0x8081664 Offset: 0x8081664 VA: 0x8081664
	|-ExposedList<int>.FindLast
	|
	|-RVA: 0x8085E28 Offset: 0x8085E28 VA: 0x8085E28
	|-ExposedList<object>.FindLast
	|
	|-RVA: 0x808A66C Offset: 0x808A66C VA: 0x808A66C
	|-ExposedList<float>.FindLast
	|
	|-RVA: 0x808EF64 Offset: 0x808EF64 VA: 0x808EF64
	|-ExposedList<SubmeshInstruction>.FindLast
	|
	|-RVA: 0x8093A68 Offset: 0x8093A68 VA: 0x8093A68
	|-ExposedList<Vector2>.FindLast
	|
	|-RVA: 0x8098450 Offset: 0x8098450 VA: 0x8098450
	|-ExposedList<Vector3>.FindLast
	|
	|-RVA: 0x809DBE4 Offset: 0x809DBE4 VA: 0x809DBE4
	|-ExposedList<__Il2CppFullySharedGenericType>.FindLast
	*/

	// RVA: -1 Offset: -1
	public int FindLastIndex(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8078814 Offset: 0x8078814 VA: 0x8078814
	|-ExposedList<bool>.FindLastIndex
	|
	|-RVA: 0x807CFBC Offset: 0x807CFBC VA: 0x807CFBC
	|-ExposedList<Color32>.FindLastIndex
	|
	|-RVA: 0x80817CC Offset: 0x80817CC VA: 0x80817CC
	|-ExposedList<int>.FindLastIndex
	|
	|-RVA: 0x8085F90 Offset: 0x8085F90 VA: 0x8085F90
	|-ExposedList<object>.FindLastIndex
	|
	|-RVA: 0x808A7D4 Offset: 0x808A7D4 VA: 0x808A7D4
	|-ExposedList<float>.FindLastIndex
	|
	|-RVA: 0x808F0F4 Offset: 0x808F0F4 VA: 0x808F0F4
	|-ExposedList<SubmeshInstruction>.FindLastIndex
	|
	|-RVA: 0x8093BD4 Offset: 0x8093BD4 VA: 0x8093BD4
	|-ExposedList<Vector2>.FindLastIndex
	|
	|-RVA: 0x80985C8 Offset: 0x80985C8 VA: 0x80985C8
	|-ExposedList<Vector3>.FindLastIndex
	|
	|-RVA: 0x809DDB8 Offset: 0x809DDB8 VA: 0x809DDB8
	|-ExposedList<__Il2CppFullySharedGenericType>.FindLastIndex
	*/

	// RVA: -1 Offset: -1
	public int FindLastIndex(int startIndex, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8078938 Offset: 0x8078938 VA: 0x8078938
	|-ExposedList<bool>.FindLastIndex
	|
	|-RVA: 0x807D0E0 Offset: 0x807D0E0 VA: 0x807D0E0
	|-ExposedList<Color32>.FindLastIndex
	|
	|-RVA: 0x80818F0 Offset: 0x80818F0 VA: 0x80818F0
	|-ExposedList<int>.FindLastIndex
	|
	|-RVA: 0x80860B4 Offset: 0x80860B4 VA: 0x80860B4
	|-ExposedList<object>.FindLastIndex
	|
	|-RVA: 0x808A8F8 Offset: 0x808A8F8 VA: 0x808A8F8
	|-ExposedList<float>.FindLastIndex
	|
	|-RVA: 0x808F218 Offset: 0x808F218 VA: 0x808F218
	|-ExposedList<SubmeshInstruction>.FindLastIndex
	|
	|-RVA: 0x8093CF8 Offset: 0x8093CF8 VA: 0x8093CF8
	|-ExposedList<Vector2>.FindLastIndex
	|
	|-RVA: 0x80986EC Offset: 0x80986EC VA: 0x80986EC
	|-ExposedList<Vector3>.FindLastIndex
	|
	|-RVA: 0x809DF00 Offset: 0x809DF00 VA: 0x809DF00
	|-ExposedList<__Il2CppFullySharedGenericType>.FindLastIndex
	*/

	// RVA: -1 Offset: -1
	public int FindLastIndex(int startIndex, int count, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8078AD4 Offset: 0x8078AD4 VA: 0x8078AD4
	|-ExposedList<bool>.FindLastIndex
	|
	|-RVA: 0x807D27C Offset: 0x807D27C VA: 0x807D27C
	|-ExposedList<Color32>.FindLastIndex
	|
	|-RVA: 0x8081A8C Offset: 0x8081A8C VA: 0x8081A8C
	|-ExposedList<int>.FindLastIndex
	|
	|-RVA: 0x8086250 Offset: 0x8086250 VA: 0x8086250
	|-ExposedList<object>.FindLastIndex
	|
	|-RVA: 0x808AA94 Offset: 0x808AA94 VA: 0x808AA94
	|-ExposedList<float>.FindLastIndex
	|
	|-RVA: 0x808F3B4 Offset: 0x808F3B4 VA: 0x808F3B4
	|-ExposedList<SubmeshInstruction>.FindLastIndex
	|
	|-RVA: 0x8093E94 Offset: 0x8093E94 VA: 0x8093E94
	|-ExposedList<Vector2>.FindLastIndex
	|
	|-RVA: 0x8098888 Offset: 0x8098888 VA: 0x8098888
	|-ExposedList<Vector3>.FindLastIndex
	|
	|-RVA: 0x809E0A4 Offset: 0x809E0A4 VA: 0x809E0A4
	|-ExposedList<__Il2CppFullySharedGenericType>.FindLastIndex
	*/

	// RVA: -1 Offset: -1
	private int GetLastIndex(int startIndex, int count, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8078C34 Offset: 0x8078C34 VA: 0x8078C34
	|-ExposedList<bool>.GetLastIndex
	|
	|-RVA: 0x807D3DC Offset: 0x807D3DC VA: 0x807D3DC
	|-ExposedList<Color32>.GetLastIndex
	|
	|-RVA: 0x8081BEC Offset: 0x8081BEC VA: 0x8081BEC
	|-ExposedList<int>.GetLastIndex
	|
	|-RVA: 0x80863B0 Offset: 0x80863B0 VA: 0x80863B0
	|-ExposedList<object>.GetLastIndex
	|
	|-RVA: 0x808ABF4 Offset: 0x808ABF4 VA: 0x808ABF4
	|-ExposedList<float>.GetLastIndex
	|
	|-RVA: 0x808F514 Offset: 0x808F514 VA: 0x808F514
	|-ExposedList<SubmeshInstruction>.GetLastIndex
	|
	|-RVA: 0x8093FF4 Offset: 0x8093FF4 VA: 0x8093FF4
	|-ExposedList<Vector2>.GetLastIndex
	|
	|-RVA: 0x80989E8 Offset: 0x80989E8 VA: 0x80989E8
	|-ExposedList<Vector3>.GetLastIndex
	|
	|-RVA: 0x809E258 Offset: 0x809E258 VA: 0x809E258
	|-ExposedList<__Il2CppFullySharedGenericType>.GetLastIndex
	*/

	// RVA: -1 Offset: -1
	public void ForEach(Action<T> action) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8078D00 Offset: 0x8078D00 VA: 0x8078D00
	|-ExposedList<bool>.ForEach
	|
	|-RVA: 0x807D4A8 Offset: 0x807D4A8 VA: 0x807D4A8
	|-ExposedList<Color32>.ForEach
	|
	|-RVA: 0x8081CB8 Offset: 0x8081CB8 VA: 0x8081CB8
	|-ExposedList<int>.ForEach
	|
	|-RVA: 0x808647C Offset: 0x808647C VA: 0x808647C
	|-ExposedList<object>.ForEach
	|
	|-RVA: 0x808ACC8 Offset: 0x808ACC8 VA: 0x808ACC8
	|-ExposedList<float>.ForEach
	|
	|-RVA: 0x808F608 Offset: 0x808F608 VA: 0x808F608
	|-ExposedList<SubmeshInstruction>.ForEach
	|
	|-RVA: 0x80940CC Offset: 0x80940CC VA: 0x80940CC
	|-ExposedList<Vector2>.ForEach
	|
	|-RVA: 0x8098AD4 Offset: 0x8098AD4 VA: 0x8098AD4
	|-ExposedList<Vector3>.ForEach
	|
	|-RVA: 0x809E440 Offset: 0x809E440 VA: 0x809E440
	|-ExposedList<__Il2CppFullySharedGenericType>.ForEach
	*/

	// RVA: -1 Offset: -1
	public ExposedList.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8078DEC Offset: 0x8078DEC VA: 0x8078DEC
	|-ExposedList<bool>.GetEnumerator
	|
	|-RVA: 0x807D594 Offset: 0x807D594 VA: 0x807D594
	|-ExposedList<Color32>.GetEnumerator
	|
	|-RVA: 0x8081DA4 Offset: 0x8081DA4 VA: 0x8081DA4
	|-ExposedList<int>.GetEnumerator
	|
	|-RVA: 0x8086568 Offset: 0x8086568 VA: 0x8086568
	|-ExposedList<object>.GetEnumerator
	|
	|-RVA: 0x808ADB4 Offset: 0x808ADB4 VA: 0x808ADB4
	|-ExposedList<float>.GetEnumerator
	|
	|-RVA: 0x808F720 Offset: 0x808F720 VA: 0x808F720
	|-ExposedList<SubmeshInstruction>.GetEnumerator
	|
	|-RVA: 0x80941CC Offset: 0x80941CC VA: 0x80941CC
	|-ExposedList<Vector2>.GetEnumerator
	|
	|-RVA: 0x8098BE4 Offset: 0x8098BE4 VA: 0x8098BE4
	|-ExposedList<Vector3>.GetEnumerator
	|
	|-RVA: 0x809E634 Offset: 0x809E634 VA: 0x809E634
	|-ExposedList<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public ExposedList<T> GetRange(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8078E38 Offset: 0x8078E38 VA: 0x8078E38
	|-ExposedList<bool>.GetRange
	|
	|-RVA: 0x807D5E0 Offset: 0x807D5E0 VA: 0x807D5E0
	|-ExposedList<Color32>.GetRange
	|
	|-RVA: 0x8081DF0 Offset: 0x8081DF0 VA: 0x8081DF0
	|-ExposedList<int>.GetRange
	|
	|-RVA: 0x80865B4 Offset: 0x80865B4 VA: 0x80865B4
	|-ExposedList<object>.GetRange
	|
	|-RVA: 0x808AE00 Offset: 0x808AE00 VA: 0x808AE00
	|-ExposedList<float>.GetRange
	|
	|-RVA: 0x808F770 Offset: 0x808F770 VA: 0x808F770
	|-ExposedList<SubmeshInstruction>.GetRange
	|
	|-RVA: 0x8094218 Offset: 0x8094218 VA: 0x8094218
	|-ExposedList<Vector2>.GetRange
	|
	|-RVA: 0x8098C30 Offset: 0x8098C30 VA: 0x8098C30
	|-ExposedList<Vector3>.GetRange
	|
	|-RVA: 0x809E71C Offset: 0x809E71C VA: 0x809E71C
	|-ExposedList<__Il2CppFullySharedGenericType>.GetRange
	*/

	// RVA: -1 Offset: -1
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8078F90 Offset: 0x8078F90 VA: 0x8078F90
	|-ExposedList<bool>.IndexOf
	|
	|-RVA: 0x807D738 Offset: 0x807D738 VA: 0x807D738
	|-ExposedList<Color32>.IndexOf
	|
	|-RVA: 0x8081F48 Offset: 0x8081F48 VA: 0x8081F48
	|-ExposedList<int>.IndexOf
	|
	|-RVA: 0x808670C Offset: 0x808670C VA: 0x808670C
	|-ExposedList<object>.IndexOf
	|
	|-RVA: 0x808AF58 Offset: 0x808AF58 VA: 0x808AF58
	|-ExposedList<float>.IndexOf
	|
	|-RVA: 0x808F8C8 Offset: 0x808F8C8 VA: 0x808F8C8
	|-ExposedList<SubmeshInstruction>.IndexOf
	|
	|-RVA: 0x8094370 Offset: 0x8094370 VA: 0x8094370
	|-ExposedList<Vector2>.IndexOf
	|
	|-RVA: 0x8098D88 Offset: 0x8098D88 VA: 0x8098D88
	|-ExposedList<Vector3>.IndexOf
	|
	|-RVA: 0x809E8BC Offset: 0x809E8BC VA: 0x809E8BC
	|-ExposedList<__Il2CppFullySharedGenericType>.IndexOf
	*/

	// RVA: -1 Offset: -1
	public int IndexOf(T item, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8078FE8 Offset: 0x8078FE8 VA: 0x8078FE8
	|-ExposedList<bool>.IndexOf
	|
	|-RVA: 0x807D790 Offset: 0x807D790 VA: 0x807D790
	|-ExposedList<Color32>.IndexOf
	|
	|-RVA: 0x8081FA0 Offset: 0x8081FA0 VA: 0x8081FA0
	|-ExposedList<int>.IndexOf
	|
	|-RVA: 0x8086764 Offset: 0x8086764 VA: 0x8086764
	|-ExposedList<object>.IndexOf
	|
	|-RVA: 0x808AFB0 Offset: 0x808AFB0 VA: 0x808AFB0
	|-ExposedList<float>.IndexOf
	|
	|-RVA: 0x808F940 Offset: 0x808F940 VA: 0x808F940
	|-ExposedList<SubmeshInstruction>.IndexOf
	|
	|-RVA: 0x80943D0 Offset: 0x80943D0 VA: 0x80943D0
	|-ExposedList<Vector2>.IndexOf
	|
	|-RVA: 0x8098DF8 Offset: 0x8098DF8 VA: 0x8098DF8
	|-ExposedList<Vector3>.IndexOf
	|
	|-RVA: 0x809EA84 Offset: 0x809EA84 VA: 0x809EA84
	|-ExposedList<__Il2CppFullySharedGenericType>.IndexOf
	*/

	// RVA: -1 Offset: -1
	public int IndexOf(T item, int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80790C0 Offset: 0x80790C0 VA: 0x80790C0
	|-ExposedList<bool>.IndexOf
	|
	|-RVA: 0x807D868 Offset: 0x807D868 VA: 0x807D868
	|-ExposedList<Color32>.IndexOf
	|
	|-RVA: 0x8082078 Offset: 0x8082078 VA: 0x8082078
	|-ExposedList<int>.IndexOf
	|
	|-RVA: 0x808683C Offset: 0x808683C VA: 0x808683C
	|-ExposedList<object>.IndexOf
	|
	|-RVA: 0x808B088 Offset: 0x808B088 VA: 0x808B088
	|-ExposedList<float>.IndexOf
	|
	|-RVA: 0x808FA44 Offset: 0x808FA44 VA: 0x808FA44
	|-ExposedList<SubmeshInstruction>.IndexOf
	|
	|-RVA: 0x80944B0 Offset: 0x80944B0 VA: 0x80944B0
	|-ExposedList<Vector2>.IndexOf
	|
	|-RVA: 0x8098EE8 Offset: 0x8098EE8 VA: 0x8098EE8
	|-ExposedList<Vector3>.IndexOf
	|
	|-RVA: 0x809EC88 Offset: 0x809EC88 VA: 0x809EC88
	|-ExposedList<__Il2CppFullySharedGenericType>.IndexOf
	*/

	// RVA: -1 Offset: -1
	private void Shift(int start, int delta) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80791BC Offset: 0x80791BC VA: 0x80791BC
	|-ExposedList<bool>.Shift
	|
	|-RVA: 0x807D964 Offset: 0x807D964 VA: 0x807D964
	|-ExposedList<Color32>.Shift
	|
	|-RVA: 0x8082174 Offset: 0x8082174 VA: 0x8082174
	|-ExposedList<int>.Shift
	|
	|-RVA: 0x8086938 Offset: 0x8086938 VA: 0x8086938
	|-ExposedList<object>.Shift
	|
	|-RVA: 0x808B18C Offset: 0x808B18C VA: 0x808B18C
	|-ExposedList<float>.Shift
	|
	|-RVA: 0x808FB68 Offset: 0x808FB68 VA: 0x808FB68
	|-ExposedList<SubmeshInstruction>.Shift
	|
	|-RVA: 0x80945BC Offset: 0x80945BC VA: 0x80945BC
	|-ExposedList<Vector2>.Shift
	|
	|-RVA: 0x8099004 Offset: 0x8099004 VA: 0x8099004
	|-ExposedList<Vector3>.Shift
	|
	|-RVA: 0x809EEC8 Offset: 0x809EEC8 VA: 0x809EEC8
	|-ExposedList<__Il2CppFullySharedGenericType>.Shift
	*/

	// RVA: -1 Offset: -1
	private void CheckIndex(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8079230 Offset: 0x8079230 VA: 0x8079230
	|-ExposedList<bool>.CheckIndex
	|
	|-RVA: 0x807D9D8 Offset: 0x807D9D8 VA: 0x807D9D8
	|-ExposedList<Color32>.CheckIndex
	|
	|-RVA: 0x80821E8 Offset: 0x80821E8 VA: 0x80821E8
	|-ExposedList<int>.CheckIndex
	|
	|-RVA: 0x80869AC Offset: 0x80869AC VA: 0x80869AC
	|-ExposedList<object>.CheckIndex
	|
	|-RVA: 0x808B200 Offset: 0x808B200 VA: 0x808B200
	|-ExposedList<float>.CheckIndex
	|
	|-RVA: 0x808FBDC Offset: 0x808FBDC VA: 0x808FBDC
	|-ExposedList<SubmeshInstruction>.CheckIndex
	|
	|-RVA: 0x8094630 Offset: 0x8094630 VA: 0x8094630
	|-ExposedList<Vector2>.CheckIndex
	|
	|-RVA: 0x8099078 Offset: 0x8099078 VA: 0x8099078
	|-ExposedList<Vector3>.CheckIndex
	|
	|-RVA: 0x809EF3C Offset: 0x809EF3C VA: 0x809EF3C
	|-ExposedList<__Il2CppFullySharedGenericType>.CheckIndex
	*/

	// RVA: -1 Offset: -1
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8079290 Offset: 0x8079290 VA: 0x8079290
	|-ExposedList<bool>.Insert
	|
	|-RVA: 0x807DA38 Offset: 0x807DA38 VA: 0x807DA38
	|-ExposedList<Color32>.Insert
	|
	|-RVA: 0x8082248 Offset: 0x8082248 VA: 0x8082248
	|-ExposedList<int>.Insert
	|
	|-RVA: 0x8086A0C Offset: 0x8086A0C VA: 0x8086A0C
	|-ExposedList<object>.Insert
	|
	|-RVA: 0x808B260 Offset: 0x808B260 VA: 0x808B260
	|-ExposedList<float>.Insert
	|
	|-RVA: 0x808FC3C Offset: 0x808FC3C VA: 0x808FC3C
	|-ExposedList<SubmeshInstruction>.Insert
	|
	|-RVA: 0x8094690 Offset: 0x8094690 VA: 0x8094690
	|-ExposedList<Vector2>.Insert
	|
	|-RVA: 0x80990D8 Offset: 0x80990D8 VA: 0x80990D8
	|-ExposedList<Vector3>.Insert
	|
	|-RVA: 0x809EF9C Offset: 0x809EF9C VA: 0x809EF9C
	|-ExposedList<__Il2CppFullySharedGenericType>.Insert
	*/

	// RVA: -1 Offset: -1
	private void CheckCollection(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807940C Offset: 0x807940C VA: 0x807940C
	|-ExposedList<bool>.CheckCollection
	|
	|-RVA: 0x807DBB4 Offset: 0x807DBB4 VA: 0x807DBB4
	|-ExposedList<Color32>.CheckCollection
	|
	|-RVA: 0x80823C4 Offset: 0x80823C4 VA: 0x80823C4
	|-ExposedList<int>.CheckCollection
	|
	|-RVA: 0x8086B90 Offset: 0x8086B90 VA: 0x8086B90
	|-ExposedList<object>.CheckCollection
	|
	|-RVA: 0x808B3E4 Offset: 0x808B3E4 VA: 0x808B3E4
	|-ExposedList<float>.CheckCollection
	|
	|-RVA: 0x808FDD4 Offset: 0x808FDD4 VA: 0x808FDD4
	|-ExposedList<SubmeshInstruction>.CheckCollection
	|
	|-RVA: 0x8094818 Offset: 0x8094818 VA: 0x8094818
	|-ExposedList<Vector2>.CheckCollection
	|
	|-RVA: 0x8099274 Offset: 0x8099274 VA: 0x8099274
	|-ExposedList<Vector3>.CheckCollection
	|
	|-RVA: 0x809F25C Offset: 0x809F25C VA: 0x809F25C
	|-ExposedList<__Il2CppFullySharedGenericType>.CheckCollection
	*/

	// RVA: -1 Offset: -1
	public void InsertRange(int index, IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8079460 Offset: 0x8079460 VA: 0x8079460
	|-ExposedList<bool>.InsertRange
	|
	|-RVA: 0x807DC08 Offset: 0x807DC08 VA: 0x807DC08
	|-ExposedList<Color32>.InsertRange
	|
	|-RVA: 0x8082418 Offset: 0x8082418 VA: 0x8082418
	|-ExposedList<int>.InsertRange
	|
	|-RVA: 0x8086BE4 Offset: 0x8086BE4 VA: 0x8086BE4
	|-ExposedList<object>.InsertRange
	|
	|-RVA: 0x808B438 Offset: 0x808B438 VA: 0x808B438
	|-ExposedList<float>.InsertRange
	|
	|-RVA: 0x808FE28 Offset: 0x808FE28 VA: 0x808FE28
	|-ExposedList<SubmeshInstruction>.InsertRange
	|
	|-RVA: 0x809486C Offset: 0x809486C VA: 0x809486C
	|-ExposedList<Vector2>.InsertRange
	|
	|-RVA: 0x80992C8 Offset: 0x80992C8 VA: 0x80992C8
	|-ExposedList<Vector3>.InsertRange
	|
	|-RVA: 0x809F2B0 Offset: 0x809F2B0 VA: 0x809F2B0
	|-ExposedList<__Il2CppFullySharedGenericType>.InsertRange
	*/

	// RVA: -1 Offset: -1
	private void InsertCollection(int index, ICollection<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807978C Offset: 0x807978C VA: 0x807978C
	|-ExposedList<bool>.InsertCollection
	|
	|-RVA: 0x807DF34 Offset: 0x807DF34 VA: 0x807DF34
	|-ExposedList<Color32>.InsertCollection
	|
	|-RVA: 0x8082744 Offset: 0x8082744 VA: 0x8082744
	|-ExposedList<int>.InsertCollection
	|
	|-RVA: 0x8086F10 Offset: 0x8086F10 VA: 0x8086F10
	|-ExposedList<object>.InsertCollection
	|
	|-RVA: 0x808B764 Offset: 0x808B764 VA: 0x808B764
	|-ExposedList<float>.InsertCollection
	|
	|-RVA: 0x8090154 Offset: 0x8090154 VA: 0x8090154
	|-ExposedList<SubmeshInstruction>.InsertCollection
	|
	|-RVA: 0x8094B98 Offset: 0x8094B98 VA: 0x8094B98
	|-ExposedList<Vector2>.InsertCollection
	|
	|-RVA: 0x80995F4 Offset: 0x80995F4 VA: 0x80995F4
	|-ExposedList<Vector3>.InsertCollection
	|
	|-RVA: 0x809F630 Offset: 0x809F630 VA: 0x809F630
	|-ExposedList<__Il2CppFullySharedGenericType>.InsertCollection
	*/

	// RVA: -1 Offset: -1
	private void InsertEnumeration(int index, IEnumerable<T> enumerable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8079A18 Offset: 0x8079A18 VA: 0x8079A18
	|-ExposedList<bool>.InsertEnumeration
	|
	|-RVA: 0x807E1C0 Offset: 0x807E1C0 VA: 0x807E1C0
	|-ExposedList<Color32>.InsertEnumeration
	|
	|-RVA: 0x80829D0 Offset: 0x80829D0 VA: 0x80829D0
	|-ExposedList<int>.InsertEnumeration
	|
	|-RVA: 0x808719C Offset: 0x808719C VA: 0x808719C
	|-ExposedList<object>.InsertEnumeration
	|
	|-RVA: 0x808B9F0 Offset: 0x808B9F0 VA: 0x808B9F0
	|-ExposedList<float>.InsertEnumeration
	|
	|-RVA: 0x80903E0 Offset: 0x80903E0 VA: 0x80903E0
	|-ExposedList<SubmeshInstruction>.InsertEnumeration
	|
	|-RVA: 0x8094E24 Offset: 0x8094E24 VA: 0x8094E24
	|-ExposedList<Vector2>.InsertEnumeration
	|
	|-RVA: 0x8099880 Offset: 0x8099880 VA: 0x8099880
	|-ExposedList<Vector3>.InsertEnumeration
	|
	|-RVA: 0x809F8A4 Offset: 0x809F8A4 VA: 0x809F8A4
	|-ExposedList<__Il2CppFullySharedGenericType>.InsertEnumeration
	*/

	// RVA: -1 Offset: -1
	public int LastIndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8079D88 Offset: 0x8079D88 VA: 0x8079D88
	|-ExposedList<bool>.LastIndexOf
	|
	|-RVA: 0x807E530 Offset: 0x807E530 VA: 0x807E530
	|-ExposedList<Color32>.LastIndexOf
	|
	|-RVA: 0x8082D40 Offset: 0x8082D40 VA: 0x8082D40
	|-ExposedList<int>.LastIndexOf
	|
	|-RVA: 0x808750C Offset: 0x808750C VA: 0x808750C
	|-ExposedList<object>.LastIndexOf
	|
	|-RVA: 0x808BD68 Offset: 0x808BD68 VA: 0x808BD68
	|-ExposedList<float>.LastIndexOf
	|
	|-RVA: 0x8090778 Offset: 0x8090778 VA: 0x8090778
	|-ExposedList<SubmeshInstruction>.LastIndexOf
	|
	|-RVA: 0x80951A4 Offset: 0x80951A4 VA: 0x80951A4
	|-ExposedList<Vector2>.LastIndexOf
	|
	|-RVA: 0x8099C10 Offset: 0x8099C10 VA: 0x8099C10
	|-ExposedList<Vector3>.LastIndexOf
	|
	|-RVA: 0x809FD48 Offset: 0x809FD48 VA: 0x809FD48
	|-ExposedList<__Il2CppFullySharedGenericType>.LastIndexOf
	*/

	// RVA: -1 Offset: -1
	public int LastIndexOf(T item, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8079DE0 Offset: 0x8079DE0 VA: 0x8079DE0
	|-ExposedList<bool>.LastIndexOf
	|
	|-RVA: 0x807E588 Offset: 0x807E588 VA: 0x807E588
	|-ExposedList<Color32>.LastIndexOf
	|
	|-RVA: 0x8082D98 Offset: 0x8082D98 VA: 0x8082D98
	|-ExposedList<int>.LastIndexOf
	|
	|-RVA: 0x8087564 Offset: 0x8087564 VA: 0x8087564
	|-ExposedList<object>.LastIndexOf
	|
	|-RVA: 0x808BDC0 Offset: 0x808BDC0 VA: 0x808BDC0
	|-ExposedList<float>.LastIndexOf
	|
	|-RVA: 0x80907F0 Offset: 0x80907F0 VA: 0x80907F0
	|-ExposedList<SubmeshInstruction>.LastIndexOf
	|
	|-RVA: 0x8095204 Offset: 0x8095204 VA: 0x8095204
	|-ExposedList<Vector2>.LastIndexOf
	|
	|-RVA: 0x8099C80 Offset: 0x8099C80 VA: 0x8099C80
	|-ExposedList<Vector3>.LastIndexOf
	|
	|-RVA: 0x809FF14 Offset: 0x809FF14 VA: 0x809FF14
	|-ExposedList<__Il2CppFullySharedGenericType>.LastIndexOf
	*/

	// RVA: -1 Offset: -1
	public int LastIndexOf(T item, int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8079EB0 Offset: 0x8079EB0 VA: 0x8079EB0
	|-ExposedList<bool>.LastIndexOf
	|
	|-RVA: 0x807E658 Offset: 0x807E658 VA: 0x807E658
	|-ExposedList<Color32>.LastIndexOf
	|
	|-RVA: 0x8082E68 Offset: 0x8082E68 VA: 0x8082E68
	|-ExposedList<int>.LastIndexOf
	|
	|-RVA: 0x8087634 Offset: 0x8087634 VA: 0x8087634
	|-ExposedList<object>.LastIndexOf
	|
	|-RVA: 0x808BE98 Offset: 0x808BE98 VA: 0x808BE98
	|-ExposedList<float>.LastIndexOf
	|
	|-RVA: 0x80908EC Offset: 0x80908EC VA: 0x80908EC
	|-ExposedList<SubmeshInstruction>.LastIndexOf
	|
	|-RVA: 0x80952E4 Offset: 0x80952E4 VA: 0x80952E4
	|-ExposedList<Vector2>.LastIndexOf
	|
	|-RVA: 0x8099D70 Offset: 0x8099D70 VA: 0x8099D70
	|-ExposedList<Vector3>.LastIndexOf
	|
	|-RVA: 0x80A0114 Offset: 0x80A0114 VA: 0x80A0114
	|-ExposedList<__Il2CppFullySharedGenericType>.LastIndexOf
	*/

	// RVA: -1 Offset: -1
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A03C Offset: 0x807A03C VA: 0x807A03C
	|-ExposedList<bool>.Remove
	|
	|-RVA: 0x807E7E4 Offset: 0x807E7E4 VA: 0x807E7E4
	|-ExposedList<Color32>.Remove
	|
	|-RVA: 0x8082FF4 Offset: 0x8082FF4 VA: 0x8082FF4
	|-ExposedList<int>.Remove
	|
	|-RVA: 0x80877C0 Offset: 0x80877C0 VA: 0x80877C0
	|-ExposedList<object>.Remove
	|
	|-RVA: 0x808C02C Offset: 0x808C02C VA: 0x808C02C
	|-ExposedList<float>.Remove
	|
	|-RVA: 0x8090A98 Offset: 0x8090A98 VA: 0x8090A98
	|-ExposedList<SubmeshInstruction>.Remove
	|
	|-RVA: 0x8095480 Offset: 0x8095480 VA: 0x8095480
	|-ExposedList<Vector2>.Remove
	|
	|-RVA: 0x8099F1C Offset: 0x8099F1C VA: 0x8099F1C
	|-ExposedList<Vector3>.Remove
	|
	|-RVA: 0x80A03DC Offset: 0x80A03DC VA: 0x80A03DC
	|-ExposedList<__Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1
	public int RemoveAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A100 Offset: 0x807A100 VA: 0x807A100
	|-ExposedList<bool>.RemoveAll
	|
	|-RVA: 0x807E8AC Offset: 0x807E8AC VA: 0x807E8AC
	|-ExposedList<Color32>.RemoveAll
	|
	|-RVA: 0x80830B8 Offset: 0x80830B8 VA: 0x80830B8
	|-ExposedList<int>.RemoveAll
	|
	|-RVA: 0x8087884 Offset: 0x8087884 VA: 0x8087884
	|-ExposedList<object>.RemoveAll
	|
	|-RVA: 0x808C0F0 Offset: 0x808C0F0 VA: 0x808C0F0
	|-ExposedList<float>.RemoveAll
	|
	|-RVA: 0x8090B78 Offset: 0x8090B78 VA: 0x8090B78
	|-ExposedList<SubmeshInstruction>.RemoveAll
	|
	|-RVA: 0x809554C Offset: 0x809554C VA: 0x809554C
	|-ExposedList<Vector2>.RemoveAll
	|
	|-RVA: 0x8099FF8 Offset: 0x8099FF8 VA: 0x8099FF8
	|-ExposedList<Vector3>.RemoveAll
	|
	|-RVA: 0x80A05E4 Offset: 0x80A05E4 VA: 0x80A05E4
	|-ExposedList<__Il2CppFullySharedGenericType>.RemoveAll
	*/

	// RVA: -1 Offset: -1
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A378 Offset: 0x807A378 VA: 0x807A378
	|-ExposedList<bool>.RemoveAt
	|
	|-RVA: 0x807EB24 Offset: 0x807EB24 VA: 0x807EB24
	|-ExposedList<Color32>.RemoveAt
	|
	|-RVA: 0x8083330 Offset: 0x8083330 VA: 0x8083330
	|-ExposedList<int>.RemoveAt
	|
	|-RVA: 0x8087B00 Offset: 0x8087B00 VA: 0x8087B00
	|-ExposedList<object>.RemoveAt
	|
	|-RVA: 0x808C368 Offset: 0x808C368 VA: 0x808C368
	|-ExposedList<float>.RemoveAt
	|
	|-RVA: 0x8090E5C Offset: 0x8090E5C VA: 0x8090E5C
	|-ExposedList<SubmeshInstruction>.RemoveAt
	|
	|-RVA: 0x80957DC Offset: 0x80957DC VA: 0x80957DC
	|-ExposedList<Vector2>.RemoveAt
	|
	|-RVA: 0x809A2B8 Offset: 0x809A2B8 VA: 0x809A2B8
	|-ExposedList<Vector3>.RemoveAt
	|
	|-RVA: 0x80A0AE8 Offset: 0x80A0AE8 VA: 0x80A0AE8
	|-ExposedList<__Il2CppFullySharedGenericType>.RemoveAt
	*/

	// RVA: -1 Offset: -1
	public T Pop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A460 Offset: 0x807A460 VA: 0x807A460
	|-ExposedList<bool>.Pop
	|
	|-RVA: 0x807EC0C Offset: 0x807EC0C VA: 0x807EC0C
	|-ExposedList<Color32>.Pop
	|
	|-RVA: 0x8083418 Offset: 0x8083418 VA: 0x8083418
	|-ExposedList<int>.Pop
	|
	|-RVA: 0x8087BE8 Offset: 0x8087BE8 VA: 0x8087BE8
	|-ExposedList<object>.Pop
	|
	|-RVA: 0x808C450 Offset: 0x808C450 VA: 0x808C450
	|-ExposedList<float>.Pop
	|
	|-RVA: 0x8090F44 Offset: 0x8090F44 VA: 0x8090F44
	|-ExposedList<SubmeshInstruction>.Pop
	|
	|-RVA: 0x80958C4 Offset: 0x80958C4 VA: 0x80958C4
	|-ExposedList<Vector2>.Pop
	|
	|-RVA: 0x809A3A0 Offset: 0x809A3A0 VA: 0x809A3A0
	|-ExposedList<Vector3>.Pop
	|
	|-RVA: 0x80A0BD8 Offset: 0x80A0BD8 VA: 0x80A0BD8
	|-ExposedList<__Il2CppFullySharedGenericType>.Pop
	*/

	// RVA: -1 Offset: -1
	public void RemoveRange(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A4FC Offset: 0x807A4FC VA: 0x807A4FC
	|-ExposedList<bool>.RemoveRange
	|
	|-RVA: 0x807ECB0 Offset: 0x807ECB0 VA: 0x807ECB0
	|-ExposedList<Color32>.RemoveRange
	|
	|-RVA: 0x80834BC Offset: 0x80834BC VA: 0x80834BC
	|-ExposedList<int>.RemoveRange
	|
	|-RVA: 0x8087C98 Offset: 0x8087C98 VA: 0x8087C98
	|-ExposedList<object>.RemoveRange
	|
	|-RVA: 0x808C4E8 Offset: 0x808C4E8 VA: 0x808C4E8
	|-ExposedList<float>.RemoveRange
	|
	|-RVA: 0x809100C Offset: 0x809100C VA: 0x809100C
	|-ExposedList<SubmeshInstruction>.RemoveRange
	|
	|-RVA: 0x809595C Offset: 0x809595C VA: 0x809595C
	|-ExposedList<Vector2>.RemoveRange
	|
	|-RVA: 0x809A444 Offset: 0x809A444 VA: 0x809A444
	|-ExposedList<Vector3>.RemoveRange
	|
	|-RVA: 0x80A0DC4 Offset: 0x80A0DC4 VA: 0x80A0DC4
	|-ExposedList<__Il2CppFullySharedGenericType>.RemoveRange
	*/

	// RVA: -1 Offset: -1
	public void Reverse() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A5D8 Offset: 0x807A5D8 VA: 0x807A5D8
	|-ExposedList<bool>.Reverse
	|
	|-RVA: 0x807ED8C Offset: 0x807ED8C VA: 0x807ED8C
	|-ExposedList<Color32>.Reverse
	|
	|-RVA: 0x8083598 Offset: 0x8083598 VA: 0x8083598
	|-ExposedList<int>.Reverse
	|
	|-RVA: 0x8087D74 Offset: 0x8087D74 VA: 0x8087D74
	|-ExposedList<object>.Reverse
	|
	|-RVA: 0x808C5C4 Offset: 0x808C5C4 VA: 0x808C5C4
	|-ExposedList<float>.Reverse
	|
	|-RVA: 0x80910E8 Offset: 0x80910E8 VA: 0x80910E8
	|-ExposedList<SubmeshInstruction>.Reverse
	|
	|-RVA: 0x8095A38 Offset: 0x8095A38 VA: 0x8095A38
	|-ExposedList<Vector2>.Reverse
	|
	|-RVA: 0x809A520 Offset: 0x809A520 VA: 0x809A520
	|-ExposedList<Vector3>.Reverse
	|
	|-RVA: 0x80A0EDC Offset: 0x80A0EDC VA: 0x80A0EDC
	|-ExposedList<__Il2CppFullySharedGenericType>.Reverse
	*/

	// RVA: -1 Offset: -1
	public void Reverse(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A63C Offset: 0x807A63C VA: 0x807A63C
	|-ExposedList<bool>.Reverse
	|
	|-RVA: 0x807EDF0 Offset: 0x807EDF0 VA: 0x807EDF0
	|-ExposedList<Color32>.Reverse
	|
	|-RVA: 0x80835FC Offset: 0x80835FC VA: 0x80835FC
	|-ExposedList<int>.Reverse
	|
	|-RVA: 0x8087DD8 Offset: 0x8087DD8 VA: 0x8087DD8
	|-ExposedList<object>.Reverse
	|
	|-RVA: 0x808C628 Offset: 0x808C628 VA: 0x808C628
	|-ExposedList<float>.Reverse
	|
	|-RVA: 0x809114C Offset: 0x809114C VA: 0x809114C
	|-ExposedList<SubmeshInstruction>.Reverse
	|
	|-RVA: 0x8095A9C Offset: 0x8095A9C VA: 0x8095A9C
	|-ExposedList<Vector2>.Reverse
	|
	|-RVA: 0x809A584 Offset: 0x809A584 VA: 0x809A584
	|-ExposedList<Vector3>.Reverse
	|
	|-RVA: 0x80A0F70 Offset: 0x80A0F70 VA: 0x80A0F70
	|-ExposedList<__Il2CppFullySharedGenericType>.Reverse
	*/

	// RVA: -1 Offset: -1
	public void Sort() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A6DC Offset: 0x807A6DC VA: 0x807A6DC
	|-ExposedList<bool>.Sort
	|
	|-RVA: 0x807EE90 Offset: 0x807EE90 VA: 0x807EE90
	|-ExposedList<Color32>.Sort
	|
	|-RVA: 0x808369C Offset: 0x808369C VA: 0x808369C
	|-ExposedList<int>.Sort
	|
	|-RVA: 0x8087E78 Offset: 0x8087E78 VA: 0x8087E78
	|-ExposedList<object>.Sort
	|
	|-RVA: 0x808C6C8 Offset: 0x808C6C8 VA: 0x808C6C8
	|-ExposedList<float>.Sort
	|
	|-RVA: 0x80911EC Offset: 0x80911EC VA: 0x80911EC
	|-ExposedList<SubmeshInstruction>.Sort
	|
	|-RVA: 0x8095B3C Offset: 0x8095B3C VA: 0x8095B3C
	|-ExposedList<Vector2>.Sort
	|
	|-RVA: 0x809A624 Offset: 0x809A624 VA: 0x809A624
	|-ExposedList<Vector3>.Sort
	|
	|-RVA: 0x80A1068 Offset: 0x80A1068 VA: 0x80A1068
	|-ExposedList<__Il2CppFullySharedGenericType>.Sort
	*/

	// RVA: -1 Offset: -1
	public void Sort(IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A774 Offset: 0x807A774 VA: 0x807A774
	|-ExposedList<bool>.Sort
	|
	|-RVA: 0x807EF28 Offset: 0x807EF28 VA: 0x807EF28
	|-ExposedList<Color32>.Sort
	|
	|-RVA: 0x8083734 Offset: 0x8083734 VA: 0x8083734
	|-ExposedList<int>.Sort
	|
	|-RVA: 0x8087F10 Offset: 0x8087F10 VA: 0x8087F10
	|-ExposedList<object>.Sort
	|
	|-RVA: 0x808C760 Offset: 0x808C760 VA: 0x808C760
	|-ExposedList<float>.Sort
	|
	|-RVA: 0x8091284 Offset: 0x8091284 VA: 0x8091284
	|-ExposedList<SubmeshInstruction>.Sort
	|
	|-RVA: 0x8095BD4 Offset: 0x8095BD4 VA: 0x8095BD4
	|-ExposedList<Vector2>.Sort
	|
	|-RVA: 0x809A6BC Offset: 0x809A6BC VA: 0x809A6BC
	|-ExposedList<Vector3>.Sort
	|
	|-RVA: 0x80A115C Offset: 0x80A115C VA: 0x80A115C
	|-ExposedList<__Il2CppFullySharedGenericType>.Sort
	*/

	// RVA: -1 Offset: -1
	public void Sort(Comparison<T> comparison) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A7E0 Offset: 0x807A7E0 VA: 0x807A7E0
	|-ExposedList<bool>.Sort
	|
	|-RVA: 0x807EF94 Offset: 0x807EF94 VA: 0x807EF94
	|-ExposedList<Color32>.Sort
	|
	|-RVA: 0x80837A0 Offset: 0x80837A0 VA: 0x80837A0
	|-ExposedList<int>.Sort
	|
	|-RVA: 0x8087F7C Offset: 0x8087F7C VA: 0x8087F7C
	|-ExposedList<object>.Sort
	|
	|-RVA: 0x808C7CC Offset: 0x808C7CC VA: 0x808C7CC
	|-ExposedList<float>.Sort
	|
	|-RVA: 0x80912F0 Offset: 0x80912F0 VA: 0x80912F0
	|-ExposedList<SubmeshInstruction>.Sort
	|
	|-RVA: 0x8095C40 Offset: 0x8095C40 VA: 0x8095C40
	|-ExposedList<Vector2>.Sort
	|
	|-RVA: 0x809A728 Offset: 0x809A728 VA: 0x809A728
	|-ExposedList<Vector3>.Sort
	|
	|-RVA: 0x80A1200 Offset: 0x80A1200 VA: 0x80A1200
	|-ExposedList<__Il2CppFullySharedGenericType>.Sort
	*/

	// RVA: -1 Offset: -1
	public void Sort(int index, int count, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A840 Offset: 0x807A840 VA: 0x807A840
	|-ExposedList<bool>.Sort
	|
	|-RVA: 0x807EFF4 Offset: 0x807EFF4 VA: 0x807EFF4
	|-ExposedList<Color32>.Sort
	|
	|-RVA: 0x8083800 Offset: 0x8083800 VA: 0x8083800
	|-ExposedList<int>.Sort
	|
	|-RVA: 0x8087FDC Offset: 0x8087FDC VA: 0x8087FDC
	|-ExposedList<object>.Sort
	|
	|-RVA: 0x808C82C Offset: 0x808C82C VA: 0x808C82C
	|-ExposedList<float>.Sort
	|
	|-RVA: 0x8091350 Offset: 0x8091350 VA: 0x8091350
	|-ExposedList<SubmeshInstruction>.Sort
	|
	|-RVA: 0x8095CA0 Offset: 0x8095CA0 VA: 0x8095CA0
	|-ExposedList<Vector2>.Sort
	|
	|-RVA: 0x809A788 Offset: 0x809A788 VA: 0x809A788
	|-ExposedList<Vector3>.Sort
	|
	|-RVA: 0x80A1290 Offset: 0x80A1290 VA: 0x80A1290
	|-ExposedList<__Il2CppFullySharedGenericType>.Sort
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A8E8 Offset: 0x807A8E8 VA: 0x807A8E8
	|-ExposedList<bool>.ToArray
	|
	|-RVA: 0x807F09C Offset: 0x807F09C VA: 0x807F09C
	|-ExposedList<Color32>.ToArray
	|
	|-RVA: 0x80838A8 Offset: 0x80838A8 VA: 0x80838A8
	|-ExposedList<int>.ToArray
	|
	|-RVA: 0x8088084 Offset: 0x8088084 VA: 0x8088084
	|-ExposedList<object>.ToArray
	|
	|-RVA: 0x808C8D4 Offset: 0x808C8D4 VA: 0x808C8D4
	|-ExposedList<float>.ToArray
	|
	|-RVA: 0x80913F8 Offset: 0x80913F8 VA: 0x80913F8
	|-ExposedList<SubmeshInstruction>.ToArray
	|
	|-RVA: 0x8095D48 Offset: 0x8095D48 VA: 0x8095D48
	|-ExposedList<Vector2>.ToArray
	|
	|-RVA: 0x809A830 Offset: 0x809A830 VA: 0x809A830
	|-ExposedList<Vector3>.ToArray
	|
	|-RVA: 0x80A1390 Offset: 0x80A1390 VA: 0x80A1390
	|-ExposedList<__Il2CppFullySharedGenericType>.ToArray
	*/

	// RVA: -1 Offset: -1
	public void TrimExcess() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807A964 Offset: 0x807A964 VA: 0x807A964
	|-ExposedList<bool>.TrimExcess
	|
	|-RVA: 0x807F118 Offset: 0x807F118 VA: 0x807F118
	|-ExposedList<Color32>.TrimExcess
	|
	|-RVA: 0x8083924 Offset: 0x8083924 VA: 0x8083924
	|-ExposedList<int>.TrimExcess
	|
	|-RVA: 0x8088100 Offset: 0x8088100 VA: 0x8088100
	|-ExposedList<object>.TrimExcess
	|
	|-RVA: 0x808C950 Offset: 0x808C950 VA: 0x808C950
	|-ExposedList<float>.TrimExcess
	|
	|-RVA: 0x8091474 Offset: 0x8091474 VA: 0x8091474
	|-ExposedList<SubmeshInstruction>.TrimExcess
	|
	|-RVA: 0x8095DC4 Offset: 0x8095DC4 VA: 0x8095DC4
	|-ExposedList<Vector2>.TrimExcess
	|
	|-RVA: 0x809A8AC Offset: 0x809A8AC VA: 0x809A8AC
	|-ExposedList<Vector3>.TrimExcess
	|
	|-RVA: 0x80A140C Offset: 0x80A140C VA: 0x80A140C
	|-ExposedList<__Il2CppFullySharedGenericType>.TrimExcess
	*/

	// RVA: -1 Offset: -1
	public bool TrueForAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807AA00 Offset: 0x807AA00 VA: 0x807AA00
	|-ExposedList<bool>.TrueForAll
	|
	|-RVA: 0x807F1B4 Offset: 0x807F1B4 VA: 0x807F1B4
	|-ExposedList<Color32>.TrueForAll
	|
	|-RVA: 0x80839C0 Offset: 0x80839C0 VA: 0x80839C0
	|-ExposedList<int>.TrueForAll
	|
	|-RVA: 0x808819C Offset: 0x808819C VA: 0x808819C
	|-ExposedList<object>.TrueForAll
	|
	|-RVA: 0x808C9EC Offset: 0x808C9EC VA: 0x808C9EC
	|-ExposedList<float>.TrueForAll
	|
	|-RVA: 0x8091510 Offset: 0x8091510 VA: 0x8091510
	|-ExposedList<SubmeshInstruction>.TrueForAll
	|
	|-RVA: 0x8095E60 Offset: 0x8095E60 VA: 0x8095E60
	|-ExposedList<Vector2>.TrueForAll
	|
	|-RVA: 0x809A948 Offset: 0x809A948 VA: 0x809A948
	|-ExposedList<Vector3>.TrueForAll
	|
	|-RVA: 0x80A1498 Offset: 0x80A1498 VA: 0x80A1498
	|-ExposedList<__Il2CppFullySharedGenericType>.TrueForAll
	*/

	// RVA: -1 Offset: -1
	public int get_Capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807AB88 Offset: 0x807AB88 VA: 0x807AB88
	|-ExposedList<bool>.get_Capacity
	|
	|-RVA: 0x807F33C Offset: 0x807F33C VA: 0x807F33C
	|-ExposedList<Color32>.get_Capacity
	|
	|-RVA: 0x8083B48 Offset: 0x8083B48 VA: 0x8083B48
	|-ExposedList<int>.get_Capacity
	|
	|-RVA: 0x8088324 Offset: 0x8088324 VA: 0x8088324
	|-ExposedList<object>.get_Capacity
	|
	|-RVA: 0x808CB74 Offset: 0x808CB74 VA: 0x808CB74
	|-ExposedList<float>.get_Capacity
	|
	|-RVA: 0x80916C8 Offset: 0x80916C8 VA: 0x80916C8
	|-ExposedList<SubmeshInstruction>.get_Capacity
	|
	|-RVA: 0x8096000 Offset: 0x8096000 VA: 0x8096000
	|-ExposedList<Vector2>.get_Capacity
	|
	|-RVA: 0x809AAE4 Offset: 0x809AAE4 VA: 0x809AAE4
	|-ExposedList<Vector3>.get_Capacity
	|
	|-RVA: 0x80A1720 Offset: 0x80A1720 VA: 0x80A1720
	|-ExposedList<__Il2CppFullySharedGenericType>.get_Capacity
	*/

	// RVA: -1 Offset: -1
	public void set_Capacity(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807ABA4 Offset: 0x807ABA4 VA: 0x807ABA4
	|-ExposedList<bool>.set_Capacity
	|
	|-RVA: 0x807F358 Offset: 0x807F358 VA: 0x807F358
	|-ExposedList<Color32>.set_Capacity
	|
	|-RVA: 0x8083B64 Offset: 0x8083B64 VA: 0x8083B64
	|-ExposedList<int>.set_Capacity
	|
	|-RVA: 0x8088340 Offset: 0x8088340 VA: 0x8088340
	|-ExposedList<object>.set_Capacity
	|
	|-RVA: 0x808CB90 Offset: 0x808CB90 VA: 0x808CB90
	|-ExposedList<float>.set_Capacity
	|
	|-RVA: 0x80916E4 Offset: 0x80916E4 VA: 0x80916E4
	|-ExposedList<SubmeshInstruction>.set_Capacity
	|
	|-RVA: 0x809601C Offset: 0x809601C VA: 0x809601C
	|-ExposedList<Vector2>.set_Capacity
	|
	|-RVA: 0x809AB00 Offset: 0x809AB00 VA: 0x809AB00
	|-ExposedList<Vector3>.set_Capacity
	|
	|-RVA: 0x80A173C Offset: 0x80A173C VA: 0x80A173C
	|-ExposedList<__Il2CppFullySharedGenericType>.set_Capacity
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807AC20 Offset: 0x807AC20 VA: 0x807AC20
	|-ExposedList<bool>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x807F3D4 Offset: 0x807F3D4 VA: 0x807F3D4
	|-ExposedList<Color32>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8083BE0 Offset: 0x8083BE0 VA: 0x8083BE0
	|-ExposedList<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80883BC Offset: 0x80883BC VA: 0x80883BC
	|-ExposedList<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x808CC0C Offset: 0x808CC0C VA: 0x808CC0C
	|-ExposedList<float>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8091760 Offset: 0x8091760 VA: 0x8091760
	|-ExposedList<SubmeshInstruction>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8096098 Offset: 0x8096098 VA: 0x8096098
	|-ExposedList<Vector2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x809AB7C Offset: 0x809AB7C VA: 0x809AB7C
	|-ExposedList<Vector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80A17FC Offset: 0x80A17FC VA: 0x80A17FC
	|-ExposedList<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807ACCC Offset: 0x807ACCC VA: 0x807ACCC
	|-ExposedList<bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x807F480 Offset: 0x807F480 VA: 0x807F480
	|-ExposedList<Color32>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8083C8C Offset: 0x8083C8C VA: 0x8083C8C
	|-ExposedList<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8088468 Offset: 0x8088468 VA: 0x8088468
	|-ExposedList<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x808CCB8 Offset: 0x808CCB8 VA: 0x808CCB8
	|-ExposedList<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8091810 Offset: 0x8091810 VA: 0x8091810
	|-ExposedList<SubmeshInstruction>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8096144 Offset: 0x8096144 VA: 0x8096144
	|-ExposedList<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x809AC20 Offset: 0x809AC20 VA: 0x809AC20
	|-ExposedList<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80A191C Offset: 0x80A191C VA: 0x80A191C
	|-ExposedList<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x807AD78 Offset: 0x807AD78 VA: 0x807AD78
	|-ExposedList<bool>..cctor
	|
	|-RVA: 0x807F52C Offset: 0x807F52C VA: 0x807F52C
	|-ExposedList<Color32>..cctor
	|
	|-RVA: 0x8083D38 Offset: 0x8083D38 VA: 0x8083D38
	|-ExposedList<int>..cctor
	|
	|-RVA: 0x8088514 Offset: 0x8088514 VA: 0x8088514
	|-ExposedList<object>..cctor
	|
	|-RVA: 0x808CD64 Offset: 0x808CD64 VA: 0x808CD64
	|-ExposedList<float>..cctor
	|
	|-RVA: 0x80918C0 Offset: 0x80918C0 VA: 0x80918C0
	|-ExposedList<SubmeshInstruction>..cctor
	|
	|-RVA: 0x80961F0 Offset: 0x80961F0 VA: 0x80961F0
	|-ExposedList<Vector2>..cctor
	|
	|-RVA: 0x809ACC4 Offset: 0x809ACC4 VA: 0x809ACC4
	|-ExposedList<Vector3>..cctor
	|
	|-RVA: 0x80A1A3C Offset: 0x80A1A3C VA: 0x80A1A3C
	|-ExposedList<__Il2CppFullySharedGenericType>..cctor
	*/
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct Enumerator<T> : IEnumerator<T>, IEnumerator, IDisposable // TypeDefIndex: 41899
{

	// Fields
	private ExposedList<T> l; // 0x0
	private int next; // 0x0
	private int ver; // 0x0
	private T current; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ExposedList<T> l) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDEDA0 Offset: 0x7EDEDA0 VA: 0x7EDEDA0
	|-ExposedList.Enumerator<bool>..ctor
	|
	|-RVA: 0x7EE1EF0 Offset: 0x7EE1EF0 VA: 0x7EE1EF0
	|-ExposedList.Enumerator<Color32>..ctor
	|
	|-RVA: 0x7EE6A64 Offset: 0x7EE6A64 VA: 0x7EE6A64
	|-ExposedList.Enumerator<int>..ctor
	|
	|-RVA: 0x7EECD28 Offset: 0x7EECD28 VA: 0x7EECD28
	|-ExposedList.Enumerator<object>..ctor
	|
	|-RVA: 0x7EF2EAC Offset: 0x7EF2EAC VA: 0x7EF2EAC
	|-ExposedList.Enumerator<float>..ctor
	|
	|-RVA: 0x7EF4948 Offset: 0x7EF4948 VA: 0x7EF4948
	|-ExposedList.Enumerator<SubmeshInstruction>..ctor
	|
	|-RVA: 0x7EF90B4 Offset: 0x7EF90B4 VA: 0x7EF90B4
	|-ExposedList.Enumerator<Vector2>..ctor
	|
	|-RVA: 0x7EFA800 Offset: 0x7EFA800 VA: 0x7EFA800
	|-ExposedList.Enumerator<Vector3>..ctor
	|
	|-RVA: 0x7EFF09C Offset: 0x7EFF09C VA: 0x7EFF09C
	|-ExposedList.Enumerator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDEE18 Offset: 0x7EDEE18 VA: 0x7EDEE18
	|-ExposedList.Enumerator<bool>.Dispose
	|
	|-RVA: 0x7EE1F68 Offset: 0x7EE1F68 VA: 0x7EE1F68
	|-ExposedList.Enumerator<Color32>.Dispose
	|
	|-RVA: 0x7EE6ADC Offset: 0x7EE6ADC VA: 0x7EE6ADC
	|-ExposedList.Enumerator<int>.Dispose
	|
	|-RVA: 0x7EECDA0 Offset: 0x7EECDA0 VA: 0x7EECDA0
	|-ExposedList.Enumerator<object>.Dispose
	|
	|-RVA: 0x7EF2F24 Offset: 0x7EF2F24 VA: 0x7EF2F24
	|-ExposedList.Enumerator<float>.Dispose
	|
	|-RVA: 0x7EF49E0 Offset: 0x7EF49E0 VA: 0x7EF49E0
	|-ExposedList.Enumerator<SubmeshInstruction>.Dispose
	|
	|-RVA: 0x7EF912C Offset: 0x7EF912C VA: 0x7EF912C
	|-ExposedList.Enumerator<Vector2>.Dispose
	|
	|-RVA: 0x7EFA87C Offset: 0x7EFA87C VA: 0x7EFA87C
	|-ExposedList.Enumerator<Vector3>.Dispose
	|
	|-RVA: 0x7EFF1D4 Offset: 0x7EFF1D4 VA: 0x7EFF1D4
	|-ExposedList.Enumerator<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1
	private void VerifyState() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDEE30 Offset: 0x7EDEE30 VA: 0x7EDEE30
	|-ExposedList.Enumerator<bool>.VerifyState
	|
	|-RVA: 0x7EE1F80 Offset: 0x7EE1F80 VA: 0x7EE1F80
	|-ExposedList.Enumerator<Color32>.VerifyState
	|
	|-RVA: 0x7EE6AF4 Offset: 0x7EE6AF4 VA: 0x7EE6AF4
	|-ExposedList.Enumerator<int>.VerifyState
	|
	|-RVA: 0x7EECDB8 Offset: 0x7EECDB8 VA: 0x7EECDB8
	|-ExposedList.Enumerator<object>.VerifyState
	|
	|-RVA: 0x7EF2F3C Offset: 0x7EF2F3C VA: 0x7EF2F3C
	|-ExposedList.Enumerator<float>.VerifyState
	|
	|-RVA: 0x7EF49F8 Offset: 0x7EF49F8 VA: 0x7EF49F8
	|-ExposedList.Enumerator<SubmeshInstruction>.VerifyState
	|
	|-RVA: 0x7EF9144 Offset: 0x7EF9144 VA: 0x7EF9144
	|-ExposedList.Enumerator<Vector2>.VerifyState
	|
	|-RVA: 0x7EFA894 Offset: 0x7EFA894 VA: 0x7EFA894
	|-ExposedList.Enumerator<Vector3>.VerifyState
	|
	|-RVA: 0x7EFF2C4 Offset: 0x7EFF2C4 VA: 0x7EFF2C4
	|-ExposedList.Enumerator<__Il2CppFullySharedGenericType>.VerifyState
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDEF34 Offset: 0x7EDEF34 VA: 0x7EDEF34
	|-ExposedList.Enumerator<bool>.MoveNext
	|
	|-RVA: 0x7EE2084 Offset: 0x7EE2084 VA: 0x7EE2084
	|-ExposedList.Enumerator<Color32>.MoveNext
	|
	|-RVA: 0x7EE6BF8 Offset: 0x7EE6BF8 VA: 0x7EE6BF8
	|-ExposedList.Enumerator<int>.MoveNext
	|
	|-RVA: 0x7EECEBC Offset: 0x7EECEBC VA: 0x7EECEBC
	|-ExposedList.Enumerator<object>.MoveNext
	|
	|-RVA: 0x7EF3040 Offset: 0x7EF3040 VA: 0x7EF3040
	|-ExposedList.Enumerator<float>.MoveNext
	|
	|-RVA: 0x7EF4AFC Offset: 0x7EF4AFC VA: 0x7EF4AFC
	|-ExposedList.Enumerator<SubmeshInstruction>.MoveNext
	|
	|-RVA: 0x7EF9248 Offset: 0x7EF9248 VA: 0x7EF9248
	|-ExposedList.Enumerator<Vector2>.MoveNext
	|
	|-RVA: 0x7EFA990 Offset: 0x7EFA990 VA: 0x7EFA990
	|-ExposedList.Enumerator<Vector3>.MoveNext
	|
	|-RVA: 0x7EFF548 Offset: 0x7EFF548 VA: 0x7EFF548
	|-ExposedList.Enumerator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDF020 Offset: 0x7EDF020 VA: 0x7EDF020
	|-ExposedList.Enumerator<bool>.get_Current
	|
	|-RVA: 0x7EE2170 Offset: 0x7EE2170 VA: 0x7EE2170
	|-ExposedList.Enumerator<Color32>.get_Current
	|
	|-RVA: 0x7EE6CE4 Offset: 0x7EE6CE4 VA: 0x7EE6CE4
	|-ExposedList.Enumerator<int>.get_Current
	|
	|-RVA: 0x7EECFB0 Offset: 0x7EECFB0 VA: 0x7EECFB0
	|-ExposedList.Enumerator<object>.get_Current
	|
	|-RVA: 0x7EF312C Offset: 0x7EF312C VA: 0x7EF312C
	|-ExposedList.Enumerator<float>.get_Current
	|
	|-RVA: 0x7EF4C00 Offset: 0x7EF4C00 VA: 0x7EF4C00
	|-ExposedList.Enumerator<SubmeshInstruction>.get_Current
	|
	|-RVA: 0x7EF9334 Offset: 0x7EF9334 VA: 0x7EF9334
	|-ExposedList.Enumerator<Vector2>.get_Current
	|
	|-RVA: 0x7EFAA88 Offset: 0x7EFAA88 VA: 0x7EFAA88
	|-ExposedList.Enumerator<Vector3>.get_Current
	|
	|-RVA: 0x7EFF9DC Offset: 0x7EFF9DC VA: 0x7EFF9DC
	|-ExposedList.Enumerator<__Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDF030 Offset: 0x7EDF030 VA: 0x7EDF030
	|-ExposedList.Enumerator<bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE2180 Offset: 0x7EE2180 VA: 0x7EE2180
	|-ExposedList.Enumerator<Color32>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE6CF4 Offset: 0x7EE6CF4 VA: 0x7EE6CF4
	|-ExposedList.Enumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EECFC0 Offset: 0x7EECFC0 VA: 0x7EECFC0
	|-ExposedList.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF313C Offset: 0x7EF313C VA: 0x7EF313C
	|-ExposedList.Enumerator<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF4C28 Offset: 0x7EF4C28 VA: 0x7EF4C28
	|-ExposedList.Enumerator<SubmeshInstruction>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF9344 Offset: 0x7EF9344 VA: 0x7EF9344
	|-ExposedList.Enumerator<Vector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EFAAA0 Offset: 0x7EFAAA0 VA: 0x7EFAAA0
	|-ExposedList.Enumerator<Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EFFB94 Offset: 0x7EFFB94 VA: 0x7EFFB94
	|-ExposedList.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDF120 Offset: 0x7EDF120 VA: 0x7EDF120
	|-ExposedList.Enumerator<bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE2270 Offset: 0x7EE2270 VA: 0x7EE2270
	|-ExposedList.Enumerator<Color32>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE6DE4 Offset: 0x7EE6DE4 VA: 0x7EE6DE4
	|-ExposedList.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EED0B0 Offset: 0x7EED0B0 VA: 0x7EED0B0
	|-ExposedList.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF322C Offset: 0x7EF322C VA: 0x7EF322C
	|-ExposedList.Enumerator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF4D18 Offset: 0x7EF4D18 VA: 0x7EF4D18
	|-ExposedList.Enumerator<SubmeshInstruction>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF9434 Offset: 0x7EF9434 VA: 0x7EF9434
	|-ExposedList.Enumerator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFAB90 Offset: 0x7EFAB90 VA: 0x7EFAB90
	|-ExposedList.Enumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFFCD8 Offset: 0x7EFFCD8 VA: 0x7EFFCD8
	|-ExposedList.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/
}
