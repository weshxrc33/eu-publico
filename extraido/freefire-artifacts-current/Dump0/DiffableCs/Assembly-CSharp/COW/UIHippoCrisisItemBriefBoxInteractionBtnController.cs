// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisItemBriefBoxInteractionBtnController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16938
{

	// Fields
	private UIHippoCrisisItemBriefBoxInteractionBtnView m_View; // 0xB0
	private Vector2 m_NormalSize; // 0xB8
	private Vector2 m_SmallSize; // 0xC0
	private HippoCrisisDragSourceInfo m_CurDragSourceInfo; // 0xC8
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xF8
	private bool m_IsInventoryItem; // 0x100
	private bool m_IsCanDragItem; // 0x101
	private bool m_WaitingModifyEquip; // 0x102

	// Methods

	// RVA: 0x1FC9EAC Offset: 0x1FC9EAC VA: 0x1FC9EAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FC9F58 Offset: 0x1FC9F58 VA: 0x1FC9F58 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FCA168 Offset: 0x1FCA168 VA: 0x1FCA168 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1FC8290 Offset: 0x1FC8290 VA: 0x1FC8290
	public void SetViewData(HippoCrisisItemBriefBoxBtnData data) { }

	// RVA: 0x1FC8A00 Offset: 0x1FC8A00 VA: 0x1FC8A00
	public UIWidget GetGuideWidget() { }

	// RVA: 0x1FC8A68 Offset: 0x1FC8A68 VA: 0x1FC8A68
	public UIButton GetGuideButton() { }

	// RVA: 0x1FCA3F4 Offset: 0x1FCA3F4 VA: 0x1FCA3F4
	private void SetBtnSize(EHCBriefBoxBtnSizeType sizeType) { }

	// RVA: 0x1FCA724 Offset: 0x1FCA724 VA: 0x1FCA724
	private void OnClickEquipBtn() { }

	// RVA: 0x1FCAE70 Offset: 0x1FCAE70 VA: 0x1FCAE70
	private void OnSetToStorageBinBtn() { }

	// RVA: 0x1FCB3DC Offset: 0x1FCB3DC VA: 0x1FCB3DC
	private void OnClickSetToBagBtn() { }

	// RVA: 0x1FCB948 Offset: 0x1FCB948 VA: 0x1FCB948
	private void OnClickSellBtn() { }

	// RVA: 0x1FCC3D4 Offset: 0x1FCC3D4 VA: 0x1FCC3D4
	private void OnClickUnEquipBtn() { }

	// RVA: 0x1FCC940 Offset: 0x1FCC940 VA: 0x1FCC940
	private void OnClickBuyBtn() { }

	// RVA: 0x1FCCCC4 Offset: 0x1FCCCC4 VA: 0x1FCCCC4
	private void OnClickDropBtn() { }

	// RVA: 0x1FCD22C Offset: 0x1FCD22C VA: 0x1FCD22C
	private void OnClickSetToInventoryBtn() { }

	// RVA: 0x1FCAC88 Offset: 0x1FCAC88 VA: 0x1FCAC88
	private void CheckAndCloseBriefBox(HippoCrisisDragOperationResult dragOperationResult) { }

	// RVA: 0x1FCAD24 Offset: 0x1FCAD24 VA: 0x1FCAD24
	private void BtnReponse(HippoCrisisDragOperationResult dragOperationResult, HippoCrisisDragSourceInfo info) { }

	// RVA: 0x1FCD798 Offset: 0x1FCD798 VA: 0x1FCD798
	private void HideBriefBox() { }

	// RVA: 0x1FCBDFC Offset: 0x1FCBDFC VA: 0x1FCBDFC
	private void PopSellWnd() { }

	// RVA: 0x1FCA33C Offset: 0x1FCA33C VA: 0x1FCA33C
	private void CheckAndSetInventoryBtnState() { }

	// RVA: 0x1FCA1CC Offset: 0x1FCA1CC VA: 0x1FCA1CC
	private void CheckAndSetStorageBinBtnState() { }

	// RVA: 0x1FCA284 Offset: 0x1FCA284 VA: 0x1FCA284
	private void CheckAndSetBagBtnState() { }

	// RVA: 0x1FCD870 Offset: 0x1FCD870 VA: 0x1FCD870
	private void SetBtnState(HippoCrisisDragOperationResult dragOperationResult) { }

	// RVA: 0x1FCD97C Offset: 0x1FCD97C VA: 0x1FCD97C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1FCDAD8 Offset: 0x1FCDAD8 VA: 0x1FCDAD8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1FCDB64 Offset: 0x1FCDB64 VA: 0x1FCDB64
	public void .ctor() { }

	// RVA: 0x1FCDC04 Offset: 0x1FCDC04 VA: 0x1FCDC04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FCDC0C Offset: 0x1FCDC0C VA: 0x1FCDC0C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16937
{

	// Fields
	public static readonly UIHippoCrisisItemBriefBoxInteractionBtnController.<>c <>9; // 0x0
	public static Action <>9__26_0; // 0x8

	// Methods

	// RVA: 0x1FCDC14 Offset: 0x1FCDC14 VA: 0x1FCDC14
	private static void .cctor() { }

	// RVA: 0x1FCDC78 Offset: 0x1FCDC78 VA: 0x1FCDC78
	public void .ctor() { }

	// RVA: 0x1FCDC80 Offset: 0x1FCDC80 VA: 0x1FCDC80
	internal void <PopSellWnd>b__26_0() { }
}
