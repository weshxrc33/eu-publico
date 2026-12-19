// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSShopItemData : CSVBaseData, IGetId // TypeDefIndex: 11416
{

	// Fields
	public uint iID; // 0x10
	public uint originalPrice; // 0x14
	public uint price; // 0x18
	public uint filter; // 0x1C
	public uint limitation; // 0x20
	public uint TeamLimitation; // 0x24
	public uint stack; // 0x28
	public List<uint> hideCheckItemList; // 0x30
	public uint quickBuy; // 0x38
	public byte maxLevel; // 0x3C
	public bool onlyShow; // 0x3D
	public bool bonus; // 0x3E
	public uint faction; // 0x40
	public uint resetTime; // 0x44
	public uint maxCount; // 0x48
	public byte TechPointLimit; // 0x4C
	public uint requiredBattleStyle; // 0x50
	public uint requiredBattleStyleAbility; // 0x54
	public uint BooyahBountyLimit; // 0x58
	public byte RefreshSlot; // 0x5C
	public uint MaxReinforceCount; // 0x60
	public FIAJNOOKGAO ReplaceReason; // 0x64
	public bool isSurpriseItem; // 0x68

	// Methods

	// RVA: 0x4760AB8 Offset: 0x4760AB8 VA: 0x4760AB8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4760B14 Offset: 0x4760B14 VA: 0x4760B14 Slot: 14
	public uint GetId() { }

	// RVA: 0x4760B6C Offset: 0x4760B6C VA: 0x4760B6C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4760D7C Offset: 0x4760D7C VA: 0x4760D7C
	public void .ctor() { }

	// RVA: 0x4760E04 Offset: 0x4760E04 VA: 0x4760E04
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4760E50 Offset: 0x4760E50 VA: 0x4760E50
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
