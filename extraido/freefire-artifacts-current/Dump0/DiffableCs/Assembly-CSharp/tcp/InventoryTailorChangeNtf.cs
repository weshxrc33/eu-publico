// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class InventoryTailorChangeNtf // TypeDefIndex: 1915
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] tailor_ids; // 0x10
	[ProtoMember(2)]
	public List<InventoryTailorChangeNtf.ChangeUnlockInfo> unlocks; // 0x18

	// Methods

	// RVA: 0x2209C14 Offset: 0x2209C14 VA: 0x2209C14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ChangeUnlockInfo // TypeDefIndex: 1913
{

	// Fields
	[ProtoMember(1)]
	public uint tailor_id; // 0x10
	[ProtoMember(2)]
	public uint unlock_id; // 0x14
	[ProtoMember(3)]
	public InventoryTailorChangeNtf.UnlockType type; // 0x18

	// Methods

	// RVA: 0x2209CA0 Offset: 0x2209CA0 VA: 0x2209CA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum UnlockType // TypeDefIndex: 1914
{

	// Fields
	public int value__; // 0x0
	public const InventoryTailorChangeNtf.UnlockType UnlockTypeNone = 0;
	public const InventoryTailorChangeNtf.UnlockType UnlockTypeBuy = 1;
	public const InventoryTailorChangeNtf.UnlockType UnlockTypeUnlock = 2;
	public const InventoryTailorChangeNtf.UnlockType UnlockTypeExistsReward = 3;
	public const InventoryTailorChangeNtf.UnlockType UnlockTypeBase = 4;
}
