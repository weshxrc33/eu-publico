// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetItemLimitedInGameRes // TypeDefIndex: 9474
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetItemLimitedInGameRes.DropInfo> info; // 0x10

	// Methods

	// RVA: 0x3DAC95C Offset: 0x3DAC95C VA: 0x3DAC95C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class DropInfo // TypeDefIndex: 9473
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint got_cnt; // 0x14
	[ProtoMember(3)]
	public uint daily_quantity; // 0x18
	[ProtoMember(4)]
	public uint game_mode; // 0x1C

	// Methods

	// RVA: 0x3DAC9E8 Offset: 0x3DAC9E8 VA: 0x3DAC9E8
	public void .ctor() { }
}
