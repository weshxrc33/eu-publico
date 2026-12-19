// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisisEquipmentBaseController : UIHippoCrisisCanDragItem, IUIHippoCrisisDragResponseController // TypeDefIndex: 21472
{

	// Fields
	public Nullable<bool> IsEmpty; // 0x118
	protected GameObject EmptyWarning; // 0x120
	protected GameObject Empty; // 0x128
	protected GameObject NotEmpty; // 0x130
	protected UIButton EquipClickBtn; // 0x138
	protected GameObject Selected; // 0x140
	protected GameObject BreathVFX; // 0x148

	// Methods

	// RVA: 0x35BA224 Offset: 0x35BA224 VA: 0x35BA224 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35BA6BC Offset: 0x35BA6BC VA: 0x35BA6BC
	private void OnShowItemBriefBox(UiHippoCrisisShowItemBriefboxContext ctx) { }

	// RVA: 0x35BA778 Offset: 0x35BA778 VA: 0x35BA778 Slot: 56
	protected override void RefreshIcon() { }

	// RVA: 0x35BA7DC Offset: 0x35BA7DC VA: 0x35BA7DC
	public void RefreshEmptyWarning(bool show) { }

	// RVA: 0x35BA898 Offset: 0x35BA898 VA: 0x35BA898
	public void RefreshBreathVFX(bool show) { }

	// RVA: 0x35BA954 Offset: 0x35BA954 VA: 0x35BA954
	public void HideBreathVFX() { }

	// RVA: 0x35BA9B8 Offset: 0x35BA9B8 VA: 0x35BA9B8 Slot: 62
	public virtual void OnClickBtn() { }

	[IDTag(3)]
	// RVA: 0x35BAAF4 Offset: 0x35BAAF4 VA: 0x35BAAF4
	public void HideSelected() { }

	[IDTag(0)]
	// RVA: 0x35BAB9C Offset: 0x35BAB9C VA: 0x35BAB9C
	public void HideSelected(int slot, bool isEmpty) { }

	[IDTag(1)]
	// RVA: 0x35BAC60 Offset: 0x35BAC60 VA: 0x35BAC60
	public void HideSelected(UiHippoCrisisClickAttachContext ctx) { }

	[IDTag(2)]
	// RVA: 0x35BAD1C Offset: 0x35BAD1C VA: 0x35BAD1C
	public void HideSelected(UiHippoCrisisClickBagsafeitemContext ctx) { }

	// RVA: 0x35BADD8 Offset: 0x35BADD8 VA: 0x35BADD8 Slot: 63
	public virtual void SetData(EHippoCrisisEquipmentSlot slot, IHippoCrisisBackPackItemUIData data, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x35BAEEC Offset: 0x35BAEEC VA: 0x35BAEEC Slot: 57
	public override bool OnDragStart() { }

	// RVA: 0x35BB150 Offset: 0x35BB150 VA: 0x35BB150 Slot: 61
	public HippoCrisisDragOperationResult HippoCrisisDragResponseCB(HippoCrisisDragSourceInfo sourceInfo, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x35BB228 Offset: 0x35BB228 VA: 0x35BB228 Slot: 58
	public override void OnDragRelease(GameObject surface) { }

	// RVA: 0x35BB308 Offset: 0x35BB308 VA: 0x35BB308
	public void .ctor() { }

	// RVA: 0x35BB310 Offset: 0x35BB310 VA: 0x35BB310
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35BB318 Offset: 0x35BB318 VA: 0x35BB318
	public void <>iFixBaseProxy_RefreshIcon() { }

	// RVA: 0x35BB320 Offset: 0x35BB320 VA: 0x35BB320
	public bool <>iFixBaseProxy_OnDragStart() { }

	// RVA: 0x35BB328 Offset: 0x35BB328 VA: 0x35BB328
	public void <>iFixBaseProxy_OnDragRelease(GameObject P0) { }
}
