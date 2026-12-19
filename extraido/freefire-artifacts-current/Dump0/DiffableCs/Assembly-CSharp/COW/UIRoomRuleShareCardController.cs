// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRoomRuleShareCardController : UIPopupWindowController // TypeDefIndex: 23366
{

	// Fields
	private UIRoomRuleShareCardView m_CardView; // 0xF0
	private UIModelRoomRuleShare m_ShareModel; // 0xF8
	private RoomInfo m_Room; // 0x100
	private RoomRuleShareCardData m_Card; // 0x108
	private Texture2D m_QrTexture; // 0x110
	private string m_ShareLink; // 0x118
	private readonly List<UIRoomRuleTagPreviewItemController> m_Tags; // 0x120
	private bool m_CaptureInProgress; // 0x128
	private bool m_MapReady; // 0x129
	private bool m_BackgroundReady; // 0x12A
	private bool m_QrResolved; // 0x12B
	private bool m_PreviewOpened; // 0x12C
	private Camera m_CaptureCamera; // 0x130
	private static readonly Vector3 CaptureRootOffset; // 0x0

	// Methods

	// RVA: 0x3F3FC48 Offset: 0x3F3FC48 VA: 0x3F3FC48
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F3FCFC Offset: 0x3F3FCFC VA: 0x3F3FCFC Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3F3FD5C Offset: 0x3F3FD5C VA: 0x3F3FD5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F40038 Offset: 0x3F40038 VA: 0x3F40038
	public void ShowRoom(RoomInfo room) { }

	// RVA: 0x3F40FC0 Offset: 0x3F40FC0 VA: 0x3F40FC0
	public void ShowPreset(ulong presetId) { }

	// RVA: 0x3F41148 Offset: 0x3F41148 VA: 0x3F41148 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F41260 Offset: 0x3F41260 VA: 0x3F41260 Slot: 48
	public override void BeforeSharePreview() { }

	// RVA: 0x3F412E0 Offset: 0x3F412E0 VA: 0x3F412E0 Slot: 49
	public override void AfterSharePreview() { }

	// RVA: 0x3F400F8 Offset: 0x3F400F8 VA: 0x3F400F8
	private void SetCard(RoomRuleShareCardData card) { }

	// RVA: 0x3F41D80 Offset: 0x3F41D80 VA: 0x3F41D80
	private void RefreshActionStates() { }

	// RVA: 0x3F4134C Offset: 0x3F4134C VA: 0x3F4134C
	private void RefreshTags(RoomRuleShareCardData card) { }

	// RVA: 0x3F41688 Offset: 0x3F41688 VA: 0x3F41688
	private void RefreshSettings(RoomRuleShareCardData card) { }

	// RVA: 0x3F4223C Offset: 0x3F4223C VA: 0x3F4223C
	private void SetSetting(UILabel label, RoomRuleSnapshot rules, UIModelCustomRoom.ECustomRoomGameSetting setting) { }

	[IteratorStateMachine]
	// RVA: 0x3F41F0C Offset: 0x3F41F0C VA: 0x3F41F0C
	private IEnumerator CaptureCard() { }

	// RVA: 0x3F423E0 Offset: 0x3F423E0 VA: 0x3F423E0
	private Camera GetCaptureCamera() { }

	// RVA: 0x3F42784 Offset: 0x3F42784 VA: 0x3F42784
	public void .ctor() { }

	// RVA: 0x3F42810 Offset: 0x3F42810 VA: 0x3F42810
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3F42868 Offset: 0x3F42868 VA: 0x3F42868
	private void <ShowPreset>b__18_0(RoomRuleShareCardData card) { }

	// RVA: 0x3F42878 Offset: 0x3F42878 VA: 0x3F42878
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x3F42880 Offset: 0x3F42880 VA: 0x3F42880
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F42888 Offset: 0x3F42888 VA: 0x3F42888
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3F42890 Offset: 0x3F42890 VA: 0x3F42890
	public void <>iFixBaseProxy_BeforeSharePreview() { }

	// RVA: 0x3F42898 Offset: 0x3F42898 VA: 0x3F42898
	public void <>iFixBaseProxy_AfterSharePreview() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 23364
{

	// Fields
	public UIRoomRuleShareCardController <>4__this; // 0x10
	public RoomRuleShareCardData card; // 0x18

	// Methods

	// RVA: 0x3F41344 Offset: 0x3F41344 VA: 0x3F41344
	public void .ctor() { }

	// RVA: 0x3F428A0 Offset: 0x3F428A0 VA: 0x3F428A0
	internal void <SetCard>b__0() { }

	// RVA: 0x3F42944 Offset: 0x3F42944 VA: 0x3F42944
	internal void <SetCard>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureCard>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23365
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRoomRuleShareCardController <>4__this; // 0x20
	private float <backgroundDeadline>5__2; // 0x28
	private UISprite <creatorAvatar>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F423B4 Offset: 0x3F423B4 VA: 0x3F423B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F42AB8 Offset: 0x3F42AB8 VA: 0x3F42AB8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F42ABC Offset: 0x3F42ABC VA: 0x3F42ABC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F43170 Offset: 0x3F43170 VA: 0x3F43170 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F43178 Offset: 0x3F43178 VA: 0x3F43178 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F431B8 Offset: 0x3F431B8 VA: 0x3F431B8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
