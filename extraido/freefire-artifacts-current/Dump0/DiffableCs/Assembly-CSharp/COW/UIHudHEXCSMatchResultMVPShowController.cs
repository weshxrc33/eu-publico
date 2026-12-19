// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudHEXCSMatchResultMVPShowController : UIHudMatchResultMVPShowController // TypeDefIndex: 17833
{

	// Fields
	private const int BuildIconCount = 5;
	private UIHudHEXCSMVPBuildView m_BuildView; // 0x128
	private readonly List<IHexBuildCardInfo> m_BuildCards; // 0x130
	private UIHexBRBuildTipsController m_BuildTips; // 0x138
	private UIClickMask m_BuildTipsClickMask; // 0x140

	// Methods

	// RVA: 0x246ECC8 Offset: 0x246ECC8 VA: 0x246ECC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x246ED74 Offset: 0x246ED74 VA: 0x246ED74 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x246EEF8 Offset: 0x246EEF8 VA: 0x246EEF8 Slot: 56
	public override void SetData(NDBAPALGBFN gameMode, TeammateStats mvpData, bool isWin) { }

	// RVA: 0x246F05C Offset: 0x246F05C VA: 0x246F05C
	private bool ShowBuild(UIHudMatchResultMVPShowView mvpView, uint[] buildCardIds) { }

	// RVA: 0x246F68C Offset: 0x246F68C VA: 0x246F68C
	private void OnBuildClick(GameObject go) { }

	// RVA: 0x246EDE0 Offset: 0x246EDE0 VA: 0x246EDE0
	private void CloseBuildTips() { }

	// RVA: 0x246FA64 Offset: 0x246FA64 VA: 0x246FA64
	public void .ctor() { }

	// RVA: 0x246FAF0 Offset: 0x246FAF0 VA: 0x246FAF0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x246FAF8 Offset: 0x246FAF8 VA: 0x246FAF8
	public void <>iFixBaseProxy_SetData(NDBAPALGBFN P0, TeammateStats P1, bool P2) { }
}
