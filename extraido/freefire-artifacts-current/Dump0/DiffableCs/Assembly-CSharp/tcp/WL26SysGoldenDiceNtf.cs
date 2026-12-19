// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WL26SysGoldenDiceNtf // TypeDefIndex: 1952
{

	// Fields
	[ProtoMember(1)]
	public List<WL26SysGoldenDiceNtf.WL26SysBoardDice> board_dices; // 0x10

	// Methods

	// RVA: 0x220A458 Offset: 0x220A458 VA: 0x220A458
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class WL26SysBoardDice // TypeDefIndex: 1951
{

	// Fields
	[ProtoMember(1)]
	public ulong sender_account_id; // 0x10
	[ProtoMember(2)]
	public uint board_id; // 0x18

	// Methods

	// RVA: 0x220A4E4 Offset: 0x220A4E4 VA: 0x220A4E4
	public void .ctor() { }
}
