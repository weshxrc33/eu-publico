// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Activation
internal class RemoteActivator : MarshalByRefObject, IActivator // TypeDefIndex: 40666
{

	// Properties
	public IActivator NextActivator { get; }

	// Methods

	// RVA: 0x8A1C7AC Offset: 0x8A1C7AC VA: 0x8A1C7AC Slot: 7
	public IConstructionReturnMessage Activate(IConstructionCallMessage msg) { }

	// RVA: 0x8A1CCA4 Offset: 0x8A1CCA4 VA: 0x8A1CCA4 Slot: 6
	public IActivator get_NextActivator() { }
}
