// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonYearRewardItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19013
{

	// Fields
	private UISeasonYearRewardItemView m_View; // 0xB0
	private UIStandardItemMiniController m_ItemCtrl; // 0xB8
	private const uint BigRewardHeroicCnt = 6;
	protected ClientActivityDesc m_TaskDesc; // 0xC0
	private bool m_IsBigReward; // 0xC8
	private uint m_SeasonYearId; // 0xCC
	private int m_Index; // 0xD0
	protected string FirstInAnim; // 0xD8
	protected string NormalInAnim; // 0xE0
	private uint m_AnimDelayCall; // 0xE8

	// Methods

	// RVA: 0x29D4510 Offset: 0x29D4510 VA: 0x29D4510
	public static ResourceID GetResourceID() { }

	// RVA: 0x29D45BC Offset: 0x29D45BC VA: 0x29D45BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29D4844 Offset: 0x29D4844 VA: 0x29D4844 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x29D490C Offset: 0x29D490C VA: 0x29D490C
	public void SetRewardView(ClientActivityDesc taskDesc, uint seasonYearId, int index) { }

	// RVA: 0x29D4F1C Offset: 0x29D4F1C VA: 0x29D4F1C
	public void PlayDelayShowAnim(ESeasonYearMainAnimType animType) { }

	// RVA: 0x29D50D0 Offset: 0x29D50D0 VA: 0x29D50D0
	private void DelayShowUIFX() { }

	// RVA: 0x29D515C Offset: 0x29D515C VA: 0x29D515C Slot: 58
	protected virtual void OnClaimBtnClick() { }

	// RVA: 0x29D5248 Offset: 0x29D5248 VA: 0x29D5248
	private void LogPreviewClick() { }

	// RVA: 0x29D53A8 Offset: 0x29D53A8 VA: 0x29D53A8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29D5490 Offset: 0x29D5490 VA: 0x29D5490 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x29D551C Offset: 0x29D551C VA: 0x29D551C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x29D55D8 Offset: 0x29D55D8 VA: 0x29D55D8
	private void <PlayDelayShowAnim>b__14_0() { }

	// RVA: 0x29D55DC Offset: 0x29D55DC VA: 0x29D55DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29D55E4 Offset: 0x29D55E4 VA: 0x29D55E4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
