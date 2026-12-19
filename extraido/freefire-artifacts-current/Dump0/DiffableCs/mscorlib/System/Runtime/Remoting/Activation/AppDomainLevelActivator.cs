// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Activation
internal class AppDomainLevelActivator : IActivator // TypeDefIndex: 40659
{

	// Fields
	private string _activationUrl; // 0x10
	private IActivator _next; // 0x18

	// Properties
	public IActivator NextActivator { get; }

	// Methods

	// RVA: 0x8A1B21C Offset: 0x8A1B21C VA: 0x8A1B21C
	public void .ctor(string activationUrl, IActivator next) { }

	// RVA: 0x8A1B8B0 Offset: 0x8A1B8B0 VA: 0x8A1B8B0 Slot: 4
	public IActivator get_NextActivator() { }

	// RVA: 0x8A1B8B8 Offset: 0x8A1B8B8 VA: 0x8A1B8B8 Slot: 5
	public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall) { }
}
