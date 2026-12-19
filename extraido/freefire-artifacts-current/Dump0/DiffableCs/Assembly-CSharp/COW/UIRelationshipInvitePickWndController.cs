// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRelationshipInvitePickWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 23254
{

	// Fields
	private UIRelationshipInvitePickWndView m_View; // 0xF0
	private bool m_HasSearch; // 0xF8
	private uint m_WinkCall; // 0xFC
	private List<FriendAccountInfo> m_CachedFriends; // 0x100

	// Methods

	// RVA: 0x3ECDAB4 Offset: 0x3ECDAB4 VA: 0x3ECDAB4 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3ECDB18 Offset: 0x3ECDB18 VA: 0x3ECDB18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ECDE80 Offset: 0x3ECDE80 VA: 0x3ECDE80 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3ECDF74 Offset: 0x3ECDF74 VA: 0x3ECDF74
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ECE020 Offset: 0x3ECE020 VA: 0x3ECE020 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3ECE090 Offset: 0x3ECE090 VA: 0x3ECE090 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3ECE170 Offset: 0x3ECE170 VA: 0x3ECE170
	public void SetUIData(List<FriendAccountInfo> needShowFriendList) { }

	// RVA: 0x3ECE48C Offset: 0x3ECE48C VA: 0x3ECE48C
	private void ResetSearchInput() { }

	// RVA: 0x3ECE39C Offset: 0x3ECE39C VA: 0x3ECE39C
	private void RefreshScrollView() { }

	// RVA: 0x3ECE580 Offset: 0x3ECE580 VA: 0x3ECE580
	private void OnSearchInputGetFocus() { }

	// RVA: 0x3ECE638 Offset: 0x3ECE638 VA: 0x3ECE638
	private void OnSearchInputChange() { }

	// RVA: 0x3ECE6C8 Offset: 0x3ECE6C8 VA: 0x3ECE6C8
	private void OnSearchBtnClick() { }

	// RVA: 0x3ECEA7C Offset: 0x3ECEA7C VA: 0x3ECEA7C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3ECEB08 Offset: 0x3ECEB08 VA: 0x3ECEB08
	private void <OnSearchBtnClick>b__15_0() { }

	// RVA: 0x3ECEB34 Offset: 0x3ECEB34 VA: 0x3ECEB34
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x3ECEB3C Offset: 0x3ECEB3C VA: 0x3ECEB3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ECEB44 Offset: 0x3ECEB44 VA: 0x3ECEB44
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23253
{

	// Fields
	public static readonly UIRelationshipInvitePickWndController.<>c <>9; // 0x0
	public static Comparison<FriendAccountInfo> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x3ECEB4C Offset: 0x3ECEB4C VA: 0x3ECEB4C
	private static void .cctor() { }

	// RVA: 0x3ECEBB0 Offset: 0x3ECEBB0 VA: 0x3ECEBB0
	public void .ctor() { }

	// RVA: 0x3ECEBB8 Offset: 0x3ECEBB8 VA: 0x3ECEBB8
	internal int <SetUIData>b__10_0(FriendAccountInfo a, FriendAccountInfo b) { }
}
