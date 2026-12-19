// Dll : mscorlib.dll
// Namespace: System
internal class TypeNames // TypeDefIndex: 40217
{
}

// Dll : mscorlib.dll
// Namespace: 
internal abstract class ATypeName : TypeName, IEquatable<TypeName> // TypeDefIndex: 40216
{

	// Properties
	public abstract string DisplayName { get; }

	// Methods

	//  Slot: 6
	public abstract string get_DisplayName();

	// RVA: 0x8BD7F2C Offset: 0x8BD7F2C VA: 0x8BD7F2C Slot: 5
	public bool Equals(TypeName other) { }

	// RVA: 0x8BD8020 Offset: 0x8BD8020 VA: 0x8BD8020 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BD8078 Offset: 0x8BD8078 VA: 0x8BD8078 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8BD80DC Offset: 0x8BD80DC VA: 0x8BD80DC
	protected void .ctor() { }
}
