// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInvUpgradeInfoPanelController : UIBaseController // TypeDefIndex: 17382
{

	// Fields
	private const int MAX_COMPLETE_GEM_COUNT = 3;
	private const int MAX_FRAG_GEM_COUNT = 2;
	private const int MAX_UPGRADE_LEVEL_COUNT = 5;
	private UIHudInvUpgradeInfoPanelView m_View; // 0xB0
	private InGameLevelUpgradeManager m_InGameLevelUpgradeManager; // 0xB8
	private List<UISprite> m_CompleteGemSpriteList; // 0xC0
	private List<UIButton> m_CompleteGemButtonList; // 0xC8
	private List<UISprite> m_FragGemSpriteList; // 0xD0
	private List<UIButton> m_FragGemButtonList; // 0xD8
	private List<UIHudInvUpgradeItemController> m_UpgradeItemControllers; // 0xE0
	private bool m_BRUpgradeSysOpen; // 0xE8
	private bool m_HasShowTutorial; // 0xE9

	// Methods

	// RVA: 0x222CB8C Offset: 0x222CB8C VA: 0x222CB8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x222CC40 Offset: 0x222CC40 VA: 0x222CC40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x222DEFC Offset: 0x222DEFC VA: 0x222DEFC
	public void CheckAndShowTutorial() { }

	// RVA: 0x222D4CC Offset: 0x222D4CC VA: 0x222D4CC
	private void InitUpgradeSource() { }

	// RVA: 0x222E060 Offset: 0x222E060 VA: 0x222E060
	private void OnCompleteGemButtonClicked() { }

	// RVA: 0x222E398 Offset: 0x222E398 VA: 0x222E398
	private void OnFragGemButtonClicked() { }

	// RVA: 0x222DA20 Offset: 0x222DA20 VA: 0x222DA20
	private void InitUpgradeLine() { }

	// RVA: 0x222E8E4 Offset: 0x222E8E4 VA: 0x222E8E4
	private void OnUpgradeLevelChanged(int level) { }

	// RVA: 0x222EE38 Offset: 0x222EE38 VA: 0x222EE38
	private void OnUpgradeCurLevelGenChanged(int gen) { }

	// RVA: 0x222EFC8 Offset: 0x222EFC8 VA: 0x222EFC8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x222F050 Offset: 0x222F050 VA: 0x222F050
	private void <CheckAndShowTutorial>b__14_0() { }

	// RVA: 0x222F108 Offset: 0x222F108 VA: 0x222F108
	public void <>iFixBaseProxy_OnUIInit() { }
}
