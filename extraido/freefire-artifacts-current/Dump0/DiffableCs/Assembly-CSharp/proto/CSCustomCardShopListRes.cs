// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCustomCardShopListRes // TypeDefIndex: 9306
{

	// Fields
	[ProtoMember(1)]
	public List<CSCustomCardShopListRes.cardInfo> cards; // 0x10

	// Methods

	// RVA: 0x3CB1460 Offset: 0x3CB1460 VA: 0x3CB1460
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class cardInfo // TypeDefIndex: 9305
{

	// Fields
	[ProtoMember(1)]
	public uint card_id; // 0x10
	[ProtoMember(2)]
	public uint amount; // 0x14

	// Methods

	// RVA: 0x3CB14EC Offset: 0x3CB14EC VA: 0x3CB14EC
	public void .ctor() { }
}
