// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GameOpeningInfoReq // TypeDefIndex: 1981
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string language; // 0x18
	[ProtoMember(3)]
	public byte[] feature_param; // 0x20
	[ProtoMember(4)]
	public byte[] flag_param; // 0x28
	[ProtoMember(5)]
	public bool is_login; // 0x30

	// Methods

	// RVA: 0x220AD74 Offset: 0x220AD74 VA: 0x220AD74
	public void .ctor() { }
}
