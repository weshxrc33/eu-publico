// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[ComVisible(true)]
public class RemotingSurrogateSelector : ISurrogateSelector // TypeDefIndex: 40714
{

	// Fields
	private static Type s_cachedTypeObjRef; // 0x0
	private static ObjRefSurrogate _objRefSurrogate; // 0x8
	private static RemotingSurrogate _objRemotingSurrogate; // 0x10
	private ISurrogateSelector _next; // 0x10

	// Methods

	// RVA: 0x8A1AC1C Offset: 0x8A1AC1C VA: 0x8A1AC1C
	public void .ctor() { }

	// RVA: 0x8A2BB2C Offset: 0x8A2BB2C VA: 0x8A2BB2C Slot: 5
	public virtual ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector ssout) { }

	// RVA: 0x8A2BD3C Offset: 0x8A2BD3C VA: 0x8A2BD3C
	private static void .cctor() { }
}
