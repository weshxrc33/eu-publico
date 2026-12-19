// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIMicPermissionDenialTipsBoxController : UIPopupWindowController // TypeDefIndex: 22763
{

	// Fields
	private UIHighPingTipsBoxView m_View; // 0xF0
	private float m_AcculatedTime; // 0xF8
	private int m_CountDownLabelTime; // 0xFC
	private UIMicPermissionDenialTipsBoxController.ECloseReason m_CloseReason; // 0x100

	// Methods

	// RVA: 0x3C4F7FC Offset: 0x3C4F7FC VA: 0x3C4F7FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C4F8A8 Offset: 0x3C4F8A8 VA: 0x3C4F8A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C4FD98 Offset: 0x3C4FD98 VA: 0x3C4FD98 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3C4FE90 Offset: 0x3C4FE90 VA: 0x3C4FE90
	private void OnCloseBtn(UIMicPermissionDenialTipsBoxController.ECloseReason reason, bool goToSettings) { }

	// RVA: 0x3C4FF7C Offset: 0x3C4FF7C VA: 0x3C4FF7C
	private void Update() { }

	// RVA: 0x3C501C0 Offset: 0x3C501C0 VA: 0x3C501C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3C5029C Offset: 0x3C5029C VA: 0x3C5029C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C502AC Offset: 0x3C502AC VA: 0x3C502AC
	private void <OnUIInit>b__6_0() { }

	[CompilerGenerated]
	// RVA: 0x3C50340 Offset: 0x3C50340 VA: 0x3C50340
	private void <OnUIInit>b__6_1() { }

	[CompilerGenerated]
	// RVA: 0x3C503D4 Offset: 0x3C503D4 VA: 0x3C503D4
	private void <OnUIInit>b__6_2() { }

	// RVA: 0x3C503E0 Offset: 0x3C503E0 VA: 0x3C503E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C503E8 Offset: 0x3C503E8 VA: 0x3C503E8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3C503F0 Offset: 0x3C503F0 VA: 0x3C503F0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ECloseReason // TypeDefIndex: 22762
{

	// Fields
	public int value__; // 0x0
	public const UIMicPermissionDenialTipsBoxController.ECloseReason CloseBtn = 1;
	public const UIMicPermissionDenialTipsBoxController.ECloseReason LaterBtn = 2;
	public const UIMicPermissionDenialTipsBoxController.ECloseReason GotoBtn = 3;
	public const UIMicPermissionDenialTipsBoxController.ECloseReason TimeOut = 4;
	public const UIMicPermissionDenialTipsBoxController.ECloseReason Others = 5;
}
