// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudClanGameInfoController : UIBaseController // TypeDefIndex: 21229
{

	// Fields
	private UIHudClanGameInfoView m_View; // 0xB0
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xB8
	private const uint TOPITEMCOUNT = 3;
	private Vector2 NORMALITEM_SIZE; // 0xC0
	private ulong m_StartShowTime; // 0xC8
	private ulong m_ShowTime; // 0xD0
	private bool m_firstHidePage; // 0xD8

	// Methods

	// RVA: 0x3471224 Offset: 0x3471224 VA: 0x3471224
	public static ResourceID GetResourceID() { }

	// RVA: 0x34712D0 Offset: 0x34712D0 VA: 0x34712D0
	private void SetControlStatus() { }

	// RVA: 0x3471418 Offset: 0x3471418 VA: 0x3471418 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3471A10 Offset: 0x3471A10 VA: 0x3471A10 Slot: 39
	public override void Show() { }

	// RVA: 0x3471A7C Offset: 0x3471A7C VA: 0x3471A7C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3471BB8 Offset: 0x3471BB8 VA: 0x3471BB8 Slot: 40
	public override void Hide() { }

	// RVA: 0x3471D18 Offset: 0x3471D18 VA: 0x3471D18
	private void ShowRankBtn() { }

	// RVA: 0x3471740 Offset: 0x3471740 VA: 0x3471740
	private void InitGameInfoItemTemplate() { }

	// RVA: 0x3471820 Offset: 0x3471820 VA: 0x3471820
	private void InitGameInfoItemList() { }

	// RVA: 0x3471D8C Offset: 0x3471D8C VA: 0x3471D8C
	private void ScrollToMyClan() { }

	// RVA: 0x3471EAC Offset: 0x3471EAC VA: 0x3471EAC
	private void RefreshView() { }

	// RVA: 0x3471F08 Offset: 0x3471F08 VA: 0x3471F08 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3471F6C Offset: 0x3471F6C VA: 0x3471F6C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3471FD0 Offset: 0x3471FD0 VA: 0x3471FD0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3472034 Offset: 0x3472034 VA: 0x3472034
	public void SetViewData() { }

	// RVA: 0x3472090 Offset: 0x3472090 VA: 0x3472090
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3472120 Offset: 0x3472120 VA: 0x3472120
	private UITable2.IUITable2Item <InitGameInfoItemTemplate>b__14_0() { }

	// RVA: 0x34721D4 Offset: 0x34721D4 VA: 0x34721D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34721DC Offset: 0x34721DC VA: 0x34721DC
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x34721E4 Offset: 0x34721E4 VA: 0x34721E4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x34721EC Offset: 0x34721EC VA: 0x34721EC
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x34721F4 Offset: 0x34721F4 VA: 0x34721F4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x34721FC Offset: 0x34721FC VA: 0x34721FC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3472204 Offset: 0x3472204 VA: 0x3472204
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
