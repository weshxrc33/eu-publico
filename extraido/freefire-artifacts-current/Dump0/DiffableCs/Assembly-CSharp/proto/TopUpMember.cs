// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TopUpMember // TypeDefIndex: 7383
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic account_info_basic; // 0x10
	[ProtoMember(2)]
	public uint top_up_amount; // 0x18
	[ProtoMember(3)]
	public long join_timestamp; // 0x20
	[ProtoMember(4)]
	public long leave_timestamp; // 0x28
	[ProtoMember(5)]
	public uint unlock_deadline_setting; // 0x30
	[ProtoMember(6)]
	public long unlock_deadline_timestamp; // 0x38

	// Methods

	// RVA: 0x3A91E68 Offset: 0x3A91E68 VA: 0x3A91E68
	public void .ctor() { }
}
