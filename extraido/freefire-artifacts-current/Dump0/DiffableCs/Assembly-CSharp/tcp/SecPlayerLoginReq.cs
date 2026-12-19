// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SecPlayerLoginReq // TypeDefIndex: 1591
{

	// Fields
	[ProtoMember(1)]
	public uint area_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string client_version_code; // 0x18
	[ProtoMember(3)]
	public uint client_architecture; // 0x20
	[ProtoMember(4)]
	public uint is_new_client; // 0x24
	[ProtoMember(5)]
	public uint is_reconnect; // 0x28

	// Methods

	// RVA: 0x2200AB4 Offset: 0x2200AB4 VA: 0x2200AB4
	public void .ctor() { }
}
