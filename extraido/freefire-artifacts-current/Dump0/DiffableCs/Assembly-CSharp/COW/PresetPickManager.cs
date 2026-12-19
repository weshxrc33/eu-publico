// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PresetPickManager : SingletonModule<PresetPickManager> // TypeDefIndex: 13784
{

	// Fields
	private float PresetSkillLastRequestTime; // 0x14
	private float PresetLoadoutLastRequestTime; // 0x18
	private float PresetChangingStateSyncInterval; // 0x1C
	private List<PresetPickData> m_PresetPickDataList; // 0x20

	// Methods

	// RVA: 0x6A1F7E4 Offset: 0x6A1F7E4 VA: 0x6A1F7E4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x6A1F838 Offset: 0x6A1F838 VA: 0x6A1F838 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x6A1F900 Offset: 0x6A1F900 VA: 0x6A1F900
	public bool SendPresetSkillChooseRequest(uint presetId) { }

	// RVA: 0x6A1FB18 Offset: 0x6A1FB18 VA: 0x6A1FB18
	public bool SendPresetLoadoutChooseRequest(uint loadoutId) { }

	// RVA: 0x6A1FD30 Offset: 0x6A1FD30 VA: 0x6A1FD30
	public bool SyncChangingState(bool forceSync, bool isChangingSkill, bool isChangingLoadout) { }

	// RVA: 0x6A1FF5C Offset: 0x6A1FF5C VA: 0x6A1FF5C
	public bool CheckPlayerNeedAutoOpenPresetPick() { }

	// RVA: 0x6A204FC Offset: 0x6A204FC VA: 0x6A204FC
	private uint GetCurPlayerPresetPickParam(uint gameMode, uint matchMode) { }

	// RVA: 0x6A20700 Offset: 0x6A20700 VA: 0x6A20700
	public void .ctor() { }
}
