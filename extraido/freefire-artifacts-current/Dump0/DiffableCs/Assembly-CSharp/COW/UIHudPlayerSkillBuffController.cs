// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudPlayerSkillBuffController : UIBaseController // TypeDefIndex: 21807
{

	// Fields
	private EHudPlayerSkillBuffType m_HudPlayerSkillBuffType; // 0xAC
	private UIHudPlayerSkillBuffView m_View; // 0xB0
	private Player m_Player; // 0xB8
	private UIHudBuffPopOverController m_BuffPopOver; // 0xC0
	private UIHudPlayerDebuffController m_PlayerDebuffCtrl; // 0xC8
	private UIHudSkillEffectCountingController m_ActiveSkillCountingCtrl; // 0xD0
	private UIHudSkillEffectCountingController m_ActiveSkillCountingCtrl2; // 0xD8
	private Vector3 m_InitDebuffPos; // 0xE0
	private BitArrayBoolean isBuffVisible; // 0xF0
	private const uint ISActiveSkill = 1;
	private const uint ISSkillStrengthenArmor = 2;
	private const uint ISBuffTemplate = 4;
	private const uint ISPassiveSkill = 32;
	private const int BuffWidth = 40;
	private uint AndrewSkillId; // 0xF8
	private List<EKPHLHBPONG> m_CurrentBuffBehaivorList; // 0x100
	private Dictionary<ulong, UIHudBuffTemplateController> m_CurBuffHUDDataUIDToUIItemMap; // 0x108
	private List<ulong> m_CurBuffHUDDataIDOrderList; // 0x110
	private List<UIHudBuffTemplateController> m_ItemControllers; // 0x118
	private List<ulong> m_PetSkillsList; // 0x120
	private List<ulong> m_SkillsList; // 0x128
	private List<ulong> m_BuffList; // 0x130
	private List<ulong> m_ParentBuffList; // 0x138
	private List<ulong> m_GunBuffList; // 0x140
	private Dictionary<uint, BuffShowTipsData> m_SpecialBuffs; // 0x148
	private List<BuffShowTipsData> m_SpecialList; // 0x150
	private int m_CurrentMissionCount; // 0x158
	private Dictionary<uint, UIhudSkillPassiveBuffController> m_PassiveSkillCtrls; // 0x160
	private uint GameStreamerID; // 0x168
	private uint m_KillEnemyToAddSpSkillId; // 0x16C
	private AMNKDPLMJEO m_KillEnemyToAddSp; // 0x170
	private Vector3 LevelSysOriginPosition; // 0x178
	private Vector3 TableGroupOriginPosition; // 0x184
	private const int MaxBuffCount = 3;
	private VisualInstanceHolder m_BuffListVfxHolder; // 0x190
	private Vector3 m_BuffListVfxRelativePos; // 0x198
	private bool m_RefreshTipsPos; // 0x1A4
	private float m_LabelOffsetX1; // 0x1A8
	private float m_LabelOffsetX2; // 0x1AC
	private float m_LabelOffsetY1; // 0x1B0
	private float m_LabelOffsetY2; // 0x1B4
	private HMGPJFPFGNN m_BindPlayer; // 0x1B8
	private List<UIHudSkillTemplateController> m_PetSkillCtrlList; // 0x1D0
	private UIHudSkillTemplateController m_TeamSharedSkillCtrl; // 0x1D8
	private UIHudOBActiveSkillController m_OBActiveSkillCtrl; // 0x1E0
	private List<UIHudDynamicSkillTemplateController> m_DynamicSkillCtrls; // 0x1E8
	private Dictionary<string, UIHudSkillTemplateController> m_SkillDict; // 0x1F0
	private Dictionary<string, UIHudDynamicSkillTemplateController> m_DynamicSkillDict; // 0x1F8
	private const uint DynamicSkillCnt = 5;
	private Player mLastSkillPlayer; // 0x200
	private Vector3 m_OBSize; // 0x208
	private UIVFXTrackController m_ExpVFXTrackCtrl; // 0x218
	private uint m_AddExpDelayCallID; // 0x220
	private uint m_PetLineDelayCallId; // 0x224
	private bool m_LongPressed; // 0x228
	private UIHudPlayerSkillBuffController.ELongPressType m_LongPressedType; // 0x22C
	private UIHudPlayerSkillBuffController.ELongPressType m_CurShowType; // 0x230

	// Methods

	// RVA: 0x37BF10C Offset: 0x37BF10C VA: 0x37BF10C
	public static ResourceID GetResourceID() { }

	// RVA: 0x37BF1B8 Offset: 0x37BF1B8 VA: 0x37BF1B8
	private UITable GetBuffsAndDebuffTable() { }

	// RVA: 0x37BF240 Offset: 0x37BF240 VA: 0x37BF240
	private UITable GetGunBuffTable() { }

	// RVA: 0x37BF2C8 Offset: 0x37BF2C8 VA: 0x37BF2C8
	private UITable GetSkillsTable() { }

	// RVA: 0x37BF330 Offset: 0x37BF330 VA: 0x37BF330 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37C14F0 Offset: 0x37C14F0 VA: 0x37C14F0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x37C1D28 Offset: 0x37C1D28 VA: 0x37C1D28 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37C20CC Offset: 0x37C20CC VA: 0x37C20CC Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x37C220C Offset: 0x37C220C VA: 0x37C220C
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x37C5870 Offset: 0x37C5870 VA: 0x37C5870
	private void OnHudPlayerStatsVisibleChanged(bool isVisible) { }

	// RVA: 0x37C1628 Offset: 0x37C1628 VA: 0x37C1628
	private void RefreshLayout() { }

	// RVA: 0x37C5908 Offset: 0x37C5908 VA: 0x37C5908
	private void RepositionDebuffTableOnly() { }

	[IDTag(0)]
	// RVA: 0x37C596C Offset: 0x37C596C VA: 0x37C596C
	private void RepositionTables(UIHudPlayerSkillBuffController.EHudRepositionMask mask) { }

	[IDTag(1)]
	// RVA: 0x37C1484 Offset: 0x37C1484 VA: 0x37C1484
	private void RepositionTables(object[] data) { }

	// RVA: 0x37C3658 Offset: 0x37C3658 VA: 0x37C3658
	private void OnBindNoLocalPlayerRefreshBuffShow() { }

	// RVA: 0x37C3350 Offset: 0x37C3350 VA: 0x37C3350
	private void OnBindNoLocalPlayerRefreshBuffShowEX() { }

	// RVA: 0x37C2A7C Offset: 0x37C2A7C VA: 0x37C2A7C
	private void InitBuffs() { }

	// RVA: 0x37C26CC Offset: 0x37C26CC VA: 0x37C26CC
	private void InitBuffsEX() { }

	// RVA: 0x37C13D4 Offset: 0x37C13D4 VA: 0x37C13D4
	public void ActiveAllBuff(bool value) { }

	// RVA: 0x37C6980 Offset: 0x37C6980 VA: 0x37C6980
	public void ChangeDebuffPos(uint flag, bool v) { }

	// RVA: 0x37C5218 Offset: 0x37C5218 VA: 0x37C5218
	private void OnActiveSkillCountingStart(OOADMBAGAPO param) { }

	// RVA: 0x37C6AE8 Offset: 0x37C6AE8 VA: 0x37C6AE8
	private void ChangeSpecialList() { }

	// RVA: 0x37C6BB4 Offset: 0x37C6BB4 VA: 0x37C6BB4
	private void HideExtraBuffs() { }

	// RVA: 0x37C7ACC Offset: 0x37C7ACC VA: 0x37C7ACC
	private void OnActiveSkillCountingEnd(UiStopActiveSkillContext ctx) { }

	// RVA: 0x37C7DC4 Offset: 0x37C7DC4 VA: 0x37C7DC4
	private void OnLocalPlayerDead() { }

	// RVA: 0x37C38A4 Offset: 0x37C38A4 VA: 0x37C38A4
	public void ShowBuffBehaviourChange(uint id, bool showIcon, bool showDuration) { }

	// RVA: 0x37C874C Offset: 0x37C874C VA: 0x37C874C
	private void OnBuffBehaviorChangedEX(EKPHLHBPONG bevData, byte stype, float duration, bool needDuration = true) { }

	// RVA: 0x37C8168 Offset: 0x37C8168 VA: 0x37C8168
	private void OnBuffBehaviorChanged(EKPHLHBPONG bevData, byte stype, float duration, bool needDuration = true) { }

	// RVA: 0x37C8AB8 Offset: 0x37C8AB8 VA: 0x37C8AB8
	protected void OnBuffECAHUDDataBatchChange(GEvent gEvent) { }

	// RVA: 0x37C64BC Offset: 0x37C64BC VA: 0x37C64BC
	private void ProcessBuffHUDDataChange(bool isRefreshUI, bool isNeedSort, List<ALDENEKEKBP> updateInfoList) { }

	// RVA: 0x37C8894 Offset: 0x37C8894 VA: 0x37C8894
	private void ProcessSingleBuffHUDDataChange(bool isRefreshUI, ALDENEKEKBP updateInfo) { }

	// RVA: 0x37C8D60 Offset: 0x37C8D60 VA: 0x37C8D60
	private void UpdateBuffUIContent(ulong hudDataUID, UIHudBuffTemplateController itemUI, List<uint> updateTypeList) { }

	// RVA: 0x37C9A40 Offset: 0x37C9A40 VA: 0x37C9A40
	private void OnBuffBehaviorChangedParam(UiUpdateBuffBehaviorContext ctx) { }

	// RVA: 0x37C5DB4 Offset: 0x37C5DB4 VA: 0x37C5DB4
	private void RefreshUI() { }

	// RVA: 0x37C9CB8 Offset: 0x37C9CB8 VA: 0x37C9CB8
	private bool ShowLeftGunBuff() { }

	// RVA: 0x37C90B0 Offset: 0x37C90B0 VA: 0x37C90B0
	private void RefreshUIEX(ALDENEKEKBP updateInfo) { }

	// RVA: 0x37C9DB0 Offset: 0x37C9DB0 VA: 0x37C9DB0
	private bool UpdateGunBuffParent(UIHudBuffTemplateController targetCon, ulong uId) { }

	// RVA: 0x37C9B2C Offset: 0x37C9B2C VA: 0x37C9B2C
	private void BuffChangeUpdate(int gunBuffNew, int gunBuffOld) { }

	// RVA: 0x37C7928 Offset: 0x37C7928 VA: 0x37C7928
	private void TryUpdateBuffTips() { }

	// RVA: 0x37CA154 Offset: 0x37CA154 VA: 0x37CA154
	private void OnUpdateDebuff() { }

	// RVA: 0x37CA254 Offset: 0x37CA254 VA: 0x37CA254
	protected void OnWeaponBuffActive(UiUpdateWeaponBuffActiveContext ctx) { }

	// RVA: 0x37CA754 Offset: 0x37CA754 VA: 0x37CA754
	protected void OnLocalPlayerHitOther(GEvent data) { }

	// RVA: 0x37CAA64 Offset: 0x37CAA64 VA: 0x37CAA64
	private void OnFreyDamageReductionRefresh() { }

	// RVA: 0x37CA42C Offset: 0x37CA42C VA: 0x37CA42C
	protected void OnWeaponBuffEffect(bool active, uint behaviorID) { }

	// RVA: 0x37CADE4 Offset: 0x37CADE4 VA: 0x37CADE4
	private Vector3 GetOpenDownPos(BuffPopOverType value) { }

	// RVA: 0x37CAEDC Offset: 0x37CAEDC VA: 0x37CAEDC
	private List<ulong> GetBuffsInfo(BuffPopOverType value) { }

	// RVA: 0x37C9FD0 Offset: 0x37C9FD0 VA: 0x37C9FD0
	private UIWidget GetMaskContainer(BuffPopOverType value) { }

	// RVA: 0x37CB050 Offset: 0x37CB050 VA: 0x37CB050
	private void ShowBuffsPopInfo(int value) { }

	[IDTag(0)]
	// RVA: 0x37CB408 Offset: 0x37CB408 VA: 0x37CB408
	public void AddPetSkill(uint id) { }

	// RVA: 0x37CB518 Offset: 0x37CB518 VA: 0x37CB518
	public void RemovePetSkill(uint id) { }

	// RVA: 0x37CB5C0 Offset: 0x37CB5C0 VA: 0x37CB5C0
	public void ClearPetSkill() { }

	// RVA: 0x37C5C24 Offset: 0x37C5C24 VA: 0x37C5C24
	public void RepositionSkills() { }

	// RVA: 0x37CB650 Offset: 0x37CB650 VA: 0x37CB650
	private void UpdatePetLinePosition() { }

	// RVA: 0x37CB878 Offset: 0x37CB878 VA: 0x37CB878
	public void AddSkill(uint id) { }

	// RVA: 0x37CB988 Offset: 0x37CB988 VA: 0x37CB988
	public void ClearSkill() { }

	// RVA: 0x37CBA18 Offset: 0x37CBA18 VA: 0x37CBA18
	private void OnMissionMiniInfoChange(bool value) { }

	// RVA: 0x37CBB6C Offset: 0x37CBB6C VA: 0x37CBB6C
	private void OnUpdateSkillIcon() { }

	// RVA: 0x37CBCD4 Offset: 0x37CBCD4 VA: 0x37CBCD4
	private void UpdateActiveIcon(UIHudSkillEffectCountingController ctrl) { }

	// RVA: 0x37C3250 Offset: 0x37C3250 VA: 0x37C3250
	private void RefreshObBuffs() { }

	// RVA: 0x37CBDC0 Offset: 0x37CBDC0 VA: 0x37CBDC0
	private void OnStreamerOBCountChange(int count) { }

	// RVA: 0x37CBF90 Offset: 0x37CBF90 VA: 0x37CBF90
	private void OnPlayerKillEnemyAddSpKillCountChange(int count) { }

	// RVA: 0x37CC0AC Offset: 0x37CC0AC VA: 0x37CC0AC
	private void ShowPassiveBuff(int count, ref uint baseID, AvatarSkillData skillData) { }

	// RVA: 0x37CC4DC Offset: 0x37CC4DC VA: 0x37CC4DC
	private void HidePassiveBuff(uint skillId) { }

	// RVA: 0x37CC7E0 Offset: 0x37CC7E0 VA: 0x37CC7E0
	private uint GetOriginalSkillIdForPresetCopy(uint skillId) { }

	// RVA: 0x37CC8A4 Offset: 0x37CC8A4 VA: 0x37CC8A4
	public void OnClickCopyPresetBtn() { }

	// RVA: 0x37CD0F0 Offset: 0x37CD0F0 VA: 0x37CD0F0
	private void ReplayForceUpdateUI() { }

	// RVA: 0x37CD1DC Offset: 0x37CD1DC VA: 0x37CD1DC
	private void OnPetSkillChangeIcon(GEvent evt) { }

	// RVA: 0x37CD4BC Offset: 0x37CD4BC VA: 0x37CD4BC
	private void OnPetSkillCoolDownAnim(GEvent evt) { }

	// RVA: 0x37CD79C Offset: 0x37CD79C VA: 0x37CD79C
	public void OnPlayerSkillCoolDownAnim(GEvent evt) { }

	// RVA: 0x37CD964 Offset: 0x37CD964 VA: 0x37CD964
	public void OnPetSkillFlashAnim(GEvent evt) { }

	// RVA: 0x37CDC8C Offset: 0x37CDC8C VA: 0x37CDC8C
	public void OnPlayerSkillFlashAnim(GEvent evt) { }

	// RVA: 0x37CDE78 Offset: 0x37CDE78 VA: 0x37CDE78
	public void OnPetSkillBrightAnim(GEvent evt) { }

	// RVA: 0x37CE174 Offset: 0x37CE174 VA: 0x37CE174
	public void OnPlayerSkillBrightAnim(GEvent data) { }

	// RVA: 0x37CE358 Offset: 0x37CE358 VA: 0x37CE358
	private void OnAddPlayer() { }

	[IDTag(1)]
	// RVA: 0x37CE4B8 Offset: 0x37CE4B8 VA: 0x37CE4B8
	private void OnObservePlayer(OnSwitchLocalPlayerContext ctx) { }

	[IDTag(0)]
	// RVA: 0x37CE664 Offset: 0x37CE664 VA: 0x37CE664
	private void OnObservePlayer(StartObserveTargetContext ctx) { }

	// RVA: 0x37CE534 Offset: 0x37CE534 VA: 0x37CE534
	private void OnObservePlayerInternal(Player player) { }

	// RVA: 0x37CEB44 Offset: 0x37CEB44 VA: 0x37CEB44
	private void CleanAllPetSkillCtrl() { }

	// RVA: 0x37CEF1C Offset: 0x37CEF1C VA: 0x37CEF1C
	private void OnPlayerPostInit() { }

	// RVA: 0x37CED64 Offset: 0x37CED64 VA: 0x37CED64
	private void RecycleSkillTemplateCtrl(UIHudSkillTemplateController skillTemplateController) { }

	// RVA: 0x37CD154 Offset: 0x37CD154 VA: 0x37CD154
	private void SetCopyPresetBtnVisibleAndModifySize(bool visible) { }

	// RVA: 0x37CF0F0 Offset: 0x37CF0F0 VA: 0x37CF0F0
	private void OnHudCustomizeSettingChanged(object[] data) { }

	// RVA: 0x37CEF8C Offset: 0x37CEF8C VA: 0x37CEF8C
	private void ModifySizeForHudFour(bool isOB) { }

	// RVA: 0x37C39C4 Offset: 0x37C39C4 VA: 0x37C39C4
	private void RefreshSkillStatus(IGGCNIFHOLO reason = 0, HashSet<uint> newSkillIDs) { }

	// RVA: 0x37CF2E4 Offset: 0x37CF2E4 VA: 0x37CF2E4
	private void PlayVFXTrack(Vector3 startPos, Vector3 endPos) { }

	// RVA: 0x37CFC60 Offset: 0x37CFC60 VA: 0x37CFC60
	private void RecycleUnusedSkillItems(List<UIHudSkillTemplateController> showingSkillCtrls) { }

	// RVA: 0x37CFFC8 Offset: 0x37CFFC8 VA: 0x37CFFC8
	private bool IsDoubleActiveSkillMode() { }

	// RVA: 0x37D0070 Offset: 0x37D0070 VA: 0x37D0070
	private void ShowOBActiveSkillIcon(Player player) { }

	[IDTag(1)]
	// RVA: 0x37CF72C Offset: 0x37CF72C VA: 0x37CF72C
	private void UpdateOBActiveSkillIcon(AvatarSkillData data, Player player) { }

	[IDTag(0)]
	// RVA: 0x37CF1B4 Offset: 0x37CF1B4 VA: 0x37CF1B4
	private void UpdateOBActiveSkillIcon(GJGHHDOCGBM data, Player player) { }

	// RVA: 0x37C0B4C Offset: 0x37C0B4C VA: 0x37C0B4C
	private void InitSkillTemplatePool() { }

	// RVA: 0x37D0194 Offset: 0x37D0194 VA: 0x37D0194
	private void OnPetSkillChanged(NetworkPet ctx) { }

	// RVA: 0x37D0218 Offset: 0x37D0218 VA: 0x37D0218
	private void OnAddPetSkill(UiHudPetAddContext ctx) { }

	[IDTag(1)]
	// RVA: 0x37CF85C Offset: 0x37CF85C VA: 0x37CF85C
	private void AddPetSkill(NetworkPet pet, List<UIHudSkillTemplateController> showingSkillCtrls) { }

	// RVA: 0x37D0314 Offset: 0x37D0314 VA: 0x37D0314
	private void AddPetSkillByPetSkillData(PetSkillLevelData ctx) { }

	// RVA: 0x37CF448 Offset: 0x37CF448 VA: 0x37CF448
	private UIHudSkillTemplateController OpenSkillTemplateFromPool(Transform transform, List<UIHudSkillTemplateController> showingSkillCtrls) { }

	// RVA: 0x37D0638 Offset: 0x37D0638 VA: 0x37D0638
	private void Update() { }

	// RVA: 0x37D0A3C Offset: 0x37D0A3C VA: 0x37D0A3C
	private void UpdateTipsPosition() { }

	// RVA: 0x37D0DB0 Offset: 0x37D0DB0 VA: 0x37D0DB0
	private UIHudPlayerSkillBuffController.ScreenQuadrant GetScreenQuadrant(Vector3 screenPos, Vector2 screenCenter) { }

	// RVA: 0x37D0764 Offset: 0x37D0764 VA: 0x37D0764
	private string GetZombiePlusLongPressDescription(UIHudPlayerSkillBuffController.ELongPressType pressType) { }

	// RVA: 0x37D0E74 Offset: 0x37D0E74 VA: 0x37D0E74
	private void OnEXPChanged(uint data0, uint data1) { }

	// RVA: 0x37CE6E0 Offset: 0x37CE6E0 VA: 0x37CE6E0
	private void RefreshExp() { }

	// RVA: 0x37CE950 Offset: 0x37CE950 VA: 0x37CE950
	private void RefreshLevel() { }

	// RVA: 0x37D131C Offset: 0x37D131C VA: 0x37D131C
	private void OnLevelChanged(uint playerId, uint expLevel) { }

	// RVA: 0x37D1510 Offset: 0x37D1510 VA: 0x37D1510
	private void OnHudSelectionChanged() { }

	// RVA: 0x37D1594 Offset: 0x37D1594 VA: 0x37D1594
	private void OnShowBuffListVFX(GEvent gEvent) { }

	// RVA: 0x37D180C Offset: 0x37D180C VA: 0x37D180C
	public void ShowBuffListCustomVFX(ResourceID resID, float lifeTimeSec) { }

	// RVA: 0x37C2188 Offset: 0x37C2188 VA: 0x37C2188
	private void HideBuffListCustomVFX() { }

	// RVA: 0x37D1A40 Offset: 0x37D1A40 VA: 0x37D1A40 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x37D1B98 Offset: 0x37D1B98 VA: 0x37D1B98
	private void RemovePetSkillByType(uint id) { }

	// RVA: 0x37D1DB4 Offset: 0x37D1DB4 VA: 0x37D1DB4
	private void OnSkillChanged(UiCurrentPlayerSkillChangedContext ctx) { }

	// RVA: 0x37D2028 Offset: 0x37D2028 VA: 0x37D2028
	public Vector3 GetBuffIconPos() { }

	// RVA: 0x37D209C Offset: 0x37D209C VA: 0x37D209C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x37D24E8 Offset: 0x37D24E8 VA: 0x37D24E8
	private void <OnUIInit>b__47_0(bool press) { }

	[CompilerGenerated]
	// RVA: 0x37D24F8 Offset: 0x37D24F8 VA: 0x37D24F8
	private void <OnUIInit>b__47_1(bool press) { }

	[CompilerGenerated]
	// RVA: 0x37D2508 Offset: 0x37D2508 VA: 0x37D2508
	private void <RepositionSkills>b__94_0() { }

	[CompilerGenerated]
	// RVA: 0x37D250C Offset: 0x37D250C VA: 0x37D250C
	private void <OnEXPChanged>b__160_0() { }

	// RVA: 0x37D2544 Offset: 0x37D2544 VA: 0x37D2544
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37D254C Offset: 0x37D254C VA: 0x37D254C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x37D2554 Offset: 0x37D2554 VA: 0x37D2554
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x37D255C Offset: 0x37D255C VA: 0x37D255C
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x37D2564 Offset: 0x37D2564 VA: 0x37D2564
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ScreenQuadrant // TypeDefIndex: 21796
{

	// Fields
	public int value__; // 0x0
	public const UIHudPlayerSkillBuffController.ScreenQuadrant TopLeft = 0;
	public const UIHudPlayerSkillBuffController.ScreenQuadrant TopRight = 1;
	public const UIHudPlayerSkillBuffController.ScreenQuadrant BottomLeft = 2;
	public const UIHudPlayerSkillBuffController.ScreenQuadrant BottomRight = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
private enum EHudRepositionMask // TypeDefIndex: 21797
{

	// Fields
	public int value__; // 0x0
	public const UIHudPlayerSkillBuffController.EHudRepositionMask None = 0;
	public const UIHudPlayerSkillBuffController.EHudRepositionMask Buffs = 1;
	public const UIHudPlayerSkillBuffController.EHudRepositionMask GunBuff = 2;
	public const UIHudPlayerSkillBuffController.EHudRepositionMask Skills = 4;
	public const UIHudPlayerSkillBuffController.EHudRepositionMask Debuff = 8;
	public const UIHudPlayerSkillBuffController.EHudRepositionMask All = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ELongPressType // TypeDefIndex: 21798
{

	// Fields
	public int value__; // 0x0
	public const UIHudPlayerSkillBuffController.ELongPressType exp = 1;
	public const UIHudPlayerSkillBuffController.ELongPressType level = 2;
	public const UIHudPlayerSkillBuffController.ELongPressType weaponDamageRate = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21799
{

	// Fields
	public static readonly UIHudPlayerSkillBuffController.<>c <>9; // 0x0
	public static Comparison<ulong> <>9__72_0; // 0x8

	// Methods

	// RVA: 0x37D256C Offset: 0x37D256C VA: 0x37D256C
	private static void .cctor() { }

	// RVA: 0x37D25D0 Offset: 0x37D25D0 VA: 0x37D25D0
	public void .ctor() { }

	// RVA: 0x37D25D8 Offset: 0x37D25D8 VA: 0x37D25D8
	internal int <ProcessBuffHUDDataChange>b__72_0(ulong a, ulong b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass118_0 // TypeDefIndex: 21800
{

	// Fields
	public string skillType; // 0x10

	// Methods

	// RVA: 0x37CD4B4 Offset: 0x37CD4B4 VA: 0x37CD4B4
	public void .ctor() { }

	// RVA: 0x37D26B8 Offset: 0x37D26B8 VA: 0x37D26B8
	internal bool <OnPetSkillChangeIcon>b__0(UIHudSkillTemplateController i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass119_0 // TypeDefIndex: 21801
{

	// Fields
	public string skillType; // 0x10

	// Methods

	// RVA: 0x37CD794 Offset: 0x37CD794 VA: 0x37CD794
	public void .ctor() { }

	// RVA: 0x37D26DC Offset: 0x37D26DC VA: 0x37D26DC
	internal bool <OnPetSkillCoolDownAnim>b__0(UIHudSkillTemplateController i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass147_0 // TypeDefIndex: 21802
{

	// Fields
	public string skillTypeStr; // 0x10

	// Methods

	// RVA: 0x37D0630 Offset: 0x37D0630 VA: 0x37D0630
	public void .ctor() { }

	// RVA: 0x37D2700 Offset: 0x37D2700 VA: 0x37D2700
	internal bool <AddPetSkillByPetSkillData>b__0(UIHudSkillTemplateController temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass169_0 // TypeDefIndex: 21803
{

	// Fields
	public string petSkillType; // 0x10

	// Methods

	// RVA: 0x37D1DAC Offset: 0x37D1DAC VA: 0x37D1DAC
	public void .ctor() { }

	// RVA: 0x37D2724 Offset: 0x37D2724 VA: 0x37D2724
	internal bool <RemovePetSkillByType>b__0(UIHudSkillTemplateController temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 21804
{

	// Fields
	public EKPHLHBPONG bevData; // 0x10

	// Methods

	// RVA: 0x37C8AB0 Offset: 0x37C8AB0 VA: 0x37C8AB0
	public void .ctor() { }

	// RVA: 0x37D2748 Offset: 0x37D2748 VA: 0x37D2748
	internal bool <OnBuffBehaviorChanged>b__0(EKPHLHBPONG temp) { }

	// RVA: 0x37D2794 Offset: 0x37D2794 VA: 0x37D2794
	internal bool <OnBuffBehaviorChanged>b__1(EKPHLHBPONG temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass84_0 // TypeDefIndex: 21805
{

	// Fields
	public EKPHLHBPONG weaponBehavorData; // 0x10

	// Methods

	// RVA: 0x37CAA5C Offset: 0x37CAA5C VA: 0x37CAA5C
	public void .ctor() { }

	// RVA: 0x37D27E0 Offset: 0x37D27E0 VA: 0x37D27E0
	internal bool <OnLocalPlayerHitOther>b__0(UIHudBuffTemplateController temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 21806
{

	// Fields
	public EKPHLHBPONG buffBehaviorData; // 0x10

	// Methods

	// RVA: 0x37CADDC Offset: 0x37CADDC VA: 0x37CADDC
	public void .ctor() { }

	// RVA: 0x37D281C Offset: 0x37D281C VA: 0x37D281C
	internal bool <OnWeaponBuffEffect>b__0(UIHudBuffTemplateController temp) { }
}
