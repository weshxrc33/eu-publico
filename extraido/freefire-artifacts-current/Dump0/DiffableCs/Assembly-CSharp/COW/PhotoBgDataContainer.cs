// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class PhotoBgDataContainer // TypeDefIndex: 27318
{

	// Fields
	protected List<PhotoBackGroundData> m_BackGroundDatas; // 0x10

	// Methods

	//  Slot: 4
	public abstract void RequestData(Action<bool> callback);

	//  Slot: 5
	public abstract void OnSelectBackground(PhotoBackGroundData bgData);

	//  Slot: 6
	public abstract void ClearData();

	// RVA: 0x4D76DBC Offset: 0x4D76DBC VA: 0x4D76DBC
	public List<PhotoBackGroundData> GetBackgroundDatas() { }

	// RVA: 0x4D79304 Offset: 0x4D79304 VA: 0x4D79304 Slot: 7
	public virtual Type GetBigEventBgItemController() { }

	// RVA: 0x4D793CC Offset: 0x4D793CC VA: 0x4D793CC Slot: 8
	public virtual string GetFormatPhotoBgTimeStamp() { }

	// RVA: 0x4D7945C Offset: 0x4D7945C VA: 0x4D7945C Slot: 9
	public virtual bool IsPhotoBgTabFirstClicked() { }

	// RVA: 0x4D794B8 Offset: 0x4D794B8 VA: 0x4D794B8 Slot: 10
	public virtual void MarkPhotoBgTabAsFirstClicked() { }

	// RVA: 0x4D79514 Offset: 0x4D79514 VA: 0x4D79514 Slot: 11
	public virtual bool IsUnlockPhotoBgTab() { }

	// RVA: 0x4D79570 Offset: 0x4D79570 VA: 0x4D79570 Slot: 12
	public virtual bool ShouldShowPhotoBgTabRedDot() { }

	// RVA: 0x4D795CC Offset: 0x4D795CC VA: 0x4D795CC Slot: 13
	public virtual void MarkPhotoBgTabAsClicked() { }

	// RVA: 0x4D79628 Offset: 0x4D79628 VA: 0x4D79628 Slot: 14
	public virtual void SetNavigateFromPhotoBg(bool shouldReturn) { }

	// RVA: 0x4D7968C Offset: 0x4D7968C VA: 0x4D7968C Slot: 15
	public virtual bool GetAndClearNavigateFromPhotoBg() { }

	// RVA: 0x4D796E8 Offset: 0x4D796E8 VA: 0x4D796E8
	protected void .ctor() { }
}
