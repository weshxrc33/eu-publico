// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HDQualityDevSpecWhitelistData : CSVBaseData // TypeDefIndex: 11512
{

	// Fields
	public int id; // 0x10
	public string strDeviceName; // 0x18
	public string strCPU; // 0x20
	public string strGPU; // 0x28
	public uint[] uRAMRange; // 0x30
	public int processorSize; // 0x38
	public bool bUseHDWeaponEffect; // 0x3C
	public bool bUseHDAudio; // 0x3D
	public bool bUseHDAnimation; // 0x3E
	public bool bUseHDLogin; // 0x3F
	public bool bUseHDLobby; // 0x40
	public bool bUseHDTexture; // 0x41
	public ENEKGKBCHIK graphicsQuality; // 0x44
	public int[] mapNeoParadiseMaxConfig; // 0x48
	public int iSortPriority; // 0x50

	// Methods

	// RVA: 0x49BB4C0 Offset: 0x49BB4C0 VA: 0x49BB4C0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BB51C Offset: 0x49BB51C VA: 0x49BB51C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x49BB8DC Offset: 0x49BB8DC VA: 0x49BB8DC
	private int GetStringCompDistance(string InBase, string InTarget) { }

	// RVA: 0x49BB9F8 Offset: 0x49BB9F8 VA: 0x49BB9F8
	public bool SetupSortPriority(string InCurDeviceName, string InCurCPU, string InCurGPU, int InCurSysMemSize, int InCurProcessorSize) { }

	// RVA: 0x49BBAF0 Offset: 0x49BBAF0 VA: 0x49BBAF0
	private void SetupSortPriorityForItems(string InCurCPU, string InCurGPU, int InCurSysMemSize, int InCurProcessorSize) { }

	// RVA: 0x49BBBFC Offset: 0x49BBBFC VA: 0x49BBBFC
	public void .ctor() { }

	// RVA: 0x49BBC84 Offset: 0x49BBC84 VA: 0x49BBC84
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BBCD0 Offset: 0x49BBCD0 VA: 0x49BBCD0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
