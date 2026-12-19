// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[ComVisible(true)]
[Serializable]
public class ObjRef : IObjectReference, ISerializable // TypeDefIndex: 40592
{

	// Fields
	private IChannelInfo channel_info; // 0x10
	private string uri; // 0x18
	private IRemotingTypeInfo typeInfo; // 0x20
	private IEnvoyInfo envoyInfo; // 0x28
	private int flags; // 0x30
	private Type _serverType; // 0x38
	private static int MarshalledObjectRef; // 0x0
	private static int WellKnowObjectRef; // 0x4

	// Properties
	internal bool IsReferenceToWellKnow { get; }
	public virtual IChannelInfo ChannelInfo { get; }
	public virtual IEnvoyInfo EnvoyInfo { get; set; }
	public virtual IRemotingTypeInfo TypeInfo { get; set; }
	public virtual string URI { get; set; }
	internal Type ServerType { get; }

	// Methods

	// RVA: 0x89F7F00 Offset: 0x89F7F00 VA: 0x89F7F00
	public void .ctor() { }

	// RVA: 0x89F7FE8 Offset: 0x89F7FE8 VA: 0x89F7FE8
	internal void .ctor(string uri, IChannelInfo cinfo) { }

	// RVA: 0x89F8038 Offset: 0x89F8038 VA: 0x89F8038
	internal ObjRef DeserializeInTheCurrentDomain(int domainId, byte[] tInfo) { }

	// RVA: 0x89F8190 Offset: 0x89F8190 VA: 0x89F8190
	internal byte[] SerializeType() { }

	// RVA: 0x89F8228 Offset: 0x89F8228 VA: 0x89F8228
	internal void .ctor(Type type, string url, object remoteChannelData) { }

	// RVA: 0x89F8344 Offset: 0x89F8344 VA: 0x89F8344
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89F88E4 Offset: 0x89F88E4 VA: 0x89F88E4
	internal bool get_IsReferenceToWellKnow() { }

	[ReliabilityContract]
	// RVA: 0x89F8958 Offset: 0x89F8958 VA: 0x89F8958 Slot: 6
	public virtual IChannelInfo get_ChannelInfo() { }

	// RVA: 0x89F8960 Offset: 0x89F8960 VA: 0x89F8960 Slot: 7
	public virtual IEnvoyInfo get_EnvoyInfo() { }

	// RVA: 0x89F8968 Offset: 0x89F8968 VA: 0x89F8968 Slot: 8
	public virtual void set_EnvoyInfo(IEnvoyInfo value) { }

	// RVA: 0x89F8970 Offset: 0x89F8970 VA: 0x89F8970 Slot: 9
	public virtual IRemotingTypeInfo get_TypeInfo() { }

	// RVA: 0x89F8978 Offset: 0x89F8978 VA: 0x89F8978 Slot: 10
	public virtual void set_TypeInfo(IRemotingTypeInfo value) { }

	// RVA: 0x89F8980 Offset: 0x89F8980 VA: 0x89F8980 Slot: 11
	public virtual string get_URI() { }

	// RVA: 0x89F8988 Offset: 0x89F8988 VA: 0x89F8988 Slot: 12
	public virtual void set_URI(string value) { }

	// RVA: 0x89F8990 Offset: 0x89F8990 VA: 0x89F8990 Slot: 13
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x89F8B6C Offset: 0x89F8B6C VA: 0x89F8B6C Slot: 14
	public virtual object GetRealObject(StreamingContext context) { }

	// RVA: 0x89F7F28 Offset: 0x89F7F28 VA: 0x89F7F28
	internal void UpdateChannelInfo() { }

	// RVA: 0x89F8D30 Offset: 0x89F8D30 VA: 0x89F8D30
	internal Type get_ServerType() { }

	// RVA: 0x89F8EF4 Offset: 0x89F8EF4 VA: 0x89F8EF4
	private static void .cctor() { }
}
