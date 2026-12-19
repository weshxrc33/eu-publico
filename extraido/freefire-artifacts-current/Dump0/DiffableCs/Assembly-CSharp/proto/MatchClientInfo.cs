// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchClientInfo // TypeDefIndex: 6722
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string tpsdk_str; // 0x10
	[ProtoMember(2)]
	public uint start_time; // 0x18
	[ProtoMember(3)]
	public byte[] file_exception; // 0x20
	[ProtoMember(4)]
	public byte[] lib_result; // 0x28
	[ProtoMember(5)]
	public uint exception_count; // 0x30
	[ProtoMember(6)]
	public uint scan_count; // 0x34
	[ProtoMember(7)]
	public byte[] native_result; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string client_version; // 0x40
	[ProtoMember(9)]
	public uint channel_type; // 0x48
	[ProtoMember(10)]
	public uint architecture_type; // 0x4C

	// Methods

	// RVA: 0x3A86064 Offset: 0x3A86064 VA: 0x3A86064
	public void .ctor() { }
}
