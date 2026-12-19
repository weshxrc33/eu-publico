// Dll : mscorlib.dll
// Namespace: System
[Serializable]
internal class DefaultBinder : Binder // TypeDefIndex: 40142
{

	// Fields
	private static DefaultBinder.Primitives[] _primitiveConversions; // 0x0

	// Methods

	// RVA: 0x8BA3DEC Offset: 0x8BA3DEC VA: 0x8BA3DEC Slot: 5
	public override MethodBase BindToMethod(BindingFlags bindingAttr, MethodBase[] match, ref object[] args, ParameterModifier[] modifiers, CultureInfo cultureInfo, string[] names, out object state) { }

	// RVA: 0x8BA6D88 Offset: 0x8BA6D88 VA: 0x8BA6D88 Slot: 4
	public override FieldInfo BindToField(BindingFlags bindingAttr, FieldInfo[] match, object value, CultureInfo cultureInfo) { }

	// RVA: 0x8BA74AC Offset: 0x8BA74AC VA: 0x8BA74AC Slot: 9
	public override PropertyInfo SelectProperty(BindingFlags bindingAttr, PropertyInfo[] match, Type returnType, Type[] indexes, ParameterModifier[] modifiers) { }

	// RVA: 0x8BA8F80 Offset: 0x8BA8F80 VA: 0x8BA8F80 Slot: 6
	public override object ChangeType(object value, Type type, CultureInfo cultureInfo) { }

	// RVA: 0x8BA8FDC Offset: 0x8BA8FDC VA: 0x8BA8FDC Slot: 7
	public override void ReorderArgumentArray(ref object[] args, object state) { }

	// RVA: 0x8BA9320 Offset: 0x8BA9320 VA: 0x8BA9320
	public static MethodBase ExactBinding(MethodBase[] match, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8BA9818 Offset: 0x8BA9818 VA: 0x8BA9818
	public static PropertyInfo ExactPropertyBinding(PropertyInfo[] match, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8BA8850 Offset: 0x8BA8850 VA: 0x8BA8850
	private static int FindMostSpecific(ParameterInfo[] p1, int[] paramOrder1, Type paramArrayType1, ParameterInfo[] p2, int[] paramOrder2, Type paramArrayType2, Type[] types, object[] args) { }

	// RVA: 0x8BA83B0 Offset: 0x8BA83B0 VA: 0x8BA83B0
	private static int FindMostSpecificType(Type c1, Type c2, Type t) { }

	// RVA: 0x8BA6AE8 Offset: 0x8BA6AE8 VA: 0x8BA6AE8
	private static int FindMostSpecificMethod(MethodBase m1, int[] paramOrder1, Type paramArrayType1, MethodBase m2, int[] paramOrder2, Type paramArrayType2, Type[] types, object[] args) { }

	// RVA: 0x8BA7294 Offset: 0x8BA7294 VA: 0x8BA7294
	private static int FindMostSpecificField(FieldInfo cur1, FieldInfo cur2) { }

	// RVA: 0x8BA8D68 Offset: 0x8BA8D68 VA: 0x8BA8D68
	private static int FindMostSpecificProperty(PropertyInfo cur1, PropertyInfo cur2) { }

	// RVA: 0x8BA9B70 Offset: 0x8BA9B70 VA: 0x8BA9B70
	internal static bool CompareMethodSigAndName(MethodBase m1, MethodBase m2) { }

	// RVA: 0x8BA9D04 Offset: 0x8BA9D04 VA: 0x8BA9D04
	internal static int GetHierarchyDepth(Type t) { }

	// RVA: 0x8BA9630 Offset: 0x8BA9630 VA: 0x8BA9630
	internal static MethodBase FindMostDerivedNewSlotMeth(MethodBase[] match, int cMatches) { }

	// RVA: 0x8BA6964 Offset: 0x8BA6964 VA: 0x8BA6964
	private static void ReorderParams(int[] paramOrder, object[] vars) { }

	// RVA: 0x8BA6470 Offset: 0x8BA6470 VA: 0x8BA6470
	private static bool CreateParamOrder(int[] paramOrder, ParameterInfo[] pars, string[] names) { }

	// RVA: 0x8BA80E4 Offset: 0x8BA80E4 VA: 0x8BA80E4
	private static bool CanConvertPrimitive(RuntimeType source, RuntimeType target) { }

	// RVA: 0x8BA67E0 Offset: 0x8BA67E0 VA: 0x8BA67E0
	private static bool CanConvertPrimitiveObjectToType(object source, RuntimeType type) { }

	// RVA: 0x8BA9DB0 Offset: 0x8BA9DB0 VA: 0x8BA9DB0
	internal static bool CompareMethodSig(MethodBase m1, MethodBase m2) { }

	// RVA: 0x8BA9F44 Offset: 0x8BA9F44 VA: 0x8BA9F44 Slot: 8
	public sealed override MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x8BAA824 Offset: 0x8BAA824 VA: 0x8BAA824
	private static bool CanChangePrimitive(Type source, Type target) { }

	// RVA: 0x8BAA8B0 Offset: 0x8BAA8B0 VA: 0x8BAA8B0
	private static bool CanPrimitiveWiden(Type source, Type target) { }

	// RVA: 0x8BAA9B8 Offset: 0x8BAA9B8 VA: 0x8BAA9B8
	public void .ctor() { }

	// RVA: 0x8BAA9C0 Offset: 0x8BAA9C0 VA: 0x8BAA9C0
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class BinderState // TypeDefIndex: 40139
{

	// Fields
	internal int[] m_argsMap; // 0x10
	internal int m_originalSize; // 0x18
	internal bool m_isParamArray; // 0x1C

	// Methods

	// RVA: 0x8BA6914 Offset: 0x8BA6914 VA: 0x8BA6914
	internal void .ctor(int[] argsMap, int originalSize, bool isParamArray) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Flags]
private enum Primitives // TypeDefIndex: 40140
{

	// Fields
	public int value__; // 0x0
	public const DefaultBinder.Primitives Boolean = 8;
	public const DefaultBinder.Primitives Char = 16;
	public const DefaultBinder.Primitives SByte = 32;
	public const DefaultBinder.Primitives Byte = 64;
	public const DefaultBinder.Primitives Int16 = 128;
	public const DefaultBinder.Primitives UInt16 = 256;
	public const DefaultBinder.Primitives Int32 = 512;
	public const DefaultBinder.Primitives UInt32 = 1024;
	public const DefaultBinder.Primitives Int64 = 2048;
	public const DefaultBinder.Primitives UInt64 = 4096;
	public const DefaultBinder.Primitives Single = 8192;
	public const DefaultBinder.Primitives Double = 16384;
	public const DefaultBinder.Primitives Decimal = 32768;
	public const DefaultBinder.Primitives DateTime = 65536;
	public const DefaultBinder.Primitives String = 262144;
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40141
{

	// Fields
	public static readonly DefaultBinder.<>c <>9; // 0x0
	public static Predicate<Type> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x8BAAA5C Offset: 0x8BAAA5C VA: 0x8BAAA5C
	private static void .cctor() { }

	// RVA: 0x8BAAAC0 Offset: 0x8BAAAC0 VA: 0x8BAAAC0
	public void .ctor() { }

	// RVA: 0x8BAAAC8 Offset: 0x8BAAAC8 VA: 0x8BAAAC8
	internal bool <SelectProperty>b__2_0(Type t) { }
}
