// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal class IllogicalCallContext // TypeDefIndex: 40673
{

	// Fields
	private Hashtable m_Datastore; // 0x10
	private object m_HostContext; // 0x18

	// Properties
	private Hashtable Datastore { get; }
	internal object HostContext { get; set; }
	internal bool HasUserData { get; }

	// Methods

	// RVA: 0x8A1D3F0 Offset: 0x8A1D3F0 VA: 0x8A1D3F0
	private Hashtable get_Datastore() { }

	// RVA: 0x8A1D478 Offset: 0x8A1D478 VA: 0x8A1D478
	internal object get_HostContext() { }

	// RVA: 0x8A1D480 Offset: 0x8A1D480 VA: 0x8A1D480
	internal void set_HostContext(object value) { }

	// RVA: 0x8A1D488 Offset: 0x8A1D488 VA: 0x8A1D488
	internal bool get_HasUserData() { }

	// RVA: 0x8A1D4DC Offset: 0x8A1D4DC VA: 0x8A1D4DC
	public IllogicalCallContext CreateCopy() { }

	// RVA: 0x8A1D820 Offset: 0x8A1D820 VA: 0x8A1D820
	public void .ctor() { }
}
