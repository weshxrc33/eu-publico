// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditPlotEditorDialogueItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18773
{

	// Fields
	public OPOPPDBALIF DialogueData; // 0xB0
	private ANOEMAOLMFH m_PlotBelongs; // 0xB8
	private UIHudSceneEditPlotEditorDialogueItemView m_View; // 0xC0
	private UIModelUGCPlotEdit m_Model; // 0xC8
	private List<UIHudSceneEditPlotEditorDialogueOptionItemController> m_OptionControllers; // 0xD0
	private float m_HeightPadding; // 0xD8
	private float m_SelectedHeightPading; // 0xDC
	private UIAtlas m_ActorOriginAtlas; // 0xE0
	private UISpriteData m_ActorOriginSpriteData; // 0xE8

	// Methods

	// RVA: 0x28DCA34 Offset: 0x28DCA34 VA: 0x28DCA34
	public static ResourceID GetResourceID() { }

	// RVA: 0x28DCAE0 Offset: 0x28DCAE0 VA: 0x28DCAE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28DCE0C Offset: 0x28DCE0C VA: 0x28DCE0C
	public void SetViewData(OPOPPDBALIF dialogueData, int index, ANOEMAOLMFH plotBelongs) { }

	// RVA: 0x28DD744 Offset: 0x28DD744 VA: 0x28DD744
	public void AddCallback(EventDelegate.Callback callback) { }

	// RVA: 0x28DD80C Offset: 0x28DD80C VA: 0x28DD80C
	public void SetSelected(bool value) { }

	// RVA: 0x28DD8D0 Offset: 0x28DD8D0 VA: 0x28DD8D0
	private void OnBtnDeleteClick() { }

	// RVA: 0x28DD608 Offset: 0x28DD608 VA: 0x28DD608
	private void RefreshDeleteBtn() { }

	// RVA: 0x28DDB04 Offset: 0x28DDB04 VA: 0x28DDB04 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x28DDB90 Offset: 0x28DDB90 VA: 0x28DDB90 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x28DCF00 Offset: 0x28DCF00 VA: 0x28DCF00
	private void RefreshDisplay() { }

	// RVA: 0x28DDD00 Offset: 0x28DDD00 VA: 0x28DDD00
	private void RefreshSelectedOption() { }

	// RVA: 0x28DE320 Offset: 0x28DE320 VA: 0x28DE320
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28DE3D8 Offset: 0x28DE3D8 VA: 0x28DE3D8
	private void <OnBtnDeleteClick>b__14_0() { }

	// RVA: 0x28DE414 Offset: 0x28DE414 VA: 0x28DE414
	public void <>iFixBaseProxy_OnUIInit() { }
}
