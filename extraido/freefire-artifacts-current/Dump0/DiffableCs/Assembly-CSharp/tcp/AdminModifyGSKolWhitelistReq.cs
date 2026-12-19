// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AdminModifyGSKolWhitelistReq // TypeDefIndex: 2005
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string noti_region; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] add_account_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public ulong[] del_account_ids; // 0x20

	// Methods

	// RVA: 0x220B2C4 Offset: 0x220B2C4 VA: 0x220B2C4
	public void .ctor() { }
}
