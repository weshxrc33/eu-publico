// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarChampionshipInfoController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 20109
{

	// Fields
	private const string FAST_MSG_TEAMLEADER_CHOOSE_CLANWAR_KEY = "T_42_ZZ_CHANGEMODE";
	private UIClanWarChampionshipInfoView m_View; // 0xB0
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0xB8
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xC0
	private UIModelClan m_ModelClan; // 0xC8
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xD0
	private ClanWarChampionshipStage m_Stage; // 0xD8
	private UIStandardCarouselController m_CarouselController; // 0xE0
	private UIClanWarChampionshipMathPoolController m_MathPoolController; // 0xE8
	private const int ITEMWIDTH = 120;
	private const int ITEMHEIGHT = 150;
	private const int GRIDDOTWIDTH = 25;
	private const int GRIDDOTHEIGHT = 6;
	private const int DOTWIDTH = 22;
	private const int DOTHEIGHT = 6;
	private const string LOBBY_BANNER_DOT_ENABLE_SPRITE_NAME = "FF_UI_Lobby_BannerTab01";
	private const string LOBBY_BANNER_DOT_DISABLE_SPRITE_NAME = "FF_UI_Lobby_BannerTab02";
	private const uint COLOR_GRAY = 285178997;
	private const uint COLOR_WHITE = 524310066;
	private Color m_WhiteColor; // 0xF0
	private Color m_GrayColor; // 0x100
	private UIClanWarV2LeaderBoardMiniController m_MiniLeaderBoardControllerInQualifier; // 0x110
	private UIClanWarV2LeaderBoardMiniController m_MiniLeaderBoardControllerInEliminator; // 0x118
	private string m_Region; // 0x120
	private bool m_InitLeaderBoard; // 0x128

	// Methods

	// RVA: 0x2F39E08 Offset: 0x2F39E08 VA: 0x2F39E08
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F39EB4 Offset: 0x2F39EB4 VA: 0x2F39EB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F3A588 Offset: 0x2F3A588 VA: 0x2F3A588
	public void RefreshView() { }

	// RVA: 0x2F3ADC0 Offset: 0x2F3ADC0 VA: 0x2F3ADC0
	private void RefreshAward() { }

	// RVA: 0x2F3C198 Offset: 0x2F3C198 VA: 0x2F3C198
	private void RefreshQualifierWarmUp() { }

	// RVA: 0x2F3C4C0 Offset: 0x2F3C4C0 VA: 0x2F3C4C0
	private void RefreshQualifierMatch() { }

	// RVA: 0x2F3DD54 Offset: 0x2F3DD54 VA: 0x2F3DD54
	private void RefreshQulifierBtn() { }

	// RVA: 0x2F3CB1C Offset: 0x2F3CB1C VA: 0x2F3CB1C
	private void RefreshQualifierSettlement() { }

	// RVA: 0x2F3CECC Offset: 0x2F3CECC VA: 0x2F3CECC
	private void RefreshEliminatorWarmUp() { }

	// RVA: 0x2F3D184 Offset: 0x2F3D184 VA: 0x2F3D184
	private void RefreshEliminatorMatch() { }

	// RVA: 0x2F3DF04 Offset: 0x2F3DF04 VA: 0x2F3DF04
	private uint GetTargetRankClanScore(int rank) { }

	// RVA: 0x2F3DA04 Offset: 0x2F3DA04 VA: 0x2F3DA04
	private void RefreshEliminatorSettlement() { }

	// RVA: 0x2F3B560 Offset: 0x2F3B560 VA: 0x2F3B560
	private void RefreshOutInQualifier() { }

	// RVA: 0x2F3B870 Offset: 0x2F3B870 VA: 0x2F3B870
	private void RefreshOutInEliminator() { }

	// RVA: 0x2F3BC44 Offset: 0x2F3BC44 VA: 0x2F3BC44
	private void RefreshEliminatorFinish() { }

	[IteratorStateMachine]
	// RVA: 0x2F3E1A4 Offset: 0x2F3E1A4 VA: 0x2F3E1A4
	private IEnumerator SelectRankTabDefaultCoroutine() { }

	// RVA: 0x2F3BE68 Offset: 0x2F3BE68 VA: 0x2F3BE68
	private void RefreshEliminatorBtnTable() { }

	// RVA: 0x2F3E280 Offset: 0x2F3E280 VA: 0x2F3E280
	private void OnRuleBtnInQualifierWarmUpClick() { }

	// RVA: 0x2F3E4CC Offset: 0x2F3E4CC VA: 0x2F3E4CC
	private void OnRuleBtnInQualifierMatchClick() { }

	// RVA: 0x2F3E718 Offset: 0x2F3E718 VA: 0x2F3E718
	private void OnRuleBtnInEliminatorClick() { }

	// RVA: 0x2F3E964 Offset: 0x2F3E964 VA: 0x2F3E964
	private void OnOutTipBtnClick() { }

	// RVA: 0x2F3EBB0 Offset: 0x2F3EBB0 VA: 0x2F3EBB0
	private void OnQualifierBtnClick() { }

	// RVA: 0x2F3ECBC Offset: 0x2F3ECBC VA: 0x2F3ECBC
	private void CheckAndPlayClanWar() { }

	// RVA: 0x2F3F234 Offset: 0x2F3F234 VA: 0x2F3F234
	private void SendLobbyClanWarMsg() { }

	// RVA: 0x2F3EF84 Offset: 0x2F3EF84 VA: 0x2F3EF84
	private void ChooseClanWarMode() { }

	// RVA: 0x2F3F3E0 Offset: 0x2F3F3E0 VA: 0x2F3F3E0
	private void OnMatchPoolBtnClick() { }

	// RVA: 0x2F3F644 Offset: 0x2F3F644 VA: 0x2F3F644
	private void OnEquipBtnClick() { }

	// RVA: 0x2F3F7C8 Offset: 0x2F3F7C8 VA: 0x2F3F7C8
	private void OnEliminatorBattleBtnClick() { }

	// RVA: 0x2F3F8D4 Offset: 0x2F3F8D4 VA: 0x2F3F8D4
	private void CheckAndPlayClanWarChampionship() { }

	// RVA: 0x2F3FB9C Offset: 0x2F3FB9C VA: 0x2F3FB9C
	private void ChooseClanWarChampionshipMode() { }

	// RVA: 0x2F3FDB4 Offset: 0x2F3FDB4 VA: 0x2F3FDB4
	private void OnRankTabClick() { }

	// RVA: 0x2F40294 Offset: 0x2F40294 VA: 0x2F40294
	private void OnResultTabClick() { }

	// RVA: 0x2F40360 Offset: 0x2F40360 VA: 0x2F40360
	public void ShowClanBriefBox(ClanInfo info) { }

	// RVA: 0x2F4052C Offset: 0x2F4052C VA: 0x2F4052C Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2F4060C Offset: 0x2F4060C VA: 0x2F4060C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2F4067C Offset: 0x2F4067C VA: 0x2F4067C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F406E0 Offset: 0x2F406E0 VA: 0x2F406E0 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F40838 Offset: 0x2F40838 VA: 0x2F40838 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F40924 Offset: 0x2F40924 VA: 0x2F40924
	public void .ctor() { }

	// RVA: 0x2F409CC Offset: 0x2F409CC VA: 0x2F409CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F409D4 Offset: 0x2F409D4 VA: 0x2F409D4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20107
{

	// Fields
	public static readonly UIClanWarChampionshipInfoController.<>c <>9; // 0x0
	public static Comparison<LeaderBoardInfo> <>9__35_0; // 0x8

	// Methods

	// RVA: 0x2F409DC Offset: 0x2F409DC VA: 0x2F409DC
	private static void .cctor() { }

	// RVA: 0x2F40A40 Offset: 0x2F40A40 VA: 0x2F40A40
	public void .ctor() { }

	// RVA: 0x2F40A48 Offset: 0x2F40A48 VA: 0x2F40A48
	internal int <GetTargetRankClanScore>b__35_0(LeaderBoardInfo x, LeaderBoardInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SelectRankTabDefaultCoroutine>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20108
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIClanWarChampionshipInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2F3E254 Offset: 0x2F3E254 VA: 0x2F3E254
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2F40A74 Offset: 0x2F40A74 VA: 0x2F40A74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2F40A78 Offset: 0x2F40A78 VA: 0x2F40A78 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2F40B54 Offset: 0x2F40B54 VA: 0x2F40B54 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2F40B5C Offset: 0x2F40B5C VA: 0x2F40B5C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2F40B9C Offset: 0x2F40B9C VA: 0x2F40B9C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
