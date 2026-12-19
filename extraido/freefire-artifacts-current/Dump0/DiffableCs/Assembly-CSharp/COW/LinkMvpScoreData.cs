// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LinkMvpScoreData : CSVBaseData // TypeDefIndex: 11636
{

	// Fields
	public uint Id; // 0x10
	public int MinScore; // 0x14
	public int MaxScore; // 0x18
	public string Evaluation; // 0x20

	// Methods

	// RVA: 0x4CAFDCC Offset: 0x4CAFDCC VA: 0x4CAFDCC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CAFE28 Offset: 0x4CAFE28 VA: 0x4CAFE28 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CAFFC0 Offset: 0x4CAFFC0 VA: 0x4CAFFC0
	public static string GetEvaluation(int score) { }

	// RVA: 0x4CB0244 Offset: 0x4CB0244 VA: 0x4CB0244
	public void .ctor() { }

	// RVA: 0x4CB02CC Offset: 0x4CB02CC VA: 0x4CB02CC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CB0318 Offset: 0x4CB0318 VA: 0x4CB0318
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
