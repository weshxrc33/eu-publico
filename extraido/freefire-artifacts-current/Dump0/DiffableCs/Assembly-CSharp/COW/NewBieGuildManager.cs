// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewBieGuildManager : SingletonModule<NewBieGuildManager> // TypeDefIndex: 27570
{

	// Fields
	private bool m_IsNeedGuide; // 0x12
	private NewBieGuildBasProcessor m_CurretGuide; // 0x18
	private List<NewBieGuildBasProcessor> m_NewBieLobbyGuideList; // 0x20
	private Queue<NewBieGuildBasProcessor> m_NotCloseGuideQueue; // 0x28
	private UIRightReigonClickMask m_ClickMask; // 0x30
	private UIWidget m_BtnStartWidget; // 0x38
	private Dictionary<int, NewPlayerGuideData> m_NewBieGuideDataDict; // 0x40
	private int m_BuildGuideLoadoutId; // 0x48

	// Properties
	public int GuideLoadoutIdByGuideId { get; }

	// Methods

	// RVA: 0x4E50380 Offset: 0x4E50380 VA: 0x4E50380 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E5046C Offset: 0x4E5046C VA: 0x4E5046C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E50818 Offset: 0x4E50818 VA: 0x4E50818
	public void ClearAtlasRefrence() { }

	// RVA: 0x4E50910 Offset: 0x4E50910 VA: 0x4E50910
	public void SetProcessor(List<NewBieGuildBasProcessor> processors) { }

	// RVA: 0x4E50AF4 Offset: 0x4E50AF4 VA: 0x4E50AF4
	private void SortNewbieLobbyGuideList() { }

	// RVA: 0x4E50C4C Offset: 0x4E50C4C VA: 0x4E50C4C
	public void SetBtnStartWidget(UIWidget newWidget) { }

	// RVA: 0x4E50CBC Offset: 0x4E50CBC VA: 0x4E50CBC
	public void ClearRefenceWidgets() { }

	// RVA: 0x4E50E40 Offset: 0x4E50E40 VA: 0x4E50E40
	public void OpenGuide() { }

	[IDTag(1)]
	// RVA: 0x4E51628 Offset: 0x4E51628 VA: 0x4E51628
	public bool ShowSystemGuide(NewBieGuildBasProcessor guideBarProcessor) { }

	[IDTag(0)]
	// RVA: 0x4E5180C Offset: 0x4E5180C VA: 0x4E5180C
	public bool ShowSystemGuide(NewbieGuideId guideId, UIWidget bindWidget, CommonGuideSetting guideSetting, UIAnchor.Side anchorSide, UIButton bindBtn, Transform openTransform, Action onCloseAction, int newDepth = -1, List<EventDelegate> guideMaskAction, bool needClickClose = false) { }

	// RVA: 0x4E51A44 Offset: 0x4E51A44 VA: 0x4E51A44
	public bool ShowSystemHandGuide(NewbieGuideId guideId, Transform openTransform, TutorialUIType tutoType, float delayCloseTime = 0) { }

	// RVA: 0x4E51B50 Offset: 0x4E51B50 VA: 0x4E51B50
	public void UpdateGuideMaskDepth(int newDepth) { }

	// RVA: 0x4E51C4C Offset: 0x4E51C4C VA: 0x4E51C4C
	public bool CheckCanGuide(NewbieGuideId guideId) { }

	// RVA: 0x4E4DD10 Offset: 0x4E4DD10 VA: 0x4E4DD10
	public void SetBackendOrPlayerPrefFlag(NewbieGuideId guideId, int prefValue = 1) { }

	// RVA: 0x4E4EB40 Offset: 0x4E4EB40 VA: 0x4E4EB40
	public bool GetBackendOrPlayerPrefFlag(NewbieGuideId guideId) { }

	// RVA: 0x4E51D2C Offset: 0x4E51D2C VA: 0x4E51D2C
	public bool GetBackendOrPlayerPrefFlagContainNextStep(NewbieGuideId guideId) { }

	// RVA: 0x4E51E14 Offset: 0x4E51E14 VA: 0x4E51E14
	public NewbieGuideId GetCurrentGuideId() { }

	// RVA: 0x4E51EA4 Offset: 0x4E51EA4 VA: 0x4E51EA4
	public bool CheckIsInForceGuide() { }

	// RVA: 0x4E51FA0 Offset: 0x4E51FA0 VA: 0x4E51FA0
	public bool CheckCurrentGuideIdMatch(NewbieGuideId guideId) { }

	// RVA: 0x4E521E8 Offset: 0x4E521E8 VA: 0x4E521E8
	public bool IsInHCGuide() { }

	// RVA: 0x4E52398 Offset: 0x4E52398 VA: 0x4E52398
	public void CloseMatchGuide(NewbieGuideId guideId) { }

	// RVA: 0x4E5168C Offset: 0x4E5168C VA: 0x4E5168C
	private bool CheckAndDoGuide(NewBieGuildBasProcessor guideBarProcessor) { }

	// RVA: 0x4E51404 Offset: 0x4E51404 VA: 0x4E51404
	private void UpdateClickMask() { }

	// RVA: 0x4E524CC Offset: 0x4E524CC VA: 0x4E524CC
	private void CloseGivenGuide(NewBieGuildBasProcessor guide) { }

	// RVA: 0x4E4ED70 Offset: 0x4E4ED70 VA: 0x4E4ED70
	public void CloseClickMask() { }

	// RVA: 0x4E526E0 Offset: 0x4E526E0 VA: 0x4E526E0
	public bool CheckInGuide() { }

	// RVA: 0x4E52074 Offset: 0x4E52074 VA: 0x4E52074
	public bool CheckHasGuideCtrl() { }

	// RVA: 0x4E50FB8 Offset: 0x4E50FB8 VA: 0x4E50FB8
	public void CloseGuide() { }

	// RVA: 0x4E52740 Offset: 0x4E52740 VA: 0x4E52740
	public void CloseAllUnCloseGuideInQueue() { }

	// RVA: 0x4E4E444 Offset: 0x4E4E444 VA: 0x4E4E444
	public NewPlayerGuideData GetCsvData(int guideId) { }

	// RVA: 0x4E5280C Offset: 0x4E5280C VA: 0x4E5280C
	public bool GetGuideIsDefaultShowed(int guideId) { }

	// RVA: 0x4E52894 Offset: 0x4E52894 VA: 0x4E52894
	public UICommonGuideController GetCurrentGuideCtrl() { }

	// RVA: 0x4E512BC Offset: 0x4E512BC VA: 0x4E512BC
	private void ChooseGuide() { }

	// RVA: 0x4E50590 Offset: 0x4E50590 VA: 0x4E50590
	private void InitGuideData() { }

	// RVA: 0x4E52970 Offset: 0x4E52970 VA: 0x4E52970
	public int get_GuideLoadoutIdByGuideId() { }

	// RVA: 0x4E5241C Offset: 0x4E5241C VA: 0x4E5241C
	private bool CheckInBuildGuide() { }

	// RVA: 0x4E529D0 Offset: 0x4E529D0 VA: 0x4E529D0
	public bool CheckInLobbyGuideWithMaskInLevel2() { }

	// RVA: 0x4E52CA8 Offset: 0x4E52CA8 VA: 0x4E52CA8
	public bool CheckInLobbyGuideIsReadyToShow() { }

	// RVA: 0x4E52DA0 Offset: 0x4E52DA0 VA: 0x4E52DA0
	public int GetWeaponSkinCustomLastShowedStep() { }

	// RVA: 0x4E52F3C Offset: 0x4E52F3C VA: 0x4E52F3C
	private NewbieGuideId GetWeaponSkinCustomGuideIdByStep(EWeaponSkinCustomGuildStep step) { }

	// RVA: 0x4E52FB4 Offset: 0x4E52FB4 VA: 0x4E52FB4
	public NewbieGuideId GetBuildPetGuideIdByStep(EGuidePetAndLoadout step) { }

	// RVA: 0x4E5302C Offset: 0x4E5302C VA: 0x4E5302C
	public int GetHippoCrisisInventoryShowedStep(bool init = false) { }

	// RVA: 0x4E533C0 Offset: 0x4E533C0 VA: 0x4E533C0
	private NewbieGuideId GetHippoCrisisInventoryGuideIdByStep(EHippoCrisisInventoryGuideStep step) { }

	// RVA: 0x4E53430 Offset: 0x4E53430 VA: 0x4E53430
	public int GetBuildPetGuideLastShowedStep() { }

	// RVA: 0x4E536F0 Offset: 0x4E536F0 VA: 0x4E536F0
	public NewbieGuideId GetPresetGuideIdByStepV2(EGuideV2PresetNewbie step) { }

	// RVA: 0x4E5377C Offset: 0x4E5377C VA: 0x4E5377C
	public int GetPresetGuideV2LastStep() { }

	// RVA: 0x4E539D0 Offset: 0x4E539D0 VA: 0x4E539D0
	public NewbieGuideId GetWeaponSkinAndDetailPopGuideIdByStep(EGuideWeaponSkinAndDetailPop step) { }

	// RVA: 0x4E53A48 Offset: 0x4E53A48 VA: 0x4E53A48
	public int GetWeaponSkinAndDetailPopLastShowedStep() { }

	// RVA: 0x4E53C40 Offset: 0x4E53C40 VA: 0x4E53C40
	public NewbieGuideId GetEmoteEquipGuideIdByStep(EGuideV2EmoteEquip step) { }

	// RVA: 0x4E53CC0 Offset: 0x4E53CC0 VA: 0x4E53CC0
	public int GetEmoteEquipLastShowedStep() { }

	// RVA: 0x4E53E48 Offset: 0x4E53E48 VA: 0x4E53E48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27569
{

	// Fields
	public static readonly NewBieGuildManager.<>c <>9; // 0x0
	public static Comparison<NewBieGuildBasProcessor> <>9__11_0; // 0x8

	// Methods

	// RVA: 0x4E53EA0 Offset: 0x4E53EA0 VA: 0x4E53EA0
	private static void .cctor() { }

	// RVA: 0x4E53F04 Offset: 0x4E53F04 VA: 0x4E53F04
	public void .ctor() { }

	// RVA: 0x4E53F0C Offset: 0x4E53F0C VA: 0x4E53F0C
	internal int <SortNewbieLobbyGuideList>b__11_0(NewBieGuildBasProcessor a, NewBieGuildBasProcessor b) { }
}
