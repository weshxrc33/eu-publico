// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCustomCardReceiveListRes // TypeDefIndex: 9304
{

	// Fields
	[ProtoMember(1)]
	public List<CSCustomCardReceiveListRes.receiveCardInfo> infos; // 0x10

	// Methods

	// RVA: 0x3CB13CC Offset: 0x3CB13CC VA: 0x3CB13CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class receiveCardInfo // TypeDefIndex: 9303
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint card_id; // 0x18
	[ProtoMember(3)]
	public uint serial; // 0x1C

	// Methods

	// RVA: 0x3CB1458 Offset: 0x3CB1458 VA: 0x3CB1458
	public void .ctor() { }
}
