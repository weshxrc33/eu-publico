// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHighlightTargetPlayerController : UIHudNameBaseController // TypeDefIndex: 21464
{

	// Fields
	private UIHudHighlightTargetPlayerView m_View; // 0x108
	private HMGPJFPFGNN m_PlayerID; // 0x110
	private Vector3 m_IconOffset; // 0x128
	private uint m_AttachedMaxLevelVFXUniqueID; // 0x134

	// Methods

	// RVA: 0x35AB8E0 Offset: 0x35AB8E0 VA: 0x35AB8E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x35AB98C Offset: 0x35AB98C VA: 0x35AB98C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35ABB34 Offset: 0x35ABB34 VA: 0x35ABB34 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35ABE64 Offset: 0x35ABE64 VA: 0x35ABE64 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35ABEFC Offset: 0x35ABEFC VA: 0x35ABEFC Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x35AC04C Offset: 0x35AC04C VA: 0x35AC04C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x35AC1DC Offset: 0x35AC1DC VA: 0x35AC1DC
	public void BindPlayer(HMGPJFPFGNN player_id) { }

	// RVA: 0x35ABBA0 Offset: 0x35ABBA0 VA: 0x35ABBA0
	public void DetachVFX() { }

	// RVA: 0x35AC50C Offset: 0x35AC50C VA: 0x35AC50C
	public void OnShowAddFriendPlayerVFX(HMGPJFPFGNN playerID) { }

	// RVA: 0x35AC83C Offset: 0x35AC83C VA: 0x35AC83C
	public void .ctor() { }

	// RVA: 0x35AC854 Offset: 0x35AC854 VA: 0x35AC854
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35AC85C Offset: 0x35AC85C VA: 0x35AC85C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x35AC864 Offset: 0x35AC864 VA: 0x35AC864
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x35AC86C Offset: 0x35AC86C VA: 0x35AC86C
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x35AC874 Offset: 0x35AC874 VA: 0x35AC874
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
