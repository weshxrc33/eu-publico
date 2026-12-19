// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UICommonSettingItemMultiSelectController : UICommonSettingItemBaseController // TypeDefIndex: 20255
{

	// Fields
	private EMagicVoicePreviewResult m_MagicVoicePreviewResult; // 0xB0
	private List<UICommonSettingItemMultiSelectItemController> m_ItemList; // 0xB8
	private CommonSettingItemMagicVoiceData m_Data; // 0xC0
	private UICommonSettingItemMultiSelectView m_View; // 0xC8
	private UIModelVoice m_modelVoice; // 0xD0
	private const int BgMargin = 40;

	// Methods

	// RVA: 0x2FC6514 Offset: 0x2FC6514 VA: 0x2FC6514
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FC65C0 Offset: 0x2FC65C0 VA: 0x2FC65C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FC695C Offset: 0x2FC695C VA: 0x2FC695C
	private void OnGameVoiceEngineInit(bool success) { }

	// RVA: 0x2FC6A84 Offset: 0x2FC6A84 VA: 0x2FC6A84
	private void OnMagicVoiceInit(bool success) { }

	// RVA: 0x2FC6BAC Offset: 0x2FC6BAC VA: 0x2FC6BAC Slot: 56
	public override void SetViewData(CommonSettingItemDataBase data, int type) { }

	// RVA: 0x2FC6E38 Offset: 0x2FC6E38 VA: 0x2FC6E38
	private void RefreshUI() { }

	// RVA: 0x2FC7790 Offset: 0x2FC7790 VA: 0x2FC7790
	public void OnSelectEffect(int effectId) { }

	// RVA: 0x2FC7E34 Offset: 0x2FC7E34 VA: 0x2FC7E34
	private void OnMagicVoicePreviewResult(EMagicVoicePreviewResult result) { }

	// RVA: 0x2FC8150 Offset: 0x2FC8150 VA: 0x2FC8150 Slot: 59
	protected virtual void UpdateBGWidth() { }

	// RVA: 0x2FC7614 Offset: 0x2FC7614 VA: 0x2FC7614
	private void RefreshBg() { }

	// RVA: 0x2FC828C Offset: 0x2FC828C VA: 0x2FC828C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2FC833C Offset: 0x2FC833C VA: 0x2FC833C
	private void OnDisable() { }

	// RVA: 0x2FC83E4 Offset: 0x2FC83E4 VA: 0x2FC83E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2FC84DC Offset: 0x2FC84DC VA: 0x2FC84DC
	private void <SetViewData>b__9_0() { }

	// RVA: 0x2FC850C Offset: 0x2FC850C VA: 0x2FC850C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FC8514 Offset: 0x2FC8514 VA: 0x2FC8514
	public void <>iFixBaseProxy_SetViewData(CommonSettingItemDataBase P0, int P1) { }

	// RVA: 0x2FC8590 Offset: 0x2FC8590 VA: 0x2FC8590
	public void <>iFixBaseProxy_OnDestroy() { }
}
