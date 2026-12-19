// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPartialTrasferController : UIBaseController // TypeDefIndex: 21747
{

	// Fields
	private UIHudPartialTrasferView m_View; // 0xB0
	private UIItem m_DropItem; // 0xB8
	private HMGPJFPFGNN m_Receiver; // 0xC0
	private int m_DroppedCount; // 0xD8
	private UIClickMask m_ClickMask; // 0xE0
	private bool m_IsToken; // 0xE8

	// Methods

	// RVA: 0x3774EB0 Offset: 0x3774EB0 VA: 0x3774EB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3774F5C Offset: 0x3774F5C VA: 0x3774F5C
	public static bool KillCamDontDestroy() { }

	// RVA: 0x3774FA8 Offset: 0x3774FA8 VA: 0x3774FA8 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x3775008 Offset: 0x3775008 VA: 0x3775008 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3775184 Offset: 0x3775184 VA: 0x3775184 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x37753E4 Offset: 0x37753E4 VA: 0x37753E4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x377560C Offset: 0x377560C VA: 0x377560C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3775450 Offset: 0x3775450 VA: 0x3775450
	private void CreateClickMask() { }

	// RVA: 0x3775738 Offset: 0x3775738 VA: 0x3775738
	private void DestroyClickMask() { }

	// RVA: 0x37757BC Offset: 0x37757BC VA: 0x37757BC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x37758A4 Offset: 0x37758A4 VA: 0x37758A4
	public void SetUIData(UIItem dropitem, HMGPJFPFGNN id) { }

	// RVA: 0x3775FF4 Offset: 0x3775FF4 VA: 0x3775FF4
	private void OnCancelBtnClick() { }

	// RVA: 0x377613C Offset: 0x377613C VA: 0x377613C
	private void OnComfirmBtnClick() { }

	// RVA: 0x377636C Offset: 0x377636C VA: 0x377636C
	private void OnMinusBtn() { }

	// RVA: 0x37763F0 Offset: 0x37763F0 VA: 0x37763F0
	private void OnPlusBtn() { }

	// RVA: 0x3775E94 Offset: 0x3775E94 VA: 0x3775E94
	private void RefreshCount(bool refreshSlider = true) { }

	// RVA: 0x3776480 Offset: 0x3776480 VA: 0x3776480
	private void RefreshSlider() { }

	// RVA: 0x37765E4 Offset: 0x37765E4 VA: 0x37765E4
	private void OnCntValueChange() { }

	// RVA: 0x3776794 Offset: 0x3776794 VA: 0x3776794
	public void .ctor() { }

	// RVA: 0x377681C Offset: 0x377681C VA: 0x377681C
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x3776824 Offset: 0x3776824 VA: 0x3776824
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x377682C Offset: 0x377682C VA: 0x377682C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3776834 Offset: 0x3776834 VA: 0x3776834
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x377683C Offset: 0x377683C VA: 0x377683C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3776844 Offset: 0x3776844 VA: 0x3776844
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
