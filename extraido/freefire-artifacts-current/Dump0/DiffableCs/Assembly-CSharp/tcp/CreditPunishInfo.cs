// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CreditPunishInfo : IMessage // TypeDefIndex: 2348
{

	// Fields
	[ProtoMember(1)]
	public uint cdt_type; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x14
	[ProtoMember(3)]
	public uint game_mode; // 0x18
	[ProtoMember(4)]
	public uint group_mode; // 0x1C
	[ProtoMember(5)]
	public uint cdt_credit_score; // 0x20

	// Methods

	// RVA: 0x2211044 Offset: 0x2211044 VA: 0x2211044
	public void .ctor() { }

	// RVA: 0x221104C Offset: 0x221104C VA: 0x221104C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
