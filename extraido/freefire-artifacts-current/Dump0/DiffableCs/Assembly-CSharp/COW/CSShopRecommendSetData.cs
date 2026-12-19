// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSShopRecommendSetData : CSVBaseData // TypeDefIndex: 11419
{

	// Fields
	public uint ItemID; // 0x10
	public bool HasMainWeapon; // 0x14
	public int Weight; // 0x18
	public string EsScale; // 0x20
	public List<CSShopRecommendSetData.PriceRange> Prices; // 0x28

	// Methods

	// RVA: 0x47610EC Offset: 0x47610EC VA: 0x47610EC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4761148 Offset: 0x4761148 VA: 0x4761148 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4761504 Offset: 0x4761504 VA: 0x4761504
	public void .ctor() { }

	// RVA: 0x476158C Offset: 0x476158C VA: 0x476158C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x47615D8 Offset: 0x47615D8 VA: 0x47615D8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PriceRange // TypeDefIndex: 11418
{

	// Fields
	public int Min; // 0x10
	public int Max; // 0x14

	// Methods

	// RVA: 0x47614FC Offset: 0x47614FC VA: 0x47614FC
	public void .ctor() { }
}
