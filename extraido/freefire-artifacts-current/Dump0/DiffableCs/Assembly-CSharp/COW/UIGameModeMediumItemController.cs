// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModeMediumItemController : UIGameModeBaseItemController // TypeDefIndex: 20963
{

	// Fields
	private UIGameModeCasualInfoController m_InfoCtrl; // 0x190
	private UIGameModeMediumItemView m_MediumItemView; // 0x198
	private UIGameModeHCRankInfoController m_HPRankCtrl; // 0x1A0
	private bool m_IgnoreHonorChallengeChange; // 0x1A8
	private float m_LastHonorChallengeCheckBtnClickTime; // 0x1AC

	// Methods

	// RVA: 0x3316B90 Offset: 0x3316B90 VA: 0x3316B90 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3316BEC Offset: 0x3316BEC VA: 0x3316BEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3316C98 Offset: 0x3316C98 VA: 0x3316C98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x331707C Offset: 0x331707C VA: 0x331707C Slot: 63
	protected override ResourceID SelectEffectResID() { }

	// RVA: 0x3317138 Offset: 0x3317138 VA: 0x3317138 Slot: 62
	protected override ResourceID ClickEffectResID() { }

	// RVA: 0x33171F4 Offset: 0x33171F4 VA: 0x33171F4 Slot: 70
	protected override void SetMapModeUI(MapModeData mapModeData) { }

	// RVA: 0x3316FC0 Offset: 0x3316FC0 VA: 0x3316FC0
	private void RefreshRoomModeIcon() { }

	// RVA: 0x33177F4 Offset: 0x33177F4 VA: 0x33177F4
	private void RefreshHonorChallengeView(MapModeData mapModeData) { }

	// RVA: 0x3317B08 Offset: 0x3317B08 VA: 0x3317B08
	private bool IsHonorChallengeChecked(MapModeData mapModeData) { }

	// RVA: 0x3317B90 Offset: 0x3317B90 VA: 0x3317B90 Slot: 80
	protected override void OnGroupModeStateChanged() { }

	// RVA: 0x33172E8 Offset: 0x33172E8 VA: 0x33172E8
	private void RefreshHonorChallengeNetworkTexture(MapModeData mapModeData) { }

	// RVA: 0x3317C70 Offset: 0x3317C70 VA: 0x3317C70
	private void OnHonorChallengeChanged() { }

	// RVA: 0x3317EDC Offset: 0x3317EDC VA: 0x3317EDC Slot: 76
	public override void OnModeBtnClick() { }

	// RVA: 0x33181A4 Offset: 0x33181A4 VA: 0x33181A4
	private bool ApplyHonorChallengeSelection() { }

	// RVA: 0x3317A40 Offset: 0x3317A40 VA: 0x3317A40
	private bool IsPresetRoomModeCandidate() { }

	// RVA: 0x331755C Offset: 0x331755C VA: 0x331755C
	private void RefreshSpecialMatchCDN(MapModeData mapModeData) { }

	// RVA: 0x33189F0 Offset: 0x33189F0 VA: 0x33189F0
	private void SetHippoCrisisRankView() { }

	// RVA: 0x3318C18 Offset: 0x3318C18 VA: 0x3318C18 Slot: 61
	public override void SetUIData(uint matchMode, List<MapModeData> dataList, EGameModeUIType gameModeUiType) { }

	// RVA: 0x3319604 Offset: 0x3319604 VA: 0x3319604 Slot: 67
	protected override void SetItemUIData(List<MapModeData> dataList) { }

	// RVA: 0x3319A4C Offset: 0x3319A4C VA: 0x3319A4C Slot: 77
	protected override void OnGameModeVisiableChange(bool data) { }

	// RVA: 0x3319AD8 Offset: 0x3319AD8 VA: 0x3319AD8 Slot: 73
	protected override bool IsTopRightTakenByInfoCtrl() { }

	// RVA: 0x3319BB0 Offset: 0x3319BB0 VA: 0x3319BB0 Slot: 72
	protected override void SetInfoCtrlHelperBtnActive(bool active) { }

	// RVA: 0x3319CA4 Offset: 0x3319CA4 VA: 0x3319CA4 Slot: 69
	protected override void OnDownLoadStateChange(bool flag) { }

	// RVA: 0x3319D98 Offset: 0x3319D98 VA: 0x3319D98 Slot: 79
	protected override void OnRoomCreateRuleUpdated() { }

	// RVA: 0x3319DF8 Offset: 0x3319DF8 VA: 0x3319DF8
	private void OnShowCSGuide(int csGuideItemIndex) { }

	// RVA: 0x3319860 Offset: 0x3319860 VA: 0x3319860
	public int GetPanelOverLiveEffects() { }

	// RVA: 0x3319F20 Offset: 0x3319F20 VA: 0x3319F20 Slot: 82
	protected override bool CheckBanMatchState(ref long punishUntil) { }

	// RVA: 0x331A014 Offset: 0x331A014 VA: 0x331A014
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x331A094 Offset: 0x331A094 VA: 0x331A094
	private void <RefreshSpecialMatchCDN>b__20_0() { }

	// RVA: 0x331A100 Offset: 0x331A100 VA: 0x331A100
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x331A17C Offset: 0x331A17C VA: 0x331A17C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x331A180 Offset: 0x331A180 VA: 0x331A180
	public ResourceID <>iFixBaseProxy_SelectEffectResID() { }

	// RVA: 0x331A184 Offset: 0x331A184 VA: 0x331A184
	public ResourceID <>iFixBaseProxy_ClickEffectResID() { }

	// RVA: 0x331A188 Offset: 0x331A188 VA: 0x331A188
	public void <>iFixBaseProxy_SetMapModeUI(MapModeData P0) { }

	// RVA: 0x331A18C Offset: 0x331A18C VA: 0x331A18C
	public void <>iFixBaseProxy_OnGroupModeStateChanged() { }

	// RVA: 0x331A244 Offset: 0x331A244 VA: 0x331A244
	public void <>iFixBaseProxy_OnModeBtnClick() { }

	// RVA: 0x331A248 Offset: 0x331A248 VA: 0x331A248
	public void <>iFixBaseProxy_SetUIData(uint P0, List<MapModeData> P1, EGameModeUIType P2) { }

	// RVA: 0x331A24C Offset: 0x331A24C VA: 0x331A24C
	public void <>iFixBaseProxy_SetItemUIData(List<MapModeData> P0) { }

	// RVA: 0x331A2B0 Offset: 0x331A2B0 VA: 0x331A2B0
	public void <>iFixBaseProxy_OnGameModeVisiableChange(bool P0) { }

	// RVA: 0x331A2B4 Offset: 0x331A2B4 VA: 0x331A2B4
	public bool <>iFixBaseProxy_IsTopRightTakenByInfoCtrl() { }

	// RVA: 0x331A310 Offset: 0x331A310 VA: 0x331A310
	public void <>iFixBaseProxy_SetInfoCtrlHelperBtnActive(bool P0) { }

	// RVA: 0x331A3D8 Offset: 0x331A3D8 VA: 0x331A3D8
	public void <>iFixBaseProxy_OnDownLoadStateChange(bool P0) { }

	// RVA: 0x331A4A0 Offset: 0x331A4A0 VA: 0x331A4A0
	public void <>iFixBaseProxy_OnRoomCreateRuleUpdated() { }

	// RVA: 0x331A558 Offset: 0x331A558 VA: 0x331A558
	public bool <>iFixBaseProxy_CheckBanMatchState(ref long P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20962
{

	// Fields
	public static readonly UIGameModeMediumItemController.<>c <>9; // 0x0
	public static Func<MapModeData, bool> <>9__18_0; // 0x8
	public static Func<MapModeData, uint> <>9__18_1; // 0x10
	public static Action <>9__18_2; // 0x18

	// Methods

	// RVA: 0x331A5BC Offset: 0x331A5BC VA: 0x331A5BC
	private static void .cctor() { }

	// RVA: 0x331A620 Offset: 0x331A620 VA: 0x331A620
	public void .ctor() { }

	// RVA: 0x331A628 Offset: 0x331A628 VA: 0x331A628
	internal bool <ApplyHonorChallengeSelection>b__18_0(MapModeData mapData) { }

	// RVA: 0x331A634 Offset: 0x331A634 VA: 0x331A634
	internal uint <ApplyHonorChallengeSelection>b__18_1(MapModeData mapData) { }

	// RVA: 0x331A64C Offset: 0x331A64C VA: 0x331A64C
	internal void <ApplyHonorChallengeSelection>b__18_2() { }
}
