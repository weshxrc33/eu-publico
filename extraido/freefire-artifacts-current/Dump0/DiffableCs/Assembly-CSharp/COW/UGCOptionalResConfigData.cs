// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCOptionalResConfigData : CSVBaseData // TypeDefIndex: 14230
{

	// Fields
	public string ResName; // 0x10
	public ResourceID ResId; // 0x18
	private readonly List<int> ObCodes; // 0x20
	private readonly List<int> ResLevels; // 0x28
	private string CompatibleInfoForDebug; // 0x30
	public bool IsRecommended; // 0x38
	private bool RandomMatchDependent; // 0x39
	private int[] DependantConfigIDs; // 0x40

	// Methods

	// RVA: 0x77C9600 Offset: 0x77C9600 VA: 0x77C9600 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x77C9E08 Offset: 0x77C9E08 VA: 0x77C9E08 Slot: 8
	public override string GetPrimaryKey() { }

	[IDTag(0)]
	// RVA: 0x77C9E60 Offset: 0x77C9E60 VA: 0x77C9E60
	public bool IsNecessary(int OBCode, UGCOptionalResConfigData.EUGCOptionalResDownloadType downloadType) { }

	[IDTag(1)]
	// RVA: 0x77CA034 Offset: 0x77CA034 VA: 0x77CA034
	public bool IsNecessary(int configID) { }

	// RVA: 0x77C9890 Offset: 0x77C9890 VA: 0x77C9890
	private void PasteCompatibleInfo(string compatibleInfo) { }

	// RVA: 0x77C9F44 Offset: 0x77C9F44 VA: 0x77C9F44
	private UGCOptionalResConfigData.EUGCOptionalResLevel GetLevelByOBCode(int OBCode) { }

	// RVA: 0x77CA0D4 Offset: 0x77CA0D4 VA: 0x77CA0D4
	public void .ctor() { }

	// RVA: 0x77CA1E4 Offset: 0x77CA1E4 VA: 0x77CA1E4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x77CA1EC Offset: 0x77CA1EC VA: 0x77CA1EC
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUGCOptionalResLevel // TypeDefIndex: 14228
{

	// Fields
	public int value__; // 0x0
	public const UGCOptionalResConfigData.EUGCOptionalResLevel NecessaryResource = 1;
	public const UGCOptionalResConfigData.EUGCOptionalResLevel EditorNecessaryResource = 2;
	public const UGCOptionalResConfigData.EUGCOptionalResLevel NotNecessaryResource = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUGCOptionalResDownloadType // TypeDefIndex: 14229
{

	// Fields
	public int value__; // 0x0
	public const UGCOptionalResConfigData.EUGCOptionalResDownloadType EnterGame = 0;
	public const UGCOptionalResConfigData.EUGCOptionalResDownloadType EnterCraftLand = 1;
	public const UGCOptionalResConfigData.EUGCOptionalResDownloadType RandomMatch = 2;
}
