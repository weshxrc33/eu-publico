// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class NetworkClient // TypeDefIndex: 39066
{

	// Fields
	protected INetworkSession m_Session; // 0x10
	protected NetworkMessageDispatcher m_MessageDispatcher; // 0x18

	// Methods

	// RVA: 0x71D9488 Offset: 0x71D9488 VA: 0x71D9488
	public void SetEnableSimpleInvokeExceptionInfo(bool b) { }

	// RVA: 0x71D94A4 Offset: 0x71D94A4 VA: 0x71D94A4
	public bool Connect(string serverAddr, int port, string proxyAddr = "", int proxyPort = 0, bool connectProxy = false) { }

	// RVA: 0x71D9680 Offset: 0x71D9680 VA: 0x71D9680 Slot: 4
	public virtual void Close(bool isSendNotification = true) { }

	// RVA: 0x71D9750 Offset: 0x71D9750 VA: 0x71D9750
	public bool IsConnected() { }

	// RVA: -1 Offset: -1
	public void RegisterHandler<T>(uint cmd, NetworkMessageDispatcher.NetworkMessageHandler<T> handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79718B4 Offset: 0x79718B4 VA: 0x79718B4
	|-NetworkClient.RegisterHandler<object>
	|
	|-RVA: 0x7971924 Offset: 0x7971924 VA: 0x7971924
	|-NetworkClient.RegisterHandler<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void UnregisterHandler<T>(uint cmd, NetworkMessageDispatcher.NetworkMessageHandler<T> handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79719CC Offset: 0x79719CC VA: 0x79719CC
	|-NetworkClient.UnregisterHandler<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x71D982C Offset: 0x71D982C VA: 0x71D982C
	public void RegisterFrameEndHandler(uint cmd, NetworkMessageDispatcher.NetworkMessageDelayHandler handler) { }

	// RVA: 0x71D9A24 Offset: 0x71D9A24 VA: 0x71D9A24
	protected void RegisterSession(INetworkSession sess) { }

	// RVA: 0x71D9A38 Offset: 0x71D9A38 VA: 0x71D9A38
	public void .ctor() { }
}
