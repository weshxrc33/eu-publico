// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[ComVisible(true)]
public static class RemotingServices // TypeDefIndex: 40600
{

	// Fields
	private static Hashtable uri_hash; // 0x0
	private static BinaryFormatter _serializationFormatter; // 0x8
	private static BinaryFormatter _deserializationFormatter; // 0x10
	private static string app_id; // 0x18
	private static readonly object app_id_lock; // 0x20
	private static int next_id; // 0x28
	private static readonly MethodInfo FieldSetterMethod; // 0x30
	private static readonly MethodInfo FieldGetterMethod; // 0x38

	// Methods

	// RVA: 0x8A01A40 Offset: 0x8A01A40 VA: 0x8A01A40
	private static void .cctor() { }

	// RVA: 0x8A01DCC Offset: 0x8A01DCC VA: 0x8A01DCC
	internal static object InternalExecute(MethodBase method, object obj, object[] parameters, out object[] out_args) { }

	// RVA: 0x8A01DD0 Offset: 0x8A01DD0 VA: 0x8A01DD0
	internal static MethodBase GetVirtualMethod(Type type, MethodBase method) { }

	// RVA: 0x8A01DD4 Offset: 0x8A01DD4 VA: 0x8A01DD4
	public static bool IsTransparentProxy(object proxy) { }

	// RVA: 0x8A01E14 Offset: 0x8A01E14 VA: 0x8A01E14
	internal static IMethodReturnMessage InternalExecuteMessage(MarshalByRefObject target, IMethodCallMessage reqMsg) { }

	[ComVisible(true)]
	// RVA: 0x8A029F8 Offset: 0x8A029F8 VA: 0x8A029F8
	public static object Connect(Type classToProxy, string url) { }

	[ComVisible(true)]
	// RVA: 0x8A02B80 Offset: 0x8A02B80 VA: 0x8A02B80
	public static object Connect(Type classToProxy, string url, object data) { }

	// RVA: 0x8A02C8C Offset: 0x8A02C8C VA: 0x8A02C8C
	public static Type GetServerTypeForUri(string URI) { }

	// RVA: 0x89F8CA8 Offset: 0x89F8CA8 VA: 0x89F8CA8
	public static object Unmarshal(ObjRef objectRef) { }

	// RVA: 0x8A03090 Offset: 0x8A03090 VA: 0x8A03090
	public static object Unmarshal(ObjRef objectRef, bool fRefine) { }

	// RVA: 0x8A0356C Offset: 0x8A0356C VA: 0x8A0356C
	public static ObjRef Marshal(MarshalByRefObject Obj) { }

	// RVA: 0x8A035C4 Offset: 0x8A035C4 VA: 0x8A035C4
	public static ObjRef Marshal(MarshalByRefObject Obj, string ObjURI, Type RequestedType) { }

	// RVA: 0x8A0368C Offset: 0x8A0368C VA: 0x8A0368C
	private static string NewUri() { }

	[ReliabilityContract]
	// RVA: 0x8A03640 Offset: 0x8A03640 VA: 0x8A03640
	public static RealProxy GetRealProxy(object proxy) { }

	// RVA: 0x8A03F7C Offset: 0x8A03F7C VA: 0x8A03F7C
	public static MethodBase GetMethodBaseFromMethodMessage(IMethodMessage msg) { }

	// RVA: 0x8A04290 Offset: 0x8A04290 VA: 0x8A04290
	internal static MethodBase GetMethodBaseFromName(Type type, string methodName, Type[] signature) { }

	// RVA: 0x8A044BC Offset: 0x8A044BC VA: 0x8A044BC
	private static MethodBase FindInterfaceMethod(Type type, string methodName, Type[] signature) { }

	// RVA: 0x8A04618 Offset: 0x8A04618 VA: 0x8A04618
	public static void GetObjectData(object obj, SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A0473C Offset: 0x8A0473C VA: 0x8A0473C
	public static bool IsOneWay(MethodBase method) { }

	// RVA: 0x8A04808 Offset: 0x8A04808 VA: 0x8A04808
	internal static object CreateClientProxy(ActivatedClientTypeEntry entry, object[] activationAttributes) { }

	// RVA: 0x8A04920 Offset: 0x8A04920 VA: 0x8A04920
	internal static object CreateClientProxy(Type objectType, string url, object[] activationAttributes) { }

	// RVA: 0x8A04B74 Offset: 0x8A04B74 VA: 0x8A04B74
	internal static object CreateClientProxy(WellKnownClientTypeEntry entry) { }

	// RVA: 0x8A04BF8 Offset: 0x8A04BF8 VA: 0x8A04BF8
	internal static object CreateClientProxyForContextBound(Type type, object[] activationAttributes) { }

	// RVA: 0x8A02D88 Offset: 0x8A02D88 VA: 0x8A02D88
	internal static Identity GetIdentityForUri(string uri) { }

	// RVA: 0x8A04E14 Offset: 0x8A04E14 VA: 0x8A04E14
	private static string RemoveAppNameFromUri(string uri) { }

	// RVA: 0x8A04F4C Offset: 0x8A04F4C VA: 0x8A04F4C
	internal static ClientIdentity GetOrCreateClientIdentity(ObjRef objRef, Type proxyType, out object clientProxy) { }

	// RVA: 0x8A04A64 Offset: 0x8A04A64 VA: 0x8A04A64
	private static IMessageSink GetClientChannelSinkChain(string url, object channelData, out string objectUri) { }

	// RVA: 0x8A058D4 Offset: 0x8A058D4 VA: 0x8A058D4
	internal static ClientActivatedIdentity CreateContextBoundObjectIdentity(Type objectType) { }

	// RVA: 0x8A03E48 Offset: 0x8A03E48 VA: 0x8A03E48
	internal static ClientActivatedIdentity CreateClientActivatedServerIdentity(MarshalByRefObject realObject, Type objectType, string objectUri) { }

	// RVA: 0x89FA328 Offset: 0x89FA328 VA: 0x89FA328
	internal static ServerIdentity CreateWellKnownServerIdentity(Type objectType, string objectUri, WellKnownObjectMode mode) { }

	// RVA: 0x8A03A0C Offset: 0x8A03A0C VA: 0x8A03A0C
	private static void RegisterServerIdentity(ServerIdentity identity) { }

	// RVA: 0x8A033F4 Offset: 0x8A033F4 VA: 0x8A033F4
	internal static object GetProxyForRemoteObject(ObjRef objref, Type classToProxy) { }

	// RVA: 0x8A02B00 Offset: 0x8A02B00 VA: 0x8A02B00
	internal static object GetRemoteObject(ObjRef objRef, Type proxyType) { }

	// RVA: 0x8A05B94 Offset: 0x8A05B94 VA: 0x8A05B94
	internal static byte[] SerializeCallData(object obj) { }

	// RVA: 0x8A05DE4 Offset: 0x8A05DE4 VA: 0x8A05DE4
	internal static object DeserializeCallData(byte[] array) { }

	// RVA: 0x8A06074 Offset: 0x8A06074 VA: 0x8A06074
	internal static byte[] SerializeExceptionData(Exception ex) { }

	// RVA: 0x8A01D5C Offset: 0x8A01D5C VA: 0x8A01D5C
	private static void RegisterInternalChannels() { }

	// RVA: 0x8A05620 Offset: 0x8A05620 VA: 0x8A05620
	internal static void DisposeIdentity(Identity ident) { }

	// RVA: 0x8A061F4 Offset: 0x8A061F4 VA: 0x8A061F4
	internal static Identity GetMessageTargetIdentity(IMessage msg) { }

	// RVA: 0x8A065DC Offset: 0x8A065DC VA: 0x8A065DC
	internal static void SetMessageTargetIdentity(IMessage msg, Identity ident) { }

	// RVA: 0x8A066FC Offset: 0x8A066FC VA: 0x8A066FC
	internal static bool UpdateOutArgObject(ParameterInfo pi, object local, object remote) { }

	// RVA: 0x8A04D98 Offset: 0x8A04D98 VA: 0x8A04D98
	private static string GetNormalizedUri(string uri) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private class CACD // TypeDefIndex: 40599
{

	// Fields
	public object d; // 0x10
	public object c; // 0x18

	// Methods

	// RVA: 0x8A05DDC Offset: 0x8A05DDC VA: 0x8A05DDC
	public void .ctor() { }
}
