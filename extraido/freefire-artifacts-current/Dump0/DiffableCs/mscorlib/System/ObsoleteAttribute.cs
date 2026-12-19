// Dll : mscorlib.dll
// Namespace: System
[Usage(horizontalAccuracy = )]
[Serializable]
public sealed class ObsoleteAttribute : Attribute // TypeDefIndex: 40046
{

	// Fields
	private string _message; // 0x10
	private bool _error; // 0x18

	// Properties
	public string Message { get; }

	// Methods

	// RVA: 0x8B76CB0 Offset: 0x8B76CB0 VA: 0x8B76CB0
	public void .ctor() { }

	// RVA: 0x8B76CE8 Offset: 0x8B76CE8 VA: 0x8B76CE8
	public void .ctor(string message) { }

	// RVA: 0x8B76D24 Offset: 0x8B76D24 VA: 0x8B76D24
	public void .ctor(string message, bool error) { }

	// RVA: 0x8B76D6C Offset: 0x8B76D6C VA: 0x8B76D6C
	public string get_Message() { }
}
