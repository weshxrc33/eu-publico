// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileMultiTeamMatchResultPlayerItemController : UIProfileNormalMatchResultItemController // TypeDefIndex: 17607
{

	// Fields
	private MatchStats m_MatchStats; // 0x310
	protected ulong m_MatchID; // 0x318

	// Properties
	public TeammateStats DataInfo { get; }

	// Methods

	// RVA: 0x2381860 Offset: 0x2381860 VA: 0x2381860
	public TeammateStats get_DataInfo() { }

	// RVA: 0x23818C0 Offset: 0x23818C0 VA: 0x23818C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x238196C Offset: 0x238196C VA: 0x238196C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2381ADC Offset: 0x2381ADC VA: 0x2381ADC Slot: 69
	public override void ShowReportButton(bool show) { }

	// RVA: 0x2381D08 Offset: 0x2381D08 VA: 0x2381D08 Slot: 90
	protected override void OnClickReportBtn() { }

	// RVA: 0x23820FC Offset: 0x23820FC VA: 0x23820FC
	public void SetMatchData(MatchStats state, ulong id) { }

	// RVA: 0x2382188 Offset: 0x2382188 VA: 0x2382188 Slot: 78
	protected override void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x23822E0 Offset: 0x23822E0 VA: 0x23822E0
	public void .ctor() { }

	// RVA: 0x23822E8 Offset: 0x23822E8 VA: 0x23822E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23822F0 Offset: 0x23822F0 VA: 0x23822F0
	public void <>iFixBaseProxy_ShowReportButton(bool P0) { }

	// RVA: 0x23822F8 Offset: 0x23822F8 VA: 0x23822F8
	public void <>iFixBaseProxy_OnClickReportBtn() { }

	// RVA: 0x2382300 Offset: 0x2382300 VA: 0x2382300
	public void <>iFixBaseProxy_OnSetPlayerData(TeammateStats P0, bool P1) { }
}
