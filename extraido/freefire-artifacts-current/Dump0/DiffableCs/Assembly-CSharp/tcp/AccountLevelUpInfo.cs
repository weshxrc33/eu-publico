// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountLevelUpInfo : IMessage // TypeDefIndex: 1562
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint level_before; // 0x18
	[ProtoMember(3)]
	public uint level_after; // 0x1C
	[ProtoMember(4)]
	public uint new_exp; // 0x20
	[ProtoMember(5)]
	public AwardDataTCP awards; // 0x28
	[ProtoMember(6)]
	public List<ExchangedAwardTCP> exchanged_awards; // 0x30

	// Methods

	// RVA: 0x21FFD58 Offset: 0x21FFD58 VA: 0x21FFD58
	public void .ctor() { }

	// RVA: 0x21FFDE4 Offset: 0x21FFDE4 VA: 0x21FFDE4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
