// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINIP26SYSMissionPopupWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15133
{

	// Fields
	private UINIP26SYSMissionPopupWndView m_View; // 0xF0
	private List<UINIP26SYSMissionItemController> mItemCtrls; // 0xF8
	private UIModelActivity m_ModelActivity; // 0x100
	private UIModelBigEvent m_ModelBigEvent; // 0x108
	private UIModelNIP26SYS m_UIModelNIP26SYS; // 0x110
	private uint m_DelayKey; // 0x118
	private bool m_claimAble; // 0x11C

	// Methods

	// RVA: 0x188E918 Offset: 0x188E918 VA: 0x188E918
	public static ResourceID GetResourceID() { }

	// RVA: 0x188E9C4 Offset: 0x188E9C4 VA: 0x188E9C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x188F0B4 Offset: 0x188F0B4 VA: 0x188F0B4
	private void OnClickClose() { }

	// RVA: 0x188EF7C Offset: 0x188EF7C VA: 0x188EF7C
	private void PlayTweenInAnimation() { }

	// RVA: 0x188F110 Offset: 0x188F110 VA: 0x188F110 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x188F168 Offset: 0x188F168 VA: 0x188F168 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x188F228 Offset: 0x188F228 VA: 0x188F228
	private void OnClickAllClaimedBtn() { }

	// RVA: 0x188F7D8 Offset: 0x188F7D8 VA: 0x188F7D8
	private void InitMissionView() { }

	// RVA: 0x188FD20 Offset: 0x188FD20 VA: 0x188FD20
	private void RefreshProgressLabel() { }

	// RVA: 0x188F8C8 Offset: 0x188F8C8 VA: 0x188F8C8
	private void FreshDailyMissionView() { }

	// RVA: 0x188FF04 Offset: 0x188FF04 VA: 0x188FF04
	private void FreshTokenInGame() { }

	// RVA: 0x1890828 Offset: 0x1890828 VA: 0x1890828 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1890A08 Offset: 0x1890A08 VA: 0x1890A08 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1890AEC Offset: 0x1890AEC VA: 0x1890AEC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1890B78 Offset: 0x1890B78 VA: 0x1890B78
	private void <OnUIInit>b__8_0() { }

	// RVA: 0x1890B80 Offset: 0x1890B80 VA: 0x1890B80
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1890B88 Offset: 0x1890B88 VA: 0x1890B88
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1890B90 Offset: 0x1890B90 VA: 0x1890B90
	public void <>iFixBaseProxy_OnUIDestory() { }
}
