// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PatchOptionalResDefData : CSVBaseData // TypeDefIndex: 11737
{

	// Fields
	public uint OptionalReDefId; // 0x10
	public uint SortId; // 0x14
	public ResDownloadType DownloadOptionalType; // 0x18
	public string[] ab_PathList; // 0x20
	public EDownloadFileType fileType; // 0x28
	public ResourceID[] resIdList; // 0x30
	public uint[] itemIdList; // 0x38

	// Methods

	// RVA: 0x4DE5F7C Offset: 0x4DE5F7C VA: 0x4DE5F7C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DE615C Offset: 0x4DE615C VA: 0x4DE615C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DE655C Offset: 0x4DE655C VA: 0x4DE655C
	public void .ctor() { }

	// RVA: 0x4DE65E4 Offset: 0x4DE65E4 VA: 0x4DE65E4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DE6630 Offset: 0x4DE6630 VA: 0x4DE6630
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
