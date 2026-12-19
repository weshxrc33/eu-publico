// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClimbingTriggerSettingManager : SingletonModule<ClimbingTriggerSettingManager> // TypeDefIndex: 12151
{

	// Fields
	private Dictionary<uint, ClimbingTriggerSettingData> m_ClimbingTriggerSettings; // 0x18

	// Methods

	// RVA: 0x5346F8C Offset: 0x5346F8C VA: 0x5346F8C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x5346FE0 Offset: 0x5346FE0 VA: 0x5346FE0
	private uint MakeDataKey(uint map_config_id, uint climbing_trigger_id) { }

	// RVA: 0x534705C Offset: 0x534705C VA: 0x534705C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x53473B8 Offset: 0x53473B8 VA: 0x53473B8
	public ClimbingTriggerSettingData GetClimbingTriggerSetting(uint map_id, uint mode_id, uint climbing_trigger_id) { }

	// RVA: 0x53474F4 Offset: 0x53474F4 VA: 0x53474F4
	public void .ctor() { }
}
