// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomMatchMakingWaitingController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23325
{

	// Fields
	private UIRoomMatchMakingWaitingView m_View; // 0xB0
	private float m_Time; // 0xB8
	private int m_TimeoutS; // 0xBC
	private Action m_OnTimeout; // 0xC0
	public Action OnCancel; // 0xC8
	private UIModelCustomRoom m_ModelRoom; // 0xD0

	// Methods

	// RVA: 0x3F1E838 Offset: 0x3F1E838 VA: 0x3F1E838
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F1E8E4 Offset: 0x3F1E8E4 VA: 0x3F1E8E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F1F508 Offset: 0x3F1F508 VA: 0x3F1F508 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F1F5D8 Offset: 0x3F1F5D8 VA: 0x3F1F5D8
	private void Update() { }

	// RVA: 0x3F1F7B0 Offset: 0x3F1F7B0 VA: 0x3F1F7B0
	protected void OnBtnCancel() { }

	// RVA: 0x3F1F834 Offset: 0x3F1F834 VA: 0x3F1F834
	private void OnBtnBackToRoom() { }

	// RVA: 0x3F1F448 Offset: 0x3F1F448 VA: 0x3F1F448
	private void InitBackRoomBtn() { }

	// RVA: 0x3F1F990 Offset: 0x3F1F990 VA: 0x3F1F990
	public void SetCancelBtnEnable(bool enable) { }

	// RVA: 0x3F1FA04 Offset: 0x3F1FA04 VA: 0x3F1FA04
	public void SetTimeout(int timeout, Action callback) { }

	// RVA: 0x3F1EEA8 Offset: 0x3F1EEA8 VA: 0x3F1EEA8
	public void RefreshUI() { }

	// RVA: 0x3F1FA8C Offset: 0x3F1FA8C VA: 0x3F1FA8C
	public void ShowCancelBtn(bool flag) { }

	// RVA: 0x3F1FB14 Offset: 0x3F1FB14 VA: 0x3F1FB14
	public void ShowBackRoomBtn() { }

	// RVA: 0x3F1FB94 Offset: 0x3F1FB94 VA: 0x3F1FB94
	public void CloseBackRoomBtn(RoomHangupendContext data) { }

	// RVA: 0x3F1FC1C Offset: 0x3F1FC1C VA: 0x3F1FC1C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F1FCA8 Offset: 0x3F1FCA8 VA: 0x3F1FCA8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F1FD74 Offset: 0x3F1FD74 VA: 0x3F1FD74
	public void .ctor() { }

	// RVA: 0x3F1FDFC Offset: 0x3F1FDFC VA: 0x3F1FDFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F1FE04 Offset: 0x3F1FE04 VA: 0x3F1FE04
	public void <>iFixBaseProxy_OnUIDestory() { }
}
