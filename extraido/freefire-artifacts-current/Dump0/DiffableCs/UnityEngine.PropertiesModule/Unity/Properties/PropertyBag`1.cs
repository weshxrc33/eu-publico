// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties
public abstract class PropertyBag<TContainer> : IPropertyBag<TContainer>, IPropertyBag, IPropertyBagRegister, IConstructor<TContainer>, IConstructor // TypeDefIndex: 44104
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private readonly InstantiationKind <InstantiationKind>k__BackingField; // 0x0

	// Properties
	private InstantiationKind Unity.Properties.IConstructor.InstantiationKind { get; }
	protected virtual InstantiationKind InstantiationKind { get; }

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C4A74 Offset: 0x84C4A74 VA: 0x84C4A74
	|-PropertyBag<Bounds>..cctor
	|
	|-RVA: 0x84C4E1C Offset: 0x84C4E1C VA: 0x84C4E1C
	|-PropertyBag<BoundsInt>..cctor
	|
	|-RVA: 0x84C51C4 Offset: 0x84C51C4 VA: 0x84C51C4
	|-PropertyBag<Color>..cctor
	|
	|-RVA: 0x84C556C Offset: 0x84C556C VA: 0x84C556C
	|-PropertyBag<object>..cctor
	|
	|-RVA: 0x84C5908 Offset: 0x84C5908 VA: 0x84C5908
	|-PropertyBag<Rect>..cctor
	|
	|-RVA: 0x84C5CB0 Offset: 0x84C5CB0 VA: 0x84C5CB0
	|-PropertyBag<RectInt>..cctor
	|
	|-RVA: 0x84C6050 Offset: 0x84C6050 VA: 0x84C6050
	|-PropertyBag<Vector2>..cctor
	|
	|-RVA: 0x84C63F0 Offset: 0x84C63F0 VA: 0x84C63F0
	|-PropertyBag<Vector2Int>..cctor
	|
	|-RVA: 0x84C678C Offset: 0x84C678C VA: 0x84C678C
	|-PropertyBag<Vector3>..cctor
	|
	|-RVA: 0x84C6B30 Offset: 0x84C6B30 VA: 0x84C6B30
	|-PropertyBag<Vector3Int>..cctor
	|
	|-RVA: 0x84C6ED8 Offset: 0x84C6ED8 VA: 0x84C6ED8
	|-PropertyBag<Vector4>..cctor
	|
	|-RVA: 0x84C7280 Offset: 0x84C7280 VA: 0x84C7280
	|-PropertyBag<__Il2CppFullySharedGenericType>..cctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private void Unity.Properties.Internal.IPropertyBagRegister.Register() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C4BE0 Offset: 0x84C4BE0 VA: 0x84C4BE0
	|-PropertyBag<Bounds>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C4F88 Offset: 0x84C4F88 VA: 0x84C4F88
	|-PropertyBag<BoundsInt>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C5330 Offset: 0x84C5330 VA: 0x84C5330
	|-PropertyBag<Color>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C56D8 Offset: 0x84C56D8 VA: 0x84C56D8
	|-PropertyBag<object>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C5A74 Offset: 0x84C5A74 VA: 0x84C5A74
	|-PropertyBag<Rect>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C5E1C Offset: 0x84C5E1C VA: 0x84C5E1C
	|-PropertyBag<RectInt>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C61BC Offset: 0x84C61BC VA: 0x84C61BC
	|-PropertyBag<Vector2>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C655C Offset: 0x84C655C VA: 0x84C655C
	|-PropertyBag<Vector2Int>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C68F8 Offset: 0x84C68F8 VA: 0x84C68F8
	|-PropertyBag<Vector3>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C6C9C Offset: 0x84C6C9C VA: 0x84C6C9C
	|-PropertyBag<Vector3Int>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C7044 Offset: 0x84C7044 VA: 0x84C7044
	|-PropertyBag<Vector4>.Unity.Properties.Internal.IPropertyBagRegister.Register
	|
	|-RVA: 0x84C73EC Offset: 0x84C73EC VA: 0x84C73EC
	|-PropertyBag<__Il2CppFullySharedGenericType>.Unity.Properties.Internal.IPropertyBagRegister.Register
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void Accept(ITypeVisitor visitor) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C4C90 Offset: 0x84C4C90 VA: 0x84C4C90
	|-PropertyBag<Bounds>.Accept
	|
	|-RVA: 0x84C5038 Offset: 0x84C5038 VA: 0x84C5038
	|-PropertyBag<BoundsInt>.Accept
	|
	|-RVA: 0x84C53E0 Offset: 0x84C53E0 VA: 0x84C53E0
	|-PropertyBag<Color>.Accept
	|
	|-RVA: 0x84C5788 Offset: 0x84C5788 VA: 0x84C5788
	|-PropertyBag<object>.Accept
	|
	|-RVA: 0x84C5B24 Offset: 0x84C5B24 VA: 0x84C5B24
	|-PropertyBag<Rect>.Accept
	|
	|-RVA: 0x84C5ECC Offset: 0x84C5ECC VA: 0x84C5ECC
	|-PropertyBag<RectInt>.Accept
	|
	|-RVA: 0x84C626C Offset: 0x84C626C VA: 0x84C626C
	|-PropertyBag<Vector2>.Accept
	|
	|-RVA: 0x84C660C Offset: 0x84C660C VA: 0x84C660C
	|-PropertyBag<Vector2Int>.Accept
	|
	|-RVA: 0x84C69A8 Offset: 0x84C69A8 VA: 0x84C69A8
	|-PropertyBag<Vector3>.Accept
	|
	|-RVA: 0x84C6D4C Offset: 0x84C6D4C VA: 0x84C6D4C
	|-PropertyBag<Vector3Int>.Accept
	|
	|-RVA: 0x84C70F4 Offset: 0x84C70F4 VA: 0x84C70F4
	|-PropertyBag<Vector4>.Accept
	|
	|-RVA: 0x84C74C4 Offset: 0x84C74C4 VA: 0x84C74C4
	|-PropertyBag<__Il2CppFullySharedGenericType>.Accept
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private InstantiationKind Unity.Properties.IConstructor.get_InstantiationKind() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C4D94 Offset: 0x84C4D94 VA: 0x84C4D94
	|-PropertyBag<Bounds>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C513C Offset: 0x84C513C VA: 0x84C513C
	|-PropertyBag<BoundsInt>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C54E4 Offset: 0x84C54E4 VA: 0x84C54E4
	|-PropertyBag<Color>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C588C Offset: 0x84C588C VA: 0x84C588C
	|-PropertyBag<object>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C5C28 Offset: 0x84C5C28 VA: 0x84C5C28
	|-PropertyBag<Rect>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C5FD0 Offset: 0x84C5FD0 VA: 0x84C5FD0
	|-PropertyBag<RectInt>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C6370 Offset: 0x84C6370 VA: 0x84C6370
	|-PropertyBag<Vector2>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C6710 Offset: 0x84C6710 VA: 0x84C6710
	|-PropertyBag<Vector2Int>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C6AAC Offset: 0x84C6AAC VA: 0x84C6AAC
	|-PropertyBag<Vector3>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C6E50 Offset: 0x84C6E50 VA: 0x84C6E50
	|-PropertyBag<Vector3Int>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C71F8 Offset: 0x84C71F8 VA: 0x84C71F8
	|-PropertyBag<Vector4>.Unity.Properties.IConstructor.get_InstantiationKind
	|
	|-RVA: 0x84C75C8 Offset: 0x84C75C8 VA: 0x84C75C8
	|-PropertyBag<__Il2CppFullySharedGenericType>.Unity.Properties.IConstructor.get_InstantiationKind
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private TContainer Unity.Properties.IConstructor<TContainer>.Instantiate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C4DC4 Offset: 0x84C4DC4 VA: 0x84C4DC4
	|-PropertyBag<Bounds>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C516C Offset: 0x84C516C VA: 0x84C516C
	|-PropertyBag<BoundsInt>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C5514 Offset: 0x84C5514 VA: 0x84C5514
	|-PropertyBag<Color>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C58BC Offset: 0x84C58BC VA: 0x84C58BC
	|-PropertyBag<object>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C5C58 Offset: 0x84C5C58 VA: 0x84C5C58
	|-PropertyBag<Rect>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C6000 Offset: 0x84C6000 VA: 0x84C6000
	|-PropertyBag<RectInt>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C63A0 Offset: 0x84C63A0 VA: 0x84C63A0
	|-PropertyBag<Vector2>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C6740 Offset: 0x84C6740 VA: 0x84C6740
	|-PropertyBag<Vector2Int>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C6ADC Offset: 0x84C6ADC VA: 0x84C6ADC
	|-PropertyBag<Vector3>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C6E80 Offset: 0x84C6E80 VA: 0x84C6E80
	|-PropertyBag<Vector3Int>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C7228 Offset: 0x84C7228 VA: 0x84C7228
	|-PropertyBag<Vector4>.Unity.Properties.IConstructor<TContainer>.Instantiate
	|
	|-RVA: 0x84C75F8 Offset: 0x84C75F8 VA: 0x84C75F8
	|-PropertyBag<__Il2CppFullySharedGenericType>.Unity.Properties.IConstructor<TContainer>.Instantiate
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1 Slot: 8
	protected virtual InstantiationKind get_InstantiationKind() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C4DFC Offset: 0x84C4DFC VA: 0x84C4DFC
	|-PropertyBag<Bounds>.get_InstantiationKind
	|
	|-RVA: 0x84C51A4 Offset: 0x84C51A4 VA: 0x84C51A4
	|-PropertyBag<BoundsInt>.get_InstantiationKind
	|
	|-RVA: 0x84C5544 Offset: 0x84C5544 VA: 0x84C5544
	|-PropertyBag<Color>.get_InstantiationKind
	|
	|-RVA: 0x84C58EC Offset: 0x84C58EC VA: 0x84C58EC
	|-PropertyBag<object>.get_InstantiationKind
	|
	|-RVA: 0x84C5C88 Offset: 0x84C5C88 VA: 0x84C5C88
	|-PropertyBag<Rect>.get_InstantiationKind
	|
	|-RVA: 0x84C6030 Offset: 0x84C6030 VA: 0x84C6030
	|-PropertyBag<RectInt>.get_InstantiationKind
	|
	|-RVA: 0x84C63D0 Offset: 0x84C63D0 VA: 0x84C63D0
	|-PropertyBag<Vector2>.get_InstantiationKind
	|
	|-RVA: 0x84C6770 Offset: 0x84C6770 VA: 0x84C6770
	|-PropertyBag<Vector2Int>.get_InstantiationKind
	|
	|-RVA: 0x84C6B0C Offset: 0x84C6B0C VA: 0x84C6B0C
	|-PropertyBag<Vector3>.get_InstantiationKind
	|
	|-RVA: 0x84C6EB8 Offset: 0x84C6EB8 VA: 0x84C6EB8
	|-PropertyBag<Vector3Int>.get_InstantiationKind
	|
	|-RVA: 0x84C7258 Offset: 0x84C7258 VA: 0x84C7258
	|-PropertyBag<Vector4>.get_InstantiationKind
	|
	|-RVA: 0x84C76C4 Offset: 0x84C76C4 VA: 0x84C76C4
	|-PropertyBag<__Il2CppFullySharedGenericType>.get_InstantiationKind
	*/

	// RVA: -1 Offset: -1 Slot: 9
	protected virtual TContainer Instantiate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C4E04 Offset: 0x84C4E04 VA: 0x84C4E04
	|-PropertyBag<Bounds>.Instantiate
	|
	|-RVA: 0x84C51AC Offset: 0x84C51AC VA: 0x84C51AC
	|-PropertyBag<BoundsInt>.Instantiate
	|
	|-RVA: 0x84C554C Offset: 0x84C554C VA: 0x84C554C
	|-PropertyBag<Color>.Instantiate
	|
	|-RVA: 0x84C58F4 Offset: 0x84C58F4 VA: 0x84C58F4
	|-PropertyBag<object>.Instantiate
	|
	|-RVA: 0x84C5C90 Offset: 0x84C5C90 VA: 0x84C5C90
	|-PropertyBag<Rect>.Instantiate
	|
	|-RVA: 0x84C6038 Offset: 0x84C6038 VA: 0x84C6038
	|-PropertyBag<RectInt>.Instantiate
	|
	|-RVA: 0x84C63D8 Offset: 0x84C63D8 VA: 0x84C63D8
	|-PropertyBag<Vector2>.Instantiate
	|
	|-RVA: 0x84C6778 Offset: 0x84C6778 VA: 0x84C6778
	|-PropertyBag<Vector2Int>.Instantiate
	|
	|-RVA: 0x84C6B14 Offset: 0x84C6B14 VA: 0x84C6B14
	|-PropertyBag<Vector3>.Instantiate
	|
	|-RVA: 0x84C6EC0 Offset: 0x84C6EC0 VA: 0x84C6EC0
	|-PropertyBag<Vector3Int>.Instantiate
	|
	|-RVA: 0x84C7260 Offset: 0x84C7260 VA: 0x84C7260
	|-PropertyBag<Vector4>.Instantiate
	|
	|-RVA: 0x84C76CC Offset: 0x84C76CC VA: 0x84C76CC
	|-PropertyBag<__Il2CppFullySharedGenericType>.Instantiate
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C4E10 Offset: 0x84C4E10 VA: 0x84C4E10
	|-PropertyBag<Bounds>..ctor
	|
	|-RVA: 0x84C51B8 Offset: 0x84C51B8 VA: 0x84C51B8
	|-PropertyBag<BoundsInt>..ctor
	|
	|-RVA: 0x84C5560 Offset: 0x84C5560 VA: 0x84C5560
	|-PropertyBag<Color>..ctor
	|
	|-RVA: 0x84C58FC Offset: 0x84C58FC VA: 0x84C58FC
	|-PropertyBag<object>..ctor
	|
	|-RVA: 0x84C5CA4 Offset: 0x84C5CA4 VA: 0x84C5CA4
	|-PropertyBag<Rect>..ctor
	|
	|-RVA: 0x84C6044 Offset: 0x84C6044 VA: 0x84C6044
	|-PropertyBag<RectInt>..ctor
	|
	|-RVA: 0x84C63E4 Offset: 0x84C63E4 VA: 0x84C63E4
	|-PropertyBag<Vector2>..ctor
	|
	|-RVA: 0x84C6780 Offset: 0x84C6780 VA: 0x84C6780
	|-PropertyBag<Vector2Int>..ctor
	|
	|-RVA: 0x84C6B24 Offset: 0x84C6B24 VA: 0x84C6B24
	|-PropertyBag<Vector3>..ctor
	|
	|-RVA: 0x84C6ECC Offset: 0x84C6ECC VA: 0x84C6ECC
	|-PropertyBag<Vector3Int>..ctor
	|
	|-RVA: 0x84C7274 Offset: 0x84C7274 VA: 0x84C7274
	|-PropertyBag<Vector4>..ctor
	|
	|-RVA: 0x84C7710 Offset: 0x84C7710 VA: 0x84C7710
	|-PropertyBag<__Il2CppFullySharedGenericType>..ctor
	*/
}
