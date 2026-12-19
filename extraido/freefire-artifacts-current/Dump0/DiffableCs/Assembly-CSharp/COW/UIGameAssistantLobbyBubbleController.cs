// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGameAssistantLobbyBubbleController : UIBaseController // TypeDefIndex: 16756
{

	// Fields
	public Transform m_AvatarTransform; // 0xB0
	public bool IsInPetLobbyPanel; // 0xB8
	private UIModelGameAssistantIntroduction m_ModelGameAssistantIntroduction; // 0xC0
	private UIModelPet m_ModelPet; // 0xC8
	private UIModelRankingTips m_ModelRankingTips; // 0xD0
	private UIGameAssistantLobbyBubbleView m_View; // 0xD8
	private UIGameAssistantLobbyBubbleInGameView m_ViewInGame; // 0xE0
	private GameObject m_NoSpriteVFX; // 0xE8
	private Camera m_Camera; // 0xF0
	private Vector3 m_AvatarPos; // 0xF8
	private Vector3 m_CameraPos; // 0x104
	private float m_CameraRotationY; // 0x110
	private const float AMPLITUDE = 0.2;
	private const float MIN_SCALE_DEGREE = 40;
	private const float DEGREE_OFFSET = 140;
	private static readonly float SCALE_OFFSET; // 0x0
	private const string TODAY_BATTLE_REPORT_BUBBLE_LOC_KEY = "T_54_TSY_NEWHELPER_TIPS";
	private ELobbyAssistDataType m_CurAssistBubbleType; // 0x114
	private ELobbyAssistDataType m_PrevAssistBubbleType; // 0x118
	private ELobbyAssistDataType m_LastRenderedAssistBubbleType; // 0x11C

	// Methods

	// RVA: 0x1F21858 Offset: 0x1F21858 VA: 0x1F21858
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F21970 Offset: 0x1F21970 VA: 0x1F21970 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F22078 Offset: 0x1F22078 VA: 0x1F22078
	private void LateUpdate() { }

	// RVA: 0x1F21C58 Offset: 0x1F21C58 VA: 0x1F21C58
	private void InjectComponentsFromView() { }

	// RVA: 0x1F226F0 Offset: 0x1F226F0 VA: 0x1F226F0
	private void ShowAssistWnd() { }

	// RVA: 0x1F22948 Offset: 0x1F22948 VA: 0x1F22948
	private void OnLobbyEntryClick() { }

	// RVA: 0x1F22F60 Offset: 0x1F22F60 VA: 0x1F22F60
	private void OnLobbyTextBubbleClick() { }

	// RVA: 0x1F230EC Offset: 0x1F230EC VA: 0x1F230EC
	private void OnPetPanelEntryClick() { }

	// RVA: 0x1F22AD4 Offset: 0x1F22AD4 VA: 0x1F22AD4
	private void OnTodayBattleReportBubbleClick() { }

	// RVA: 0x1F23464 Offset: 0x1F23464 VA: 0x1F23464
	public void SetViewData(ELobbyAssistDataType curBubbledata, bool needAdjustBubbleSprite) { }

	// RVA: 0x1F23818 Offset: 0x1F23818 VA: 0x1F23818
	public void RefreshView() { }

	// RVA: 0x1F23AFC Offset: 0x1F23AFC VA: 0x1F23AFC
	private void RefreshBubbleIcon() { }

	// RVA: 0x1F23E10 Offset: 0x1F23E10 VA: 0x1F23E10
	private bool ShouldKeepTodayBattleReportTextBubble() { }

	// RVA: 0x1F23EA8 Offset: 0x1F23EA8 VA: 0x1F23EA8
	private void LogBubbleShow(string style) { }

	// RVA: 0x1F23258 Offset: 0x1F23258 VA: 0x1F23258
	private void LogTodayBattleReportBubbleClick() { }

	// RVA: 0x1F24264 Offset: 0x1F24264 VA: 0x1F24264
	private string GetTodayBattleReportBubbleSourceName(TodayBattleReportBubbleSource source) { }

	// RVA: 0x1F23508 Offset: 0x1F23508 VA: 0x1F23508
	private void SetBubbleSprite(bool needAdjustBubbleSprite) { }

	// RVA: 0x1F2238C Offset: 0x1F2238C VA: 0x1F2238C
	public void UpdateTransform(Func<Vector3> getBubblePos) { }

	// RVA: 0x1F21F74 Offset: 0x1F21F74 VA: 0x1F21F74
	private void InitUIState() { }

	// RVA: 0x1F23948 Offset: 0x1F23948 VA: 0x1F23948
	private void ProcessNoPetVFX() { }

	// RVA: 0x1F24398 Offset: 0x1F24398 VA: 0x1F24398
	private static float CalculateScaleValue(float degree) { }

	// RVA: 0x1F24424 Offset: 0x1F24424 VA: 0x1F24424
	public void PlayNewMessageVFX() { }

	// RVA: 0x1F22E2C Offset: 0x1F22E2C VA: 0x1F22E2C
	public void StopNewMessageVFX() { }

	// RVA: 0x1F2450C Offset: 0x1F2450C VA: 0x1F2450C
	public void PlayEntryVFX() { }

	// RVA: 0x1F245FC Offset: 0x1F245FC VA: 0x1F245FC Slot: 39
	public override void Show() { }

	// RVA: 0x1F24674 Offset: 0x1F24674 VA: 0x1F24674 Slot: 40
	public override void Hide() { }

	// RVA: 0x1F246F4 Offset: 0x1F246F4 VA: 0x1F246F4
	public void ForceHide() { }

	// RVA: 0x1F24938 Offset: 0x1F24938 VA: 0x1F24938 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F249B8 Offset: 0x1F249B8 VA: 0x1F249B8
	public void .ctor() { }

	// RVA: 0x1F24AA4 Offset: 0x1F24AA4 VA: 0x1F24AA4
	private static void .cctor() { }

	// RVA: 0x1F24B40 Offset: 0x1F24B40 VA: 0x1F24B40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F24B48 Offset: 0x1F24B48 VA: 0x1F24B48
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x1F24B50 Offset: 0x1F24B50 VA: 0x1F24B50
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1F24B58 Offset: 0x1F24B58 VA: 0x1F24B58
	public void <>iFixBaseProxy_OnUIClose() { }
}
