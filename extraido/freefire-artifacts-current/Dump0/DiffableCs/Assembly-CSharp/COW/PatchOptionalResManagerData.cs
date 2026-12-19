// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PatchOptionalResManagerData : CSVBaseData // TypeDefIndex: 11747
{

	// Fields
	public uint OptionalReDefId; // 0x10
	public bool IsDownload; // 0x14
	public bool IsShow; // 0x15
	public DateTime ShowTime; // 0x18
	public DateTime EndTime; // 0x20
	public bool HideInLogin; // 0x28
	public bool HideAfterDownload; // 0x29
	public bool IsDelete; // 0x2A
	public uint DownloadHardWare; // 0x2C
	public uint AutoDownloadHardWare; // 0x30
	public int DownloadSortId; // 0x34
	public uint GoPos; // 0x38
	public string SubGopos; // 0x40
	public bool ForceDownload; // 0x48
	public bool NotAutoDownloadOldResource; // 0x49
	public uint HotSort; // 0x4C
	public bool MapDownload; // 0x50

	// Methods

	// RVA: 0x4DEB6AC Offset: 0x4DEB6AC VA: 0x4DEB6AC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DEBB78 Offset: 0x4DEBB78 VA: 0x4DEBB78 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DEBBD4 Offset: 0x4DEBBD4 VA: 0x4DEBBD4
	public void .ctor() { }

	// RVA: 0x4DEA52C Offset: 0x4DEA52C VA: 0x4DEA52C
	public void .ctor(PatchOptionalResManagerUpdateDesc UpdateItem) { }

	// RVA: 0x4DEBC5C Offset: 0x4DEBC5C VA: 0x4DEBC5C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4DEBC64 Offset: 0x4DEBC64 VA: 0x4DEBC64
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
