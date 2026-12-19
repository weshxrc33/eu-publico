// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSPeakTournamentRankIconController : UIBaseController // TypeDefIndex: 17253
{

	// Fields
	private UICSPeakTournamentRankIconView m_View; // 0xB0
	private GameObject m_VFX; // 0xB8
	public bool ShowUIFX; // 0xC0

	// Methods

	// RVA: 0x21869F8 Offset: 0x21869F8 VA: 0x21869F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2186AAC Offset: 0x2186AAC VA: 0x2186AAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2186CA0 Offset: 0x2186CA0 VA: 0x2186CA0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2185B7C Offset: 0x2185B7C VA: 0x2185B7C
	public void SetCSPeakTournamentViewData(uint points, uint rankPos = 0, bool isMAXUnlimited = true) { }

	// RVA: 0x2186F5C Offset: 0x2186F5C VA: 0x2186F5C
	public void SetCSPeakTournamentRankViewData(AccountInfoBasic info) { }

	// RVA: 0x2187030 Offset: 0x2187030 VA: 0x2187030
	public void SetCSPeakTournamentHistoryViewData(PlayerCSPeakStatsHistory historyInfo) { }

	// RVA: 0x2186D04 Offset: 0x2186D04 VA: 0x2186D04
	private void SetCSPeakTournamentRankIcon(uint points) { }

	// RVA: 0x2187198 Offset: 0x2187198 VA: 0x2187198
	public void .ctor() { }

	// RVA: 0x2187230 Offset: 0x2187230 VA: 0x2187230
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2187238 Offset: 0x2187238 VA: 0x2187238
	public void <>iFixBaseProxy_OnUIDestory() { }
}
