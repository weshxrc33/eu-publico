// Dll : mscorlib.dll
// Namespace: System.Runtime
[Serializable]
public sealed class AmbiguousImplementationException : Exception // TypeDefIndex: 40579
{

	// Methods

	// RVA: 0x89F6DA4 Offset: 0x89F6DA4 VA: 0x89F6DA4
	public void .ctor() { }

	// RVA: 0x89F6E30 Offset: 0x89F6E30 VA: 0x89F6E30
	public void .ctor(string message) { }

	// RVA: 0x89F6EAC Offset: 0x89F6EAC VA: 0x89F6EAC
	private void .ctor(SerializationInfo info, StreamingContext context) { }
}
