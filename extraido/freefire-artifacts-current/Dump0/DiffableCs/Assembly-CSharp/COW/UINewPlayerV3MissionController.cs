// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3MissionController : UIBaseController, IEasyList // TypeDefIndex: 18115
{

	// Fields
	private UINewPlayerV3MissionItemController m_DailyBigRewardMission; // 0xB0
	private List<NewPlayerMissionData> m_NormalMissionDataList; // 0xB8
	private UINewPlayerV3MissionView m_View; // 0xC0
	private UIModelNewPlayerV3 m_ModelNewPlayerV3; // 0xC8
	private const int OLD_MISSION_NUM = 3;
	private int m_CurDay; // 0xD0
	private int m_DeafultVerticalLineHeight; // 0xD4
	private float m_DeafultHorizontalLineLocalPosY; // 0xD8
	private int THREE_MISSION_VERTICAL_LINE_HEIGHT; // 0xDC
	private float THREE_MISSION_HORIZONTAL_LINE_LOCALPOSY; // 0xE0

	// Methods

	// RVA: 0x26418E4 Offset: 0x26418E4 VA: 0x26418E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2641990 Offset: 0x2641990 VA: 0x2641990 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2641BBC Offset: 0x2641BBC VA: 0x2641BBC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2641C5C Offset: 0x2641C5C VA: 0x2641C5C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2641CC0 Offset: 0x2641CC0 VA: 0x2641CC0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2641D24 Offset: 0x2641D24 VA: 0x2641D24
	public void SetViewData(int day) { }

	// RVA: 0x2642410 Offset: 0x2642410 VA: 0x2642410
	public void AdjustMissionConPosition(float offsetY) { }

	// RVA: 0x26422B8 Offset: 0x26422B8 VA: 0x26422B8
	private void SetLineBg(int missionsCount) { }

	// RVA: 0x26425E8 Offset: 0x26425E8 VA: 0x26425E8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2642658 Offset: 0x2642658 VA: 0x2642658 Slot: 58
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2642738 Offset: 0x2642738 VA: 0x2642738
	public void .ctor() { }

	// RVA: 0x2642800 Offset: 0x2642800 VA: 0x2642800
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2642808 Offset: 0x2642808 VA: 0x2642808
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2642810 Offset: 0x2642810 VA: 0x2642810
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2642818 Offset: 0x2642818 VA: 0x2642818
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
