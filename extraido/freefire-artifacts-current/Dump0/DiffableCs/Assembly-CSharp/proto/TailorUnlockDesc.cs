// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TailorUnlockDesc // TypeDefIndex: 10825
{

	// Fields
	[ProtoMember(1)]
	public uint tailor_id; // 0x10
	[ProtoMember(2)]
	public uint unlock_index; // 0x14
	[ProtoMember(3)]
	public uint cdt_type; // 0x18
	[ProtoMember(4)]
	public uint cdt_amount; // 0x1C
	[ProtoMember(5, IsPacked = true)]
	public uint[] cdt_ids; // 0x20
	[ProtoMember(6)]
	public uint unlock_type; // 0x28
	[ProtoMember(7)]
	public uint unlock_item; // 0x2C
	[DefaultValue("")]
	[ProtoMember(8)]
	public string cdt_key; // 0x30
	[ProtoMember(9)]
	public uint bundle_id; // 0x38
	[ProtoMember(10)]
	public long unlock_start_time; // 0x40
	[ProtoMember(11)]
	public long unlock_end_time; // 0x48

	// Methods

	// RVA: 0x40A652C Offset: 0x40A652C VA: 0x40A652C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CdtType // TypeDefIndex: 10823
{

	// Fields
	public int value__; // 0x0
	public const TailorUnlockDesc.CdtType CdtTypeInit = 0;
	public const TailorUnlockDesc.CdtType CdtTypeToken = 1;
	public const TailorUnlockDesc.CdtType CdtTypeClothesSet = 2;
	public const TailorUnlockDesc.CdtType CdtTypeItem = 3;
	public const TailorUnlockDesc.CdtType CdtTypeGems = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum UnlockType // TypeDefIndex: 10824
{

	// Fields
	public int value__; // 0x0
	public const TailorUnlockDesc.UnlockType UnlockTypeNone = 0;
	public const TailorUnlockDesc.UnlockType UnlockTypeClothesSet = 1;
	public const TailorUnlockDesc.UnlockType UnlockTypeClothes = 2;
	public const TailorUnlockDesc.UnlockType UnlockTypeEffectItem = 3;
	public const TailorUnlockDesc.UnlockType UnlockTypeCollectionItem = 4;
}
