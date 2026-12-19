// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSwapBindingOpenIDReq // TypeDefIndex: 9424
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string swap_token; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string old_open_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string access_token; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string new_open_id; // 0x28
	[ProtoMember(5)]
	public uint new_open_id_type; // 0x30
	[ProtoMember(6)]
	public uint platform_sdk_id; // 0x34

	// Methods

	// RVA: 0x3DAB7B8 Offset: 0x3DAB7B8 VA: 0x3DAB7B8
	public void .ctor() { }
}
