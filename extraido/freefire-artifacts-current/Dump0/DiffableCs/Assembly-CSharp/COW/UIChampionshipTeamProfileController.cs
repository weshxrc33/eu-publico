// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamProfileController : UIBaseController // TypeDefIndex: 16183
{

	// Fields
	private UIChampionshipTeamProfileView m_View; // 0xB0
	protected UIChampionshipTeamProfileController.InfoEasyListFactory m_InfoEasyListFactory; // 0xB8
	protected UIChampionshipTeamProfileController.RecordEasyListFactory m_RecordEasyListFactory; // 0xC0
	protected Dictionary<int, GameObject> m_ContentUIs; // 0xC8
	protected UIChampionshipTeamOverviewController m_TeamOverviewUI; // 0xD0
	public List<TeamChampionshipMatchData> m_MatchData; // 0xD8
	protected uint m_ChampionshipType; // 0xE0
	private Vector3 m_RecruitInitPos; // 0xE4

	// Methods

	// RVA: 0x1C73C84 Offset: 0x1C73C84 VA: 0x1C73C84
	public static ResourceID UIResource() { }

	// RVA: 0x1C73D28 Offset: 0x1C73D28 VA: 0x1C73D28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C742B8 Offset: 0x1C742B8 VA: 0x1C742B8
	protected object GetView() { }

	// RVA: -1 Offset: -1
	public T OpenChild<T>(Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CE5C0 Offset: 0x79CE5C0 VA: 0x79CE5C0
	|-UIChampionshipTeamProfileController.OpenChild<object>
	*/

	// RVA: 0x1C74310 Offset: 0x1C74310 VA: 0x1C74310
	public void UpdateTeamMemberView(TeamInfo teamInfo, List<TeamMemberWithAccountInfo> members, bool sortPresence = false) { }

	// RVA: 0x1C74688 Offset: 0x1C74688 VA: 0x1C74688
	protected Bounds CalcPriceContainerBounds(Transform priceContainer) { }

	// RVA: 0x1C7448C Offset: 0x1C7448C VA: 0x1C7448C
	public void UpdateRecruitPosition(List<TeamMemberWithAccountInfo> list) { }

	// RVA: 0x1C74708 Offset: 0x1C74708 VA: 0x1C74708
	public void UpdateRecordView(ulong teamID, List<TeamChampionshipMatchStats> matchStats) { }

	// RVA: 0x1C74EC0 Offset: 0x1C74EC0 VA: 0x1C74EC0
	protected void UpdateContentUI(UIChampionshipTeamProfileController.ContentType contentType) { }

	// RVA: 0x1C750DC Offset: 0x1C750DC VA: 0x1C750DC
	public void .ctor() { }

	// RVA: 0x1C751E8 Offset: 0x1C751E8 VA: 0x1C751E8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ContentType // TypeDefIndex: 16179
{

	// Fields
	public int value__; // 0x0
	public const UIChampionshipTeamProfileController.ContentType Memebers = 0;
	public const UIChampionshipTeamProfileController.ContentType Record = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InfoEasyListFactory : IEasyList // TypeDefIndex: 16180
{

	// Fields
	private UIChampionshipTeamProfileController teamProfile; // 0x10
	public bool ShowPresence; // 0x18
	public bool ShowPopupMenu; // 0x19

	// Methods

	// RVA: 0x1C74248 Offset: 0x1C74248 VA: 0x1C74248
	public void .ctor(UIChampionshipTeamProfileController teamProfile) { }

	// RVA: 0x1C751F0 Offset: 0x1C751F0 VA: 0x1C751F0 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1C75258 Offset: 0x1C75258 VA: 0x1C75258 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RecordEasyListFactory : IEasyList // TypeDefIndex: 16181
{

	// Fields
	private UIChampionshipTeamProfileController teamProfile; // 0x10

	// Methods

	// RVA: 0x1C74284 Offset: 0x1C74284 VA: 0x1C74284
	public void .ctor(UIChampionshipTeamProfileController teamProfile) { }

	// RVA: 0x1C75308 Offset: 0x1C75308 VA: 0x1C75308 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1C75370 Offset: 0x1C75370 VA: 0x1C75370 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16182
{

	// Fields
	public static readonly UIChampionshipTeamProfileController.<>c <>9; // 0x0
	public static Comparison<TeamChampionshipMatchData> <>9__18_0; // 0x8

	// Methods

	// RVA: 0x1C75410 Offset: 0x1C75410 VA: 0x1C75410
	private static void .cctor() { }

	// RVA: 0x1C75474 Offset: 0x1C75474 VA: 0x1C75474
	public void .ctor() { }

	// RVA: 0x1C7547C Offset: 0x1C7547C VA: 0x1C7547C
	internal int <UpdateRecordView>b__18_0(TeamChampionshipMatchData a, TeamChampionshipMatchData b) { }
}
