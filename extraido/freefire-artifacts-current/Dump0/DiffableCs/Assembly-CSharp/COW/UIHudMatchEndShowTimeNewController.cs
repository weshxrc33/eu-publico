// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMatchEndShowTimeNewController : UIHudMatchEndShowTimeController // TypeDefIndex: 21646
{

	// Fields
	private uint m_DelayCallFeedbackIcon; // 0x118
	private bool m_ShowSkin; // 0x11C
	private uint[] m_GroupMedals; // 0x120
	private List<string> feedbackItems; // 0x128
	private UIHud2NBGPMatchEndBooyahSkinView m_CurSkinComponent; // 0x130

	// Methods

	// RVA: 0x36E58B4 Offset: 0x36E58B4 VA: 0x36E58B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x36E5960 Offset: 0x36E5960 VA: 0x36E5960 Slot: 60
	protected override void CreateView() { }

	// RVA: 0x36E5ABC Offset: 0x36E5ABC VA: 0x36E5ABC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36E6028 Offset: 0x36E6028 VA: 0x36E6028
	private void OnItemFinish() { }

	// RVA: 0x36E61FC Offset: 0x36E61FC VA: 0x36E61FC
	private void PlaySkinTweenAnim() { }

	// RVA: 0x36E6398 Offset: 0x36E6398 VA: 0x36E6398
	private void HandleShowEasterEggTelescopeHud() { }

	// RVA: 0x36E6588 Offset: 0x36E6588 VA: 0x36E6588
	private void ShowEasterEggTelescopeHud() { }

	// RVA: 0x36E65F8 Offset: 0x36E65F8 VA: 0x36E65F8
	private void OnItemShow(int index) { }

	// RVA: 0x36E67CC Offset: 0x36E67CC VA: 0x36E67CC Slot: 62
	protected override void OnProcessAnimEvt(string animEvt) { }

	// RVA: 0x36E6934 Offset: 0x36E6934 VA: 0x36E6934 Slot: 64
	protected override void PlayAnimation() { }

	// RVA: 0x36E6BB4 Offset: 0x36E6BB4 VA: 0x36E6BB4 Slot: 67
	protected override void ShowGroupMedals(List<byte> groupMedals) { }

	// RVA: 0x36E7228 Offset: 0x36E7228 VA: 0x36E7228
	private void OnShowFeedbackEndIcon() { }

	// RVA: 0x36E73F0 Offset: 0x36E73F0 VA: 0x36E73F0 Slot: 61
	protected override void ShowSkinBooyahView(bool win) { }

	// RVA: 0x36E74F8 Offset: 0x36E74F8 VA: 0x36E74F8
	private bool TryShowSkinBooyah(bool win) { }

	// RVA: 0x36E7F98 Offset: 0x36E7F98 VA: 0x36E7F98
	private void GetFinalShotBooyahSkinRes(Player player, ref ResourceID uiSkinRes, ref ResourceID audioResId) { }

	// RVA: 0x36E7BB0 Offset: 0x36E7BB0 VA: 0x36E7BB0
	private void GetAcvititySkinRes(Player player, ref ResourceID uiSkinRes, ref ResourceID audioSkinRes) { }

	// RVA: 0x36E81B0 Offset: 0x36E81B0 VA: 0x36E81B0
	private void MoveSkinBooyahView() { }

	// RVA: 0x36E5D4C Offset: 0x36E5D4C VA: 0x36E5D4C
	private void RefreshUISkinChange() { }

	// RVA: 0x36E8288 Offset: 0x36E8288 VA: 0x36E8288
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x36E8314 Offset: 0x36E8314 VA: 0x36E8314
	private void <OnItemFinish>b__5_0() { }

	// RVA: 0x36E8400 Offset: 0x36E8400 VA: 0x36E8400
	public void <>iFixBaseProxy_CreateView() { }

	// RVA: 0x36E8408 Offset: 0x36E8408 VA: 0x36E8408
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36E8410 Offset: 0x36E8410 VA: 0x36E8410
	public void <>iFixBaseProxy_OnProcessAnimEvt(string P0) { }

	// RVA: 0x36E8418 Offset: 0x36E8418 VA: 0x36E8418
	public void <>iFixBaseProxy_PlayAnimation() { }

	// RVA: 0x36E8420 Offset: 0x36E8420 VA: 0x36E8420
	public void <>iFixBaseProxy_ShowGroupMedals(List<byte> P0) { }

	// RVA: 0x36E8428 Offset: 0x36E8428 VA: 0x36E8428
	public void <>iFixBaseProxy_ShowSkinBooyahView(bool P0) { }
}
