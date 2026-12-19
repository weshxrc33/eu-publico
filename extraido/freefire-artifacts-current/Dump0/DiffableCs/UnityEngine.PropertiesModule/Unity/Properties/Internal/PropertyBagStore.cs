// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties.Internal
internal static class PropertyBagStore // TypeDefIndex: 44171
{

	// Fields
	private static readonly ConcurrentDictionary<Type, IPropertyBag> s_PropertyBags; // 0x0
	private static readonly List<Type> s_RegisteredTypes; // 0x8
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<Type, IPropertyBag> NewTypeRegistered; // 0x10
	private static ReflectedPropertyBagProvider s_PropertyBagProvider; // 0x18

	// Methods

	// RVA: 0x8E2C5D4 Offset: 0x8E2C5D4 VA: 0x8E2C5D4
	private static void .cctor() { }

	// RVA: -1 Offset: -1
	internal static void AddPropertyBag<TContainer>(IPropertyBag<TContainer> propertyBag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x798AA30 Offset: 0x798AA30 VA: 0x798AA30
	|-PropertyBagStore.AddPropertyBag<Bounds>
	|
	|-RVA: 0x798B294 Offset: 0x798B294 VA: 0x798B294
	|-PropertyBagStore.AddPropertyBag<BoundsInt>
	|
	|-RVA: 0x798BAF8 Offset: 0x798BAF8 VA: 0x798BAF8
	|-PropertyBagStore.AddPropertyBag<Color>
	|
	|-RVA: 0x798C35C Offset: 0x798C35C VA: 0x798C35C
	|-PropertyBagStore.AddPropertyBag<object>
	|
	|-RVA: 0x798CBC0 Offset: 0x798CBC0 VA: 0x798CBC0
	|-PropertyBagStore.AddPropertyBag<Rect>
	|
	|-RVA: 0x798D424 Offset: 0x798D424 VA: 0x798D424
	|-PropertyBagStore.AddPropertyBag<RectInt>
	|
	|-RVA: 0x798DC88 Offset: 0x798DC88 VA: 0x798DC88
	|-PropertyBagStore.AddPropertyBag<Vector2>
	|
	|-RVA: 0x798E4EC Offset: 0x798E4EC VA: 0x798E4EC
	|-PropertyBagStore.AddPropertyBag<Vector2Int>
	|
	|-RVA: 0x798ED50 Offset: 0x798ED50 VA: 0x798ED50
	|-PropertyBagStore.AddPropertyBag<Vector3>
	|
	|-RVA: 0x798F5B4 Offset: 0x798F5B4 VA: 0x798F5B4
	|-PropertyBagStore.AddPropertyBag<Vector3Int>
	|
	|-RVA: 0x798FE18 Offset: 0x798FE18 VA: 0x798FE18
	|-PropertyBagStore.AddPropertyBag<Vector4>
	|
	|-RVA: 0x799067C Offset: 0x799067C VA: 0x799067C
	|-PropertyBagStore.AddPropertyBag<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	internal static IPropertyBag<TContainer> GetPropertyBag<TContainer>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7990F20 Offset: 0x7990F20 VA: 0x7990F20
	|-PropertyBagStore.GetPropertyBag<Bounds>
	|
	|-RVA: 0x799112C Offset: 0x799112C VA: 0x799112C
	|-PropertyBagStore.GetPropertyBag<BoundsInt>
	|
	|-RVA: 0x7991338 Offset: 0x7991338 VA: 0x7991338
	|-PropertyBagStore.GetPropertyBag<Color>
	|
	|-RVA: 0x7991544 Offset: 0x7991544 VA: 0x7991544
	|-PropertyBagStore.GetPropertyBag<object>
	|
	|-RVA: 0x7991750 Offset: 0x7991750 VA: 0x7991750
	|-PropertyBagStore.GetPropertyBag<Rect>
	|
	|-RVA: 0x799195C Offset: 0x799195C VA: 0x799195C
	|-PropertyBagStore.GetPropertyBag<RectInt>
	|
	|-RVA: 0x7991B68 Offset: 0x7991B68 VA: 0x7991B68
	|-PropertyBagStore.GetPropertyBag<Vector2>
	|
	|-RVA: 0x7991D74 Offset: 0x7991D74 VA: 0x7991D74
	|-PropertyBagStore.GetPropertyBag<Vector2Int>
	|
	|-RVA: 0x7991F80 Offset: 0x7991F80 VA: 0x7991F80
	|-PropertyBagStore.GetPropertyBag<Vector3>
	|
	|-RVA: 0x799218C Offset: 0x799218C VA: 0x799218C
	|-PropertyBagStore.GetPropertyBag<Vector3Int>
	|
	|-RVA: 0x7992398 Offset: 0x7992398 VA: 0x7992398
	|-PropertyBagStore.GetPropertyBag<Vector4>
	|
	|-RVA: 0x79925A4 Offset: 0x79925A4 VA: 0x79925A4
	|-PropertyBagStore.GetPropertyBag<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8E29154 Offset: 0x8E29154 VA: 0x8E29154
	internal static IPropertyBag GetPropertyBag(Type type) { }
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
internal struct TypedStore<TContainer> // TypeDefIndex: 44170
{

	// Fields
	public static IPropertyBag<TContainer> PropertyBag; // 0x0
}
