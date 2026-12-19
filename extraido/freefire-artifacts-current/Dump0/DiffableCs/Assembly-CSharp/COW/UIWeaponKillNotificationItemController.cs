// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWeaponKillNotificationItemController : UIBaseController // TypeDefIndex: 24461
{

	// Fields
	private const string BP_ICON_SPRITE = "Minimap_BooyahPass_Kill";
	private UIWeaponKillNotificationItemView m_View; // 0xB0
	private bool m_Pending; // 0xB8
	private uint m_DelayCallID; // 0xBC
	private Timer m_ShowupTimer; // 0xC0
	private Dictionary<ResourceID, GameObject> m_GoEffects; // 0xC8
	private HashSet<uint> m_EffectTickets; // 0xD0
	private string m_KillVerbColor; // 0xD8

	// Methods

	// RVA: 0x43C6404 Offset: 0x43C6404 VA: 0x43C6404
	public static ResourceID GetResourceID() { }

	// RVA: 0x43C64B0 Offset: 0x43C64B0 VA: 0x43C64B0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x43C6510 Offset: 0x43C6510 VA: 0x43C6510
	public static bool DontDestroy() { }

	// RVA: 0x43C655C Offset: 0x43C655C VA: 0x43C655C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x43C66D8 Offset: 0x43C66D8 VA: 0x43C66D8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x43C6A28 Offset: 0x43C6A28 VA: 0x43C6A28 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x43C6A8C Offset: 0x43C6A8C VA: 0x43C6A8C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x43C6898 Offset: 0x43C6898 VA: 0x43C6898
	private void SetBPIconAndVfx() { }

	// RVA: 0x43C6FE8 Offset: 0x43C6FE8 VA: 0x43C6FE8
	private void SetFFWSIcon(PendingNotification notification) { }

	// RVA: 0x43C71AC Offset: 0x43C71AC VA: 0x43C71AC
	private void SetBadgeIconAndVfx(PendingNotification notification) { }

	// RVA: 0x43C7580 Offset: 0x43C7580 VA: 0x43C7580
	public bool IsActive(float gameTime) { }

	// RVA: 0x43C7628 Offset: 0x43C7628 VA: 0x43C7628
	public void SetKillInfo(float gameTime, PendingNotification notification) { }

	// RVA: 0x43C8AB8 Offset: 0x43C8AB8 VA: 0x43C8AB8
	private void RefreshLayoutForAligned() { }

	[IteratorStateMachine]
	// RVA: 0x43C8B50 Offset: 0x43C8B50 VA: 0x43C8B50
	private IEnumerator AllignCenterOrLeft() { }

	// RVA: 0x43C8C04 Offset: 0x43C8C04 VA: 0x43C8C04
	public void ShowPreviewNotification(uint itemId, bool ignorePending = false) { }

	// RVA: 0x43C6D20 Offset: 0x43C6D20 VA: 0x43C6D20
	public void ResetNotification() { }

	// RVA: 0x43C8790 Offset: 0x43C8790 VA: 0x43C8790
	private void SetQualityBGBySkinId(uint weaponSkinID) { }

	// RVA: 0x43C8398 Offset: 0x43C8398 VA: 0x43C8398
	private void ShowSkinEffect(uint itemId, HMGPJFPFGNN killerId, bool ignoreKillId = false) { }

	// RVA: 0x43C9234 Offset: 0x43C9234 VA: 0x43C9234
	private void ShowSkinEffectGo(ResourceID resId) { }

	// RVA: 0x43C6E04 Offset: 0x43C6E04 VA: 0x43C6E04
	private void CancelAsyncLoadSkinEffectGo() { }

	// RVA: 0x43C8F8C Offset: 0x43C8F8C VA: 0x43C8F8C
	public bool ShowHandWeaponAnnounceEffect(HMGPJFPFGNN killerId) { }

	// RVA: 0x43C95EC Offset: 0x43C95EC VA: 0x43C95EC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x43C96A0 Offset: 0x43C96A0 VA: 0x43C96A0
	private void <ShowPreviewNotification>b__22_0() { }

	// RVA: 0x43C96DC Offset: 0x43C96DC VA: 0x43C96DC
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x43C96E4 Offset: 0x43C96E4 VA: 0x43C96E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x43C96EC Offset: 0x43C96EC VA: 0x43C96EC
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x43C96F4 Offset: 0x43C96F4 VA: 0x43C96F4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x43C96FC Offset: 0x43C96FC VA: 0x43C96FC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 24459
{

	// Fields
	public UIWeaponKillNotificationItemController <>4__this; // 0x10
	public ResourceID resId; // 0x18

	// Methods

	// RVA: 0x43C9704 Offset: 0x43C9704 VA: 0x43C9704
	public void .ctor() { }

	// RVA: 0x43C970C Offset: 0x43C970C VA: 0x43C970C
	internal void <ShowSkinEffectGo>b__0(uint ticket, bool success, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AllignCenterOrLeft>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24460
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWeaponKillNotificationItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x43C9AA4 Offset: 0x43C9AA4 VA: 0x43C9AA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x43C9AD0 Offset: 0x43C9AD0 VA: 0x43C9AD0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x43C9AD4 Offset: 0x43C9AD4 VA: 0x43C9AD4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x43C9D38 Offset: 0x43C9D38 VA: 0x43C9D38 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x43C9D40 Offset: 0x43C9D40 VA: 0x43C9D40 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x43C9D80 Offset: 0x43C9D80 VA: 0x43C9D80 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
