// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCrossModeTipController : UIBaseController // TypeDefIndex: 21288
{

	// Fields
	private UIHudCrossModeTipView m_View; // 0xB0
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xB8
	private UIModelLadderMatch m_ModelLadderBR; // 0xC0
	private ELadderRankStages m_CurRankStage; // 0xC8
	private UIBRRankIconController m_BRRankIconController; // 0xD0
	private UICSRankIconController m_CSRankIconController; // 0xD8
	private float m_TimeShowCrossModeView; // 0xE0
	private uint m_ShowCrossModeViewDelayCall; // 0xE4
	public const string HEROIC_ANIM_CLIP = "UIFX_UIHudCrossModeTippHeroic_In";
	public const string MASTER_ANIM_CLIP = "UIFX_UIHudCrossModeTippMaster_In";

	// Methods

	// RVA: 0x34A78F0 Offset: 0x34A78F0 VA: 0x34A78F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x34A799C Offset: 0x34A799C VA: 0x34A799C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34A7BD0 Offset: 0x34A7BD0 VA: 0x34A7BD0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34A7CF8 Offset: 0x34A7CF8 VA: 0x34A7CF8
	public void SetViewData(JAOINJHFCPM matchMode, int depth, ELadderRankStages rankStage) { }

	// RVA: 0x34A8704 Offset: 0x34A8704 VA: 0x34A8704
	public void PlayCrossModeAnim() { }

	// RVA: 0x34A7C3C Offset: 0x34A7C3C VA: 0x34A7C3C
	private void CancelShowCrossModeViewDelayCall() { }

	// RVA: 0x34A8898 Offset: 0x34A8898 VA: 0x34A8898
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34A8930 Offset: 0x34A8930 VA: 0x34A8930
	private void <PlayCrossModeAnim>b__14_0() { }

	// RVA: 0x34A8A4C Offset: 0x34A8A4C VA: 0x34A8A4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34A8A54 Offset: 0x34A8A54 VA: 0x34A8A54
	public void <>iFixBaseProxy_OnUIDestory() { }
}
