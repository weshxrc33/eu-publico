// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipOtherFormController : UINavigationController // TypeDefIndex: 16161
{

	// Fields
	private uint m_ChampionshipType; // 0x124
	private uint m_TeamID; // 0x128
	private UIChampionshipOtherFormView m_View; // 0x130
	private UIChampionshipTeamProfileOtherController m_TeamCtrl; // 0x138
	private UIStandardDrawerTabController m_DrawerTabCtrl; // 0x140
	private UIModelChampionship m_ModelChampionship; // 0x148

	// Methods

	// RVA: 0x1C65EF4 Offset: 0x1C65EF4 VA: 0x1C65EF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C65F98 Offset: 0x1C65F98 VA: 0x1C65F98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C66188 Offset: 0x1C66188 VA: 0x1C66188 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1C66444 Offset: 0x1C66444 VA: 0x1C66444
	public void CreateTab() { }

	// RVA: 0x1C662D0 Offset: 0x1C662D0 VA: 0x1C662D0
	public void CreateTeamPage() { }

	// RVA: 0x1C66BBC Offset: 0x1C66BBC VA: 0x1C66BBC
	private void OnBtnTeamPageClick() { }

	// RVA: 0x1C66C38 Offset: 0x1C66C38 VA: 0x1C66C38
	public void .ctor() { }

	// RVA: 0x1C66CC0 Offset: 0x1C66CC0 VA: 0x1C66CC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C66CC8 Offset: 0x1C66CC8 VA: 0x1C66CC8
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NavArgs // TypeDefIndex: 16158
{

	// Fields
	public uint cpType; // 0x10
	public uint teamID; // 0x14
	public bool self; // 0x18
	public uint scaleType; // 0x1C

	// Methods

	// RVA: 0x1C66CD0 Offset: 0x1C66CD0 VA: 0x1C66CD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPage // TypeDefIndex: 16159
{

	// Fields
	public int value__; // 0x0
	public const UIChampionshipOtherFormController.EPage Team = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ETeamSubPage // TypeDefIndex: 16160
{

	// Fields
	public int value__; // 0x0
	public const UIChampionshipOtherFormController.ETeamSubPage Info = 0;
	public const UIChampionshipOtherFormController.ETeamSubPage Record = 1;
}
