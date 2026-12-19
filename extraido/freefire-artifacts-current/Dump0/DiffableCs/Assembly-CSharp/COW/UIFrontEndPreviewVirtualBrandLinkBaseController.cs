// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewVirtualBrandLinkBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewVirtualBrandLinkBaseView> // TypeDefIndex: 24300
{

	// Fields
	private UIModelVirtualBrand m_ModedlVirtualBrand; // 0xD8
	private uint m_BrandID; // 0xE0
	private Action m_GotoCallBack; // 0xE8
	public Vector3 m_MoveUpPos; // 0xF0
	public const uint BRANDLINK_CHECK_BACKPACK = 2;
	public const uint BRANDLINK_CHECK_HAIRSTYLE = 4;

	// Methods

	// RVA: 0x4334C84 Offset: 0x4334C84 VA: 0x4334C84 Slot: 57
	protected override void InitView() { }

	// RVA: 0x4334DDC Offset: 0x4334DDC VA: 0x4334DDC
	public void RefreshBrand(uint brandID) { }

	// RVA: 0x4334ED4 Offset: 0x4334ED4 VA: 0x4334ED4
	public void SetPos(bool needMoveUp) { }

	// RVA: 0x4334FB4 Offset: 0x4334FB4 VA: 0x4334FB4
	public void SetGotoCallback(Action action) { }

	// RVA: 0x43350B0 Offset: 0x43350B0 VA: 0x43350B0
	private void ClearGotoCallback() { }

	// RVA: 0x4335118 Offset: 0x4335118 VA: 0x4335118
	private void OnGotoBtnClick() { }

	// RVA: 0x4335240 Offset: 0x4335240 VA: 0x4335240
	public void SetMainPanelDepth(int depth) { }

	// RVA: 0x43352B4 Offset: 0x43352B4 VA: 0x43352B4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x4335350 Offset: 0x4335350 VA: 0x4335350
	protected void .ctor() { }

	// RVA: 0x43353B8 Offset: 0x43353B8 VA: 0x43353B8
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x43353BC Offset: 0x43353BC VA: 0x43353BC
	public void <>iFixBaseProxy_OnUIClose() { }
}
