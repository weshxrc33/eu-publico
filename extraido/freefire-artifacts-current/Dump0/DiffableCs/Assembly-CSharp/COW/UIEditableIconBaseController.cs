// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEditableIconBaseController : UIBaseController // TypeDefIndex: 20413
{

	// Fields
	protected bool IsSelect; // 0xAA
	protected bool IsVertical; // 0xAB
	protected UIEditableIconDropItem MoveDropItem; // 0xB0
	protected UIEditableIconDropItem RotatingDropItem; // 0xB8
	protected UIEditableIconDropItem ScalingDropItem; // 0xC0
	protected GameObject EditContainer; // 0xC8
	protected GameObject RotatingBtnContainer; // 0xD0
	protected GameObject ScalingBtnContainer; // 0xD8
	protected GameObject DeleteBtnContainer; // 0xE0
	protected GameObject CopyBtnContainer; // 0xE8
	protected GameObject BorderIcon; // 0xF0
	protected Transform TargetTransform; // 0xF8
	protected UISprite IconSprite; // 0x100
	protected UILabel DescLabel; // 0x108
	protected UILabel TxtLabel; // 0x110
	protected TweenAlpha TwinkleAnim; // 0x118
	protected UIButton SelectBtn; // 0x120
	protected UIButton CopyBtn; // 0x128
	protected UIButton DeleteBtn; // 0x130
	protected UISprite Line01; // 0x138
	protected UISprite Line02; // 0x140
	protected UISprite Line03; // 0x148
	protected UISprite Line04; // 0x150
	protected UIWidget TargatWidget; // 0x158
	protected Transform SyncTransfrom; // 0x160
	protected StickerWithResConfig CurStickerConfig; // 0x168
	protected PhotoEditBackgroundData CurEditBackgroundData; // 0x170
	protected UIPanel TargetPanel; // 0x178
	public int CurHashCode; // 0x180
	protected bool CanDrag; // 0x184

	// Properties
	public Transform TargetTransformRef { get; }

	// Methods

	// RVA: 0x307A50C Offset: 0x307A50C VA: 0x307A50C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x307A9F0 Offset: 0x307A9F0 VA: 0x307A9F0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x307A8DC Offset: 0x307A8DC VA: 0x307A8DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x307D670 Offset: 0x307D670 VA: 0x307D670 Slot: 56
	public virtual void PlayTwinkleAnim() { }

	// RVA: 0x307C80C Offset: 0x307C80C VA: 0x307C80C Slot: 57
	public virtual void SetSelectState(bool isSelect, bool isManualSelect = false) { }

	[IDTag(0)]
	// RVA: 0x307B8C8 Offset: 0x307B8C8 VA: 0x307B8C8 Slot: 58
	public virtual void SetViewData(UIWidget widgetBound, StickerWithResConfig stickerWithResConfig, string descLabel, bool isVertical = false) { }

	[IDTag(1)]
	// RVA: 0x307D840 Offset: 0x307D840 VA: 0x307D840 Slot: 59
	public virtual void SetViewData(UIWidget widgetBound, PhotoEditBackgroundData editBackgroundData, string descLabel, bool isVertical = false) { }

	// RVA: 0x307AFCC Offset: 0x307AFCC VA: 0x307AFCC Slot: 60
	public virtual void SetDepth(int depth) { }

	// RVA: 0x307C648 Offset: 0x307C648 VA: 0x307C648 Slot: 61
	public virtual int GetDepth() { }

	// RVA: 0x307C790 Offset: 0x307C790 VA: 0x307C790 Slot: 62
	public virtual int GetStickerID() { }

	// RVA: 0x307DE94 Offset: 0x307DE94 VA: 0x307DE94
	public uint GetEditBackgroundID() { }

	// RVA: 0x307DF14 Offset: 0x307DF14 VA: 0x307DF14 Slot: 63
	protected virtual void SyncDropItemTransform() { }

	// RVA: 0x307E2A4 Offset: 0x307E2A4 VA: 0x307E2A4 Slot: 64
	protected virtual void OnScaleDragMove() { }

	// RVA: 0x307EDF0 Offset: 0x307EDF0 VA: 0x307EDF0
	private void OnDragMove() { }

	// RVA: 0x307B624 Offset: 0x307B624 VA: 0x307B624
	public void SetStickerUnSelectBtn() { }

	// RVA: 0x307EF6C Offset: 0x307EF6C VA: 0x307EF6C
	public Transform get_TargetTransformRef() { }

	// RVA: 0x307EFCC Offset: 0x307EFCC VA: 0x307EFCC
	public void SetAllDropItemDragBounds(Bounds bounds) { }

	// RVA: 0x307F1C8 Offset: 0x307F1C8 VA: 0x307F1C8
	public void DisableResetWhenDrop() { }

	// RVA: 0x307F360 Offset: 0x307F360 VA: 0x307F360
	public void SetStickerTransform(Vector3 position, Quaternion rotation, Vector3 localScale) { }

	// RVA: 0x307F53C Offset: 0x307F53C VA: 0x307F53C Slot: 65
	protected virtual void OnCopyBtnClick() { }

	// RVA: 0x307CE2C Offset: 0x307CE2C VA: 0x307CE2C Slot: 66
	protected virtual void OnDeleteBtnClick() { }

	// RVA: 0x307F764 Offset: 0x307F764 VA: 0x307F764 Slot: 67
	public virtual void SetTimeLableColor(string colorStr) { }

	// RVA: 0x307C4DC Offset: 0x307C4DC VA: 0x307C4DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x307F7C0 Offset: 0x307F7C0 VA: 0x307F7C0
	private void <OnUIInit>b__30_0() { }

	[CompilerGenerated]
	// RVA: 0x307F808 Offset: 0x307F808 VA: 0x307F808
	private void <SetViewData>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x307F844 Offset: 0x307F844 VA: 0x307F844
	private void <SetViewData>b__36_0() { }

	// RVA: 0x307F880 Offset: 0x307F880 VA: 0x307F880
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x307F888 Offset: 0x307F888 VA: 0x307F888
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x307F890 Offset: 0x307F890 VA: 0x307F890
	public void <>iFixBaseProxy_OnUIDestory() { }
}
