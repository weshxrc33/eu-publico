// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSWinterLand25BMiniGameRes // TypeDefIndex: 9775
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2)]
	public uint mini_game_cur_progress; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] mini_game_claimed_progress; // 0x20

	// Methods

	// RVA: 0x3DB2CC0 Offset: 0x3DB2CC0 VA: 0x3DB2CC0
	public void .ctor() { }
}
