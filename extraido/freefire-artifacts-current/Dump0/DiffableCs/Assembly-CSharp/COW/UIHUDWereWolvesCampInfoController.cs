// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDWereWolvesCampInfoController : UIBaseController // TypeDefIndex: 24030
{

	// Fields
	private UIHUDWereWolvesCampInfoView m_View; // 0xB0
	private KeyHelperWereWolvesCampHUD m_KeyHelper; // 0xB8
	private float m_EndTime; // 0xC0
	private float m_TotalTime; // 0xC4
	private int lastLeftTimeS; // 0xC8

	// Methods

	// RVA: 0x423D2E4 Offset: 0x423D2E4 VA: 0x423D2E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x423D390 Offset: 0x423D390 VA: 0x423D390 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x423D5E4 Offset: 0x423D5E4 VA: 0x423D5E4
	public void ShowData(bool isWolf, int wolfCount, List<byte> teammateWolfsColorIndex, float endTime, bool isPredictToolOwner) { }

	// RVA: 0x423DBD8 Offset: 0x423DBD8 VA: 0x423DBD8
	private void SetWolfTeamateInfo(List<byte> teammateWolfsColorIndex) { }

	// RVA: 0x423E004 Offset: 0x423E004 VA: 0x423E004
	private void Update() { }

	// RVA: 0x423D860 Offset: 0x423D860 VA: 0x423D860
	private void UpdateLeftTimeShow() { }

	// RVA: 0x423E064 Offset: 0x423E064 VA: 0x423E064
	public void .ctor() { }

	// RVA: 0x423E0FC Offset: 0x423E0FC VA: 0x423E0FC
	public void <>iFixBaseProxy_OnUIInit() { }
}
