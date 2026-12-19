// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties
public abstract class Property<TContainer, TValue> : IProperty<TContainer>, IProperty, IAttributes // TypeDefIndex: 44081
{

	// Fields
	private List<Attribute> m_Attributes; // 0x0

	// Properties
	public abstract string Name { get; }

	// Methods

	//  Slot: 7
	public abstract string get_Name();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-Property<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Name
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public Type DeclaredValueType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C7CE0 Offset: 0x84C7CE0 VA: 0x84C7CE0
	|-Property<Bounds, Vector3>.DeclaredValueType
	|
	|-RVA: 0x84C852C Offset: 0x84C852C VA: 0x84C852C
	|-Property<BoundsInt, Vector3Int>.DeclaredValueType
	|
	|-RVA: 0x84C8D78 Offset: 0x84C8D78 VA: 0x84C8D78
	|-Property<Color, float>.DeclaredValueType
	|
	|-RVA: 0x84C95C4 Offset: 0x84C95C4 VA: 0x84C95C4
	|-Property<object, int>.DeclaredValueType
	|
	|-RVA: 0x84C9E10 Offset: 0x84C9E10 VA: 0x84C9E10
	|-Property<Rect, float>.DeclaredValueType
	|
	|-RVA: 0x84CA65C Offset: 0x84CA65C VA: 0x84CA65C
	|-Property<RectInt, int>.DeclaredValueType
	|
	|-RVA: 0x84CAEA8 Offset: 0x84CAEA8 VA: 0x84CAEA8
	|-Property<Vector2, float>.DeclaredValueType
	|
	|-RVA: 0x84CB6F4 Offset: 0x84CB6F4 VA: 0x84CB6F4
	|-Property<Vector2Int, int>.DeclaredValueType
	|
	|-RVA: 0x84CC0BC Offset: 0x84CC0BC VA: 0x84CC0BC
	|-Property<Vector3, float>.DeclaredValueType
	|
	|-RVA: 0x84CC908 Offset: 0x84CC908 VA: 0x84CC908
	|-Property<Vector3Int, int>.DeclaredValueType
	|
	|-RVA: 0x84CD154 Offset: 0x84CD154 VA: 0x84CD154
	|-Property<Vector4, float>.DeclaredValueType
	|
	|-RVA: 0x84CD9A0 Offset: 0x84CD9A0 VA: 0x84CD9A0
	|-Property<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.DeclaredValueType
	*/

	// RVA: -1 Offset: -1
	protected void AddAttribute(Attribute attribute) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C7D94 Offset: 0x84C7D94 VA: 0x84C7D94
	|-Property<Bounds, Vector3>.AddAttribute
	|
	|-RVA: 0x84C85E0 Offset: 0x84C85E0 VA: 0x84C85E0
	|-Property<BoundsInt, Vector3Int>.AddAttribute
	|
	|-RVA: 0x84C8E2C Offset: 0x84C8E2C VA: 0x84C8E2C
	|-Property<Color, float>.AddAttribute
	|
	|-RVA: 0x84C9678 Offset: 0x84C9678 VA: 0x84C9678
	|-Property<object, int>.AddAttribute
	|
	|-RVA: 0x84C9EC4 Offset: 0x84C9EC4 VA: 0x84C9EC4
	|-Property<Rect, float>.AddAttribute
	|
	|-RVA: 0x84CA710 Offset: 0x84CA710 VA: 0x84CA710
	|-Property<RectInt, int>.AddAttribute
	|
	|-RVA: 0x84CAF5C Offset: 0x84CAF5C VA: 0x84CAF5C
	|-Property<Vector2, float>.AddAttribute
	|
	|-RVA: 0x84CB7A8 Offset: 0x84CB7A8 VA: 0x84CB7A8
	|-Property<Vector2Int, int>.AddAttribute
	|
	|-RVA: 0x84CC170 Offset: 0x84CC170 VA: 0x84CC170
	|-Property<Vector3, float>.AddAttribute
	|
	|-RVA: 0x84CC9BC Offset: 0x84CC9BC VA: 0x84CC9BC
	|-Property<Vector3Int, int>.AddAttribute
	|
	|-RVA: 0x84CD208 Offset: 0x84CD208 VA: 0x84CD208
	|-Property<Vector4, float>.AddAttribute
	|
	|-RVA: 0x84CDA54 Offset: 0x84CDA54 VA: 0x84CDA54
	|-Property<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddAttribute
	*/

	// RVA: -1 Offset: -1
	protected void AddAttributes(IEnumerable<Attribute> attributes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C7E50 Offset: 0x84C7E50 VA: 0x84C7E50
	|-Property<Bounds, Vector3>.AddAttributes
	|
	|-RVA: 0x84C869C Offset: 0x84C869C VA: 0x84C869C
	|-Property<BoundsInt, Vector3Int>.AddAttributes
	|
	|-RVA: 0x84C8EE8 Offset: 0x84C8EE8 VA: 0x84C8EE8
	|-Property<Color, float>.AddAttributes
	|
	|-RVA: 0x84C9734 Offset: 0x84C9734 VA: 0x84C9734
	|-Property<object, int>.AddAttributes
	|
	|-RVA: 0x84C9F80 Offset: 0x84C9F80 VA: 0x84C9F80
	|-Property<Rect, float>.AddAttributes
	|
	|-RVA: 0x84CA7CC Offset: 0x84CA7CC VA: 0x84CA7CC
	|-Property<RectInt, int>.AddAttributes
	|
	|-RVA: 0x84CB018 Offset: 0x84CB018 VA: 0x84CB018
	|-Property<Vector2, float>.AddAttributes
	|
	|-RVA: 0x84CB864 Offset: 0x84CB864 VA: 0x84CB864
	|-Property<Vector2Int, int>.AddAttributes
	|
	|-RVA: 0x84CC22C Offset: 0x84CC22C VA: 0x84CC22C
	|-Property<Vector3, float>.AddAttributes
	|
	|-RVA: 0x84CCA78 Offset: 0x84CCA78 VA: 0x84CCA78
	|-Property<Vector3Int, int>.AddAttributes
	|
	|-RVA: 0x84CD2C4 Offset: 0x84CD2C4 VA: 0x84CD2C4
	|-Property<Vector4, float>.AddAttributes
	|
	|-RVA: 0x84CDB10 Offset: 0x84CDB10 VA: 0x84CDB10
	|-Property<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddAttributes
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private void Unity.Properties.Internal.IAttributes.AddAttribute(Attribute attribute) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C7F10 Offset: 0x84C7F10 VA: 0x84C7F10
	|-Property<Bounds, Vector3>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84C875C Offset: 0x84C875C VA: 0x84C875C
	|-Property<BoundsInt, Vector3Int>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84C8FA8 Offset: 0x84C8FA8 VA: 0x84C8FA8
	|-Property<Color, float>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84C97F4 Offset: 0x84C97F4 VA: 0x84C97F4
	|-Property<object, int>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84CA040 Offset: 0x84CA040 VA: 0x84CA040
	|-Property<Rect, float>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84CA88C Offset: 0x84CA88C VA: 0x84CA88C
	|-Property<RectInt, int>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84CB0D8 Offset: 0x84CB0D8 VA: 0x84CB0D8
	|-Property<Vector2, float>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84CB924 Offset: 0x84CB924 VA: 0x84CB924
	|-Property<Vector2Int, int>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84CC2EC Offset: 0x84CC2EC VA: 0x84CC2EC
	|-Property<Vector3, float>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84CCB38 Offset: 0x84CCB38 VA: 0x84CCB38
	|-Property<Vector3Int, int>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84CD384 Offset: 0x84CD384 VA: 0x84CD384
	|-Property<Vector4, float>.Unity.Properties.Internal.IAttributes.AddAttribute
	|
	|-RVA: 0x84CDBD0 Offset: 0x84CDBD0 VA: 0x84CDBD0
	|-Property<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Unity.Properties.Internal.IAttributes.AddAttribute
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void Unity.Properties.Internal.IAttributes.AddAttributes(IEnumerable<Attribute> attributes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C80C0 Offset: 0x84C80C0 VA: 0x84C80C0
	|-Property<Bounds, Vector3>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84C890C Offset: 0x84C890C VA: 0x84C890C
	|-Property<BoundsInt, Vector3Int>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84C9158 Offset: 0x84C9158 VA: 0x84C9158
	|-Property<Color, float>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84C99A4 Offset: 0x84C99A4 VA: 0x84C99A4
	|-Property<object, int>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84CA1F0 Offset: 0x84CA1F0 VA: 0x84CA1F0
	|-Property<Rect, float>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84CAA3C Offset: 0x84CAA3C VA: 0x84CAA3C
	|-Property<RectInt, int>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84CB288 Offset: 0x84CB288 VA: 0x84CB288
	|-Property<Vector2, float>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84CBAD4 Offset: 0x84CBAD4 VA: 0x84CBAD4
	|-Property<Vector2Int, int>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84CC49C Offset: 0x84CC49C VA: 0x84CC49C
	|-Property<Vector3, float>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84CCCE8 Offset: 0x84CCCE8 VA: 0x84CCCE8
	|-Property<Vector3Int, int>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84CD534 Offset: 0x84CD534 VA: 0x84CD534
	|-Property<Vector4, float>.Unity.Properties.Internal.IAttributes.AddAttributes
	|
	|-RVA: 0x84CDD80 Offset: 0x84CDD80 VA: 0x84CDD80
	|-Property<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Unity.Properties.Internal.IAttributes.AddAttributes
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool HasAttribute<TAttribute>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784C1BC Offset: 0x784C1BC VA: 0x784C1BC
	|-Property<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.HasAttribute<object>
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C8524 Offset: 0x84C8524 VA: 0x84C8524
	|-Property<Bounds, Vector3>..ctor
	|
	|-RVA: 0x84C8D70 Offset: 0x84C8D70 VA: 0x84C8D70
	|-Property<BoundsInt, Vector3Int>..ctor
	|
	|-RVA: 0x84C95BC Offset: 0x84C95BC VA: 0x84C95BC
	|-Property<Color, float>..ctor
	|
	|-RVA: 0x84C9E08 Offset: 0x84C9E08 VA: 0x84C9E08
	|-Property<object, int>..ctor
	|
	|-RVA: 0x84CA654 Offset: 0x84CA654 VA: 0x84CA654
	|-Property<Rect, float>..ctor
	|
	|-RVA: 0x84CAEA0 Offset: 0x84CAEA0 VA: 0x84CAEA0
	|-Property<RectInt, int>..ctor
	|
	|-RVA: 0x84CB6EC Offset: 0x84CB6EC VA: 0x84CB6EC
	|-Property<Vector2, float>..ctor
	|
	|-RVA: 0x84CBF38 Offset: 0x84CBF38 VA: 0x84CBF38
	|-Property<Vector2Int, int>..ctor
	|
	|-RVA: 0x84CC900 Offset: 0x84CC900 VA: 0x84CC900
	|-Property<Vector3, float>..ctor
	|
	|-RVA: 0x84CD14C Offset: 0x84CD14C VA: 0x84CD14C
	|-Property<Vector3Int, int>..ctor
	|
	|-RVA: 0x84CD998 Offset: 0x84CD998 VA: 0x84CD998
	|-Property<Vector4, float>..ctor
	|
	|-RVA: 0x84CE1E4 Offset: 0x84CE1E4 VA: 0x84CE1E4
	|-Property<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/
}
