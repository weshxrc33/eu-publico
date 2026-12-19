// Dll : mscorlib.dll
// Namespace: System
[Usage(Current = )]
[Serializable]
public sealed class AttributeUsageAttribute : Attribute // TypeDefIndex: 39954
{

	// Fields
	private AttributeTargets _attributeTarget; // 0x10
	private bool _allowMultiple; // 0x14
	private bool _inherited; // 0x15
	internal static AttributeUsageAttribute Default; // 0x0

	// Properties
	public bool AllowMultiple { get; set; }
	public bool Inherited { get; set; }

	// Methods

	// RVA: 0x8AD4C3C Offset: 0x8AD4C3C VA: 0x8AD4C3C
	public void .ctor(AttributeTargets validOn) { }

	// RVA: 0x8AD4C78 Offset: 0x8AD4C78 VA: 0x8AD4C78
	public bool get_AllowMultiple() { }

	// RVA: 0x8AD4C80 Offset: 0x8AD4C80 VA: 0x8AD4C80
	public void set_AllowMultiple(bool value) { }

	// RVA: 0x8AD4C88 Offset: 0x8AD4C88 VA: 0x8AD4C88
	public bool get_Inherited() { }

	// RVA: 0x8AD4C90 Offset: 0x8AD4C90 VA: 0x8AD4C90
	public void set_Inherited(bool value) { }

	// RVA: 0x8AD4C98 Offset: 0x8AD4C98 VA: 0x8AD4C98
	private static void .cctor() { }
}
