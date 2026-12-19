// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPresetPickTeammateInfoController : UIBaseController // TypeDefIndex: 21842
{

	// Fields
	private UIHudPresetPickTeammateInfoView m_View; // 0xB0
	private UIHudPresetPickSkillItemController m_SkillItemCtrl; // 0xB8
	private uint m_ChangingSkillVFXHolderID; // 0xC0
	private uint m_ChangingLoadoutVFXHolderID; // 0xC4
	private uint m_ChangeSuccessSkillVFXHolderID; // 0xC8
	private uint m_ChangeSuccessLoadoutVFXHolderID; // 0xCC
	private HMGPJFPFGNN m_PlayerID; // 0xD0
	private string m_PlayerName; // 0xE8

	// Methods

	// RVA: 0x380B0A0 Offset: 0x380B0A0 VA: 0x380B0A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x380B154 Offset: 0x380B154 VA: 0x380B154 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x380B2F0 Offset: 0x380B2F0 VA: 0x380B2F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x380B4F8 Offset: 0x380B4F8 VA: 0x380B4F8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3805014 Offset: 0x3805014 VA: 0x3805014
	public void SetViewData(HMGPJFPFGNN playerID) { }

	// RVA: 0x3806690 Offset: 0x3806690 VA: 0x3806690
	public void RefreshPlayerActiveSkill(bool needRefreshVFX = false) { }

	// RVA: 0x3807A18 Offset: 0x3807A18 VA: 0x3807A18
	public void RefreshPlayerLoadout(bool needRefreshVFX = false) { }

	// RVA: 0x380B8C0 Offset: 0x380B8C0 VA: 0x380B8C0
	private void ShowEmptyLoadoutIcon(bool show) { }

	// RVA: 0x380B5D0 Offset: 0x380B5D0 VA: 0x380B5D0
	private void RefreshChangingVFXView() { }

	// RVA: 0x38083D8 Offset: 0x38083D8 VA: 0x38083D8
	public void SetIsChangingSkillVFXView(bool isChanging) { }

	// RVA: 0x3808618 Offset: 0x3808618 VA: 0x3808618
	public void SetIsChangingLoadoutVFXView(bool isChanging) { }

	// RVA: 0x380B730 Offset: 0x380B730 VA: 0x380B730
	private void PlayChangeSuccessSkillVFX() { }

	// RVA: 0x380B968 Offset: 0x380B968 VA: 0x380B968
	private void PlayChangeSuccessLoadoutVFX() { }

	// RVA: 0x380BAF8 Offset: 0x380BAF8 VA: 0x380BAF8
	private void RefreshPlayerName() { }

	// RVA: 0x380B35C Offset: 0x380B35C VA: 0x380B35C
	private void ClearUIFX() { }

	// RVA: 0x380BCD4 Offset: 0x380BCD4 VA: 0x380BCD4
	public void .ctor() { }

	// RVA: 0x380BD5C Offset: 0x380BD5C VA: 0x380BD5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x380BD64 Offset: 0x380BD64 VA: 0x380BD64
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x380BD6C Offset: 0x380BD6C VA: 0x380BD6C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
