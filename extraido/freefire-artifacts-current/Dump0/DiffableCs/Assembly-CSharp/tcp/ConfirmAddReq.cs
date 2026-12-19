// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ConfirmAddReq // TypeDefIndex: 1665
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public ulong confirmer_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string clan_channel_secret; // 0x20

	// Methods

	// RVA: 0x22015C8 Offset: 0x22015C8 VA: 0x22015C8
	public void .ctor() { }
}
