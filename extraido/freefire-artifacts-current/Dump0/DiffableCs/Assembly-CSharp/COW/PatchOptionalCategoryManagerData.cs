// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PatchOptionalCategoryManagerData : CSVBaseData // TypeDefIndex: 11738
{

	// Fields
	public uint OptionalReDefId; // 0x10
	public uint Type; // 0x14
	public uint SortId; // 0x18
	public OptionalDownloadClientType ClientType; // 0x1C
	public uint ModelType; // 0x20
	public string OptionalResTitle; // 0x28
	public string OptionalResTips; // 0x30
	public string OptionalResCDN; // 0x38
	public string OptionalResIcon; // 0x40
	public RecommendLevel Tag; // 0x48
	public string HotOptionalResCDN; // 0x50
	public string OptionalResTipsDetail; // 0x58
	public string[] OptionalResTipsContent; // 0x60
	public bool HaveDetailsShow; // 0x68

	// Methods

	// RVA: 0x4DE6638 Offset: 0x4DE6638 VA: 0x4DE6638 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DE6694 Offset: 0x4DE6694 VA: 0x4DE6694 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DE6AD8 Offset: 0x4DE6AD8 VA: 0x4DE6AD8
	public void .ctor() { }

	// RVA: 0x4DE6B60 Offset: 0x4DE6B60 VA: 0x4DE6B60
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DE6BAC Offset: 0x4DE6BAC VA: 0x4DE6BAC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
