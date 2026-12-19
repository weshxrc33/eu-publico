// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPresetAgentController : UIBaseController // TypeDefIndex: 18253
{

	// Fields
	private UIPresetAgentView m_View; // 0xB0
	private EPresetAgentScene m_Scene; // 0xB8
	private UIPresetAgentBubbleController m_BubbleCtrl; // 0xC0
	private UIPresetAgentFastMessagePanelController m_WindowCtrl; // 0xC8
	private bool m_IsBubbleShow; // 0xD0
	private bool m_IsWindowShow; // 0xD1
	private UIClickMask m_ClickMask; // 0xD8
	private Camera m_Camera; // 0xE0
	private LineRenderer m_Render; // 0xE8
	private Vector3[] m_PosList; // 0xF0
	private UIPresetAgentController.AgentState m_AgentState; // 0xF8
	private bool m_CanDrag; // 0xFC
	private float m_CurDragCD; // 0x100
	private float m_TotalDragCD; // 0x104
	private bool m_IsPressed; // 0x108
	private bool m_GlobalTouchEnd; // 0x109
	private Vector3 m_PositionDragEnd; // 0x10C
	private EPresetDragInteractableItemType m_CurHoverItemType; // 0x118
	private bool m_IsHoverScrollRegion; // 0x11C
	private object m_CurHoverItemData; // 0x120
	private PresetAgentPinMarkReceiver m_CurHoverItemPinMarkReceiver; // 0x128

	// Methods

	// RVA: 0x26CA3B4 Offset: 0x26CA3B4 VA: 0x26CA3B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x26CA468 Offset: 0x26CA468 VA: 0x26CA468 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26CAB44 Offset: 0x26CAB44 VA: 0x26CAB44 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x26CACB0 Offset: 0x26CACB0 VA: 0x26CACB0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x26CAD50 Offset: 0x26CAD50 VA: 0x26CAD50
	private void Update() { }

	// RVA: 0x26CB250 Offset: 0x26CB250 VA: 0x26CB250
	public void SetViewData(EPresetAgentScene scene) { }

	// RVA: 0x26CB2B8 Offset: 0x26CB2B8 VA: 0x26CB2B8
	public void ShowAgentDefaultQuestion(uint defaultQuestionId) { }

	// RVA: 0x26CB6A4 Offset: 0x26CB6A4 VA: 0x26CB6A4
	public void OnPresetAgentChangeDepth(int depth) { }

	// RVA: 0x26C9AC0 Offset: 0x26C9AC0 VA: 0x26C9AC0
	public void RefreshBubbleDragCD() { }

	// RVA: 0x26CA60C Offset: 0x26CA60C VA: 0x26CA60C
	private void InitEvent() { }

	// RVA: 0x26CA888 Offset: 0x26CA888 VA: 0x26CA888
	private void InitLineRender() { }

	// RVA: 0x26CB7B0 Offset: 0x26CB7B0 VA: 0x26CB7B0
	private void OnButtonClick() { }

	// RVA: 0x26CABC8 Offset: 0x26CABC8 VA: 0x26CABC8
	private void ResetView() { }

	// RVA: 0x26CBED4 Offset: 0x26CBED4 VA: 0x26CBED4
	private void ShowAgentBubble(string text, uint recommendId, uint avatarId, List<uint> fastChatIds, float freezeTime = 0, bool loop = false) { }

	// RVA: 0x26C9B28 Offset: 0x26C9B28 VA: 0x26C9B28
	public void HideAgentBubble() { }

	// RVA: 0x26CBA68 Offset: 0x26CBA68 VA: 0x26CBA68
	private void ShowAgentWindow() { }

	// RVA: 0x26CB940 Offset: 0x26CB940 VA: 0x26CB940
	private void HideAgentWindow() { }

	// RVA: 0x26CC1A0 Offset: 0x26CC1A0 VA: 0x26CC1A0
	private void RefreshWindowClickMask() { }

	// RVA: 0x26CC434 Offset: 0x26CC434 VA: 0x26CC434
	private void OnDragStart(GameObject go) { }

	// RVA: 0x26CC734 Offset: 0x26CC734 VA: 0x26CC734
	private void OnDragEnd(GameObject go) { }

	// RVA: 0x26CBC58 Offset: 0x26CBC58 VA: 0x26CBC58
	private void StopDrag() { }

	// RVA: 0x26CADB0 Offset: 0x26CADB0 VA: 0x26CADB0
	private void UpdateDrag() { }

	// RVA: 0x26CCD08 Offset: 0x26CCD08 VA: 0x26CCD08
	private void UpdateScrollRegion() { }

	// RVA: 0x26CC884 Offset: 0x26CC884 VA: 0x26CC884
	private bool IsHoverSelf() { }

	// RVA: 0x26CCF10 Offset: 0x26CCF10 VA: 0x26CCF10
	private void GetHoverItemTypeAndData(out EPresetDragInteractableItemType hoverItemType, out object hoverItemData, bool excludeScrollRegions = false) { }

	// RVA: 0x26CCA24 Offset: 0x26CCA24 VA: 0x26CCA24
	private void TryRequestMarkItem(Vector3 screenPos) { }

	// RVA: 0x26CC6C8 Offset: 0x26CC6C8 VA: 0x26CC6C8
	private bool CheckTouchValid() { }

	// RVA: 0x26CAA80 Offset: 0x26CAA80 VA: 0x26CAA80
	private void UpdateAgentIconState(UIPresetAgentController.AgentState state) { }

	// RVA: 0x26CD0F4 Offset: 0x26CD0F4 VA: 0x26CD0F4
	private PresetAgentPinMarkReceiver GetReceiverAtPosition(Vector3 screenPos, PresetAgentPinMarkReceiver excludeReceiver, bool nonScrollOnly = false) { }

	// RVA: 0x26CD514 Offset: 0x26CD514 VA: 0x26CD514
	private PresetAgentPinMarkReceiver GetPresetAgentPinMarkReceiver(Vector3 screenPos) { }

	// RVA: 0x26CCC5C Offset: 0x26CCC5C VA: 0x26CCC5C
	private PresetAgentPinMarkReceiver GetNextHighestPriorityNonScrollReceiver(Vector3 screenPos, PresetAgentPinMarkReceiver excludeReceiver) { }

	// RVA: 0x26CD5B8 Offset: 0x26CD5B8 VA: 0x26CD5B8
	private void OnPinMark(PresetAgentPinMarkContext ctx) { }

	// RVA: 0x26CD83C Offset: 0x26CD83C VA: 0x26CD83C
	private void OnFastMessageClick(uint subType) { }

	// RVA: 0x26CDD28 Offset: 0x26CDD28 VA: 0x26CDD28
	private PresetAgentPrompt GetPlayerRecommendation(uint subType, bool isLowLevel, bool forceRandom = false) { }

	// RVA: 0x26CE160 Offset: 0x26CE160 VA: 0x26CE160
	private uint GetRandomRecType() { }

	// RVA: 0x26CE1DC Offset: 0x26CE1DC VA: 0x26CE1DC
	private OccupationInfo GetHighestOccupationFromSeasons(OccupationDetailInfo brInfo, OccupationDetailInfo csInfo) { }

	// RVA: 0x26CD6FC Offset: 0x26CD6FC VA: 0x26CD6FC
	private bool IsPinMarkValid(EPresetDragInteractableItemType itemType) { }

	// RVA: 0x26CD768 Offset: 0x26CD768 VA: 0x26CD768
	private void ProcessPinMarkData(EPresetDragInteractableItemType itemType, uint avatarId) { }

	// RVA: 0x26CDF70 Offset: 0x26CDF70 VA: 0x26CDF70
	private void PlayRecommendation(PresetAgentPrompt data) { }

	// RVA: 0x26CB584 Offset: 0x26CB584 VA: 0x26CB584
	private void PlayAudioFile(string url, uint id, Action<bool, uint, AudioClip> onDownloadCallback, AudioType audioType) { }

	// RVA: 0x26CB494 Offset: 0x26CB494 VA: 0x26CB494
	private void ShowAgentBubbleLoading(EPresetAgentScene scene) { }

	// RVA: 0x26CBFB4 Offset: 0x26CBFB4 VA: 0x26CBFB4
	private void TryCreateAgentBubble() { }

	// RVA: 0x26CE4D4 Offset: 0x26CE4D4 VA: 0x26CE4D4
	private void AudioCDNDownloadCallback(bool success, uint id, AudioClip clip, PresetAgentPrompt data) { }

	// RVA: 0x26CE7DC Offset: 0x26CE7DC VA: 0x26CE7DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x26CE8DC Offset: 0x26CE8DC VA: 0x26CE8DC
	private void <RefreshWindowClickMask>b__29_0() { }

	// RVA: 0x26CE8E4 Offset: 0x26CE8E4 VA: 0x26CE8E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26CE8EC Offset: 0x26CE8EC VA: 0x26CE8EC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x26CE8F4 Offset: 0x26CE8F4 VA: 0x26CE8F4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum AgentState // TypeDefIndex: 18250
{

	// Fields
	public int value__; // 0x0
	public const UIPresetAgentController.AgentState Normal = 0;
	public const UIPresetAgentController.AgentState Cancel = 1;
	public const UIPresetAgentController.AgentState CancelActive = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 18251
{

	// Fields
	public UIPresetAgentController <>4__this; // 0x10
	public PresetAgentPrompt data; // 0x18

	// Methods

	// RVA: 0x26CB48C Offset: 0x26CB48C VA: 0x26CB48C
	public void .ctor() { }

	// RVA: 0x26CE8FC Offset: 0x26CE8FC VA: 0x26CE8FC
	internal void <ShowAgentDefaultQuestion>b__0(bool success, uint id, AudioClip clip) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 18252
{

	// Fields
	public UIPresetAgentController <>4__this; // 0x10
	public PresetAgentPrompt data; // 0x18

	// Methods

	// RVA: 0x26CE4CC Offset: 0x26CE4CC VA: 0x26CE4CC
	public void .ctor() { }

	// RVA: 0x26CEA24 Offset: 0x26CEA24 VA: 0x26CEA24
	internal void <PlayRecommendation>b__0(bool success, uint id, AudioClip clip) { }
}
