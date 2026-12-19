// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties
public abstract class ContainerPropertyBag<TContainer> : PropertyBag<TContainer> // TypeDefIndex: 44091
{

	// Fields
	private readonly List<IProperty<TContainer>> m_PropertiesList; // 0x0
	private readonly Dictionary<string, IProperty<TContainer>> m_PropertiesHash; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8733020 Offset: 0x8733020 VA: 0x8733020
	|-ContainerPropertyBag<Bounds>..cctor
	|
	|-RVA: 0x87333CC Offset: 0x87333CC VA: 0x87333CC
	|-ContainerPropertyBag<BoundsInt>..cctor
	|
	|-RVA: 0x8733778 Offset: 0x8733778 VA: 0x8733778
	|-ContainerPropertyBag<Color>..cctor
	|
	|-RVA: 0x8733B24 Offset: 0x8733B24 VA: 0x8733B24
	|-ContainerPropertyBag<object>..cctor
	|
	|-RVA: 0x8733ED0 Offset: 0x8733ED0 VA: 0x8733ED0
	|-ContainerPropertyBag<Rect>..cctor
	|
	|-RVA: 0x873427C Offset: 0x873427C VA: 0x873427C
	|-ContainerPropertyBag<RectInt>..cctor
	|
	|-RVA: 0x8734628 Offset: 0x8734628 VA: 0x8734628
	|-ContainerPropertyBag<Vector2>..cctor
	|
	|-RVA: 0x87349D4 Offset: 0x87349D4 VA: 0x87349D4
	|-ContainerPropertyBag<Vector2Int>..cctor
	|
	|-RVA: 0x8734D80 Offset: 0x8734D80 VA: 0x8734D80
	|-ContainerPropertyBag<Vector3>..cctor
	|
	|-RVA: 0x873512C Offset: 0x873512C VA: 0x873512C
	|-ContainerPropertyBag<Vector3Int>..cctor
	|
	|-RVA: 0x87354D8 Offset: 0x87354D8 VA: 0x87354D8
	|-ContainerPropertyBag<Vector4>..cctor
	|
	|-RVA: 0x8735884 Offset: 0x8735884 VA: 0x8735884
	|-ContainerPropertyBag<__Il2CppFullySharedGenericType>..cctor
	*/

	// RVA: -1 Offset: -1
	protected void AddProperty<TValue>(Property<TContainer, TValue> property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7848878 Offset: 0x7848878 VA: 0x7848878
	|-ContainerPropertyBag<Bounds>.AddProperty<Vector3>
	|
	|-RVA: 0x7848984 Offset: 0x7848984 VA: 0x7848984
	|-ContainerPropertyBag<BoundsInt>.AddProperty<Vector3Int>
	|
	|-RVA: 0x7848A90 Offset: 0x7848A90 VA: 0x7848A90
	|-ContainerPropertyBag<Color>.AddProperty<float>
	|
	|-RVA: 0x7848B9C Offset: 0x7848B9C VA: 0x7848B9C
	|-ContainerPropertyBag<object>.AddProperty<int>
	|
	|-RVA: 0x7848CA8 Offset: 0x7848CA8 VA: 0x7848CA8
	|-ContainerPropertyBag<Rect>.AddProperty<float>
	|
	|-RVA: 0x7848DB4 Offset: 0x7848DB4 VA: 0x7848DB4
	|-ContainerPropertyBag<RectInt>.AddProperty<int>
	|
	|-RVA: 0x7848EC0 Offset: 0x7848EC0 VA: 0x7848EC0
	|-ContainerPropertyBag<Vector2>.AddProperty<float>
	|
	|-RVA: 0x7848FCC Offset: 0x7848FCC VA: 0x7848FCC
	|-ContainerPropertyBag<Vector2Int>.AddProperty<int>
	|
	|-RVA: 0x78490D8 Offset: 0x78490D8 VA: 0x78490D8
	|-ContainerPropertyBag<Vector3>.AddProperty<float>
	|
	|-RVA: 0x78491E4 Offset: 0x78491E4 VA: 0x78491E4
	|-ContainerPropertyBag<Vector3Int>.AddProperty<int>
	|
	|-RVA: 0x78492F0 Offset: 0x78492F0 VA: 0x78492F0
	|-ContainerPropertyBag<Vector4>.AddProperty<float>
	|
	|-RVA: 0x78493FC Offset: 0x78493FC VA: 0x78493FC
	|-ContainerPropertyBag<__Il2CppFullySharedGenericType>.AddProperty<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool TryGetProperty(ref TContainer container, string name, out IProperty<TContainer> property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873318C Offset: 0x873318C VA: 0x873318C
	|-ContainerPropertyBag<Bounds>.TryGetProperty
	|
	|-RVA: 0x8733538 Offset: 0x8733538 VA: 0x8733538
	|-ContainerPropertyBag<BoundsInt>.TryGetProperty
	|
	|-RVA: 0x87338E4 Offset: 0x87338E4 VA: 0x87338E4
	|-ContainerPropertyBag<Color>.TryGetProperty
	|
	|-RVA: 0x8733C90 Offset: 0x8733C90 VA: 0x8733C90
	|-ContainerPropertyBag<object>.TryGetProperty
	|
	|-RVA: 0x873403C Offset: 0x873403C VA: 0x873403C
	|-ContainerPropertyBag<Rect>.TryGetProperty
	|
	|-RVA: 0x87343E8 Offset: 0x87343E8 VA: 0x87343E8
	|-ContainerPropertyBag<RectInt>.TryGetProperty
	|
	|-RVA: 0x8734794 Offset: 0x8734794 VA: 0x8734794
	|-ContainerPropertyBag<Vector2>.TryGetProperty
	|
	|-RVA: 0x8734B40 Offset: 0x8734B40 VA: 0x8734B40
	|-ContainerPropertyBag<Vector2Int>.TryGetProperty
	|
	|-RVA: 0x8734EEC Offset: 0x8734EEC VA: 0x8734EEC
	|-ContainerPropertyBag<Vector3>.TryGetProperty
	|
	|-RVA: 0x8735298 Offset: 0x8735298 VA: 0x8735298
	|-ContainerPropertyBag<Vector3Int>.TryGetProperty
	|
	|-RVA: 0x8735644 Offset: 0x8735644 VA: 0x8735644
	|-ContainerPropertyBag<Vector4>.TryGetProperty
	|
	|-RVA: 0x87359F0 Offset: 0x87359F0 VA: 0x87359F0
	|-ContainerPropertyBag<__Il2CppFullySharedGenericType>.TryGetProperty
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87331E8 Offset: 0x87331E8 VA: 0x87331E8
	|-ContainerPropertyBag<Bounds>..ctor
	|
	|-RVA: 0x8733594 Offset: 0x8733594 VA: 0x8733594
	|-ContainerPropertyBag<BoundsInt>..ctor
	|
	|-RVA: 0x8733940 Offset: 0x8733940 VA: 0x8733940
	|-ContainerPropertyBag<Color>..ctor
	|
	|-RVA: 0x8733CEC Offset: 0x8733CEC VA: 0x8733CEC
	|-ContainerPropertyBag<object>..ctor
	|
	|-RVA: 0x8734098 Offset: 0x8734098 VA: 0x8734098
	|-ContainerPropertyBag<Rect>..ctor
	|
	|-RVA: 0x8734444 Offset: 0x8734444 VA: 0x8734444
	|-ContainerPropertyBag<RectInt>..ctor
	|
	|-RVA: 0x87347F0 Offset: 0x87347F0 VA: 0x87347F0
	|-ContainerPropertyBag<Vector2>..ctor
	|
	|-RVA: 0x8734B9C Offset: 0x8734B9C VA: 0x8734B9C
	|-ContainerPropertyBag<Vector2Int>..ctor
	|
	|-RVA: 0x8734F48 Offset: 0x8734F48 VA: 0x8734F48
	|-ContainerPropertyBag<Vector3>..ctor
	|
	|-RVA: 0x87352F4 Offset: 0x87352F4 VA: 0x87352F4
	|-ContainerPropertyBag<Vector3Int>..ctor
	|
	|-RVA: 0x87356A0 Offset: 0x87356A0 VA: 0x87356A0
	|-ContainerPropertyBag<Vector4>..ctor
	|
	|-RVA: 0x8735AC4 Offset: 0x8735AC4 VA: 0x8735AC4
	|-ContainerPropertyBag<__Il2CppFullySharedGenericType>..ctor
	*/
}
