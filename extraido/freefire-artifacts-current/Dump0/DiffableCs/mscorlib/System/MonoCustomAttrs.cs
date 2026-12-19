// Dll : mscorlib.dll
// Namespace: System
internal static class MonoCustomAttrs // TypeDefIndex: 40195
{

	// Fields
	private static Assembly corlib; // 0x0
	[ThreadStatic]
	private static Dictionary<Type, AttributeUsageAttribute> usage_cache; // 0x0
	private static readonly AttributeUsageAttribute DefaultAttributeUsage; // 0x8

	// Methods

	// RVA: 0x8BC92C0 Offset: 0x8BC92C0 VA: 0x8BC92C0
	private static bool IsUserCattrProvider(object obj) { }

	// RVA: 0x8BC94F0 Offset: 0x8BC94F0 VA: 0x8BC94F0
	internal static Attribute[] GetCustomAttributesInternal(ICustomAttributeProvider obj, Type attributeType, bool pseudoAttrs) { }

	// RVA: 0x8BC94F4 Offset: 0x8BC94F4 VA: 0x8BC94F4
	internal static object[] GetPseudoCustomAttributes(ICustomAttributeProvider obj, Type attributeType) { }

	// RVA: 0x8BC984C Offset: 0x8BC984C VA: 0x8BC984C
	private static object[] GetPseudoCustomAttributes(Type type) { }

	// RVA: 0x8BC99E0 Offset: 0x8BC99E0 VA: 0x8BC99E0
	internal static object[] GetCustomAttributesBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly) { }

	// RVA: 0x8BC9BF4 Offset: 0x8BC9BF4 VA: 0x8BC9BF4
	internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	// RVA: 0x8BCAE20 Offset: 0x8BCAE20 VA: 0x8BCAE20
	internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, bool inherit) { }

	// RVA: 0x8BCAFA8 Offset: 0x8BCAFA8 VA: 0x8BCAFA8
	private static CustomAttributeData[] GetCustomAttributesDataInternal(ICustomAttributeProvider obj) { }

	// RVA: 0x8BCAFAC Offset: 0x8BCAFAC VA: 0x8BCAFAC
	internal static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj, bool inherit = false) { }

	// RVA: 0x8BCB2B8 Offset: 0x8BCB2B8 VA: 0x8BCB2B8
	internal static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	// RVA: 0x8BCB0E8 Offset: 0x8BCB0E8 VA: 0x8BCB0E8
	internal static IList<CustomAttributeData> GetCustomAttributesDataBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly) { }

	// RVA: 0x8BCC7A8 Offset: 0x8BCC7A8 VA: 0x8BCC7A8
	internal static CustomAttributeData[] GetPseudoCustomAttributesData(ICustomAttributeProvider obj, Type attributeType) { }

	// RVA: 0x8BCCB08 Offset: 0x8BCCB08 VA: 0x8BCCB08
	private static CustomAttributeData[] GetPseudoCustomAttributesData(Type type) { }

	// RVA: 0x8BCCD60 Offset: 0x8BCCD60 VA: 0x8BCCD60
	internal static bool IsDefined(ICustomAttributeProvider obj, Type attributeType, bool inherit) { }

	// RVA: 0x8BCD05C Offset: 0x8BCD05C VA: 0x8BCD05C
	internal static bool IsDefinedInternal(ICustomAttributeProvider obj, Type AttributeType) { }

	// RVA: 0x8BCD060 Offset: 0x8BCD060 VA: 0x8BCD060
	private static PropertyInfo GetBasePropertyDefinition(RuntimePropertyInfo property) { }

	// RVA: 0x8BCD3E8 Offset: 0x8BCD3E8 VA: 0x8BCD3E8
	private static EventInfo GetBaseEventDefinition(RuntimeEventInfo evt) { }

	// RVA: 0x8BCA864 Offset: 0x8BCA864 VA: 0x8BCA864
	private static ICustomAttributeProvider GetBase(ICustomAttributeProvider obj) { }

	// RVA: 0x8BCD644 Offset: 0x8BCD644 VA: 0x8BCD644
	private static AttributeUsageAttribute RetrieveAttributeUsageNoCache(Type attributeType) { }

	// RVA: 0x8BCAC38 Offset: 0x8BCAC38 VA: 0x8BCAC38
	private static AttributeUsageAttribute RetrieveAttributeUsage(Type attributeType) { }

	// RVA: 0x8BCD8BC Offset: 0x8BCD8BC VA: 0x8BCD8BC
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class AttributeInfo // TypeDefIndex: 40194
{

	// Fields
	private AttributeUsageAttribute _usage; // 0x10
	private int _inheritanceLevel; // 0x18

	// Properties
	public AttributeUsageAttribute Usage { get; }
	public int InheritanceLevel { get; }

	// Methods

	// RVA: 0x8BCADF0 Offset: 0x8BCADF0 VA: 0x8BCADF0
	public void .ctor(AttributeUsageAttribute usage, int inheritanceLevel) { }

	// RVA: 0x8BCD940 Offset: 0x8BCD940 VA: 0x8BCD940
	public AttributeUsageAttribute get_Usage() { }

	// RVA: 0x8BCD948 Offset: 0x8BCD948 VA: 0x8BCD948
	public int get_InheritanceLevel() { }
}
