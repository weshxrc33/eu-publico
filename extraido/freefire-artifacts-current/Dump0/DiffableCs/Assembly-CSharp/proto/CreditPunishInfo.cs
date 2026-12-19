// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditPunishInfo // TypeDefIndex: 7186
{

	// Fields
	[ProtoMember(1)]
	public ECreditScore.CreditCdtType cdt_type; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x14
	[ProtoMember(3)]
	public uint game_mode; // 0x18
	[ProtoMember(4)]
	public uint group_mode; // 0x1C
	[ProtoMember(5)]
	public uint cdt_credit_score; // 0x20

	// Methods

	// RVA: 0x3A8DB74 Offset: 0x3A8DB74 VA: 0x3A8DB74
	public void .ctor() { }
}
