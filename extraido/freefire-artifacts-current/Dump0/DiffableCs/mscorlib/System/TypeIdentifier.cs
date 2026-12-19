// Dll : mscorlib.dll
// Namespace: System
internal interface TypeIdentifier : TypeName, IEquatable<TypeName> // TypeDefIndex: 40215
{

	// Properties
	public abstract string InternalName { get; }

	// Methods

	//  Slot: 0
	public abstract string get_InternalName();
}
