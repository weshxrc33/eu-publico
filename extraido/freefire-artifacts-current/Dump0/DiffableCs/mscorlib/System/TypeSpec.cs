// Dll : mscorlib.dll
// Namespace: System
internal class TypeSpec // TypeDefIndex: 40224
{

	// Fields
	private TypeIdentifier name; // 0x10
	private string assembly_name; // 0x18
	private List<TypeIdentifier> nested; // 0x20
	private List<TypeSpec> generic_params; // 0x28
	private List<ModifierSpec> modifier_spec; // 0x30
	private bool is_byref; // 0x38
	private string display_fullname; // 0x40

	// Properties
	internal bool HasModifiers { get; }
	internal string DisplayFullName { get; }

	// Methods

	// RVA: 0x8BD86F0 Offset: 0x8BD86F0 VA: 0x8BD86F0
	internal bool get_HasModifiers() { }

	// RVA: 0x8BD8700 Offset: 0x8BD8700 VA: 0x8BD8700
	private string GetDisplayFullName(TypeSpec.DisplayNameFormat flags) { }

	// RVA: 0x8BD8D6C Offset: 0x8BD8D6C VA: 0x8BD8D6C
	private StringBuilder GetModifierString(StringBuilder sb) { }

	// RVA: 0x8BD8D14 Offset: 0x8BD8D14 VA: 0x8BD8D14
	internal string get_DisplayFullName() { }

	// RVA: 0x8BD8F9C Offset: 0x8BD8F9C VA: 0x8BD8F9C
	internal static TypeSpec Parse(string typeName) { }

	// RVA: 0x8BD8218 Offset: 0x8BD8218 VA: 0x8BD8218
	internal static string UnescapeInternalName(string displayName) { }

	// RVA: 0x8BD9E8C Offset: 0x8BD9E8C VA: 0x8BD9E8C
	internal Type Resolve(Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError, bool ignoreCase, ref StackCrawlMark stackMark) { }

	// RVA: 0x8BDA94C Offset: 0x8BDA94C VA: 0x8BDA94C
	private void AddName(string type_name) { }

	// RVA: 0x8BDABE8 Offset: 0x8BDABE8 VA: 0x8BDABE8
	private void AddModifier(ModifierSpec md) { }

	// RVA: 0x8BDAD08 Offset: 0x8BDAD08 VA: 0x8BDAD08
	private static void SkipSpace(string name, ref int pos) { }

	// RVA: 0x8BDADC4 Offset: 0x8BDADC4 VA: 0x8BDADC4
	private static void BoundCheck(int idx, string s) { }

	// RVA: 0x8BDAB64 Offset: 0x8BDAB64 VA: 0x8BDAB64
	private static TypeIdentifier ParsedTypeIdentifier(string displayName) { }

	// RVA: 0x8BD908C Offset: 0x8BD908C VA: 0x8BD908C
	private static TypeSpec Parse(string name, ref int p, bool is_recurse, bool allow_aqn) { }

	// RVA: 0x8BDAE4C Offset: 0x8BDAE4C VA: 0x8BDAE4C
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Flags]
internal enum DisplayNameFormat // TypeDefIndex: 40223
{

	// Fields
	public int value__; // 0x0
	public const TypeSpec.DisplayNameFormat Default = 0;
	public const TypeSpec.DisplayNameFormat WANT_ASSEMBLY = 1;
	public const TypeSpec.DisplayNameFormat NO_MODIFIERS = 2;
}
