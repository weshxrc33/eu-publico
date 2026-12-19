// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRemindReq // TypeDefIndex: 1849
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public EGroup.RemindType remind_type; // 0x18
	[ProtoMember(3)]
	public ulong remindee_id; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string deeplink; // 0x28

	// Methods

	// RVA: 0x2208998 Offset: 0x2208998 VA: 0x2208998
	public void .ctor() { }
}
