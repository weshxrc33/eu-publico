// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties
[IsReadOnly]
internal struct PropertyMember : IMemberInfo // TypeDefIndex: 44084
{

	// Fields
	internal readonly PropertyInfo m_PropertyInfo; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private readonly string <Name>k__BackingField; // 0x8

	// Properties
	public string Name { get; }
	public bool IsReadOnly { get; }
	public Type ValueType { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E27954 Offset: 0x8E27954 VA: 0x8E27954 Slot: 4
	public string get_Name() { }

	// RVA: 0x8E27964 Offset: 0x8E27964 VA: 0x8E27964 Slot: 5
	public bool get_IsReadOnly() { }

	// RVA: 0x8E279EC Offset: 0x8E279EC VA: 0x8E279EC Slot: 6
	public Type get_ValueType() { }

	// RVA: 0x8E27A64 Offset: 0x8E27A64 VA: 0x8E27A64
	public void .ctor(PropertyInfo propertyInfo) { }

	// RVA: 0x8E27ADC Offset: 0x8E27ADC VA: 0x8E27ADC Slot: 7
	public IEnumerable<Attribute> GetCustomAttributes() { }
}
