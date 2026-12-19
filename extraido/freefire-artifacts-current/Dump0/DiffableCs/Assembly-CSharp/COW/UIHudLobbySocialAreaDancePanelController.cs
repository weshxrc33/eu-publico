// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLobbySocialAreaDancePanelController : UIBaseController // TypeDefIndex: 17447
{

	// Fields
	private UIHudLobbySocialAreaDancePanelView m_View; // 0xB0
	private List<UIHudLobbySocialAreaDanceItemController> m_DanceItemControllerList; // 0xB8
	private UIHudLobbySocialAreaDanceItemController m_CurPlayingItem; // 0xC0
	private bool m_IsListVisible; // 0xC8
	private UIClickMask m_ClickMask; // 0xD0

	// Methods

	// RVA: 0x225E6A0 Offset: 0x225E6A0 VA: 0x225E6A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x225E754 Offset: 0x225E754 VA: 0x225E754 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x225EE64 Offset: 0x225EE64 VA: 0x225EE64 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x225EF54 Offset: 0x225EF54 VA: 0x225EF54
	private void ClearClickMask() { }

	// RVA: 0x225EFD8 Offset: 0x225EFD8 VA: 0x225EFD8
	public void RefreshPlayingState() { }

	// RVA: 0x225EAF0 Offset: 0x225EAF0 VA: 0x225EAF0
	private void InitDanceItems() { }

	// RVA: 0x225E388 Offset: 0x225E388 VA: 0x225E388
	public void OnDanceItemSelected(UIHudLobbySocialAreaDanceItemController item) { }

	// RVA: 0x225F338 Offset: 0x225F338 VA: 0x225F338
	private void StopCurrentDance() { }

	// RVA: 0x225F4D4 Offset: 0x225F4D4 VA: 0x225F4D4
	private void OnBtnCloseClick() { }

	// RVA: 0x225F5D4 Offset: 0x225F5D4 VA: 0x225F5D4
	private void OnBtnDanceClick() { }

	// RVA: 0x225F660 Offset: 0x225F660 VA: 0x225F660
	public void .ctor() { }

	// RVA: 0x225F6E8 Offset: 0x225F6E8 VA: 0x225F6E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x225F6F0 Offset: 0x225F6F0 VA: 0x225F6F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17446
{

	// Fields
	public static readonly UIHudLobbySocialAreaDancePanelController.<>c <>9; // 0x0
	public static Comparison<SocialLobbyDancingTemplate> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x225F6F8 Offset: 0x225F6F8 VA: 0x225F6F8
	private static void .cctor() { }

	// RVA: 0x225F75C Offset: 0x225F75C VA: 0x225F75C
	public void .ctor() { }

	// RVA: 0x225F764 Offset: 0x225F764 VA: 0x225F764
	internal int <InitDanceItems>b__10_0(SocialLobbyDancingTemplate a, SocialLobbyDancingTemplate b) { }
}
