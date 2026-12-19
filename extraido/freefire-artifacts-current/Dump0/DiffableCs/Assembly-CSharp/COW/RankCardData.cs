// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RankCardData : CSVBaseData // TypeDefIndex: 11816
{

	// Fields
	public int Id; // 0x10
	public int RPTimes; // 0x14
	public int TokenTimes; // 0x18
	public ERankCardType type; // 0x1C
	public int LowerRank; // 0x20
	public int UpperRank; // 0x24
	public string CardDesc; // 0x28

	// Methods

	// RVA: 0x4F30E24 Offset: 0x4F30E24 VA: 0x4F30E24 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F30E80 Offset: 0x4F30E80 VA: 0x4F30E80 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F31108 Offset: 0x4F31108 VA: 0x4F31108
	private ERankCardType GetCardType(int CardType) { }

	// RVA: 0x4F31188 Offset: 0x4F31188 VA: 0x4F31188
	public void .ctor() { }

	// RVA: 0x4F31210 Offset: 0x4F31210 VA: 0x4F31210
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F3125C Offset: 0x4F3125C VA: 0x4F3125C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
