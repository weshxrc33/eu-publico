// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOpenChestUnlockPanelController : UIPopupWindowController // TypeDefIndex: 22907
{

	// Fields
	private UIOpenChestUnlockPanelView m_View; // 0xF0
	private Action<bool> m_UnlockAction; // 0xF8
	private GameObject m_AnimationRoot; // 0x100
	private uint m_GachaID; // 0x108
	private UIGachaTreatureBoxV2AnimationAssist m_AnimatorAssist; // 0x110
	private bool m_Unlocked; // 0x118

	// Methods

	// RVA: 0x3D1E614 Offset: 0x3D1E614 VA: 0x3D1E614
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D1E6C0 Offset: 0x3D1E6C0 VA: 0x3D1E6C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D1EAD8 Offset: 0x3D1EAD8 VA: 0x3D1EAD8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D1ED94 Offset: 0x3D1ED94 VA: 0x3D1ED94 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3D1EF54 Offset: 0x3D1EF54 VA: 0x3D1EF54 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D1EFB8 Offset: 0x3D1EFB8 VA: 0x3D1EFB8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D1F0EC Offset: 0x3D1F0EC VA: 0x3D1F0EC
	private void PlayDropBoxAnim(bool isRepurchase) { }

	// RVA: 0x3D1F7F8 Offset: 0x3D1F7F8 VA: 0x3D1F7F8
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x3D1FBA8 Offset: 0x3D1FBA8 VA: 0x3D1FBA8
	public void SetUnlockCallback(Action<bool> action) { }

	// RVA: 0x3D1FA94 Offset: 0x3D1FA94 VA: 0x3D1FA94
	private void EndPlayDrawAnim(bool showAnime) { }

	// RVA: 0x3D1FC18 Offset: 0x3D1FC18 VA: 0x3D1FC18
	private void OnRewardPopWndClose() { }

	// RVA: 0x3D1EC8C Offset: 0x3D1EC8C VA: 0x3D1EC8C
	public void ClearCache() { }

	// RVA: 0x3D1FC7C Offset: 0x3D1FC7C VA: 0x3D1FC7C
	public void SetViewData(uint gachaID, bool isRepurchase) { }

	// RVA: 0x3D1FD00 Offset: 0x3D1FD00 VA: 0x3D1FD00
	private void OnUnlockClick(GameObject go, bool press) { }

	// RVA: 0x3D1F6E0 Offset: 0x3D1F6E0 VA: 0x3D1F6E0
	private void PlayUnlockAnimation(bool isQuick) { }

	// RVA: 0x3D1FE48 Offset: 0x3D1FE48 VA: 0x3D1FE48
	private void OnSkipClick() { }

	// RVA: 0x3D1FFA0 Offset: 0x3D1FFA0 VA: 0x3D1FFA0 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x3D2000C Offset: 0x3D2000C VA: 0x3D2000C
	public void .ctor() { }

	// RVA: 0x3D20014 Offset: 0x3D20014 VA: 0x3D20014
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D2001C Offset: 0x3D2001C VA: 0x3D2001C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3D20024 Offset: 0x3D20024 VA: 0x3D20024
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3D2002C Offset: 0x3D2002C VA: 0x3D2002C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D20034 Offset: 0x3D20034 VA: 0x3D20034
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D2003C Offset: 0x3D2003C VA: 0x3D2003C
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
