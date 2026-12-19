// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCMainSideRecItemController : UIBaseController // TypeDefIndex: 23713
{

	// Fields
	protected UIUGCMainSideRecItemView m_View; // 0xB0
	private UIModelSceneEdit m_Model; // 0xB8
	private UIUGCHotIndicatorController m_HotCtrl; // 0xC0
	private UIUGCLikeIndicatorController m_LikeCtrl; // 0xC8
	private int m_Index; // 0xD0
	protected WorkshopEditorChoiceDesc m_ChoiceInfo; // 0xD8
	private Action<uint> m_GoposCallback; // 0xE0
	private WorkshopBasicInfo m_WorkshopInfo; // 0xE8
	private const int LikeHotPadding = 20;

	// Methods

	// RVA: 0x40B76FC Offset: 0x40B76FC VA: 0x40B76FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x40B6B34 Offset: 0x40B6B34 VA: 0x40B6B34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40B6F8C Offset: 0x40B6F8C VA: 0x40B6F8C Slot: 56
	public virtual void SetViewData(int index, WorkshopEditorChoiceDesc choiceDesc, Action<uint> callback) { }

	// RVA: 0x40B77A8 Offset: 0x40B77A8 VA: 0x40B77A8
	private void RefreshExposureContext() { }

	// RVA: 0x40B7930 Offset: 0x40B7930 VA: 0x40B7930
	private void RepositionLikeAfterHot() { }

	// RVA: 0x40B7274 Offset: 0x40B7274 VA: 0x40B7274 Slot: 57
	protected virtual void OnMainRecMoreBtnClick() { }

	// RVA: 0x40B6834 Offset: 0x40B6834 VA: 0x40B6834
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40B7AD0 Offset: 0x40B7AD0 VA: 0x40B7AD0
	private void <SetViewData>b__10_0() { }

	[CompilerGenerated]
	// RVA: 0x40B7BC4 Offset: 0x40B7BC4 VA: 0x40B7BC4
	private void <SetViewData>b__10_1(WorkshopBasicInfo data) { }

	// RVA: 0x40B7F08 Offset: 0x40B7F08 VA: 0x40B7F08
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 23712
{

	// Fields
	public UIUGCMainSideRecItemController <>4__this; // 0x10
	public string fromInfo; // 0x18

	// Methods

	// RVA: 0x40B7AC8 Offset: 0x40B7AC8 VA: 0x40B7AC8
	public void .ctor() { }

	// RVA: 0x40B7F10 Offset: 0x40B7F10 VA: 0x40B7F10
	internal void <OnMainRecMoreBtnClick>b__0(SceneEditSlotInfo slotInfo) { }
}
