// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudWeaponKillNotificationItem : UIHudKillNotificationItem // TypeDefIndex: 24458
{

	// Fields
	private Dictionary<ResourceID, GameObject> m_GoEffects; // 0x100
	private HashSet<uint> m_EffectTickets; // 0x108

	// Methods

	// RVA: 0x43C546C Offset: 0x43C546C VA: 0x43C546C Slot: 4
	public override void SetKillInfo(float gameTime, PendingNotification notification) { }

	// RVA: 0x43C57E0 Offset: 0x43C57E0 VA: 0x43C57E0
	private void OnDestroy() { }

	// RVA: 0x43C5528 Offset: 0x43C5528 VA: 0x43C5528
	private void ShowSkinEffect(uint itemId, HMGPJFPFGNN killerId, bool ignoreKillId = false) { }

	// RVA: 0x43C5CDC Offset: 0x43C5CDC VA: 0x43C5CDC
	private void ShowSkinEffectGo(ResourceID resId) { }

	// RVA: 0x43C5840 Offset: 0x43C5840 VA: 0x43C5840
	private void CancelAsyncLoadSkinEffectGo() { }

	// RVA: 0x43C5A2C Offset: 0x43C5A2C VA: 0x43C5A2C
	public bool ShowHandWeaponAnnounceEffect(HMGPJFPFGNN killerId) { }

	// RVA: 0x43C6098 Offset: 0x43C6098 VA: 0x43C6098
	public void .ctor() { }

	// RVA: 0x43C6110 Offset: 0x43C6110 VA: 0x43C6110
	public void <>iFixBaseProxy_SetKillInfo(float P0, PendingNotification P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 24457
{

	// Fields
	public UIHudWeaponKillNotificationItem <>4__this; // 0x10
	public ResourceID resId; // 0x18

	// Methods

	// RVA: 0x43C6090 Offset: 0x43C6090 VA: 0x43C6090
	public void .ctor() { }

	// RVA: 0x43C6114 Offset: 0x43C6114 VA: 0x43C6114
	internal void <ShowSkinEffectGo>b__0(uint ticket, bool success, Object obj) { }
}
