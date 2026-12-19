// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBattleStyleScoreBoardBuildIconController : UIHUDCSScoreBoardBuildIconController // TypeDefIndex: 15998
{

	// Fields
	private bool m_BuildIconReady; // 0xC8
	private HMGPJFPFGNN m_BindPlayerID; // 0xD0
	private UIHudBattleStyleScoreBoardBuildIconView m_View; // 0xE8
	private UIModelLoadout m_ModelLoadout; // 0xF0
	private MOFLNNOHBOF m_BindPlayerModule; // 0xF8
	private string ExtraSkillDesc; // 0x100
	private bool m_IsPresetPickHide; // 0x108

	// Methods

	// RVA: 0x1BA6CB8 Offset: 0x1BA6CB8 VA: 0x1BA6CB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BA6D5C Offset: 0x1BA6D5C VA: 0x1BA6D5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BA6FE4 Offset: 0x1BA6FE4 VA: 0x1BA6FE4
	private void LoadBuildIcon() { }

	// RVA: 0x1BA71B8 Offset: 0x1BA71B8 VA: 0x1BA71B8
	private void RefreshLevelProperties() { }

	// RVA: 0x1BA7348 Offset: 0x1BA7348 VA: 0x1BA7348 Slot: 56
	protected override void OnBtnClick(GameObject go) { }

	// RVA: 0x1BA762C Offset: 0x1BA762C VA: 0x1BA762C Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x1BA795C Offset: 0x1BA795C VA: 0x1BA795C Slot: 58
	public override void BindPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x1BA76BC Offset: 0x1BA76BC VA: 0x1BA76BC
	private void BindPlayerModule() { }

	// RVA: 0x1BA7A98 Offset: 0x1BA7A98 VA: 0x1BA7A98
	private void ShowLoadout() { }

	// RVA: 0x1BA70F4 Offset: 0x1BA70F4 VA: 0x1BA70F4
	private void SetEmptyState() { }

	// RVA: 0x1BA7E18 Offset: 0x1BA7E18 VA: 0x1BA7E18
	private void OnPlayerLoadoutChanged(uint id) { }

	// RVA: 0x1BA7F8C Offset: 0x1BA7F8C VA: 0x1BA7F8C Slot: 59
	public override void SetPresetPickHideView(bool isPresetPickHide) { }

	// RVA: 0x1BA8030 Offset: 0x1BA8030 VA: 0x1BA8030
	public void .ctor() { }

	// RVA: 0x1BA80D8 Offset: 0x1BA80D8 VA: 0x1BA80D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BA80E0 Offset: 0x1BA80E0 VA: 0x1BA80E0
	public void <>iFixBaseProxy_OnBtnClick(GameObject P0) { }

	// RVA: 0x1BA80E8 Offset: 0x1BA80E8 VA: 0x1BA80E8
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x1BA80F0 Offset: 0x1BA80F0 VA: 0x1BA80F0
	public void <>iFixBaseProxy_BindPlayer(HMGPJFPFGNN P0) { }

	// RVA: 0x1BA8124 Offset: 0x1BA8124 VA: 0x1BA8124
	public void <>iFixBaseProxy_SetPresetPickHideView(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 15997
{

	// Fields
	public uint loadoutId; // 0x10

	// Methods

	// RVA: 0x1BA812C Offset: 0x1BA812C VA: 0x1BA812C
	public void .ctor() { }

	// RVA: 0x1BA8134 Offset: 0x1BA8134 VA: 0x1BA8134
	internal bool <ShowLoadout>b__0(Item x) { }
}
