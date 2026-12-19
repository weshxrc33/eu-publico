// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardItemMidController : UIEasyListItemController // TypeDefIndex: 19229
{

	// Fields
	public UIStandardItemMidView m_View; // 0xC8
	protected BaseItemInfo m_BaseItemInfo; // 0xD0
	private bool m_CanNotEquipTitleForAvartar; // 0xD8
	public bool ForceFullScreenPreview; // 0xD9

	// Methods

	// RVA: 0x2AFA7E0 Offset: 0x2AFA7E0 VA: 0x2AFA7E0 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x2AFA83C Offset: 0x2AFA83C VA: 0x2AFA83C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AFA8E8 Offset: 0x2AFA8E8 VA: 0x2AFA8E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AE9498 Offset: 0x2AE9498 VA: 0x2AE9498
	public void SetData(BaseItemInfo newItemInfo, bool showIPTag = true) { }

	// RVA: 0x2AFACD4 Offset: 0x2AFACD4 VA: 0x2AFACD4
	public void SetBtnClickEvent(EventDelegate.Callback callback) { }

	// RVA: 0x2AFADD0 Offset: 0x2AFADD0 VA: 0x2AFADD0
	public void SetBtnClickPreviewTip() { }

	// RVA: 0x2AE8FB0 Offset: 0x2AE8FB0 VA: 0x2AE8FB0
	public void AddBtnClickEvent(EventDelegate.Callback callback) { }

	// RVA: 0x2AE977C Offset: 0x2AE977C VA: 0x2AE977C
	public void SetLockState(bool IsLock) { }

	[IDTag(0)]
	// RVA: 0x2AFAEF0 Offset: 0x2AFAEF0 VA: 0x2AFAEF0 Slot: 64
	public virtual void SetQualityBG() { }

	// RVA: 0x2AE9600 Offset: 0x2AE9600 VA: 0x2AE9600
	public void SetClaimedState(bool show) { }

	// RVA: 0x2AE9674 Offset: 0x2AE9674 VA: 0x2AE9674
	public void SetClaimedText(string text, Nullable<UILabel.Overflow> overflowMethod) { }

	// RVA: 0x2AE97F8 Offset: 0x2AE97F8 VA: 0x2AE97F8
	public void SetHighLightState(bool show) { }

	// RVA: 0x2AE958C Offset: 0x2AE958C VA: 0x2AE958C
	public void SetGreyBGState(bool show) { }

	[IDTag(1)]
	// RVA: 0x2AFAFE0 Offset: 0x2AFAFE0 VA: 0x2AFAFE0
	public void SetQualityBG(bool show) { }

	// RVA: 0x2AFB060 Offset: 0x2AFB060 VA: 0x2AFB060
	public void UpdateQuantityLabel(string newCount) { }

	// RVA: 0x2AFB0DC Offset: 0x2AFB0DC VA: 0x2AFB0DC
	public void SetQuantityLabel(bool value) { }

	// RVA: 0x2AFAB6C Offset: 0x2AFAB6C VA: 0x2AFAB6C
	private void SetIPTag() { }

	// RVA: 0x2AFB164 Offset: 0x2AFB164 VA: 0x2AFB164
	public void SetIPTagPosAndScale(float posX, float posY, float scaleX, float scaleY) { }

	// RVA: 0x2AFB254 Offset: 0x2AFB254 VA: 0x2AFB254 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2AFB3A8 Offset: 0x2AFB3A8 VA: 0x2AFB3A8
	private void ShowItemPreview() { }

	// RVA: 0x2AFB47C Offset: 0x2AFB47C VA: 0x2AFB47C
	public void .ctor() { }

	// RVA: 0x2AFB484 Offset: 0x2AFB484 VA: 0x2AFB484
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x2AFB500 Offset: 0x2AFB500 VA: 0x2AFB500
	public void <>iFixBaseProxy_OnUIInit() { }
}
