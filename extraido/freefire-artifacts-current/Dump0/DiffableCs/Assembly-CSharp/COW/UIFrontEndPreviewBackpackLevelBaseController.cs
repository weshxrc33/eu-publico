// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewBackpackLevelBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewBackpackLevelBaseView> // TypeDefIndex: 24198
{

	// Fields
	protected List<UIToggleButton> m_BackPackBtn; // 0xD8
	private bool m_IsShow; // 0xE0

	// Methods

	// RVA: 0x42F16B4 Offset: 0x42F16B4 VA: 0x42F16B4 Slot: 57
	protected override void InitView() { }

	// RVA: 0x42F1734 Offset: 0x42F1734 VA: 0x42F1734 Slot: 62
	protected virtual void InitBackPackBtnList() { }

	[UnityMessage]
	// RVA: 0x42F1CA4 Offset: 0x42F1CA4 VA: 0x42F1CA4
	private void RefreshCollectionItemByLv(ECollectionLevel collectionLevel) { }

	// RVA: 0x42F1F04 Offset: 0x42F1F04 VA: 0x42F1F04
	public void ClickDefaultBackPack() { }

	// RVA: 0x42F2050 Offset: 0x42F2050 VA: 0x42F2050 Slot: 63
	public virtual uint GetBackpackSelectLevel() { }

	// RVA: 0x42F2100 Offset: 0x42F2100 VA: 0x42F2100
	public void ShowBackpackLevel() { }

	// RVA: 0x42F2190 Offset: 0x42F2190 VA: 0x42F2190
	public void HideBackpackLevel() { }

	// RVA: 0x42F2204 Offset: 0x42F2204 VA: 0x42F2204 Slot: 39
	public override void Show() { }

	// RVA: 0x42F2274 Offset: 0x42F2274 VA: 0x42F2274 Slot: 40
	public override void Hide() { }

	// RVA: 0x42F22E0 Offset: 0x42F22E0 VA: 0x42F22E0
	public bool IsShowBackpackLevel() { }

	// RVA: 0x42F2338 Offset: 0x42F2338 VA: 0x42F2338
	protected void .ctor() { }

	// RVA: 0x42F2390 Offset: 0x42F2390 VA: 0x42F2390
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x42F2398 Offset: 0x42F2398 VA: 0x42F2398
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x42F23A0 Offset: 0x42F23A0 VA: 0x42F23A0
	public void <>iFixBaseProxy_Hide() { }
}
