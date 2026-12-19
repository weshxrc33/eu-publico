// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileFightDataItemController : UIBaseController // TypeDefIndex: 23115
{

	// Fields
	private UIProfileFightDataItemView m_View; // 0xB0
	private Vector3[] m_5DMapMeshVetex; // 0xB8
	private float[] m_NormalizedValue; // 0xC0
	private float[] m_OriginalValue; // 0xC8
	private List<GameObject> VFXObjectList; // 0xD0
	private List<UILabel> VfxLabelList; // 0xD8
	private List<GameObject> VFXObjectList2; // 0xE0
	private List<GameObject> VFXObjectList3; // 0xE8
	private List<Transform> VFXTransformList; // 0xF0
	private const int m_5DMapLength = 72;
	private Vector3[] m_3DMapMeshVetex; // 0xF8
	private float[] m_3DNormalizedValue; // 0x100
	private float[] m_3DOriginalValue; // 0x108
	private List<GameObject> CSVFXObjectList; // 0x110
	private List<GameObject> CSVFXObjectList2; // 0x118
	private List<GameObject> CSVFXObjectList3; // 0x120
	private List<Transform> CSVFXTransformList; // 0x128
	private const int m_3DMapLength = 59;
	private static Vector3 m_MapCenterOffset; // 0x0
	private bool m_CanStartDraw5DMap; // 0x130
	private bool m_CanStartDraw3Dmap; // 0x131
	private uint m_type; // 0x134
	private EModeType m_ModeType; // 0x138
	private uint m_CurrentFightMode; // 0x13C
	private bool m_DetailDataPanelOpen; // 0x140
	private uint m_DisbleCall; // 0x144
	private uint m_DelayCallID; // 0x148
	private uint m_DelayArrowId; // 0x14C
	private ProfileDataPunishSwitchConfig m_ProfileDataPunishConfig; // 0x150
	private UIProfileMiniRankInfoController m_MiniRankInfoCtrl; // 0x158
	private List<GameObject> m_ShowInfoList; // 0x160

	// Methods

	// RVA: 0x3E0A0BC Offset: 0x3E0A0BC VA: 0x3E0A0BC
	public void SetProfileDataMasked(bool masked) { }

	// RVA: 0x3E0A138 Offset: 0x3E0A138 VA: 0x3E0A138
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E0A1E4 Offset: 0x3E0A1E4 VA: 0x3E0A1E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E0CA94 Offset: 0x3E0CA94 VA: 0x3E0CA94
	public void InitVfxList2Label() { }

	// RVA: 0x3E0CAF0 Offset: 0x3E0CAF0 VA: 0x3E0CAF0
	private void InitVfxState() { }

	// RVA: 0x3E0CC60 Offset: 0x3E0CC60 VA: 0x3E0CC60
	private void InitCsVfxState() { }

	// RVA: 0x3E0CDD0 Offset: 0x3E0CDD0 VA: 0x3E0CDD0
	private void CommonCallback() { }

	// RVA: 0x3E0D224 Offset: 0x3E0D224 VA: 0x3E0D224
	public void PlayCommonVfx() { }

	// RVA: 0x3E0D280 Offset: 0x3E0D280 VA: 0x3E0D280
	private void CSCallback() { }

	// RVA: 0x3E0D6D4 Offset: 0x3E0D6D4 VA: 0x3E0D6D4
	public void PlayCsVfx() { }

	// RVA: 0x3E0D730 Offset: 0x3E0D730 VA: 0x3E0D730 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E0DA88 Offset: 0x3E0DA88 VA: 0x3E0DA88
	private void OnDisableBtn() { }

	// RVA: 0x3E0DC98 Offset: 0x3E0DC98 VA: 0x3E0DC98
	private void OnCSRankRatingTipClick() { }

	// RVA: 0x3E0DE5C Offset: 0x3E0DE5C VA: 0x3E0DE5C
	private void OnRankRatingTipClick() { }

	// RVA: 0x3E0DF94 Offset: 0x3E0DF94 VA: 0x3E0DF94
	private void OnDetailBtnClick() { }

	// RVA: 0x3E0F158 Offset: 0x3E0F158 VA: 0x3E0F158
	public void SetModeType(EModeType modeType) { }

	[IDTag(0)]
	// RVA: 0x3E0E4E4 Offset: 0x3E0E4E4 VA: 0x3E0E4E4
	public void RefreshOneItemShowUI(uint type) { }

	[IteratorStateMachine]
	// RVA: 0x3E0F424 Offset: 0x3E0F424 VA: 0x3E0F424
	private IEnumerator StartPlayAnim() { }

	// RVA: 0x3E0F500 Offset: 0x3E0F500 VA: 0x3E0F500
	private void OnDisable() { }

	// RVA: 0x3E0F280 Offset: 0x3E0F280 VA: 0x3E0F280
	private void RefreshTopLabel(int num) { }

	// RVA: 0x3E0F55C Offset: 0x3E0F55C VA: 0x3E0F55C
	public void HideDetailPanel() { }

	// RVA: 0x3E0F5D0 Offset: 0x3E0F5D0 VA: 0x3E0F5D0
	public void ShowDetailPanel() { }

	// RVA: 0x3E0E398 Offset: 0x3E0E398 VA: 0x3E0E398
	public void RefreshProfileFightDataItemUI(uint type, PersonalRecordData data) { }

	// RVA: 0x3E0FFC8 Offset: 0x3E0FFC8 VA: 0x3E0FFC8
	public void SetCommonModeUI() { }

	// RVA: 0x3E10058 Offset: 0x3E10058 VA: 0x3E10058
	public void DisableVFx() { }

	// RVA: 0x3E101B0 Offset: 0x3E101B0 VA: 0x3E101B0
	public void RefreshVfxState() { }

	// RVA: 0x3E104FC Offset: 0x3E104FC VA: 0x3E104FC
	private void Show5DimensionalMap(float[] fieldDatas, string[] fieldNames) { }

	// RVA: 0x3E0F644 Offset: 0x3E0F644 VA: 0x3E0F644
	private void ShowProfileFightDataItemUI(PersonalRecordData data, uint type) { }

	// RVA: 0x3E10FFC Offset: 0x3E10FFC VA: 0x3E10FFC
	private void RefreshRating(double rating, uint medalGoldNumber, uint medalSilverNumber) { }

	// RVA: 0x3E10E00 Offset: 0x3E10E00 VA: 0x3E10E00
	private Vector3 SetVertexPos(int index, float normalizedValue) { }

	// RVA: 0x3E11228 Offset: 0x3E11228 VA: 0x3E11228
	private Vector3 SetCSVertexPos(int index, float normalizedValue) { }

	// RVA: 0x3E11424 Offset: 0x3E11424 VA: 0x3E11424
	public void RefreshPeriodicRankingData(CSPlayerPeriodicRankingInfoRes info) { }

	// RVA: 0x3E11F70 Offset: 0x3E11F70 VA: 0x3E11F70
	public void RefreshCSRankingData(CSLadderSeasonStatsInfo info) { }

	// RVA: 0x3E13010 Offset: 0x3E13010 VA: 0x3E13010
	public void RefreshCSPeakTournamentData(PlayerCSPeakSeasonStats info) { }

	// RVA: 0x3E128A0 Offset: 0x3E128A0 VA: 0x3E128A0
	private void Set3DVertexData(float csleader, float cssupport, float cskill, float csdamage, float csparticipation) { }

	// RVA: 0x3E138C0 Offset: 0x3E138C0 VA: 0x3E138C0
	private void DrawFiveDMap() { }

	// RVA: 0x3E13E44 Offset: 0x3E13E44 VA: 0x3E13E44
	private void DrawThreeDMap() { }

	// RVA: 0x3E13B28 Offset: 0x3E13B28 VA: 0x3E13B28
	private void DrawLine(UISprite linesp, Vector3 startpos, Vector3 endpos) { }

	// RVA: 0x3E140CC Offset: 0x3E140CC VA: 0x3E140CC
	public void SetCurrentMode(uint mode) { }

	// RVA: 0x3E14134 Offset: 0x3E14134 VA: 0x3E14134
	private void LateUpdate() { }

	// RVA: 0x3E0E294 Offset: 0x3E0E294 VA: 0x3E0E294
	private void PlayAnim(bool Forward) { }

	// RVA: 0x3E141D8 Offset: 0x3E141D8 VA: 0x3E141D8
	public void ResetArrowState() { }

	// RVA: 0x3E14368 Offset: 0x3E14368 VA: 0x3E14368
	public void ResetState() { }

	[IDTag(1)]
	// RVA: 0x3E1443C Offset: 0x3E1443C VA: 0x3E1443C
	public void RefreshOneItemShowUI() { }

	// RVA: 0x3E144A0 Offset: 0x3E144A0 VA: 0x3E144A0
	public void .ctor() { }

	// RVA: 0x3E146F8 Offset: 0x3E146F8 VA: 0x3E146F8
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3E14748 Offset: 0x3E14748 VA: 0x3E14748
	private void <OnDisableBtn>b__42_0() { }

	[CompilerGenerated]
	// RVA: 0x3E1482C Offset: 0x3E1482C VA: 0x3E1482C
	private void <ResetArrowState>b__72_0() { }

	// RVA: 0x3E14864 Offset: 0x3E14864 VA: 0x3E14864
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E1486C Offset: 0x3E1486C VA: 0x3E1486C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartPlayAnim>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23114
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIProfileFightDataItemController <>4__this; // 0x20
	private List<GameObject> <m_currgameobj>5__2; // 0x28
	private int <i>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3E0F4D4 Offset: 0x3E0F4D4 VA: 0x3E0F4D4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3E14874 Offset: 0x3E14874 VA: 0x3E14874 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3E14878 Offset: 0x3E14878 VA: 0x3E14878 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3E14C1C Offset: 0x3E14C1C VA: 0x3E14C1C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3E14C24 Offset: 0x3E14C24 VA: 0x3E14C24 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3E14C64 Offset: 0x3E14C64 VA: 0x3E14C64 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
