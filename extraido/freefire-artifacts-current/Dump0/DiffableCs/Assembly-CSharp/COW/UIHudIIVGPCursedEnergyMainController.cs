// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudIIVGPCursedEnergyMainController : UIBaseController // TypeDefIndex: 17152
{

	// Fields
	public const uint VISIBILITY_STATE_Hide_All = 268435456;
	public const uint VISIBILITY_STATE_MatchEnd_Hide = 268435456;
	private List<UIHudIIVGPCursedEnergyMainItem> m_Items; // 0xB0
	private UIHudIIVGPCursedEnergyMainView m_View; // 0xB8
	private PEFGJHINPII m_Module; // 0xC0
	private bool m_InitFinish; // 0xC8
	private List<uint> m_SkillIds; // 0xD0
	private VisualInstanceHolder m_UnlockHolder; // 0xD8
	private bool m_HasNewSelectSkill; // 0xE0
	private uint m_HudEffect; // 0xE4

	// Methods

	// RVA: 0x20EA2A0 Offset: 0x20EA2A0 VA: 0x20EA2A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x20EA34C Offset: 0x20EA34C VA: 0x20EA34C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20EA4C8 Offset: 0x20EA4C8 VA: 0x20EA4C8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x20EABE0 Offset: 0x20EABE0 VA: 0x20EABE0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20EAC68 Offset: 0x20EAC68 VA: 0x20EAC68
	private void OnSkillUnlock(uint id) { }

	// RVA: 0x20EAFCC Offset: 0x20EAFCC VA: 0x20EAFCC
	private void OnItemLevelUpClick(uint id) { }

	// RVA: 0x20EB17C Offset: 0x20EB17C VA: 0x20EB17C
	private void OnItemUnlockClick(uint id) { }

	// RVA: 0x20EB2B8 Offset: 0x20EB2B8 VA: 0x20EB2B8
	private void OnSelectClick(uint id) { }

	// RVA: 0x20EB340 Offset: 0x20EB340 VA: 0x20EB340
	private void OnItemDetailClick(uint id, Vector3 btnPos) { }

	// RVA: 0x20EB108 Offset: 0x20EB108 VA: 0x20EB108
	private void HideItemDetail() { }

	// RVA: 0x20EB618 Offset: 0x20EB618 VA: 0x20EB618
	private void OnShowIIVGPMain(bool show) { }

	// RVA: 0x20EC774 Offset: 0x20EC774 VA: 0x20EC774
	private void OnBtnBgClick() { }

	// RVA: 0x20EC7D4 Offset: 0x20EC7D4 VA: 0x20EC7D4
	private void OnBtnCloseClick() { }

	// RVA: 0x20EC8F8 Offset: 0x20EC8F8 VA: 0x20EC8F8
	private void OnCursedEnergyNumChange(uint oldValue, uint newValue) { }

	// RVA: 0x20EC974 Offset: 0x20EC974 VA: 0x20EC974
	private void OnSkillChange() { }

	// RVA: 0x20EC9D4 Offset: 0x20EC9D4 VA: 0x20EC9D4
	private void OnEquipChange(GEvent data) { }

	// RVA: 0x20ECB90 Offset: 0x20ECB90 VA: 0x20ECB90
	private void OnCurSelectSkillChange(uint skill) { }

	// RVA: 0x20ECC04 Offset: 0x20ECC04 VA: 0x20ECC04
	private void OnCostChange() { }

	// RVA: 0x20EB6A0 Offset: 0x20EB6A0 VA: 0x20EB6A0
	private void RefreshUI() { }

	// RVA: 0x20ECC64 Offset: 0x20ECC64 VA: 0x20ECC64 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x20ECD7C Offset: 0x20ECD7C VA: 0x20ECD7C
	public void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x20ECF14 Offset: 0x20ECF14 VA: 0x20ECF14
	private void OnLocalPlayerDead() { }

	// RVA: 0x20ECFC8 Offset: 0x20ECFC8 VA: 0x20ECFC8
	private void OnPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x20ED128 Offset: 0x20ED128 VA: 0x20ED128
	public void .ctor() { }

	// RVA: 0x20ED1B0 Offset: 0x20ED1B0 VA: 0x20ED1B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20ED1B8 Offset: 0x20ED1B8 VA: 0x20ED1B8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x20ED1C0 Offset: 0x20ED1C0 VA: 0x20ED1C0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x20ED1C8 Offset: 0x20ED1C8 VA: 0x20ED1C8
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 17150
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x210F19C Offset: 0x210F19C VA: 0x210F19C
	public void .ctor() { }

	// RVA: 0x210F1A4 Offset: 0x210F1A4 VA: 0x210F1A4
	internal bool <OnSkillUnlock>b__0(uint value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 17151
{

	// Fields
	public uint id; // 0x10
	public UIHudIIVGPCursedEnergyMainItem item; // 0x18
	public UIHudIIVGPCursedEnergyMainController <>4__this; // 0x20

	// Methods

	// RVA: 0x210F1B4 Offset: 0x210F1B4 VA: 0x210F1B4
	public void .ctor() { }

	// RVA: 0x210F1BC Offset: 0x210F1BC VA: 0x210F1BC
	internal void <RefreshUI>b__0() { }

	// RVA: 0x210F1E0 Offset: 0x210F1E0 VA: 0x210F1E0
	internal void <RefreshUI>b__1() { }

	// RVA: 0x210F23C Offset: 0x210F23C VA: 0x210F23C
	internal void <RefreshUI>b__2() { }

	// RVA: 0x210F260 Offset: 0x210F260 VA: 0x210F260
	internal void <RefreshUI>b__3() { }
}
