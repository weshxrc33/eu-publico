// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDRushingPetsMatchInfoController : UIBaseController // TypeDefIndex: 18493
{

	// Fields
	private UIHUDRushingPetsMatchInfoView m_View; // 0xB0
	private PKMHEDHEFEB m_CurPhaseType; // 0xB8
	private float m_EndTime; // 0xBC
	private Dictionary<string, RushingPetsLevelData> m_LevelMap; // 0xC0
	private float m_LastSecond; // 0xC8

	// Methods

	// RVA: 0x27B8EC8 Offset: 0x27B8EC8 VA: 0x27B8EC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x27B8F74 Offset: 0x27B8F74 VA: 0x27B8F74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27B9710 Offset: 0x27B9710 VA: 0x27B9710 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x27B9A94 Offset: 0x27B9A94 VA: 0x27B9A94
	private void OnNewPhase(uint id) { }

	// RVA: 0x27B9CE8 Offset: 0x27B9CE8 VA: 0x27B9CE8
	private void OnPhaseEndTimeCome(float value) { }

	// RVA: 0x27B9D5C Offset: 0x27B9D5C VA: 0x27B9D5C
	private void OnRoundAndTypeCome(UiRushingpetsRoundidandtypeContext ctx) { }

	// RVA: 0x27BA2F8 Offset: 0x27BA2F8 VA: 0x27BA2F8
	private void OnRoundPlayerCountCome(UiRushingpetsRoundplayercountContext ctx) { }

	// RVA: 0x27BA404 Offset: 0x27BA404 VA: 0x27BA404
	private void Update() { }

	// RVA: 0x27BA604 Offset: 0x27BA604 VA: 0x27BA604
	private void OnScoreChanged(PlayerScoreChangedContext ctx) { }

	// RVA: 0x27B9514 Offset: 0x27B9514 VA: 0x27B9514
	private void InitLevelData() { }

	// RVA: 0x27BA6AC Offset: 0x27BA6AC VA: 0x27BA6AC
	public void .ctor() { }

	// RVA: 0x27BA764 Offset: 0x27BA764 VA: 0x27BA764
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27BA76C Offset: 0x27BA76C VA: 0x27BA76C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
