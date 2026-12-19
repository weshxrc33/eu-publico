// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSRankingCardData : CSVBaseData // TypeDefIndex: 11405
{

	// Fields
	public int Id; // 0x10
	public bool IsNoDeduct; // 0x14
	public ERankCardType type; // 0x18
	public int LowerRank; // 0x1C
	public int UpperRank; // 0x20
	public string CardDesc; // 0x28

	// Methods

	// RVA: 0x475BA70 Offset: 0x475BA70 VA: 0x475BA70 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x475BACC Offset: 0x475BACC VA: 0x475BACC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x475BD4C Offset: 0x475BD4C VA: 0x475BD4C
	private ERankCardType GetCardType(int CardType) { }

	// RVA: 0x475BDCC Offset: 0x475BDCC VA: 0x475BDCC
	public void .ctor() { }

	// RVA: 0x475BE54 Offset: 0x475BE54 VA: 0x475BE54
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x475BEA0 Offset: 0x475BEA0 VA: 0x475BEA0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
