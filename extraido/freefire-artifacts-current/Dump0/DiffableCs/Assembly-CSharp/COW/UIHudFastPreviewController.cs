// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudFastPreviewController : UIBaseController // TypeDefIndex: 19081
{

	// Fields
	protected UIHudFastPreviewView m_View; // 0xB0
	protected readonly string HudFastPreview; // 0xB8
	protected int m_PresetIndex; // 0xC0
	protected List<CustomHudItem> m_CustomHudList; // 0xC8
	protected float TableDeltaSpace; // 0xD0
	private const int m_PrefabContentPanelDepthOffset = 0;
	private const int m_PrefabChooseContainerDepthOffset = 1;
	private uint m_ChosenBGDelayCallId; // 0xD4

	// Properties
	protected float ToggleBGLength { get; }

	// Methods

	// RVA: 0x2A1D4D0 Offset: 0x2A1D4D0 VA: 0x2A1D4D0
	protected float get_ToggleBGLength() { }

	// RVA: 0x2A1D5FC Offset: 0x2A1D5FC VA: 0x2A1D5FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A1D6B0 Offset: 0x2A1D6B0 VA: 0x2A1D6B0
	public static bool DontDestroy() { }

	// RVA: 0x2A1D764 Offset: 0x2A1D764 VA: 0x2A1D764 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x2A1D8A8 Offset: 0x2A1D8A8 VA: 0x2A1D8A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A1DBD0 Offset: 0x2A1DBD0 VA: 0x2A1DBD0 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x2A1DDA0 Offset: 0x2A1DDA0 VA: 0x2A1DDA0
	private void ResetUIVisualState() { }

	// RVA: 0x2A1DEA4 Offset: 0x2A1DEA4 VA: 0x2A1DEA4
	private void CancelChosenBGDelayCall() { }

	// RVA: 0x2A1DF58 Offset: 0x2A1DF58 VA: 0x2A1DF58 Slot: 56
	protected virtual void ResetDefaultButtonBindings() { }

	// RVA: 0x2A1E204 Offset: 0x2A1E204 VA: 0x2A1E204 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A1E270 Offset: 0x2A1E270 VA: 0x2A1E270
	public void SetViewData(int index = -1) { }

	// RVA: 0x2A1E3C8 Offset: 0x2A1E3C8 VA: 0x2A1E3C8 Slot: 57
	protected virtual void ModifyViewSize() { }

	// RVA: 0x2A1E690 Offset: 0x2A1E690 VA: 0x2A1E690
	public void UpdatePanels(int depth) { }

	// RVA: 0x2A1E720 Offset: 0x2A1E720 VA: 0x2A1E720
	public int GetPanelsDepth() { }

	// RVA: 0x2A1E788 Offset: 0x2A1E788 VA: 0x2A1E788 Slot: 58
	public virtual void RefreshHudView() { }

	// RVA: 0x2A1E8B8 Offset: 0x2A1E8B8 VA: 0x2A1E8B8
	protected void RefreshPreviewHuds() { }

	// RVA: 0x2A1ED1C Offset: 0x2A1ED1C VA: 0x2A1ED1C
	protected void RefreshHudItemPosByConfig(HudConfigItem configData, CustomHudItem uiHudItem) { }

	// RVA: 0x2A1E9B8 Offset: 0x2A1E9B8 VA: 0x2A1E9B8
	protected void RefreshHudPos(int presetIndex, int garenadDir) { }

	// RVA: 0x2A1F254 Offset: 0x2A1F254 VA: 0x2A1F254
	protected void SetGrenadeBtnExpandDirection(int direction) { }

	// RVA: 0x2A1F02C Offset: 0x2A1F02C VA: 0x2A1F02C
	protected void ChangeHudItemAnchor(string hudName, Transform uihudTrans, EUIAnchor anchor) { }

	// RVA: 0x2A1F34C Offset: 0x2A1F34C VA: 0x2A1F34C
	private void OnCustomizeBtnClick() { }

	// RVA: 0x2A1F510 Offset: 0x2A1F510 VA: 0x2A1F510 Slot: 59
	protected virtual void OnChooseBtnClick() { }

	// RVA: 0x2A1FB90 Offset: 0x2A1FB90 VA: 0x2A1FB90 Slot: 60
	protected virtual void ShowPopupMessage(string message) { }

	// RVA: 0x2A1FDA8 Offset: 0x2A1FDA8 VA: 0x2A1FDA8 Slot: 61
	public virtual void RefreshChosenStates(bool showFX = false) { }

	// RVA: 0x2A20154 Offset: 0x2A20154 VA: 0x2A20154 Slot: 62
	protected virtual void RefreshChosenUIFX(bool show) { }

	// RVA: 0x2A2021C Offset: 0x2A2021C VA: 0x2A2021C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A2030C Offset: 0x2A2030C VA: 0x2A2030C
	private void <RefreshChosenStates>b__32_0() { }

	// RVA: 0x2A203CC Offset: 0x2A203CC VA: 0x2A203CC
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x2A203D4 Offset: 0x2A203D4 VA: 0x2A203D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A203DC Offset: 0x2A203DC VA: 0x2A203DC
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x2A203E4 Offset: 0x2A203E4 VA: 0x2A203E4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
