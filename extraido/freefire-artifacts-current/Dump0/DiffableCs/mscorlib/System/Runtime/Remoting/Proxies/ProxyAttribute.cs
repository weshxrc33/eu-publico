// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Proxies
[Usage]
[ComVisible(value__ = , )]
public class ProxyAttribute : Attribute, IContextAttribute // TypeDefIndex: 40615
{

	// Methods

	// RVA: 0x8A09B28 Offset: 0x8A09B28 VA: 0x8A09B28 Slot: 6
	public virtual MarshalByRefObject CreateInstance(Type serverType) { }

	// RVA: 0x8A09C98 Offset: 0x8A09C98 VA: 0x8A09C98 Slot: 7
	public virtual RealProxy CreateProxy(ObjRef objRef, Type serverType, object serverObject, Context serverContext) { }

	[ComVisible(true)]
	// RVA: 0x8A09D0C Offset: 0x8A09D0C VA: 0x8A09D0C Slot: 4
	public void GetPropertiesForNewContext(IConstructionCallMessage msg) { }

	[ComVisible(true)]
	// RVA: 0x8A09D10 Offset: 0x8A09D10 VA: 0x8A09D10 Slot: 5
	public bool IsContextOK(Context ctx, IConstructionCallMessage msg) { }
}
