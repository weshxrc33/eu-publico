// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSeventhBSigningBoardInfoRes // TypeDefIndex: 9468
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetSeventhBSigningBoardInfoRes.SigningBoardInfo> signing_board_infos; // 0x10
	[ProtoMember(2)]
	public uint last_total; // 0x18

	// Methods

	// RVA: 0x3DAC774 Offset: 0x3DAC774 VA: 0x3DAC774
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SigningBoardInfo // TypeDefIndex: 9467
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public bool won_together; // 0x20
	[ProtoMember(4)]
	public uint match_cnt; // 0x24

	// Methods

	// RVA: 0x3DAC800 Offset: 0x3DAC800 VA: 0x3DAC800
	public void .ctor() { }
}
