// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class IceWallMakerData : CSVBaseData // TypeDefIndex: 11537
{

	// Fields
	public uint Level; // 0x10
	public ResourceID IceWallMakerIcon; // 0x14
	public uint IceWallLimited; // 0x18
	public uint IceWallChargeMax; // 0x1C
	public uint IceWallChargeSpeed; // 0x20
	public uint NeedExp; // 0x24
	public string Region; // 0x28
	private static Dictionary<string, IceWallMakerData> CurrGameIceWallMakerDatas; // 0x0

	// Methods

	// RVA: 0x49C1908 Offset: 0x49C1908 VA: 0x49C1908 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x49C1BEC Offset: 0x49C1BEC VA: 0x49C1BEC
	public static void LoadCurrGameCfgDatas() { }

	// RVA: 0x49C20B0 Offset: 0x49C20B0 VA: 0x49C20B0
	public static IceWallMakerData GetIceWallMakerData(int level) { }

	// RVA: 0x49C22F4 Offset: 0x49C22F4 VA: 0x49C22F4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49C235C Offset: 0x49C235C VA: 0x49C235C
	public void .ctor() { }

	// RVA: 0x49C23E4 Offset: 0x49C23E4 VA: 0x49C23E4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x49C23EC Offset: 0x49C23EC VA: 0x49C23EC
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
