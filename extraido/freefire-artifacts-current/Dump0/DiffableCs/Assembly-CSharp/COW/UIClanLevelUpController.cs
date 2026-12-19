// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClanLevelUpController : UIPopupWindowController // TypeDefIndex: 20066
{

	// Fields
	private UIClanLevelUpViewExt m_View; // 0xF0
	private UIModelClan m_ModelClan; // 0xF8
	private UIModelMall m_ModelMall; // 0x100
	private bool m_IsAnimFinshed; // 0x108
	private uint m_animFinishDelayCall; // 0x10C
	private List<UIClanWarLeaderboardMemberController> m_MemberList; // 0x110
	private const int MAX_RANK_COUNT = 3;

	// Methods

	// RVA: 0x2EE76D8 Offset: 0x2EE76D8 VA: 0x2EE76D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EE7784 Offset: 0x2EE7784 VA: 0x2EE7784 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EE7CB8 Offset: 0x2EE7CB8 VA: 0x2EE7CB8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2EE7D84 Offset: 0x2EE7D84 VA: 0x2EE7D84 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2EE7DE4 Offset: 0x2EE7DE4 VA: 0x2EE7DE4
	public void SetLevelData(ClanInfo clanInfo) { }

	// RVA: 0x2EE9920 Offset: 0x2EE9920 VA: 0x2EE9920
	private void TryShowClanActiveInternalRank() { }

	// RVA: 0x2EE9E2C Offset: 0x2EE9E2C VA: 0x2EE9E2C
	private void TryShowNoActivenessChange() { }

	// RVA: 0x2EE9F04 Offset: 0x2EE9F04 VA: 0x2EE9F04
	private void OnGotoClanMallBtnClick() { }

	// RVA: 0x2EE9FDC Offset: 0x2EE9FDC VA: 0x2EE9FDC
	private void OnGotoActiveBtnClick() { }

	// RVA: 0x2EEA0C4 Offset: 0x2EEA0C4 VA: 0x2EEA0C4
	private void OnShareBtnClick() { }

	// RVA: 0x2EEA204 Offset: 0x2EEA204 VA: 0x2EEA204
	private void OnCloseBtnClick() { }

	// RVA: 0x2EEA280 Offset: 0x2EEA280 VA: 0x2EEA280 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2EEA334 Offset: 0x2EEA334 VA: 0x2EEA334 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2EEA45C Offset: 0x2EEA45C VA: 0x2EEA45C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2EEA4E8 Offset: 0x2EEA4E8 VA: 0x2EEA4E8
	private void <SetLevelData>b__11_0() { }

	// RVA: 0x2EEA4F4 Offset: 0x2EEA4F4 VA: 0x2EEA4F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EEA4FC Offset: 0x2EEA4FC VA: 0x2EEA4FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2EEA504 Offset: 0x2EEA504 VA: 0x2EEA504
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x2EEA50C Offset: 0x2EEA50C VA: 0x2EEA50C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2EEA514 Offset: 0x2EEA514 VA: 0x2EEA514
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
