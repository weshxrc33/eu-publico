// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetClientDebuggerUploadURLReq // TypeDefIndex: 9357
{

	// Fields
	[ProtoMember(1)]
	public ECloudStorage.ClientDebuggerType debugger_type; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string file_name; // 0x18
	[ProtoMember(3)]
	public ulong file_size; // 0x20

	// Methods

	// RVA: 0x3CB30F4 Offset: 0x3CB30F4 VA: 0x3CB30F4
	public void .ctor() { }
}
