// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITwentySevenSeasonYearPopUpController : UIPopupWindowController // TypeDefIndex: 19029
{

	// Fields
	private const float m_CloseDelayAfterAnim = 0;
	private UITwentySevenSeasonYearPopUpView m_View; // 0xF0
	private uint m_CloseDelayCall; // 0xF8
	private bool m_GoToLadderMatchOnClose; // 0xFC
	private UINavigationUtil.UINavigationLadderMatchType m_LadderMatchType; // 0x100
	[CompilerGenerated]
	private UIBaseNavigationController <LadderMatchNavigation>k__BackingField; // 0x108

	// Properties
	public UIBaseNavigationController LadderMatchNavigation { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x29FF57C Offset: 0x29FF57C VA: 0x29FF57C
	public UIBaseNavigationController get_LadderMatchNavigation() { }

	[CompilerGenerated]
	// RVA: 0x29FF584 Offset: 0x29FF584 VA: 0x29FF584
	private void set_LadderMatchNavigation(UIBaseNavigationController value) { }

	// RVA: 0x29FF590 Offset: 0x29FF590 VA: 0x29FF590
	public static ResourceID GetResourceID() { }

	// RVA: 0x29FF644 Offset: 0x29FF644 VA: 0x29FF644 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29FF874 Offset: 0x29FF874 VA: 0x29FF874 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x29FF9B8 Offset: 0x29FF9B8 VA: 0x29FF9B8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x29FFBC8 Offset: 0x29FFBC8 VA: 0x29FFBC8 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x29FFC24 Offset: 0x29FFC24 VA: 0x29FFC24 Slot: 65
	public override void BeforeForceClose() { }

	// RVA: 0x29FFC90 Offset: 0x29FFC90 VA: 0x29FFC90
	public void PlayAndGoToLadderMatch(UINavigationUtil.UINavigationLadderMatchType ladderMatchType) { }

	// RVA: 0x29FF8E0 Offset: 0x29FF8E0 VA: 0x29FF8E0
	private void LoadCdnBg() { }

	// RVA: 0x29FFE8C Offset: 0x29FFE8C VA: 0x29FFE8C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x29FFE94 Offset: 0x29FFE94 VA: 0x29FFE94
	private void <PlayAndGoToLadderMatch>b__15_0() { }

	// RVA: 0x29FFE9C Offset: 0x29FFE9C VA: 0x29FFE9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29FFEA4 Offset: 0x29FFEA4 VA: 0x29FFEA4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x29FFEAC Offset: 0x29FFEAC VA: 0x29FFEAC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x29FFEB4 Offset: 0x29FFEB4 VA: 0x29FFEB4
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x29FFEBC Offset: 0x29FFEBC VA: 0x29FFEBC
	public void <>iFixBaseProxy_BeforeForceClose() { }
}
