// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudStackedKillNotificationController : UIHUDFeedbackItemBaseController // TypeDefIndex: 22082
{

	// Fields
	private const string REINFORCE_TOKEN_FORMAT = "+{0}";
	private UIHudStackedKillNotificationView m_View; // 0xC0
	private EntityVisualEffectManager m_EffectManager; // 0xC8
	private uint m_CurrentVFXUniqueID; // 0xD0
	private Dictionary<GameObject, uint> m_VFXGOToUniqueID; // 0xD8
	private List<GameObject> m_StackKillList; // 0xE0
	private string m_StackShowStateName; // 0xE8
	private bool SettingShowStackKillIcon; // 0xF0
	private bool CurrentShowStackKillIcon; // 0xF1
	private string MY_COLOR; // 0xF8
	private string ENEMY_COLOR; // 0x100
	private LRUCacheResource m_vfxCache; // 0x108
	private const int VFX_CACHE_CAPACITY = 15;
	private const string STATENAME_FIRSTBLOOD = "UIHudStackedKillNotification01";
	private const string STATENAME_DOUBLEKILL = "UIHudStackedKillNotification02";
	private const string STATENAME_TRIPLEKILL = "UIHudStackedKillNotification03";
	private const string STATENAME_QUADRAKILL = "UIHudStackedKillNotification04";
	private const string STATENAME_KILL_FIVE = "UIHudStackedKillNotification05";
	private const string STATENAME_KILL_EIGHT = "UIHudStackedKillNotification06";
	private string[] m_VFXAnimationNameArray; // 0x110
	private int m_CacheVFXAnimationIndex; // 0x118
	private Dictionary<string, int> m_AnimationNameIndexDict; // 0x120
	private List<string> mStackKillSoundRes; // 0x128
	private List<uint> mStackPrivilegeKillIconTypes; // 0x130
	private List<string> mStackKillSoundResNoBlood; // 0x138
	public const string SOUND_TEAMKILL = "SOUND_TEAMKILL";
	private const string SOUND_ACE = "SOUND_ACEKILL";
	private const string SOUND_AceNotification = "SOUND_AceNotification";
	private Dictionary<ResourceID, GameObject> m_DictVfx; // 0x140
	private List<string> mStackKillKey; // 0x148
	private List<string> mStackKillKeyPrivilege; // 0x150
	private List<string> mStackKillKeyNoBlood; // 0x158
	private List<string> mStackKillKeyNoBloodPrivilege; // 0x160
	private Player m_CurKiller; // 0x168
	private Player m_CurBeKill; // 0x170
	private bool MakePixelPerfect; // 0x178
	private uint m_DelayCallID; // 0x17C
	private bool m_IsPlayingLobbyKillSound; // 0x180
	private const float m_IntervarTime = 0.5;
	private uint m_TicketID; // 0x184
	private uint m_InGameStackedKillLabelGeneration; // 0x188
	private StackedKillLabelStyles m_InGameStackedKillLabelStyle; // 0x190
	private ResourceID m_InGameStackedKillLabelRes; // 0x198
	private StackedKillLabelStyles m_LobbyStackedKillLabelStyle; // 0x1A0
	private ResourceID m_LobbyStackedKillLabelRes; // 0x1A8
	private ResourceID m_LobbyDefaultKillerNameBG; // 0x1AC
	private uint mStackedKillSoundDelayCall; // 0x1B0
	private GameObject m_UIFXGo; // 0x1B8
	private ResourceID m_CurrentShowResID; // 0x1C0
	private Animation m_CurrentUIFXAnimation; // 0x1C8
	private static string SoundLocString; // 0x0

	// Methods

	// RVA: 0x390B06C Offset: 0x390B06C VA: 0x390B06C
	public EntityVisualEffectManager GetEffectManager() { }

	// RVA: 0x390B0F4 Offset: 0x390B0F4 VA: 0x390B0F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x390B1A0 Offset: 0x390B1A0 VA: 0x390B1A0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x390B244 Offset: 0x390B244 VA: 0x390B244
	public static bool DontDestroy() { }

	// RVA: 0x390B2E0 Offset: 0x390B2E0 VA: 0x390B2E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x390B638 Offset: 0x390B638 VA: 0x390B638 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x390BEEC Offset: 0x390BEEC VA: 0x390BEEC
	private void OnEscortBossRuinInfo(NotifyShowDataKill data) { }

	// RVA: 0x390C45C Offset: 0x390C45C VA: 0x390C45C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x390CF20 Offset: 0x390CF20 VA: 0x390CF20
	private void DestoryLoadUIFX() { }

	// RVA: 0x390CF7C Offset: 0x390CF7C VA: 0x390CF7C
	public void ProcessSpecialVFXInKillHud(WeaponSkinData skinData, bool sync = false) { }

	// RVA: 0x390CC58 Offset: 0x390CC58 VA: 0x390CC58
	private void HideCurrentVFX() { }

	// RVA: 0x390D8E0 Offset: 0x390D8E0 VA: 0x390D8E0
	private GameObject GetOrCreateVFXFromManager(ResourceID vfxResID) { }

	// RVA: 0x390D6A0 Offset: 0x390D6A0 VA: 0x390D6A0
	private void SetupVFX(GameObject vfxObject, ResourceID vfxResID) { }

	// RVA: 0x390DAA0 Offset: 0x390DAA0 VA: 0x390DAA0
	private bool ShouldSkipKillNotification(Player localP, Player killer, NotifyShowDataKill data) { }

	// RVA: 0x390DE24 Offset: 0x390DE24 VA: 0x390DE24
	private bool HandleKingKillType(byte kingKillType, Player killer) { }

	// RVA: 0x390E21C Offset: 0x390E21C VA: 0x390E21C
	private string GetKillCountStrLocKey(uint flags, int stacks) { }

	// RVA: 0x390E4FC Offset: 0x390E4FC VA: 0x390E4FC
	private bool CheckIsNormalNotification(EUIHudKillNotification inNotificationType) { }

	// RVA: 0x390E720 Offset: 0x390E720 VA: 0x390E720
	private bool UseDefaultKillNotification(Player killer, NotifyShowDataKill data) { }

	// RVA: 0x390E8D8 Offset: 0x390E8D8 VA: 0x390E8D8
	private string GetStackShowStateName(uint flags, int stacks) { }

	// RVA: 0x390EA60 Offset: 0x390EA60 VA: 0x390EA60
	private uint KillCnt(uint flags, int stacks) { }

	// RVA: 0x390EB80 Offset: 0x390EB80 VA: 0x390EB80
	private bool IsThreePlusStackKill(uint flags, int stacks) { }

	// RVA: 0x390EC54 Offset: 0x390EC54 VA: 0x390EC54
	private string GetKillCountBgName(uint flags, int stacks) { }

	// RVA: 0x390EDD0 Offset: 0x390EDD0 VA: 0x390EDD0
	private bool IsGlobalFirstBloodInBRMode(uint flags) { }

	// RVA: 0x390E474 Offset: 0x390E474 VA: 0x390E474
	private bool IsFirstBlood(uint flags, int killStacks) { }

	// RVA: 0x390EEA8 Offset: 0x390EEA8 VA: 0x390EEA8
	private bool IsFirstBloodSound(uint flags, int killStacks) { }

	// RVA: 0x390EFCC Offset: 0x390EFCC VA: 0x390EFCC
	private void HandleKillVFX(uint killCnt) { }

	// RVA: 0x390F59C Offset: 0x390F59C VA: 0x390F59C
	private void HandleScannerMarkSkill(uint addCoin) { }

	[IteratorStateMachine]
	// RVA: 0x390F844 Offset: 0x390F844 VA: 0x390F844
	private IEnumerator DelayShowScannerMarkVfx() { }

	// RVA: 0x390F8F8 Offset: 0x390F8F8 VA: 0x390F8F8
	private void HandleLoadoutReinforceToken(uint reinforceToken) { }

	// RVA: 0x390FB30 Offset: 0x390FB30 VA: 0x390FB30
	private void UpdateUI(NotifyShowDataKill data, Player killer, bool ShowAceNotification) { }

	// RVA: 0x390FEF8 Offset: 0x390FEF8 VA: 0x390FEF8
	private bool CheckShowStackKillIcon(NotifyShowDataKill data, Player killer) { }

	// RVA: 0x3910620 Offset: 0x3910620 VA: 0x3910620
	private void UpdateStackKillUI(NotifyShowDataKill data, Player killer, string killCountStrLocKey, bool ShowAceNotification) { }

	// RVA: 0x3912124 Offset: 0x3912124 VA: 0x3912124
	private void SetStackedKillerNameBG(uint skinID, string teamResourceName) { }

	// RVA: 0x3911030 Offset: 0x3911030 VA: 0x3911030
	private void UpdateSimpleKillUI(NotifyShowDataKill data, Player killer, string killCountStrLocKey) { }

	// RVA: 0x391239C Offset: 0x391239C VA: 0x391239C
	protected void OnKill(NotifyShowDataKill data) { }

	// RVA: 0x3912604 Offset: 0x3912604 VA: 0x3912604
	protected string GetOnKillSoundString(uint flags, int stacks, ref bool ShowAceNotification) { }

	// RVA: 0x3912934 Offset: 0x3912934 VA: 0x3912934
	protected void PlayOnKillSound(string soundIdString, bool ShowAceNotification) { }

	// RVA: 0x3912E54 Offset: 0x3912E54 VA: 0x3912E54
	public static ResourceID GetSoundResourceId(string soundIdString) { }

	// RVA: 0x3912324 Offset: 0x3912324 VA: 0x3912324
	private void DelayOrInterruptShow() { }

	// RVA: 0x3913168 Offset: 0x3913168 VA: 0x3913168
	private void DoShowStackKill() { }

	// RVA: 0x390C3E8 Offset: 0x390C3E8 VA: 0x390C3E8
	private void DoShow() { }

	// RVA: 0x391365C Offset: 0x391365C VA: 0x391365C Slot: 39
	public override void Show() { }

	// RVA: 0x390CDB4 Offset: 0x390CDB4 VA: 0x390CDB4
	private void ResetNode() { }

	// RVA: 0x390F1B4 Offset: 0x390F1B4 VA: 0x390F1B4
	private void ShowMultiKillVfx(ResourceID resId) { }

	// RVA: 0x3913794 Offset: 0x3913794 VA: 0x3913794 Slot: 56
	public override void ShowIcon(NotificationData ndata) { }

	// RVA: 0x3913834 Offset: 0x3913834 VA: 0x3913834 Slot: 59
	public override float PlayKillNotifyInLobby(uint weaponSkinId, bool loop = true, bool playSound = true, int maxDepth = 30) { }

	// RVA: 0x3913EC4 Offset: 0x3913EC4 VA: 0x3913EC4
	private void SetUIBeforeShowKillNotifyInLobby(bool inPrivilegePreview, int maxDepth) { }

	// RVA: 0x3914FCC Offset: 0x3914FCC VA: 0x3914FCC
	private void SetKillLabel(int index) { }

	// RVA: 0x39151E8 Offset: 0x39151E8 VA: 0x39151E8
	private void SetPriviliegeKillLabel(int index) { }

	// RVA: 0x3914318 Offset: 0x3914318 VA: 0x3914318
	private bool LoadLobbyStackedKillLabelStyle(uint weaponSkinId) { }

	// RVA: 0x390CAF0 Offset: 0x390CAF0 VA: 0x390CAF0
	private void ClearLobbyStackedKillLabelStyle() { }

	// RVA: 0x390BD78 Offset: 0x390BD78 VA: 0x390BD78
	private void ClearInGameStackedKillLabelStyle() { }

	// RVA: 0x39154A4 Offset: 0x39154A4 VA: 0x39154A4
	private bool SetLobbyConfiguredKillLabel(int index) { }

	// RVA: 0x39146EC Offset: 0x39146EC VA: 0x39146EC
	private void SetLobbyKillerNameBG(uint weaponSkinId) { }

	// RVA: 0x39141B8 Offset: 0x39141B8 VA: 0x39141B8
	private void ResetLobbyKillerNameBG() { }

	// RVA: 0x39148B0 Offset: 0x39148B0 VA: 0x39148B0
	private void DelayShowNextKillNotify(float delayTime, string[] stateNames, int playIndex, ResourceID[] soundResIds, bool loop, uint weaponSkinId) { }

	// RVA: 0x3913500 Offset: 0x3913500 VA: 0x3913500
	private void PlayPrivilegeAnimation() { }

	// RVA: 0x3915938 Offset: 0x3915938 VA: 0x3915938
	private void PlayStackedKillIconChange(int playIndex) { }

	// RVA: 0x39157EC Offset: 0x39157EC VA: 0x39157EC
	private void SetPrivilegeKillIconSprite(int playIndex, uint weaponSkinId) { }

	// RVA: 0x390C9AC Offset: 0x390C9AC VA: 0x390C9AC
	private void StopLobbyKillNotify() { }

	// RVA: 0x3915A70 Offset: 0x3915A70 VA: 0x3915A70
	private void OnDisable() { }

	// RVA: 0x3915AD0 Offset: 0x3915AD0 VA: 0x3915AD0 Slot: 30
	public override void OnRecyle() { }

	// RVA: 0x3915B88 Offset: 0x3915B88 VA: 0x3915B88 Slot: 40
	public override void Hide() { }

	// RVA: 0x3910230 Offset: 0x3910230 VA: 0x3910230
	private void ProcessPrivilegeVFXAdd(NotifyShowDataKill data) { }

	// RVA: 0x3911A44 Offset: 0x3911A44 VA: 0x3911A44
	private void SetNormalKillUIHudStyle(uint killCnt, bool isHeadShot, bool isRedBlood) { }

	// RVA: 0x3911924 Offset: 0x3911924 VA: 0x3911924
	private void SetPrivilegeKillHudStyle(ResourceID inIconRes) { }

	// RVA: 0x3911C48 Offset: 0x3911C48 VA: 0x3911C48
	private void SetKillCountLabel(uint killCnt, bool is34Kill, bool isPrivilegeKill, string locKey, StackedKillLabelStyles stackedKillLabelCtrl) { }

	// RVA: 0x391184C Offset: 0x391184C VA: 0x391184C
	private EPrivilegeKillIconType GetPrivilegeKillNotifyType(uint killCnt, bool isHeadShot, bool isRedBlood) { }

	// RVA: 0x390B4E4 Offset: 0x390B4E4 VA: 0x390B4E4
	private void InitializeVFXCache() { }

	// RVA: 0x390CD30 Offset: 0x390CD30 VA: 0x390CD30
	private void CleanupVFXCache() { }

	// RVA: 0x3915C98 Offset: 0x3915C98 VA: 0x3915C98
	private void RemoveVFXFromCache(ResourceID resID, GameObject go) { }

	// RVA: 0x3915FF0 Offset: 0x3915FF0 VA: 0x3915FF0
	private void HandleVFXCacheError(Exception ex) { }

	// RVA: 0x3916138 Offset: 0x3916138 VA: 0x3916138
	private GameObject CreateVFXGameObject(ResourceID resourceID) { }

	// RVA: 0x390D478 Offset: 0x390D478 VA: 0x390D478
	private bool TryGetVFXFromCache(ResourceID resourceID, out GameObject vfxObject) { }

	// RVA: 0x390D984 Offset: 0x390D984 VA: 0x390D984
	private GameObject CreateAndAddVFXToCache(ResourceID resourceID) { }

	// RVA: 0x3916550 Offset: 0x3916550 VA: 0x3916550
	public void .ctor() { }

	// RVA: 0x3918384 Offset: 0x3918384 VA: 0x3918384
	private static void .cctor() { }

	// RVA: 0x39183F8 Offset: 0x39183F8 VA: 0x39183F8
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3918400 Offset: 0x3918400 VA: 0x3918400
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3918408 Offset: 0x3918408 VA: 0x3918408
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3918410 Offset: 0x3918410 VA: 0x3918410
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3918418 Offset: 0x3918418 VA: 0x3918418
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3918420 Offset: 0x3918420 VA: 0x3918420
	public float <>iFixBaseProxy_PlayKillNotifyInLobby(uint P0, bool P1, bool P2, int P3) { }

	// RVA: 0x3918428 Offset: 0x3918428 VA: 0x3918428
	public void <>iFixBaseProxy_OnRecyle() { }

	// RVA: 0x3918430 Offset: 0x3918430 VA: 0x3918430
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 22077
{

	// Fields
	public UIHudStackedKillNotificationController <>4__this; // 0x10
	public int playIndex; // 0x18
	public uint weaponSkinId; // 0x1C
	public string[] stateNames; // 0x20
	public ResourceID[] soundResIds; // 0x28
	public AnimationClip clip; // 0x30
	public bool loop; // 0x38

	// Methods

	// RVA: 0x3918438 Offset: 0x3918438 VA: 0x3918438
	public void .ctor() { }

	// RVA: 0x3918440 Offset: 0x3918440 VA: 0x3918440
	internal void <DelayShowNextKillNotify>b__0() { }

	// RVA: 0x391847C Offset: 0x391847C VA: 0x391847C
	internal void <DelayShowNextKillNotify>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 22078
{

	// Fields
	public UIHudStackedKillNotificationController <>4__this; // 0x10
	public ResourceID killNotificationUIFXRes; // 0x18

	// Methods

	// RVA: 0x39189F8 Offset: 0x39189F8 VA: 0x39189F8
	public void .ctor() { }

	// RVA: 0x3918A00 Offset: 0x3918A00 VA: 0x3918A00
	internal void <ProcessSpecialVFXInKillHud>b__0(uint id, ResourceID resID, GameObject go) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 22079
{

	// Fields
	public UIHudStackedKillNotificationController <>4__this; // 0x10
	public ResourceID stackedKillLabelRes; // 0x18
	public uint killCnt; // 0x1C
	public NotifyShowDataKill data; // 0x20
	public bool bPriviliegeKillStyle; // 0x28
	public string killCountStrLocKey; // 0x30
	public uint labelGeneration; // 0x38

	// Methods

	// RVA: 0x3918D88 Offset: 0x3918D88 VA: 0x3918D88
	public void .ctor() { }

	// RVA: 0x3918D90 Offset: 0x3918D90 VA: 0x3918D90
	internal void <UpdateStackKillUI>b__0(uint ticket, bool isSuccess, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 22080
{

	// Fields
	public UIHudStackedKillNotificationController <>4__this; // 0x10
	public ResourceID soundID; // 0x18
	public float volume; // 0x1C

	// Methods

	// RVA: 0x3918FF8 Offset: 0x3918FF8 VA: 0x3918FF8
	public void .ctor() { }

	// RVA: 0x3919000 Offset: 0x3919000 VA: 0x3919000
	internal void <PlayOnKillSound>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowScannerMarkVfx>d__77 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22081
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudStackedKillNotificationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x391910C Offset: 0x391910C VA: 0x391910C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3919138 Offset: 0x3919138 VA: 0x3919138 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x391913C Offset: 0x391913C VA: 0x391913C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x391921C Offset: 0x391921C VA: 0x391921C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3919224 Offset: 0x3919224 VA: 0x3919224 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3919264 Offset: 0x3919264 VA: 0x3919264 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
