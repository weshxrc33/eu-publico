// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BaseChatMessageView : MonoBehaviour // TypeDefIndex: 24368
{

	// Fields
	public UIEffectSprite m_HeadPic; // 0x20
	public UILabel m_NameLabel; // 0x28
	public UILabel m_SendTimeLabel; // 0x30
	public UISprite m_PinIcon; // 0x38
	public UISprite m_LadderIcon; // 0x40
	public UISprite m_CadetIcon; // 0x48
	public UISprite m_PeakTournamentIcon; // 0x50
	public UILabel m_PeakTournamentPointsLabel; // 0x58
	public UISprite m_BannerBGNormal; // 0x60
	public UISprite m_BannerBGVip; // 0x68
	public UILabel m_Content; // 0x70
	public UILabel m_AnchorContent; // 0x78
	public UIButton m_ResendBtn; // 0x80
	public UIButton m_JoinBtn; // 0x88
	public UISprite m_StickerSprite; // 0x90
	public GameObject m_TitleContainer; // 0x98
	public UISprite m_TitleBg; // 0xA0
	public UILabel m_TitleLabel; // 0xA8
	public GameObject m_TitleEffect; // 0xB0
	private bool m_InitTitleEffect; // 0xB8
	public UIWidget m_LiftTopMessage; // 0xC0
	public GameObject m_ContentExtra; // 0xC8
	public UILabel m_ContentSystem; // 0xD0
	public UILabel m_AnchorContentSystem; // 0xD8
	public UISprite m_ContentSystemIcon; // 0xE0
	public GameObject m_PrivilegeIcon; // 0xE8
	public Transform AvatarFramePos; // 0xF0
	private GameObject m_PrimeAvatarFrame; // 0xF8
	private ResourceID m_AvatarFrameRes; // 0x100
	public GameObject m_ActivityMsgOB; // 0x108
	public GameObject m_LuckyBuffContainer; // 0x110
	public GameObject m_EVOGunContainer; // 0x118
	public GameObject m_SquadTreasureTeamContainer; // 0x120
	public GameObject m_UGCShareContainer; // 0x128
	public GameObject m_HUDShareContainer; // 0x130
	public GameObject m_PrimeSetShareContainer; // 0x138
	public UIButton m_GoposBtn; // 0x140
	public UIWidget m_GoposWidget; // 0x148
	public GameObject m_RelayMartDiscountCodeShareContainer; // 0x150
	public GameObject m_ClanTrendContainer; // 0x158
	private bool m_ShowInClanTrend; // 0x160
	public Transform m_ContentContainer; // 0x168
	public Transform m_ShowProfilePos; // 0x170
	public Transform m_NotShowProfilePos; // 0x178
	public Transform m_ChatMessageContent; // 0x180
	private const uint DEFAULT_HEAD_ID = 277048771;
	private MessageInfo m_Message; // 0x188
	private Vector3 m_LadderIconPos; // 0x190
	private Vector3 m_CadetIconPos; // 0x19C
	private Vector3 m_NameLabelPos; // 0x1A8
	private Vector3 m_PinIconPos; // 0x1B4
	private Vector3 m_PeakTournamentIconPos; // 0x1C0
	private float m_ContentExtraYOffset; // 0x1CC
	private int m_ContentSystemXOffset; // 0x1D0
	private uint m_Gopos; // 0x1D4
	private Coroutine m_SendTimePosCo; // 0x1D8
	private string m_SubGopos; // 0x1E0
	private UISprite m_BannerBG; // 0x1E8
	private Vector3 m_GrandmasterRankScale; // 0x1F0
	private Vector3 m_DefaultRankScale; // 0x1FC

	// Methods

	// RVA: 0x437D924 Offset: 0x437D924 VA: 0x437D924
	public void SetUIData(MessageInfo info) { }

	// RVA: 0x437FBD8 Offset: 0x437FBD8 VA: 0x437FBD8
	private void RefreshNameRowIcons(MessageInfo info, bool needShowProfile) { }

	// RVA: 0x4380478 Offset: 0x4380478 VA: 0x4380478
	private void RefreshLadderAndPeakIcons(MessageInfo info, bool needShowProfile) { }

	// RVA: 0x4380AE4 Offset: 0x4380AE4 VA: 0x4380AE4
	private void SyncNameLabelAutoScrollOrigin() { }

	// RVA: 0x437FD20 Offset: 0x437FD20 VA: 0x437FD20
	private void QueueRefreshSendTimeLabelPos() { }

	[IteratorStateMachine]
	// RVA: 0x4381120 Offset: 0x4381120 VA: 0x4381120
	private IEnumerator RefreshSendTimeLabelPosAfterAutoScrollSettles() { }

	// RVA: 0x43811FC Offset: 0x43811FC VA: 0x43811FC
	private void TryProcessNameLabelAutoScroll() { }

	// RVA: 0x43812F8 Offset: 0x43812F8 VA: 0x43812F8
	private void Awake() { }

	// RVA: 0x43813D4 Offset: 0x43813D4 VA: 0x43813D4
	private void OnEnable() { }

	// RVA: 0x43814C4 Offset: 0x43814C4 VA: 0x43814C4
	private void OnDisable() { }

	// RVA: 0x4380EF4 Offset: 0x4380EF4 VA: 0x4380EF4
	private void RefreshSendTimeLabelPos() { }

	// RVA: 0x438152C Offset: 0x438152C VA: 0x438152C
	private void GetNameVisibleSlotLocalX(Transform timeParent, out float leftX, out float rightX) { }

	// RVA: 0x43802B0 Offset: 0x43802B0 VA: 0x43802B0
	public void UpdatePin(uint pinId) { }

	// RVA: 0x437FDD8 Offset: 0x437FDD8 VA: 0x437FDD8
	public void RefreshAvatarFrame(MessageInfo info) { }

	// RVA: 0x4381704 Offset: 0x4381704 VA: 0x4381704
	private void MakeUpPosition() { }

	// RVA: 0x4381950 Offset: 0x4381950 VA: 0x4381950
	private void MakeUpPositionWithMentoring() { }

	// RVA: 0x4381AA4 Offset: 0x4381AA4 VA: 0x4381AA4
	public void NewBieChatItemResetNameLabelPos() { }

	// RVA: 0x437F794 Offset: 0x437F794 VA: 0x437F794
	private void ResetNameLabelPos() { }

	// RVA: 0x4380BC4 Offset: 0x4380BC4 VA: 0x4380BC4
	private void ShowPeakTournamentIcon(bool isShowPeakTournament, uint csPeakPoints) { }

	// RVA: 0x4380834 Offset: 0x4380834 VA: 0x4380834
	private void ShowCadetIcon(bool isCadet) { }

	// RVA: 0x4381C08 Offset: 0x4381C08 VA: 0x4381C08
	public void SetInClanTrend(bool value) { }

	// RVA: 0x4381C70 Offset: 0x4381C70 VA: 0x4381C70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshSendTimeLabelPosAfterAutoScrollSettles>d__65 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24367
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BaseChatMessageView <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x43811D0 Offset: 0x43811D0 VA: 0x43811D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4381DD8 Offset: 0x4381DD8 VA: 0x4381DD8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4381DDC Offset: 0x4381DDC VA: 0x4381DDC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4381E74 Offset: 0x4381E74 VA: 0x4381E74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4381E7C Offset: 0x4381E7C VA: 0x4381E7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4381EBC Offset: 0x4381EBC VA: 0x4381EBC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
