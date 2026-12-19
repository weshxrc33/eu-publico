// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DevSpecWhitelistData : CSVBaseData // TypeDefIndex: 14445
{

	// Fields
	public int id; // 0x10
	public string strDeviceName; // 0x18
	public string strOS; // 0x20
	public string strCPU; // 0x28
	public string strGPU; // 0x30
	public uint[] uRAMRange; // 0x38
	public GIEBCJDKJJF eQualityLevel; // 0x40
	public ENEKGKBCHIK eGraphicLevel; // 0x44
	public ENEKGKBCHIK eMapDesertGraphicLevel; // 0x48
	public bool bShowHighFramerateUI; // 0x4C
	public int iHighFramerateDefault; // 0x50
	public DevSpecWhitelistData.DefaultFramerateType eDefaultFramerate; // 0x54
	public bool bEnableRTShadow; // 0x58
	public bool bEnableHDGraphics; // 0x59
	public int iUnloadTime; // 0x5C
	public int iUnloadMemory; // 0x60
	public bool bLowMemeoryIOS; // 0x64
	public int iSortPriority; // 0x68
	public float resolutionReduceRate; // 0x6C
	public bool bIsBlitTypeAlways; // 0x70
	public bool IsBountyForceUseLowResource; // 0x71
	public bool bUnloadEmbeddedSceneObjects; // 0x72
	private DevSpecWhitelistData.AfterParseDataContext context; // 0x78

	// Methods

	// RVA: 0x162E420 Offset: 0x162E420 VA: 0x162E420
	public void .ctor() { }

	// RVA: 0x162E710 Offset: 0x162E710 VA: 0x162E710
	public void .ctor(int mask, string[] infos) { }

	// RVA: 0x162F000 Offset: 0x162F000 VA: 0x162F000 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x162F05C Offset: 0x162F05C VA: 0x162F05C Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x162F1E8 Offset: 0x162F1E8 VA: 0x162F1E8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x162EEAC Offset: 0x162EEAC VA: 0x162EEAC
	public static void SplitHighFramerateDefault(string str, ref int capability, ref DevSpecWhitelistData.DefaultFramerateType defaultFramerate) { }

	// RVA: 0x162E57C Offset: 0x162E57C VA: 0x162E57C
	public static void SplitResolutionReduceRateAndBlitType(string str, ref float reduceRate, ref bool isBlitTypeAlways) { }

	// RVA: 0x162F6FC Offset: 0x162F6FC VA: 0x162F6FC
	private int GetStringCompDistance(string InBase, string InTarget) { }

	// RVA: 0x162F818 Offset: 0x162F818 VA: 0x162F818
	public bool SetupSortPriority(string InCurDeviceName, string InCurCPU, string InCurGPU, int InCurSysMemSize) { }

	// RVA: 0x162F904 Offset: 0x162F904 VA: 0x162F904
	private void SetupSortPriorityForItems(string InCurCPU, string InCurGPU, int InCurSysMemSize) { }

	// RVA: 0x162FA70 Offset: 0x162FA70 VA: 0x162FA70
	private bool SpecialStringCheck(string strGPU, string InCurGPU) { }

	// RVA: 0x162FC94 Offset: 0x162FC94 VA: 0x162FC94
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x162FCE0 Offset: 0x162FCE0 VA: 0x162FCE0
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x162FCE8 Offset: 0x162FCE8 VA: 0x162FCE8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FramerateType // TypeDefIndex: 14441
{

	// Fields
	public int value__; // 0x0
	public const DevSpecWhitelistData.FramerateType F_30 = 0;
	public const DevSpecWhitelistData.FramerateType F_60 = 1;
	public const DevSpecWhitelistData.FramerateType F_90 = 2;
	public const DevSpecWhitelistData.FramerateType F_120 = 4;
	public const DevSpecWhitelistData.FramerateType F_144 = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DefaultFramerateType // TypeDefIndex: 14442
{

	// Fields
	public int value__; // 0x0
	public const DevSpecWhitelistData.DefaultFramerateType None = 0;
	public const DevSpecWhitelistData.DefaultFramerateType Fps30 = 1;
	public const DevSpecWhitelistData.DefaultFramerateType Fps40 = 2;
	public const DevSpecWhitelistData.DefaultFramerateType Fps60 = 3;
	public const DevSpecWhitelistData.DefaultFramerateType Fps90 = 4;
	public const DevSpecWhitelistData.DefaultFramerateType Fps120 = 5;
	public const DevSpecWhitelistData.DefaultFramerateType Fps144 = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum InfoType // TypeDefIndex: 14443
{

	// Fields
	public int value__; // 0x0
	public const DevSpecWhitelistData.InfoType RAM = 0;
	public const DevSpecWhitelistData.InfoType Quality = 1;
	public const DevSpecWhitelistData.InfoType Graphic = 2;
	public const DevSpecWhitelistData.InfoType ShowHighFramerateUI = 3;
	public const DevSpecWhitelistData.InfoType EnableHighFrameDefault = 4;
	public const DevSpecWhitelistData.InfoType EnableRTShadow = 5;
	public const DevSpecWhitelistData.InfoType EnableHDMemory = 6;
	public const DevSpecWhitelistData.InfoType OSVersion = 7;
	public const DevSpecWhitelistData.InfoType UnloadTime = 8;
	public const DevSpecWhitelistData.InfoType UnloadMemory = 9;
	public const DevSpecWhitelistData.InfoType MapDesertQuality = 10;
	public const DevSpecWhitelistData.InfoType ResolutionReduceRateBlitType = 11;
	public const DevSpecWhitelistData.InfoType UnloadEmbeddedSO = 12;
	public const DevSpecWhitelistData.InfoType IsBountyForceUseLowResource = 13;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AfterParseDataContext // TypeDefIndex: 14444
{

	// Fields
	public uint hdMem; // 0x10
	public string osVersionValidStr; // 0x18
	public int unloadTime; // 0x20
	public int unloadMemory; // 0x24

	// Methods

	// RVA: 0x162E574 Offset: 0x162E574 VA: 0x162E574
	public void .ctor() { }
}
