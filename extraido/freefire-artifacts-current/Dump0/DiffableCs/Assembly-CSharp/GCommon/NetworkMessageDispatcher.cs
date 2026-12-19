// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class NetworkMessageDispatcher // TypeDefIndex: 39097
{

	// Fields
	private bool m_isTcpDispatcher; // 0x10
	private Dictionary<uint, NetworkMessageHandlerPair> m_FrameEndHandlers; // 0x18
	private Dictionary<uint, NetworkMessageHandlerPair> m_Handlers; // 0x20
	private Dictionary<uint, string> m_InvokeExceptionCmds; // 0x28
	private bool m_EnableSimpleInvokeExceptionInfo; // 0x30
	private object[] m_Param; // 0x38

	// Properties
	public bool EnableSimpleInvokeExceptionInfo { set; }

	// Methods

	// RVA: 0x71D9AB0 Offset: 0x71D9AB0 VA: 0x71D9AB0
	public void .ctor(bool isTcpDispatcher = true) { }

	// RVA: 0x71E48DC Offset: 0x71E48DC VA: 0x71E48DC
	public void set_EnableSimpleInvokeExceptionInfo(bool value) { }

	// RVA: -1 Offset: -1
	public void RegisterHandler<T>(uint cmd, NetworkMessageDispatcher.NetworkMessageHandler<T> handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7971A74 Offset: 0x7971A74 VA: 0x7971A74
	|-NetworkMessageDispatcher.RegisterHandler<object>
	|
	|-RVA: 0x7971C70 Offset: 0x7971C70 VA: 0x7971C70
	|-NetworkMessageDispatcher.RegisterHandler<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x71D9844 Offset: 0x71D9844 VA: 0x71D9844
	public void RegisterFrameEndHandler(uint cmd, NetworkMessageDispatcher.NetworkMessageDelayHandler handler) { }

	// RVA: -1 Offset: -1
	public void UnregisterHandler<T>(uint cmd, NetworkMessageDispatcher.NetworkMessageHandler<T> handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7971E6C Offset: 0x7971E6C VA: 0x7971E6C
	|-NetworkMessageDispatcher.UnregisterHandler<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x71E48E4 Offset: 0x71E48E4 VA: 0x71E48E4
	public void Clear() { }

	// RVA: 0x71E36FC Offset: 0x71E36FC VA: 0x71E36FC
	public Type GetCmdType(uint cmd) { }

	// RVA: 0x71E38A0 Offset: 0x71E38A0 VA: 0x71E38A0
	public void Invoke(uint cmd, object msg) { }

	// RVA: 0x71E49F4 Offset: 0x71E49F4 VA: 0x71E49F4
	public void InvokeAtFrameEnd(HashSet<uint> cmds) { }

	// RVA: 0x71E4EB8 Offset: 0x71E4EB8 VA: 0x71E4EB8
	public bool IsCmdInvokeAtFrameEnd(uint cmd) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class NetworkMessageHandler<T> : MulticastDelegate // TypeDefIndex: 39095
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844C650 Offset: 0x844C650 VA: 0x844C650
	|-NetworkMessageDispatcher.NetworkMessageHandler<object>..ctor
	|
	|-RVA: 0x844CBAC Offset: 0x844CBAC VA: 0x844CBAC
	|-NetworkMessageDispatcher.NetworkMessageHandler<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(T arg);
	/* GenericInstMethod :
	|
	|-RVA: 0x844C774 Offset: 0x844C774 VA: 0x844C774
	|-NetworkMessageDispatcher.NetworkMessageHandler<object>.Invoke
	|
	|-RVA: 0x844CCC0 Offset: 0x844CCC0 VA: 0x844CCC0
	|-NetworkMessageDispatcher.NetworkMessageHandler<__Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(T arg, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x844C788 Offset: 0x844C788 VA: 0x844C788
	|-NetworkMessageDispatcher.NetworkMessageHandler<object>.BeginInvoke
	|
	|-RVA: 0x844CCD4 Offset: 0x844CCD4 VA: 0x844CCD4
	|-NetworkMessageDispatcher.NetworkMessageHandler<__Il2CppFullySharedGenericType>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x844C7D8 Offset: 0x844C7D8 VA: 0x844C7D8
	|-NetworkMessageDispatcher.NetworkMessageHandler<object>.EndInvoke
	|
	|-RVA: 0x844CD88 Offset: 0x844CD88 VA: 0x844CD88
	|-NetworkMessageDispatcher.NetworkMessageHandler<__Il2CppFullySharedGenericType>.EndInvoke
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class NetworkMessageDelayHandler : MulticastDelegate // TypeDefIndex: 39096
{

	// Methods

	// RVA: 0x71E4F74 Offset: 0x71E4F74 VA: 0x71E4F74
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x71E5014 Offset: 0x71E5014 VA: 0x71E5014 Slot: 13
	public virtual void Invoke();

	// RVA: 0x71E5028 Offset: 0x71E5028 VA: 0x71E5028 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x71E5080 Offset: 0x71E5080 VA: 0x71E5080 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
