// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties
[IsReadOnly]
internal struct FieldMember : IMemberInfo // TypeDefIndex: 44083
{

	// Fields
	internal readonly FieldInfo m_FieldInfo; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; // 0x8

	// Properties
	public string Name { get; }
	public bool IsReadOnly { get; }
	public Type ValueType { get; }

	// Methods

	// RVA: 0x8E276C4 Offset: 0x8E276C4 VA: 0x8E276C4
	public void .ctor(FieldInfo fieldInfo) { }

	[CompilerGenerated]
	// RVA: 0x8E27840 Offset: 0x8E27840 VA: 0x8E27840 Slot: 4
	public string get_Name() { }

	// RVA: 0x8E27850 Offset: 0x8E27850 VA: 0x8E27850 Slot: 5
	public bool get_IsReadOnly() { }

	// RVA: 0x8E27888 Offset: 0x8E27888 VA: 0x8E27888 Slot: 6
	public Type get_ValueType() { }

	// RVA: 0x8E27900 Offset: 0x8E27900 VA: 0x8E27900 Slot: 7
	public IEnumerable<Attribute> GetCustomAttributes() { }
}
