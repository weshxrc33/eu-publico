// Dll : mscorlib.dll
// Namespace: System
[ClassInterface]
[ComDefaultInterface()]
public sealed class Activator // TypeDefIndex: 40134
{

	// Methods

	// RVA: 0x8B9F24C Offset: 0x8B9F24C VA: 0x8B9F24C
	public static object CreateInstance(Type type, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture) { }

	// RVA: 0x8B9F254 Offset: 0x8B9F254 VA: 0x8B9F254
	public static object CreateInstance(Type type, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes) { }

	// RVA: 0x8B9FEB4 Offset: 0x8B9FEB4 VA: 0x8B9FEB4
	public static object CreateInstance(Type type, object[] args) { }

	// RVA: 0x8B9FECC Offset: 0x8B9FECC VA: 0x8B9FECC
	public static object CreateInstance(Type type, object[] args, object[] activationAttributes) { }

	// RVA: 0x8B9FEE4 Offset: 0x8B9FEE4 VA: 0x8B9FEE4
	public static object CreateInstance(Type type) { }

	// RVA: 0x8B9FEF0 Offset: 0x8B9FEF0 VA: 0x8B9FEF0
	public static object CreateInstance(Type type, bool nonPublic) { }

	// RVA: 0x8B9FEF8 Offset: 0x8B9FEF8 VA: 0x8B9FEF8
	internal static object CreateInstance(Type type, bool nonPublic, bool wrapExceptions) { }

	// RVA: -1 Offset: -1
	public static T CreateInstance<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7860D88 Offset: 0x7860D88 VA: 0x7860D88
	|-Activator.CreateInstance<Bounds>
	|
	|-RVA: 0x7860F94 Offset: 0x7860F94 VA: 0x7860F94
	|-Activator.CreateInstance<BoundsInt>
	|
	|-RVA: 0x78611A0 Offset: 0x78611A0 VA: 0x78611A0
	|-Activator.CreateInstance<Color>
	|
	|-RVA: 0x78613A0 Offset: 0x78613A0 VA: 0x78613A0
	|-Activator.CreateInstance<object>
	|
	|-RVA: 0x78615AC Offset: 0x78615AC VA: 0x78615AC
	|-Activator.CreateInstance<Rect>
	|
	|-RVA: 0x78617AC Offset: 0x78617AC VA: 0x78617AC
	|-Activator.CreateInstance<RectInt>
	|
	|-RVA: 0x78619AC Offset: 0x78619AC VA: 0x78619AC
	|-Activator.CreateInstance<Vector2>
	|
	|-RVA: 0x7861BA8 Offset: 0x7861BA8 VA: 0x7861BA8
	|-Activator.CreateInstance<Vector2Int>
	|
	|-RVA: 0x7861DA4 Offset: 0x7861DA4 VA: 0x7861DA4
	|-Activator.CreateInstance<Vector3>
	|
	|-RVA: 0x7861FA4 Offset: 0x7861FA4 VA: 0x7861FA4
	|-Activator.CreateInstance<Vector3Int>
	|
	|-RVA: 0x78621A8 Offset: 0x78621A8 VA: 0x78621A8
	|-Activator.CreateInstance<Vector4>
	|
	|-RVA: 0x78623A8 Offset: 0x78623A8 VA: 0x78623A8
	|-Activator.CreateInstance<__Il2CppFullySharedGenericType>
	*/
}
