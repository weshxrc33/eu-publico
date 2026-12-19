// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("")]
public class UIBaseNavigationController : UIBaseController // TypeDefIndex: 39324
{

	// Fields
	protected UINavigationData m_NavigationData; // 0xB0
	protected bool m_IsRoot; // 0xB8
	protected bool m_IsNavigationShowed; // 0xB9
	protected List<UIPopupWindowController> m_PopupWindows; // 0xC0
	protected bool m_WillBeClose; // 0xC8
	public bool IsOpenVerticalPopWnd; // 0xC9

	// Properties
	public bool WillBeClose { set; }
	public bool IsRoot { get; }
	public UINavigationData NavigationData { get; }

	// Methods

	// RVA: 0x72CC388 Offset: 0x72CC388 VA: 0x72CC388
	public void set_WillBeClose(bool value) { }

	// RVA: 0x72CC390 Offset: 0x72CC390 VA: 0x72CC390 Slot: 56
	public virtual bool NavigationCanAccess() { }

	// RVA: 0x72CC398 Offset: 0x72CC398 VA: 0x72CC398 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x72CC510 Offset: 0x72CC510 VA: 0x72CC510
	public void OnForceBlurBg() { }

	// RVA: 0x72CC9F8 Offset: 0x72CC9F8 VA: 0x72CC9F8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x72CC9FC Offset: 0x72CC9FC VA: 0x72CC9FC
	public bool get_IsRoot() { }

	// RVA: 0x72CCA04 Offset: 0x72CCA04 VA: 0x72CCA04
	public UINavigationData get_NavigationData() { }

	// RVA: 0x72CCA0C Offset: 0x72CCA0C VA: 0x72CCA0C Slot: 57
	public virtual void OnNavigationShowed(UINavigationData navigationData, bool isRoot) { }

	// RVA: 0x72CCC44 Offset: 0x72CCC44 VA: 0x72CCC44 Slot: 58
	public virtual void OnNavigationClosed() { }

	// RVA: 0x72CCE80 Offset: 0x72CCE80 VA: 0x72CCE80 Slot: 59
	public virtual void OnWillPopToNavigation(Type targetType, UIBaseNavigationController previousNavigation) { }

	// RVA: 0x72CCE84 Offset: 0x72CCE84 VA: 0x72CCE84
	public void ShowPopupWindow(UIPopupWindowController popupWindow) { }

	// RVA: 0x72CD050 Offset: 0x72CD050 VA: 0x72CD050
	public List<UIPopupWindowController> GetPopupWindows() { }

	// RVA: 0x72CD058 Offset: 0x72CD058 VA: 0x72CD058
	public void OnPopupWindowDepthIncrease(UIPopupWindowController popupWindow, uint increaseDepth) { }

	// RVA: 0x72CD17C Offset: 0x72CD17C VA: 0x72CD17C
	public void OnPopupWindowClose(UIPopupWindowController popupWindow) { }

	// RVA: 0x72CD1FC Offset: 0x72CD1FC VA: 0x72CD1FC Slot: 60
	protected virtual void OnPopupWindowListChange() { }

	// RVA: 0x72CD2B4 Offset: 0x72CD2B4 VA: 0x72CD2B4
	public void CloseAllPopupWindows() { }

	// RVA: 0x72CD4F4 Offset: 0x72CD4F4 VA: 0x72CD4F4 Slot: 61
	public virtual void OnCloseAllPopupWindows() { }

	// RVA: 0x72CD4F8 Offset: 0x72CD4F8 VA: 0x72CD4F8
	public bool HasPopupWindowsByType(Type popupType) { }

	// RVA: 0x72CD5EC Offset: 0x72CD5EC VA: 0x72CD5EC
	public void ClosePopupWindowsByType(Type popupType) { }

	// RVA: 0x72CD718 Offset: 0x72CD718 VA: 0x72CD718
	public UIPopupWindowController TopPopupWindows() { }

	// RVA: 0x72CD790 Offset: 0x72CD790 VA: 0x72CD790
	public bool HasGlassEnabledInPopupWindowList(UIPopupWindowController popupWnd) { }

	// RVA: 0x72CD9A0 Offset: 0x72CD9A0 VA: 0x72CD9A0 Slot: 62
	protected virtual bool IsCoveredByPopupWnd() { }

	// RVA: 0x72CDA5C Offset: 0x72CDA5C VA: 0x72CDA5C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x72CDBE8 Offset: 0x72CDBE8 VA: 0x72CDBE8
	public void .ctor() { }
}
