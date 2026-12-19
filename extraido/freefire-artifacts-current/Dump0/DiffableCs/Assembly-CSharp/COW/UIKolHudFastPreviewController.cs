// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIKolHudFastPreviewController : UIHudFastPreviewController // TypeDefIndex: 19090
{

	// Fields
	protected Action m_BackButtonClickAction; // 0xD8
	protected bool m_ShowChosen; // 0xE0
	protected bool m_IsKolItem; // 0xE1
	private UIModelKolHud m_ModelKolHud; // 0xE8
	protected float m_BGLength; // 0xF0
	private int m_Depth; // 0xF4

	// Properties
	public int PanelDepth { get; }

	// Methods

	// RVA: 0x2A23334 Offset: 0x2A23334 VA: 0x2A23334
	public int get_PanelDepth() { }

	// RVA: 0x2A23394 Offset: 0x2A23394 VA: 0x2A23394
	public void RegistBackButtonClick(Action action) { }

	// RVA: 0x2A23404 Offset: 0x2A23404 VA: 0x2A23404
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A234B8 Offset: 0x2A234B8 VA: 0x2A234B8
	public static bool DontDestroy() { }

	// RVA: 0x2A23500 Offset: 0x2A23500 VA: 0x2A23500 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x2A2355C Offset: 0x2A2355C VA: 0x2A2355C
	public void OpenKolPreviewGreyBG() { }

	// RVA: 0x2A23650 Offset: 0x2A23650 VA: 0x2A23650 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A237D4 Offset: 0x2A237D4 VA: 0x2A237D4
	public void SetKolViewData(KolHudDetail itemData) { }

	// RVA: 0x2A23C34 Offset: 0x2A23C34 VA: 0x2A23C34
	public void SetShareCodeViewData(KolHudDetail itemData, float BGLength = 1500) { }

	// RVA: 0x2A240D8 Offset: 0x2A240D8 VA: 0x2A240D8
	public void SetSelecetKolItem(int index = -1, float BGLength = 700) { }

	// RVA: 0x2A24284 Offset: 0x2A24284 VA: 0x2A24284
	public void SetViewDataForPreview(int index = -1, float BGLength = 700) { }

	// RVA: 0x2A23D2C Offset: 0x2A23D2C VA: 0x2A23D2C
	private void ModifyKolViewSizeByBGLength(float BGLength) { }

	// RVA: 0x2A239B0 Offset: 0x2A239B0 VA: 0x2A239B0
	private void ModifyKolViewSize() { }

	// RVA: 0x2A247B0 Offset: 0x2A247B0 VA: 0x2A247B0
	private void OnBackButtonClick() { }

	// RVA: 0x2A2386C Offset: 0x2A2386C VA: 0x2A2386C
	public void RefreshKolHudView() { }

	// RVA: 0x2A24B48 Offset: 0x2A24B48 VA: 0x2A24B48 Slot: 58
	public override void RefreshHudView() { }

	// RVA: 0x2A24BA4 Offset: 0x2A24BA4 VA: 0x2A24BA4
	public void SetKolItemData(KolHudDetail itemData) { }

	[IDTag(1)]
	// RVA: 0x2A24CB8 Offset: 0x2A24CB8 VA: 0x2A24CB8
	public void SetSelectHudBtnClickEvent() { }

	// RVA: 0x2A24DB8 Offset: 0x2A24DB8 VA: 0x2A24DB8 Slot: 59
	protected override void OnChooseBtnClick() { }

	// RVA: 0x2A25084 Offset: 0x2A25084 VA: 0x2A25084 Slot: 63
	protected virtual void RefreshKolHudPos(KolHudDetail itemData) { }

	// RVA: 0x2A24418 Offset: 0x2A24418 VA: 0x2A24418
	private void RefreshPreviewHudPosByToggleIdx(int toggleIdx) { }

	// RVA: 0x2A2482C Offset: 0x2A2482C VA: 0x2A2482C
	public void RefreshChosenStates(bool showFX = false, bool isHudUpload = false) { }

	[IDTag(0)]
	// RVA: 0x2A256CC Offset: 0x2A256CC VA: 0x2A256CC
	public void SetSelectHudBtnClickEvent(EventDelegate.Callback callback) { }

	// RVA: 0x2A25794 Offset: 0x2A25794 VA: 0x2A25794
	public void SetSelectHudBtnActive(bool active) { }

	// RVA: 0x2A2581C Offset: 0x2A2581C VA: 0x2A2581C
	public void .ctor() { }

	// RVA: 0x2A25834 Offset: 0x2A25834 VA: 0x2A25834
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x2A2583C Offset: 0x2A2583C VA: 0x2A2583C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A25844 Offset: 0x2A25844 VA: 0x2A25844
	public void <>iFixBaseProxy_RefreshHudView() { }

	// RVA: 0x2A2584C Offset: 0x2A2584C VA: 0x2A2584C
	public void <>iFixBaseProxy_OnChooseBtnClick() { }
}
