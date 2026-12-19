// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VodkaVoiceServerAddressDesc // TypeDefIndex: 11036
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string live_server_url; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string test_server_url; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string test_app_key; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string test_app_secret; // 0x30

	// Methods

	// RVA: 0x40B0978 Offset: 0x40B0978 VA: 0x40B0978
	public void .ctor() { }
}
