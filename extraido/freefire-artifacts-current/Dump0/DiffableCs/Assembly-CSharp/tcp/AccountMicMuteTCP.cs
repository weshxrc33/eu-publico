// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountMicMuteTCP : IMessage // TypeDefIndex: 1565
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint duration; // 0x18
	[ProtoMember(3)]
	public uint remaining_games; // 0x1C
	[ProtoMember(4)]
	public bool is_match_result_notify; // 0x20

	// Methods

	// RVA: 0x220052C Offset: 0x220052C VA: 0x220052C
	public void .ctor() { }

	// RVA: 0x2200534 Offset: 0x2200534 VA: 0x2200534 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
