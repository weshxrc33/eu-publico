// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Contexts
internal class DynamicPropertyCollection // TypeDefIndex: 40629
{

	// Fields
	private ArrayList _properties; // 0x10

	// Properties
	public bool HasProperties { get; }

	// Methods

	// RVA: 0x8A11BCC Offset: 0x8A11BCC VA: 0x8A11BCC
	public bool get_HasProperties() { }

	// RVA: 0x8A11FC8 Offset: 0x8A11FC8 VA: 0x8A11FC8
	public bool RegisterDynamicProperty(IDynamicProperty prop) { }

	// RVA: 0x8A123C4 Offset: 0x8A123C4 VA: 0x8A123C4
	public bool UnregisterDynamicProperty(string name) { }

	// RVA: 0x8A1270C Offset: 0x8A1270C VA: 0x8A1270C
	public void NotifyMessage(bool start, IMessage msg, bool client_site, bool async) { }

	// RVA: 0x8A14D34 Offset: 0x8A14D34 VA: 0x8A14D34
	private int FindProperty(string name) { }

	// RVA: 0x8A12568 Offset: 0x8A12568 VA: 0x8A12568
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class DynamicPropertyReg // TypeDefIndex: 40628
{

	// Fields
	public IDynamicProperty Property; // 0x10
	public IDynamicMessageSink Sink; // 0x18

	// Methods

	// RVA: 0x8A14EC8 Offset: 0x8A14EC8 VA: 0x8A14EC8
	public void .ctor() { }
}
