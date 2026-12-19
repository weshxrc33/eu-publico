// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSMissionPopupWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15103
{

	// Fields
	private UINB2RESYSMissionPopupWndView m_View; // 0xF0
	private List<UINB2RESYSMissionItemController> mMissionItemCtrls; // 0xF8
	private UIModelActivity m_ModelActivity; // 0x100
	private UIModelBigEvent m_ModelBigEvent; // 0x108
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0x110
	private uint m_DelayInitMission; // 0x118
	private readonly EActivity.SubType m_SubType; // 0x11C

	// Methods

	// RVA: 0x1864600 Offset: 0x1864600 VA: 0x1864600
	public static ResourceID GetResourceID() { }

	// RVA: 0x18646AC Offset: 0x18646AC VA: 0x18646AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1864C88 Offset: 0x1864C88 VA: 0x1864C88
	private void OnClickClose() { }

	// RVA: 0x1864B80 Offset: 0x1864B80 VA: 0x1864B80
	private void PlayTweenInAnimation() { }

	// RVA: 0x1864D60 Offset: 0x1864D60 VA: 0x1864D60 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x1864D04 Offset: 0x1864D04 VA: 0x1864D04
	private void PlayTweenOutAnimation() { }

	// RVA: 0x1864E00 Offset: 0x1864E00 VA: 0x1864E00 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1864E58 Offset: 0x1864E58 VA: 0x1864E58 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1864F18 Offset: 0x1864F18 VA: 0x1864F18
	public void LogClick(string posfix) { }

	// RVA: 0x18650C0 Offset: 0x18650C0 VA: 0x18650C0
	private void OnClickAllClaimedBtn() { }

	// RVA: 0x1865170 Offset: 0x1865170 VA: 0x1865170
	private bool RequestClaimAllMission() { }

	// RVA: 0x1865508 Offset: 0x1865508 VA: 0x1865508
	private void InitMissionView() { }

	// RVA: 0x1865A7C Offset: 0x1865A7C VA: 0x1865A7C
	private void RefreshMissionTipLabel(List<ClientActivityDesc> activityDescs) { }

	// RVA: 0x1865F3C Offset: 0x1865F3C VA: 0x1865F3C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1866054 Offset: 0x1866054 VA: 0x1866054 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1866108 Offset: 0x1866108 VA: 0x1866108
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x186619C Offset: 0x186619C VA: 0x186619C
	private void <OnUIInit>b__8_0() { }

	// RVA: 0x18661A4 Offset: 0x18661A4 VA: 0x18661A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x18661AC Offset: 0x18661AC VA: 0x18661AC
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x18661B4 Offset: 0x18661B4 VA: 0x18661B4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x18661BC Offset: 0x18661BC VA: 0x18661BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
