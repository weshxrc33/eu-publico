// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountIDCPingInfo // TypeDefIndex: 9434
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string idc; // 0x10
	[ProtoMember(2)]
	public int ping; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string lock_region; // 0x20

	// Methods

	// RVA: 0x3DABDC8 Offset: 0x3DABDC8 VA: 0x3DABDC8
	public void .ctor() { }
}
