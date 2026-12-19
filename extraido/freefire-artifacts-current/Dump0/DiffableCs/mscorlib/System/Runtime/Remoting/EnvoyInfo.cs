// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[Serializable]
internal class EnvoyInfo : IEnvoyInfo // TypeDefIndex: 40585
{

	// Fields
	private IMessageSink envoySinks; // 0x10

	// Properties
	public IMessageSink EnvoySinks { get; }

	// Methods

	// RVA: 0x89F73B4 Offset: 0x89F73B4 VA: 0x89F73B4
	public void .ctor(IMessageSink sinks) { }

	// RVA: 0x89F73E8 Offset: 0x89F73E8 VA: 0x89F73E8 Slot: 4
	public IMessageSink get_EnvoySinks() { }
}
