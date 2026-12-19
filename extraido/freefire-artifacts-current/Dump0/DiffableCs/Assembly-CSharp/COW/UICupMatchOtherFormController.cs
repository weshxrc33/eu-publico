// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchOtherFormController : UINavigationController // TypeDefIndex: 16358
{

	// Fields
	private int m_CupMatchKey; // 0x124
	private uint m_TeamID; // 0x128
	private UICupMatchOtherFormView m_View; // 0x130
	private UICupMatchTeamProfileOtherController m_TeamCtrl; // 0x138
	private UIStandardDrawerTabController m_DrawerTabCtrl; // 0x140

	// Methods

	// RVA: 0x1D5A9E0 Offset: 0x1D5A9E0 VA: 0x1D5A9E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D5AA84 Offset: 0x1D5AA84 VA: 0x1D5AA84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D5AC28 Offset: 0x1D5AC28 VA: 0x1D5AC28 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1D5AEE4 Offset: 0x1D5AEE4 VA: 0x1D5AEE4
	public void CreateTab() { }

	// RVA: 0x1D5AD70 Offset: 0x1D5AD70 VA: 0x1D5AD70
	public void CreateTeamPage() { }

	// RVA: 0x1D5B140 Offset: 0x1D5B140 VA: 0x1D5B140
	private void OnBtnTeamPageClick() { }

	// RVA: 0x1D5B1CC Offset: 0x1D5B1CC VA: 0x1D5B1CC
	public void .ctor() { }

	// RVA: 0x1D5B254 Offset: 0x1D5B254 VA: 0x1D5B254
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D5B25C Offset: 0x1D5B25C VA: 0x1D5B25C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NavArgs // TypeDefIndex: 16357
{

	// Fields
	public int cpKey; // 0x10
	public uint teamID; // 0x14
	public bool self; // 0x18
	public uint scaleType; // 0x1C

	// Methods

	// RVA: 0x1D5B264 Offset: 0x1D5B264 VA: 0x1D5B264
	public void .ctor() { }
}
