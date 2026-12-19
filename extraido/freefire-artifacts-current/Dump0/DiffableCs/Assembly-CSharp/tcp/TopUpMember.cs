// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TopUpMember // TypeDefIndex: 2426
{

	// Fields
	[ProtoMember(1)]
	public TopUpMemberProfile account_profile; // 0x10
	[ProtoMember(2)]
	public uint top_up_amount; // 0x18
	[ProtoMember(3)]
	public long join_timestamp; // 0x20
	[ProtoMember(4)]
	public long leave_timestamp; // 0x28
	[ProtoMember(5)]
	public long unlock_deadline_timestamp; // 0x30

	// Methods

	// RVA: 0x2316A00 Offset: 0x2316A00 VA: 0x2316A00
	public void .ctor() { }
}
