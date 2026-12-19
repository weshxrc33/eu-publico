// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DeviceWhiteListSpecialData : CSVBaseData // TypeDefIndex: 14436
{

	// Fields
	public uint id; // 0x10
	public string strDeviceName; // 0x18
	public uint applySkin; // 0x20
	public bool enableReduceRateSp; // 0x24
	public bool enableMinResolutionHeightSp; // 0x25
	public bool enableMinHeightSp; // 0x26
	public bool enableUnmapWebViewVMSp; // 0x27
	public int iSortPriority; // 0x28

	// Methods

	// RVA: 0x162D120 Offset: 0x162D120 VA: 0x162D120
	public void .ctor() { }

	// RVA: 0x162D18C Offset: 0x162D18C VA: 0x162D18C
	public void .ctor(int mask, string[] infos) { }

	// RVA: 0x162D4CC Offset: 0x162D4CC VA: 0x162D4CC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x162D528 Offset: 0x162D528 VA: 0x162D528 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x162D780 Offset: 0x162D780 VA: 0x162D780
	private int GetStringCompDistance(string InBase, string InTarget) { }

	// RVA: 0x162D89C Offset: 0x162D89C VA: 0x162D89C
	public bool SetupSortPriority(string InCurDeviceName) { }

	// RVA: 0x162D92C Offset: 0x162D92C VA: 0x162D92C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x162D978 Offset: 0x162D978 VA: 0x162D978
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InfoType // TypeDefIndex: 14435
{

	// Fields
	public int value__; // 0x0
	public const DeviceWhiteListSpecialData.InfoType ApplySkin = 0;
	public const DeviceWhiteListSpecialData.InfoType EnableReduceRateSp = 1;
	public const DeviceWhiteListSpecialData.InfoType EnableMinResolutionHeightSp = 2;
	public const DeviceWhiteListSpecialData.InfoType EnableMinHeightSp = 3;
	public const DeviceWhiteListSpecialData.InfoType EnableUnmapWebViewVMSp = 4;
}
