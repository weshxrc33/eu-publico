// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCOneTeamMatchResultItemController : UIHudMatchResultItemBaseController // TypeDefIndex: 17919
{

	// Fields
	private UIHudUGCSingleFightMatchResultItemView m_View; // 0x2A0
	[CompilerGenerated]
	private ulong <AccountID>k__BackingField; // 0x2A8

	// Properties
	public ulong AccountID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x24E61BC Offset: 0x24E61BC VA: 0x24E61BC
	public ulong get_AccountID() { }

	[CompilerGenerated]
	// RVA: 0x24E61C4 Offset: 0x24E61C4 VA: 0x24E61C4
	private void set_AccountID(ulong value) { }

	// RVA: 0x24E61CC Offset: 0x24E61CC VA: 0x24E61CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x24E6278 Offset: 0x24E6278 VA: 0x24E6278 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24E6544 Offset: 0x24E6544 VA: 0x24E6544 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x24E6644 Offset: 0x24E6644 VA: 0x24E6644 Slot: 84
	protected override void OnSetPlayerData(UGCPlayerStats playerStats, bool single) { }

	// RVA: 0x24E67B4 Offset: 0x24E67B4 VA: 0x24E67B4
	private void UpdatePlayerInnerUI(UGCPlayerStats playerStats) { }

	// RVA: 0x24E6B38 Offset: 0x24E6B38 VA: 0x24E6B38
	private void ShowBannerVFX(bool show) { }

	// RVA: 0x24E6C2C Offset: 0x24E6C2C VA: 0x24E6C2C
	public void .ctor() { }

	// RVA: 0x24E6C34 Offset: 0x24E6C34 VA: 0x24E6C34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24E6C3C Offset: 0x24E6C3C VA: 0x24E6C3C
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x24E6C44 Offset: 0x24E6C44 VA: 0x24E6C44
	public void <>iFixBaseProxy_OnSetPlayerData(UGCPlayerStats P0, bool P1) { }
}
