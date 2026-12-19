// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDStationBattleTipController : UIBaseController // TypeDefIndex: 16605
{

	// Fields
	public const uint VISIBILITY_STATE_KillCam_Hide = 268435456;
	public const uint VISIBILITY_STATE_Hide_All = 268435456;
	public const uint VISIBILITY_STATE_MatchEnd_Hide = 268435456;
	private UIHUDStationBattleTipView m_View; // 0xB0
	private float m_EndTime; // 0xB8
	private UITimeLabelHelper m_TimeHelper; // 0xC0
	private Dictionary<int, int> m_EnterStationUIDAndWaveIndex; // 0xC8

	// Methods

	// RVA: 0x1E54D58 Offset: 0x1E54D58 VA: 0x1E54D58
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E54E04 Offset: 0x1E54E04 VA: 0x1E54E04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E54FA0 Offset: 0x1E54FA0 VA: 0x1E54FA0
	public void RefreshState(int stationUID, int stationWaveIndex, HKLBNPLILLP teamState, float endTimeSec) { }

	// RVA: 0x1E55394 Offset: 0x1E55394 VA: 0x1E55394
	private void Update() { }

	// RVA: 0x1E55478 Offset: 0x1E55478 VA: 0x1E55478
	private void ProcessFightSound(int stationUID, int stationWaveIndex) { }

	// RVA: 0x1E5560C Offset: 0x1E5560C VA: 0x1E5560C Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x1E55764 Offset: 0x1E55764 VA: 0x1E55764
	public void .ctor() { }

	// RVA: 0x1E5581C Offset: 0x1E5581C VA: 0x1E5581C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E55824 Offset: 0x1E55824 VA: 0x1E55824
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}
