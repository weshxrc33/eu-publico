// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameModeCategoryData : CSVBaseData // TypeDefIndex: 11507
{

	// Fields
	public EGameModeCategory m_Category; // 0x10
	public List<uint> m_GameModes; // 0x18

	// Methods

	// RVA: 0x49B9B18 Offset: 0x49B9B18 VA: 0x49B9B18 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49B9BC0 Offset: 0x49B9BC0 VA: 0x49B9BC0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x49B9DF8 Offset: 0x49B9DF8 VA: 0x49B9DF8
	public bool ContainInCategory(uint gamemodeid) { }

	// RVA: 0x49B9EFC Offset: 0x49B9EFC VA: 0x49B9EFC
	public static EGameModeCategory GetGameModeCategory(uint gamemodeid) { }

	// RVA: 0x49BA15C Offset: 0x49BA15C VA: 0x49BA15C
	public void .ctor() { }

	// RVA: 0x49BA1E4 Offset: 0x49BA1E4 VA: 0x49BA1E4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BA230 Offset: 0x49BA230 VA: 0x49BA230
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
