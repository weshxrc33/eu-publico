// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PresetAgentECADataManager : SingletonModule<PresetAgentECADataManager> // TypeDefIndex: 24975
{

	// Fields
	private CSVAsyncDataMap<uint, PresetAgentECAData> m_Dict; // 0x18
	private List<PresetAgentECAData> m_List; // 0x20

	// Methods

	// RVA: 0x45749CC Offset: 0x45749CC VA: 0x45749CC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4574DD8 Offset: 0x4574DD8 VA: 0x4574DD8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4574EAC Offset: 0x4574EAC VA: 0x4574EAC Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x4574F0C Offset: 0x4574F0C VA: 0x4574F0C
	public PresetAgentECAData GetPresetAgentECADataByQuestionId(uint questionId) { }

	// RVA: 0x4574FD0 Offset: 0x4574FD0 VA: 0x4574FD0
	public List<PresetAgentECAData> GetPresetAgentECADataList() { }

	// RVA: 0x4575030 Offset: 0x4575030 VA: 0x4575030
	public void .ctor() { }

	// RVA: 0x457512C Offset: 0x457512C VA: 0x457512C
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24974
{

	// Fields
	public static readonly PresetAgentECADataManager.<>c <>9; // 0x0
	public static Func<PresetAgentECAData, uint> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x457518C Offset: 0x457518C VA: 0x457518C
	private static void .cctor() { }

	// RVA: 0x45751F0 Offset: 0x45751F0 VA: 0x45751F0
	public void .ctor() { }

	// RVA: 0x45751F8 Offset: 0x45751F8 VA: 0x45751F8
	internal uint <OnInit>b__2_0(PresetAgentECAData value) { }
}
