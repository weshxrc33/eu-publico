// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSuperEmoteController : UIBaseController // TypeDefIndex: 22094
{

	// Fields
	private UIHudSuperEmoteView m_View; // 0xB0
	private uint m_SuperEmoteId; // 0xB8
	private VisualInstanceHolder m_UIFXHolder; // 0xC0
	private bool m_UIFXHolderStart; // 0xC8
	public const uint VISIBILITY_STATE_DancePoolAreaAction = 268435456;
	public const uint VISIBILITY_STATE_FollowEmote = 268435456;
	private bool HideForTrigger; // 0xC9

	// Methods

	// RVA: 0x39219F0 Offset: 0x39219F0 VA: 0x39219F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3921A9C Offset: 0x3921A9C VA: 0x3921A9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3921C18 Offset: 0x3921C18 VA: 0x3921C18 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x39223AC Offset: 0x39223AC VA: 0x39223AC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39226B8 Offset: 0x39226B8 VA: 0x39226B8
	public void SetUIView(uint superEmoteId) { }

	// RVA: 0x39227F4 Offset: 0x39227F4 VA: 0x39227F4
	private void OnPlayBtnClick() { }

	// RVA: 0x3922DF0 Offset: 0x3922DF0 VA: 0x3922DF0
	private void OnEnterVehicleTrigger(VehicleTriggerEnterContext ctx) { }

	// RVA: 0x3922E98 Offset: 0x3922E98 VA: 0x3922E98
	private void OnExitTrigger() { }

	// RVA: 0x3922F28 Offset: 0x3922F28 VA: 0x3922F28
	private void OnEnterTrigger(int param1, int param2) { }

	// RVA: 0x3922064 Offset: 0x3922064 VA: 0x3922064
	private void RefreshFollowEmoteVisibility() { }

	// RVA: 0x3922FD8 Offset: 0x3922FD8 VA: 0x3922FD8
	private void Update() { }

	// RVA: 0x39222EC Offset: 0x39222EC VA: 0x39222EC
	private VisualInstanceHolder EnsureVisualInstanceHolder() { }

	// RVA: 0x3922634 Offset: 0x3922634 VA: 0x3922634
	private void TryReleasePreviousHolder() { }

	// RVA: 0x3923210 Offset: 0x3923210 VA: 0x3923210
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3923298 Offset: 0x3923298 VA: 0x3923298
	private void <OnPlayBtnClick>b__11_0(bool _loadSuccess) { }

	// RVA: 0x39234C0 Offset: 0x39234C0 VA: 0x39234C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39234C8 Offset: 0x39234C8 VA: 0x39234C8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x39234D0 Offset: 0x39234D0 VA: 0x39234D0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22093
{

	// Fields
	public static readonly UIHudSuperEmoteController.<>c <>9; // 0x0
	public static Action <>9__11_1; // 0x8

	// Methods

	// RVA: 0x39234D8 Offset: 0x39234D8 VA: 0x39234D8
	private static void .cctor() { }

	// RVA: 0x392353C Offset: 0x392353C VA: 0x392353C
	public void .ctor() { }

	// RVA: 0x3923544 Offset: 0x3923544 VA: 0x3923544
	internal void <OnPlayBtnClick>b__11_1() { }
}
