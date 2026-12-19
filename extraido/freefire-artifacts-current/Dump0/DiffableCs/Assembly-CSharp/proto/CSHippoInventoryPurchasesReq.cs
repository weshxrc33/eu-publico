// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSHippoInventoryPurchasesReq // TypeDefIndex: 9606
{

	// Fields
	[ProtoMember(1)]
	public List<CSHippoInventoryPurchasesReq.PurchasesInfo> purchases_list; // 0x10

	// Methods

	// RVA: 0x3DAF7E8 Offset: 0x3DAF7E8 VA: 0x3DAF7E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class PurchasesInfo // TypeDefIndex: 9605
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint amount; // 0x14

	// Methods

	// RVA: 0x3DAF874 Offset: 0x3DAF874 VA: 0x3DAF874
	public void .ctor() { }
}
