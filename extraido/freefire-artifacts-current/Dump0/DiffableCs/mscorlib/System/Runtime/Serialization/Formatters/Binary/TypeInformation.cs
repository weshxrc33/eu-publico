// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class TypeInformation // TypeDefIndex: 40811
{

	// Fields
	private string fullTypeName; // 0x10
	private string assemblyString; // 0x18
	private bool hasTypeForwardedFrom; // 0x20

	// Properties
	internal string FullTypeName { get; }
	internal string AssemblyString { get; }
	internal bool HasTypeForwardedFrom { get; }

	// Methods

	// RVA: 0x8A48EA4 Offset: 0x8A48EA4 VA: 0x8A48EA4
	internal string get_FullTypeName() { }

	// RVA: 0x8A48EAC Offset: 0x8A48EAC VA: 0x8A48EAC
	internal string get_AssemblyString() { }

	// RVA: 0x8A48EB4 Offset: 0x8A48EB4 VA: 0x8A48EB4
	internal bool get_HasTypeForwardedFrom() { }

	// RVA: 0x8A43D44 Offset: 0x8A43D44 VA: 0x8A43D44
	internal void .ctor(string fullTypeName, string assemblyString, bool hasTypeForwardedFrom) { }
}
