// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HuntingGroundDetailedInfo : IMessage // TypeDefIndex: 2353
{

	// Fields
	[ProtoMember(1)]
	public uint unlocked_difficulty; // 0x10
	[ProtoMember(2)]
	public List<HuntingGroundRecords> records; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] unlocked_difficulties; // 0x20

	// Methods

	// RVA: 0x221175C Offset: 0x221175C VA: 0x221175C
	public void .ctor() { }

	// RVA: 0x22117E8 Offset: 0x22117E8 VA: 0x22117E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
