// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoadingConfigDataManager : SingletonModule<LoadingConfigDataManager> // TypeDefIndex: 24903
{

	// Fields
	private Dictionary<uint, List<LoadingConfigData>> m_Data; // 0x18

	// Methods

	// RVA: 0x454DFB4 Offset: 0x454DFB4 VA: 0x454DFB4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x454E078 Offset: 0x454E078 VA: 0x454E078 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x454E610 Offset: 0x454E610 VA: 0x454E610
	public void GetRandomLoadingCDNAndTipsByLoadingType(uint loadingType, out string cdnUrl, out string tips) { }

	// RVA: 0x454EA64 Offset: 0x454EA64 VA: 0x454EA64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24900
{

	// Fields
	public static readonly LoadingConfigDataManager.<>c <>9; // 0x0
	public static Converter<CSVBaseData, LoadingConfigData> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x454EB0C Offset: 0x454EB0C VA: 0x454EB0C
	private static void .cctor() { }

	// RVA: 0x454EB70 Offset: 0x454EB70 VA: 0x454EB70
	public void .ctor() { }

	// RVA: 0x454EB78 Offset: 0x454EB78 VA: 0x454EB78
	internal LoadingConfigData <OnInit>b__2_0(CSVBaseData input) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 24901
{

	// Fields
	public uint currentLevel; // 0x10

	// Methods

	// RVA: 0x454EA54 Offset: 0x454EA54 VA: 0x454EA54
	public void .ctor() { }

	// RVA: 0x454EBF8 Offset: 0x454EBF8 VA: 0x454EBF8
	internal bool <GetRandomLoadingCDNAndTipsByLoadingType>b__0(LoadingConfigData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_1 // TypeDefIndex: 24902
{

	// Fields
	public uint currentGameModeId; // 0x10
	public uint currentMapId; // 0x14
	public uint currentMatchModeId; // 0x18
	public LoadingConfigDataManager.<>c__DisplayClass3_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x454EA5C Offset: 0x454EA5C VA: 0x454EA5C
	public void .ctor() { }

	// RVA: 0x454EC5C Offset: 0x454EC5C VA: 0x454EC5C
	internal bool <GetRandomLoadingCDNAndTipsByLoadingType>b__1(LoadingConfigData data) { }
}
