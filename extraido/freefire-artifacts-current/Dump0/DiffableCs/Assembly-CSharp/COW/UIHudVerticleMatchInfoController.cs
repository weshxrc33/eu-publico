// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudVerticleMatchInfoController : UIBaseController // TypeDefIndex: 23947
{

	// Fields
	private UIHudVerticleMatchInfoView m_View; // 0xB0
	private int mSeconds; // 0xB8
	private StringBuilder m_Timer; // 0xC0
	private uint min; // 0xC8
	private uint sec; // 0xCC
	private List<UIHudCSPlayerStateInfoView> m_MyTeamViews; // 0xD0
	private List<UIHudCSPlayerStateInfoView> m_OppoTeamViews; // 0xD8
	private KOLJMDNLMBI m_Game; // 0xE0
	private int m_BaseTeamCount; // 0xE8
	private uint m_BaseItemSize; // 0xEC

	// Methods

	// RVA: 0x41F9E18 Offset: 0x41F9E18 VA: 0x41F9E18
	public static ResourceID GetResourceID() { }

	// RVA: 0x41F9ECC Offset: 0x41F9ECC VA: 0x41F9ECC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41FA838 Offset: 0x41FA838 VA: 0x41FA838 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x41FAA68 Offset: 0x41FAA68 VA: 0x41FAA68
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x41FAAD0 Offset: 0x41FAAD0 VA: 0x41FAAD0
	private void OnPlayerCountChanged(UiRushingpetsRoundplayercountContext ctx) { }

	// RVA: 0x41FB074 Offset: 0x41FB074 VA: 0x41FB074
	private void OnKillCountChange(KillOtherPlayerContext ctx) { }

	// RVA: 0x41FA8C4 Offset: 0x41FA8C4 VA: 0x41FA8C4
	public void SetMainUIData() { }

	// RVA: 0x41FB200 Offset: 0x41FB200 VA: 0x41FB200
	private void Update() { }

	// RVA: 0x41FAB80 Offset: 0x41FAB80 VA: 0x41FAB80
	private void SetTeamStatesUI(List<HMGPJFPFGNN> pids, List<UIHudCSPlayerStateInfoView> views, bool ascending = true) { }

	// RVA: 0x41FB460 Offset: 0x41FB460 VA: 0x41FB460
	public void .ctor() { }

	// RVA: 0x41FB54C Offset: 0x41FB54C VA: 0x41FB54C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41FB554 Offset: 0x41FB554 VA: 0x41FB554
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
