// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopAccountSummaryInfo : IMessage // TypeDefIndex: 6618
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint exp; // 0x18
	[ProtoMember(3)]
	public uint creator_level; // 0x1C
	[ProtoMember(4)]
	public CreatorPrivilegeSwitches privilege_switches; // 0x20

	// Methods

	// RVA: 0x3988694 Offset: 0x3988694 VA: 0x3988694
	public void .ctor() { }

	// RVA: 0x398869C Offset: 0x398869C VA: 0x398869C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
