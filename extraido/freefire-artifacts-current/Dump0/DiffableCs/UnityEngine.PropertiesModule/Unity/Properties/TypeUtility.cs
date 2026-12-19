// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties
[Extension]
public static class TypeUtility // TypeDefIndex: 44121
{

	// Fields
	private static readonly ConcurrentDictionary<Type, TypeUtility.ITypeConstructor> s_TypeConstructors; // 0x0
	private static readonly MethodInfo s_CreateTypeConstructor; // 0x8
	private static readonly ConcurrentDictionary<Type, string> s_CachedResolvedName; // 0x10
	private static readonly ObjectPool<StringBuilder> s_Builders; // 0x18
	private static readonly object syncedPoolObject; // 0x20

	// Methods

	// RVA: 0x8E27C98 Offset: 0x8E27C98 VA: 0x8E27C98
	private static void .cctor() { }

	// RVA: 0x8E280F4 Offset: 0x8E280F4 VA: 0x8E280F4
	public static string GetTypeDisplayName(Type type) { }

	// RVA: 0x8E2823C Offset: 0x8E2823C VA: 0x8E2823C
	private static string GetTypeDisplayName(Type type, IReadOnlyList<Type> args, ref int argIndex) { }

	[Extension]
	// RVA: 0x8E28D28 Offset: 0x8E28D28 VA: 0x8E28D28
	public static Type GetRootType(Type type) { }

	[Preserve]
	// RVA: 0x8E28E6C Offset: 0x8E28E6C VA: 0x8E28E6C
	private static TypeUtility.ITypeConstructor CreateTypeConstructor(Type type) { }

	// RVA: -1 Offset: -1
	private static TypeUtility.ITypeConstructor<T> CreateTypeConstructor<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BD0B8 Offset: 0x79BD0B8 VA: 0x79BD0B8
	|-TypeUtility.CreateTypeConstructor<Bounds>
	|
	|-RVA: 0x79BD308 Offset: 0x79BD308 VA: 0x79BD308
	|-TypeUtility.CreateTypeConstructor<BoundsInt>
	|
	|-RVA: 0x79BD558 Offset: 0x79BD558 VA: 0x79BD558
	|-TypeUtility.CreateTypeConstructor<Color>
	|
	|-RVA: 0x79BD7A8 Offset: 0x79BD7A8 VA: 0x79BD7A8
	|-TypeUtility.CreateTypeConstructor<object>
	|
	|-RVA: 0x79BD9F8 Offset: 0x79BD9F8 VA: 0x79BD9F8
	|-TypeUtility.CreateTypeConstructor<Rect>
	|
	|-RVA: 0x79BDC48 Offset: 0x79BDC48 VA: 0x79BDC48
	|-TypeUtility.CreateTypeConstructor<RectInt>
	|
	|-RVA: 0x79BDE98 Offset: 0x79BDE98 VA: 0x79BDE98
	|-TypeUtility.CreateTypeConstructor<Vector2>
	|
	|-RVA: 0x79BE0E8 Offset: 0x79BE0E8 VA: 0x79BE0E8
	|-TypeUtility.CreateTypeConstructor<Vector2Int>
	|
	|-RVA: 0x79BE338 Offset: 0x79BE338 VA: 0x79BE338
	|-TypeUtility.CreateTypeConstructor<Vector3>
	|
	|-RVA: 0x79BE588 Offset: 0x79BE588 VA: 0x79BE588
	|-TypeUtility.CreateTypeConstructor<Vector3Int>
	|
	|-RVA: 0x79BE7D8 Offset: 0x79BE7D8 VA: 0x79BE7D8
	|-TypeUtility.CreateTypeConstructor<Vector4>
	|
	|-RVA: 0x79BEA28 Offset: 0x79BEA28 VA: 0x79BEA28
	|-TypeUtility.CreateTypeConstructor<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8E293F8 Offset: 0x8E293F8 VA: 0x8E293F8
	private static TypeUtility.ITypeConstructor GetTypeConstructor(Type type) { }

	// RVA: -1 Offset: -1
	private static TypeUtility.ITypeConstructor<T> GetTypeConstructor<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BEC8C Offset: 0x79BEC8C VA: 0x79BEC8C
	|-TypeUtility.GetTypeConstructor<object>
	|
	|-RVA: 0x79BEDCC Offset: 0x79BEDCC VA: 0x79BEDCC
	|-TypeUtility.GetTypeConstructor<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8E294E8 Offset: 0x8E294E8 VA: 0x8E294E8
	public static bool CanBeInstantiated(Type type) { }

	// RVA: -1 Offset: -1
	public static bool CanBeInstantiated<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BCDE8 Offset: 0x79BCDE8 VA: 0x79BCDE8
	|-TypeUtility.CanBeInstantiated<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static void SetExplicitInstantiationMethod<T>(Func<T> constructor) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BFE38 Offset: 0x79BFE38 VA: 0x79BFE38
	|-TypeUtility.SetExplicitInstantiationMethod<object>
	|
	|-RVA: 0x79BFFA8 Offset: 0x79BFFA8 VA: 0x79BFFA8
	|-TypeUtility.SetExplicitInstantiationMethod<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static T Instantiate<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BEF44 Offset: 0x79BEF44 VA: 0x79BEF44
	|-TypeUtility.Instantiate<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool TryInstantiate<T>(out T instance) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C013C Offset: 0x79C013C VA: 0x79C013C
	|-TypeUtility.TryInstantiate<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(Type derivedType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BF1A4 Offset: 0x79BF1A4 VA: 0x79BF1A4
	|-TypeUtility.Instantiate<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool TryInstantiate<T>(Type derivedType, out T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C0438 Offset: 0x79C0438 VA: 0x79C0438
	|-TypeUtility.TryInstantiate<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static TArray InstantiateArray<TArray>(int count = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BF3F4 Offset: 0x79BF3F4 VA: 0x79BF3F4
	|-TypeUtility.InstantiateArray<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool TryInstantiateArray<TArray>(int count, out TArray instance) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C078C Offset: 0x79C078C VA: 0x79C078C
	|-TypeUtility.TryInstantiateArray<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static TArray InstantiateArray<TArray>(Type derivedType, int count = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BF938 Offset: 0x79BF938 VA: 0x79BF938
	|-TypeUtility.InstantiateArray<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8E295F8 Offset: 0x8E295F8 VA: 0x8E295F8
	private static void CheckIsAssignableFrom(Type type, Type derivedType) { }

	// RVA: -1 Offset: -1
	private static void CheckCanBeInstantiated<T>(TypeUtility.ITypeConstructor<T> constructor) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BCF44 Offset: 0x79BCF44 VA: 0x79BCF44
	|-TypeUtility.CheckCanBeInstantiated<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8E29774 Offset: 0x8E29774 VA: 0x8E29774
	private static void CheckCanBeInstantiated(TypeUtility.ITypeConstructor constructor, Type type) { }
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private interface ITypeConstructor // TypeDefIndex: 44114
{

	// Properties
	public abstract bool CanBeInstantiated { get; }

	// Methods

	//  Slot: 0
	public abstract bool get_CanBeInstantiated();

	//  Slot: 1
	public abstract object Instantiate();
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private interface ITypeConstructor<T> : TypeUtility.ITypeConstructor // TypeDefIndex: 44115
{

	// Methods

	//  Slot: 0
	public abstract T Instantiate();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-TypeUtility.ITypeConstructor<__Il2CppFullySharedGenericType>.Instantiate
	*/

	//  Slot: 1
	public abstract void SetExplicitConstructor(Func<T> constructor);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-TypeUtility.ITypeConstructor<__Il2CppFullySharedGenericType>.SetExplicitConstructor
	*/
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private class TypeConstructor<T> : TypeUtility.ITypeConstructor<T>, TypeUtility.ITypeConstructor // TypeDefIndex: 44116
{

	// Fields
	private Func<T> m_ExplicitConstructor; // 0x0
	private Func<T> m_ImplicitConstructor; // 0x0
	private IConstructor<T> m_OverrideConstructor; // 0x0

	// Properties
	private bool Unity.Properties.TypeUtility.ITypeConstructor.CanBeInstantiated { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 6
	private bool Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8626C84 Offset: 0x8626C84 VA: 0x8626C84
	|-TypeUtility.TypeConstructor<Bounds>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x86288CC Offset: 0x86288CC VA: 0x86288CC
	|-TypeUtility.TypeConstructor<BoundsInt>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x8629620 Offset: 0x8629620 VA: 0x8629620
	|-TypeUtility.TypeConstructor<Color>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x862A324 Offset: 0x862A324 VA: 0x862A324
	|-TypeUtility.TypeConstructor<object>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x862AFFC Offset: 0x862AFFC VA: 0x862AFFC
	|-TypeUtility.TypeConstructor<Rect>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x862BD00 Offset: 0x862BD00 VA: 0x862BD00
	|-TypeUtility.TypeConstructor<RectInt>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x862C9F8 Offset: 0x862C9F8 VA: 0x862C9F8
	|-TypeUtility.TypeConstructor<Vector2>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x862D6EC Offset: 0x862D6EC VA: 0x862D6EC
	|-TypeUtility.TypeConstructor<Vector2Int>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x862E3DC Offset: 0x862E3DC VA: 0x862E3DC
	|-TypeUtility.TypeConstructor<Vector3>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x862F0DC Offset: 0x862F0DC VA: 0x862F0DC
	|-TypeUtility.TypeConstructor<Vector3Int>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x862FDD4 Offset: 0x862FDD4 VA: 0x862FDD4
	|-TypeUtility.TypeConstructor<Vector4>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	|
	|-RVA: 0x8630AD8 Offset: 0x8630AD8 VA: 0x8630AD8
	|-TypeUtility.TypeConstructor<__Il2CppFullySharedGenericType>.Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8626E2C Offset: 0x8626E2C VA: 0x8626E2C
	|-TypeUtility.TypeConstructor<Bounds>..ctor
	|
	|-RVA: 0x8628A74 Offset: 0x8628A74 VA: 0x8628A74
	|-TypeUtility.TypeConstructor<BoundsInt>..ctor
	|
	|-RVA: 0x86297C8 Offset: 0x86297C8 VA: 0x86297C8
	|-TypeUtility.TypeConstructor<Color>..ctor
	|
	|-RVA: 0x862A4CC Offset: 0x862A4CC VA: 0x862A4CC
	|-TypeUtility.TypeConstructor<object>..ctor
	|
	|-RVA: 0x862B1A4 Offset: 0x862B1A4 VA: 0x862B1A4
	|-TypeUtility.TypeConstructor<Rect>..ctor
	|
	|-RVA: 0x862BEA8 Offset: 0x862BEA8 VA: 0x862BEA8
	|-TypeUtility.TypeConstructor<RectInt>..ctor
	|
	|-RVA: 0x862CBA0 Offset: 0x862CBA0 VA: 0x862CBA0
	|-TypeUtility.TypeConstructor<Vector2>..ctor
	|
	|-RVA: 0x862D894 Offset: 0x862D894 VA: 0x862D894
	|-TypeUtility.TypeConstructor<Vector2Int>..ctor
	|
	|-RVA: 0x862E584 Offset: 0x862E584 VA: 0x862E584
	|-TypeUtility.TypeConstructor<Vector3>..ctor
	|
	|-RVA: 0x862F284 Offset: 0x862F284 VA: 0x862F284
	|-TypeUtility.TypeConstructor<Vector3Int>..ctor
	|
	|-RVA: 0x862FF7C Offset: 0x862FF7C VA: 0x862FF7C
	|-TypeUtility.TypeConstructor<Vector4>..ctor
	|
	|-RVA: 0x8630C80 Offset: 0x8630C80 VA: 0x8630C80
	|-TypeUtility.TypeConstructor<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	private void SetImplicitConstructor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8626FC8 Offset: 0x8626FC8 VA: 0x8626FC8
	|-TypeUtility.TypeConstructor<Bounds>.SetImplicitConstructor
	|
	|-RVA: 0x8628C10 Offset: 0x8628C10 VA: 0x8628C10
	|-TypeUtility.TypeConstructor<BoundsInt>.SetImplicitConstructor
	|
	|-RVA: 0x8629964 Offset: 0x8629964 VA: 0x8629964
	|-TypeUtility.TypeConstructor<Color>.SetImplicitConstructor
	|
	|-RVA: 0x862A668 Offset: 0x862A668 VA: 0x862A668
	|-TypeUtility.TypeConstructor<object>.SetImplicitConstructor
	|
	|-RVA: 0x862B340 Offset: 0x862B340 VA: 0x862B340
	|-TypeUtility.TypeConstructor<Rect>.SetImplicitConstructor
	|
	|-RVA: 0x862C044 Offset: 0x862C044 VA: 0x862C044
	|-TypeUtility.TypeConstructor<RectInt>.SetImplicitConstructor
	|
	|-RVA: 0x862CD3C Offset: 0x862CD3C VA: 0x862CD3C
	|-TypeUtility.TypeConstructor<Vector2>.SetImplicitConstructor
	|
	|-RVA: 0x862DA30 Offset: 0x862DA30 VA: 0x862DA30
	|-TypeUtility.TypeConstructor<Vector2Int>.SetImplicitConstructor
	|
	|-RVA: 0x862E720 Offset: 0x862E720 VA: 0x862E720
	|-TypeUtility.TypeConstructor<Vector3>.SetImplicitConstructor
	|
	|-RVA: 0x862F420 Offset: 0x862F420 VA: 0x862F420
	|-TypeUtility.TypeConstructor<Vector3Int>.SetImplicitConstructor
	|
	|-RVA: 0x8630118 Offset: 0x8630118 VA: 0x8630118
	|-TypeUtility.TypeConstructor<Vector4>.SetImplicitConstructor
	|
	|-RVA: 0x8630E70 Offset: 0x8630E70 VA: 0x8630E70
	|-TypeUtility.TypeConstructor<__Il2CppFullySharedGenericType>.SetImplicitConstructor
	*/

	// RVA: -1 Offset: -1
	private static T CreateValueTypeInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8627340 Offset: 0x8627340 VA: 0x8627340
	|-TypeUtility.TypeConstructor<Bounds>.CreateValueTypeInstance
	|
	|-RVA: 0x8628F88 Offset: 0x8628F88 VA: 0x8628F88
	|-TypeUtility.TypeConstructor<BoundsInt>.CreateValueTypeInstance
	|
	|-RVA: 0x8629CDC Offset: 0x8629CDC VA: 0x8629CDC
	|-TypeUtility.TypeConstructor<Color>.CreateValueTypeInstance
	|
	|-RVA: 0x862A9E0 Offset: 0x862A9E0 VA: 0x862A9E0
	|-TypeUtility.TypeConstructor<object>.CreateValueTypeInstance
	|
	|-RVA: 0x862B6B8 Offset: 0x862B6B8 VA: 0x862B6B8
	|-TypeUtility.TypeConstructor<Rect>.CreateValueTypeInstance
	|
	|-RVA: 0x862C3BC Offset: 0x862C3BC VA: 0x862C3BC
	|-TypeUtility.TypeConstructor<RectInt>.CreateValueTypeInstance
	|
	|-RVA: 0x862D0B4 Offset: 0x862D0B4 VA: 0x862D0B4
	|-TypeUtility.TypeConstructor<Vector2>.CreateValueTypeInstance
	|
	|-RVA: 0x862DDA8 Offset: 0x862DDA8 VA: 0x862DDA8
	|-TypeUtility.TypeConstructor<Vector2Int>.CreateValueTypeInstance
	|
	|-RVA: 0x862EA98 Offset: 0x862EA98 VA: 0x862EA98
	|-TypeUtility.TypeConstructor<Vector3>.CreateValueTypeInstance
	|
	|-RVA: 0x862F798 Offset: 0x862F798 VA: 0x862F798
	|-TypeUtility.TypeConstructor<Vector3Int>.CreateValueTypeInstance
	|
	|-RVA: 0x8630490 Offset: 0x8630490 VA: 0x8630490
	|-TypeUtility.TypeConstructor<Vector4>.CreateValueTypeInstance
	|
	|-RVA: 0x863126C Offset: 0x863126C VA: 0x863126C
	|-TypeUtility.TypeConstructor<__Il2CppFullySharedGenericType>.CreateValueTypeInstance
	*/

	// RVA: -1 Offset: -1
	private static T CreateScriptableObjectInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x862734C Offset: 0x862734C VA: 0x862734C
	|-TypeUtility.TypeConstructor<Bounds>.CreateScriptableObjectInstance
	|
	|-RVA: 0x8628F94 Offset: 0x8628F94 VA: 0x8628F94
	|-TypeUtility.TypeConstructor<BoundsInt>.CreateScriptableObjectInstance
	|
	|-RVA: 0x8629CF0 Offset: 0x8629CF0 VA: 0x8629CF0
	|-TypeUtility.TypeConstructor<Color>.CreateScriptableObjectInstance
	|
	|-RVA: 0x862A9E8 Offset: 0x862A9E8 VA: 0x862A9E8
	|-TypeUtility.TypeConstructor<object>.CreateScriptableObjectInstance
	|
	|-RVA: 0x862B6CC Offset: 0x862B6CC VA: 0x862B6CC
	|-TypeUtility.TypeConstructor<Rect>.CreateScriptableObjectInstance
	|
	|-RVA: 0x862C3C8 Offset: 0x862C3C8 VA: 0x862C3C8
	|-TypeUtility.TypeConstructor<RectInt>.CreateScriptableObjectInstance
	|
	|-RVA: 0x862D0C0 Offset: 0x862D0C0 VA: 0x862D0C0
	|-TypeUtility.TypeConstructor<Vector2>.CreateScriptableObjectInstance
	|
	|-RVA: 0x862DDB0 Offset: 0x862DDB0 VA: 0x862DDB0
	|-TypeUtility.TypeConstructor<Vector2Int>.CreateScriptableObjectInstance
	|
	|-RVA: 0x862EAA8 Offset: 0x862EAA8 VA: 0x862EAA8
	|-TypeUtility.TypeConstructor<Vector3>.CreateScriptableObjectInstance
	|
	|-RVA: 0x862F7A4 Offset: 0x862F7A4 VA: 0x862F7A4
	|-TypeUtility.TypeConstructor<Vector3Int>.CreateScriptableObjectInstance
	|
	|-RVA: 0x86304A4 Offset: 0x86304A4 VA: 0x86304A4
	|-TypeUtility.TypeConstructor<Vector4>.CreateScriptableObjectInstance
	|
	|-RVA: 0x86312E0 Offset: 0x86312E0 VA: 0x86312E0
	|-TypeUtility.TypeConstructor<__Il2CppFullySharedGenericType>.CreateScriptableObjectInstance
	*/

	// RVA: -1 Offset: -1
	private static T CreateClassInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86274C8 Offset: 0x86274C8 VA: 0x86274C8
	|-TypeUtility.TypeConstructor<Bounds>.CreateClassInstance
	|
	|-RVA: 0x8629110 Offset: 0x8629110 VA: 0x8629110
	|-TypeUtility.TypeConstructor<BoundsInt>.CreateClassInstance
	|
	|-RVA: 0x8629E58 Offset: 0x8629E58 VA: 0x8629E58
	|-TypeUtility.TypeConstructor<Color>.CreateClassInstance
	|
	|-RVA: 0x862AB5C Offset: 0x862AB5C VA: 0x862AB5C
	|-TypeUtility.TypeConstructor<object>.CreateClassInstance
	|
	|-RVA: 0x862B834 Offset: 0x862B834 VA: 0x862B834
	|-TypeUtility.TypeConstructor<Rect>.CreateClassInstance
	|
	|-RVA: 0x862C530 Offset: 0x862C530 VA: 0x862C530
	|-TypeUtility.TypeConstructor<RectInt>.CreateClassInstance
	|
	|-RVA: 0x862D224 Offset: 0x862D224 VA: 0x862D224
	|-TypeUtility.TypeConstructor<Vector2>.CreateClassInstance
	|
	|-RVA: 0x862DF14 Offset: 0x862DF14 VA: 0x862DF14
	|-TypeUtility.TypeConstructor<Vector2Int>.CreateClassInstance
	|
	|-RVA: 0x862EC10 Offset: 0x862EC10 VA: 0x862EC10
	|-TypeUtility.TypeConstructor<Vector3>.CreateClassInstance
	|
	|-RVA: 0x862F910 Offset: 0x862F910 VA: 0x862F910
	|-TypeUtility.TypeConstructor<Vector3Int>.CreateClassInstance
	|
	|-RVA: 0x863060C Offset: 0x863060C VA: 0x863060C
	|-TypeUtility.TypeConstructor<Vector4>.CreateClassInstance
	|
	|-RVA: 0x86314E4 Offset: 0x86314E4 VA: 0x86314E4
	|-TypeUtility.TypeConstructor<__Il2CppFullySharedGenericType>.CreateClassInstance
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void SetExplicitConstructor(Func<T> constructor) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8627534 Offset: 0x8627534 VA: 0x8627534
	|-TypeUtility.TypeConstructor<Bounds>.SetExplicitConstructor
	|
	|-RVA: 0x862917C Offset: 0x862917C VA: 0x862917C
	|-TypeUtility.TypeConstructor<BoundsInt>.SetExplicitConstructor
	|
	|-RVA: 0x8629EA8 Offset: 0x8629EA8 VA: 0x8629EA8
	|-TypeUtility.TypeConstructor<Color>.SetExplicitConstructor
	|
	|-RVA: 0x862ABAC Offset: 0x862ABAC VA: 0x862ABAC
	|-TypeUtility.TypeConstructor<object>.SetExplicitConstructor
	|
	|-RVA: 0x862B884 Offset: 0x862B884 VA: 0x862B884
	|-TypeUtility.TypeConstructor<Rect>.SetExplicitConstructor
	|
	|-RVA: 0x862C580 Offset: 0x862C580 VA: 0x862C580
	|-TypeUtility.TypeConstructor<RectInt>.SetExplicitConstructor
	|
	|-RVA: 0x862D274 Offset: 0x862D274 VA: 0x862D274
	|-TypeUtility.TypeConstructor<Vector2>.SetExplicitConstructor
	|
	|-RVA: 0x862DF64 Offset: 0x862DF64 VA: 0x862DF64
	|-TypeUtility.TypeConstructor<Vector2Int>.SetExplicitConstructor
	|
	|-RVA: 0x862EC60 Offset: 0x862EC60 VA: 0x862EC60
	|-TypeUtility.TypeConstructor<Vector3>.SetExplicitConstructor
	|
	|-RVA: 0x862F970 Offset: 0x862F970 VA: 0x862F970
	|-TypeUtility.TypeConstructor<Vector3Int>.SetExplicitConstructor
	|
	|-RVA: 0x863065C Offset: 0x863065C VA: 0x863065C
	|-TypeUtility.TypeConstructor<Vector4>.SetExplicitConstructor
	|
	|-RVA: 0x8631648 Offset: 0x8631648 VA: 0x8631648
	|-TypeUtility.TypeConstructor<__Il2CppFullySharedGenericType>.SetExplicitConstructor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private T Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x862753C Offset: 0x862753C VA: 0x862753C
	|-TypeUtility.TypeConstructor<Bounds>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x8629184 Offset: 0x8629184 VA: 0x8629184
	|-TypeUtility.TypeConstructor<BoundsInt>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x8629EB0 Offset: 0x8629EB0 VA: 0x8629EB0
	|-TypeUtility.TypeConstructor<Color>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x862ABB4 Offset: 0x862ABB4 VA: 0x862ABB4
	|-TypeUtility.TypeConstructor<object>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x862B88C Offset: 0x862B88C VA: 0x862B88C
	|-TypeUtility.TypeConstructor<Rect>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x862C588 Offset: 0x862C588 VA: 0x862C588
	|-TypeUtility.TypeConstructor<RectInt>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x862D27C Offset: 0x862D27C VA: 0x862D27C
	|-TypeUtility.TypeConstructor<Vector2>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x862DF6C Offset: 0x862DF6C VA: 0x862DF6C
	|-TypeUtility.TypeConstructor<Vector2Int>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x862EC68 Offset: 0x862EC68 VA: 0x862EC68
	|-TypeUtility.TypeConstructor<Vector3>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x862F978 Offset: 0x862F978 VA: 0x862F978
	|-TypeUtility.TypeConstructor<Vector3Int>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x8630664 Offset: 0x8630664 VA: 0x8630664
	|-TypeUtility.TypeConstructor<Vector4>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	|
	|-RVA: 0x8631650 Offset: 0x8631650 VA: 0x8631650
	|-TypeUtility.TypeConstructor<__Il2CppFullySharedGenericType>.Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object Unity.Properties.TypeUtility.ITypeConstructor.Instantiate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86278A8 Offset: 0x86278A8 VA: 0x86278A8
	|-TypeUtility.TypeConstructor<Bounds>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x86294F0 Offset: 0x86294F0 VA: 0x86294F0
	|-TypeUtility.TypeConstructor<BoundsInt>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x862A200 Offset: 0x862A200 VA: 0x862A200
	|-TypeUtility.TypeConstructor<Color>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x862AF04 Offset: 0x862AF04 VA: 0x862AF04
	|-TypeUtility.TypeConstructor<object>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x862BBDC Offset: 0x862BBDC VA: 0x862BBDC
	|-TypeUtility.TypeConstructor<Rect>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x862C8D8 Offset: 0x862C8D8 VA: 0x862C8D8
	|-TypeUtility.TypeConstructor<RectInt>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x862D5CC Offset: 0x862D5CC VA: 0x862D5CC
	|-TypeUtility.TypeConstructor<Vector2>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x862E2BC Offset: 0x862E2BC VA: 0x862E2BC
	|-TypeUtility.TypeConstructor<Vector2Int>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x862EFB8 Offset: 0x862EFB8 VA: 0x862EFB8
	|-TypeUtility.TypeConstructor<Vector3>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x862FCB0 Offset: 0x862FCB0 VA: 0x862FCB0
	|-TypeUtility.TypeConstructor<Vector3Int>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x86309B4 Offset: 0x86309B4 VA: 0x86309B4
	|-TypeUtility.TypeConstructor<Vector4>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	|
	|-RVA: 0x8631AAC Offset: 0x8631AAC VA: 0x8631AAC
	|-TypeUtility.TypeConstructor<__Il2CppFullySharedGenericType>.Unity.Properties.TypeUtility.ITypeConstructor.Instantiate
	*/
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private class NonConstructable : TypeUtility.ITypeConstructor // TypeDefIndex: 44117
{

	// Properties
	private bool Unity.Properties.TypeUtility.ITypeConstructor.CanBeInstantiated { get; }

	// Methods

	// RVA: 0x8E298C4 Offset: 0x8E298C4 VA: 0x8E298C4 Slot: 4
	private bool Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated() { }

	// RVA: 0x8E298CC Offset: 0x8E298CC VA: 0x8E298CC Slot: 5
	public object Instantiate() { }

	// RVA: 0x8E293F0 Offset: 0x8E293F0 VA: 0x8E293F0
	public void .ctor() { }
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private struct Cache<T> // TypeDefIndex: 44118
{

	// Fields
	public static TypeUtility.ITypeConstructor<T> TypeConstructor; // 0x0
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private class TypeConstructorVisitor : ITypeVisitor // TypeDefIndex: 44119
{

	// Fields
	public TypeUtility.ITypeConstructor TypeConstructor; // 0x10

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public void Visit<TContainer>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A02578 Offset: 0x7A02578 VA: 0x7A02578
	|-TypeUtility.TypeConstructorVisitor.Visit<Bounds>
	|
	|-RVA: 0x7A02620 Offset: 0x7A02620 VA: 0x7A02620
	|-TypeUtility.TypeConstructorVisitor.Visit<BoundsInt>
	|
	|-RVA: 0x7A026C8 Offset: 0x7A026C8 VA: 0x7A026C8
	|-TypeUtility.TypeConstructorVisitor.Visit<Color>
	|
	|-RVA: 0x7A02770 Offset: 0x7A02770 VA: 0x7A02770
	|-TypeUtility.TypeConstructorVisitor.Visit<object>
	|
	|-RVA: 0x7A02818 Offset: 0x7A02818 VA: 0x7A02818
	|-TypeUtility.TypeConstructorVisitor.Visit<Rect>
	|
	|-RVA: 0x7A028C0 Offset: 0x7A028C0 VA: 0x7A028C0
	|-TypeUtility.TypeConstructorVisitor.Visit<RectInt>
	|
	|-RVA: 0x7A02968 Offset: 0x7A02968 VA: 0x7A02968
	|-TypeUtility.TypeConstructorVisitor.Visit<Vector2>
	|
	|-RVA: 0x7A02A10 Offset: 0x7A02A10 VA: 0x7A02A10
	|-TypeUtility.TypeConstructorVisitor.Visit<Vector2Int>
	|
	|-RVA: 0x7A02AB8 Offset: 0x7A02AB8 VA: 0x7A02AB8
	|-TypeUtility.TypeConstructorVisitor.Visit<Vector3>
	|
	|-RVA: 0x7A02B60 Offset: 0x7A02B60 VA: 0x7A02B60
	|-TypeUtility.TypeConstructorVisitor.Visit<Vector3Int>
	|
	|-RVA: 0x7A02C08 Offset: 0x7A02C08 VA: 0x7A02C08
	|-TypeUtility.TypeConstructorVisitor.Visit<Vector4>
	|
	|-RVA: 0x7A02CB0 Offset: 0x7A02CB0 VA: 0x7A02CB0
	|-TypeUtility.TypeConstructorVisitor.Visit<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8E293E8 Offset: 0x8E293E8 VA: 0x8E293E8
	public void .ctor() { }
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 44120
{

	// Fields
	public static readonly TypeUtility.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8E29920 Offset: 0x8E29920 VA: 0x8E29920
	private static void .cctor() { }

	// RVA: 0x8E29984 Offset: 0x8E29984 VA: 0x8E29984
	public void .ctor() { }

	// RVA: 0x8E2998C Offset: 0x8E2998C VA: 0x8E2998C
	internal StringBuilder <.cctor>b__11_0() { }

	// RVA: 0x8E299E4 Offset: 0x8E299E4 VA: 0x8E299E4
	internal void <.cctor>b__11_1(StringBuilder sb) { }

	// RVA: 0x8E29A00 Offset: 0x8E29A00 VA: 0x8E29A00
	internal string <.cctor>b__11_2() { }
}
