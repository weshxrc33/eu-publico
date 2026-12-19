// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Activation
[Serializable]
internal class ContextLevelActivator : IActivator // TypeDefIndex: 40661
{

	// Fields
	private IActivator m_NextActivator; // 0x10

	// Properties
	public IActivator NextActivator { get; }

	// Methods

	// RVA: 0x8A1B26C Offset: 0x8A1B26C VA: 0x8A1B26C
	public void .ctor(IActivator next) { }

	// RVA: 0x8A1BF70 Offset: 0x8A1BF70 VA: 0x8A1BF70 Slot: 4
	public IActivator get_NextActivator() { }

	// RVA: 0x8A1BF78 Offset: 0x8A1BF78 VA: 0x8A1BF78 Slot: 5
	public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall) { }
}
