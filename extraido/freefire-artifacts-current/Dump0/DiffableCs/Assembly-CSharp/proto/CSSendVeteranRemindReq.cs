// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSendVeteranRemindReq // TypeDefIndex: 7910
{

	// Fields
	[ProtoMember(1)]
	public bool is_veteran_first_login; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] remind_account_ids; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string deeplink; // 0x20

	// Methods

	// RVA: 0x3B9E528 Offset: 0x3B9E528 VA: 0x3B9E528
	public void .ctor() { }
}
