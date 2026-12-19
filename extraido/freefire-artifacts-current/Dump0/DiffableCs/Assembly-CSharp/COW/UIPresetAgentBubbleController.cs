// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPresetAgentBubbleController : UIBaseController // TypeDefIndex: 18246
{

	// Fields
	private UIPresetAgentBubbleView m_View; // 0xB0
	private uint m_FreezeDelayCall; // 0xB8
	private uint m_RecommendId; // 0xBC
	private bool m_IsTypeWriter; // 0xC0
	private const int LABEL_MARGIN = 24;
	private const int LABEL_MARGIN_OFFSET = 16;
	private const int MESSAGE_HEIGHT = 51;
	private const int MESSAGE_WIDTH = 266;
	private const string LOADING_BUBBLE_TEXT = "......";
	private bool m_IsLoop; // 0xC1
	private string m_OriginalText; // 0xC8
	private uint m_TypeWriterDelayCall; // 0xD0
	private float m_LoopDelay; // 0xD4
	private EPresetAgentScene m_Scene; // 0xD8
	private List<uint> m_FastChatIds; // 0xE0
	private uint m_AvatarId; // 0xE8
	private List<UIPresetAgentBubbleMessageItemController> m_FastMessageItemControllers; // 0xF0

	// Methods

	// RVA: 0x26C79DC Offset: 0x26C79DC VA: 0x26C79DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x26C7A90 Offset: 0x26C7A90 VA: 0x26C7A90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26C7CC4 Offset: 0x26C7CC4 VA: 0x26C7CC4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x26C7ED8 Offset: 0x26C7ED8 VA: 0x26C7ED8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x26C7F4C Offset: 0x26C7F4C VA: 0x26C7F4C
	private void Update() { }

	// RVA: 0x26C824C Offset: 0x26C824C VA: 0x26C824C
	public void SetViewData(string text, EPresetAgentScene scene, uint recommendId, uint avatarId, List<uint> fastChatIds, float freezeTime = 0, bool loop = false, float loopDelay = 0.5) { }

	// RVA: 0x26C88AC Offset: 0x26C88AC VA: 0x26C88AC
	public void RefreshReFastChatData(uint recommendId, uint fastMessageId, uint avatarId, List<uint> fastChatIds, EPresetAgentScene scene) { }

	// RVA: 0x26C8BF0 Offset: 0x26C8BF0 VA: 0x26C8BF0
	public void PlayAudioFile(string url, uint id, Action<bool, uint, AudioClip> onDownloadCallback, AudioType audioType) { }

	// RVA: 0x26C8AF8 Offset: 0x26C8AF8 VA: 0x26C8AF8
	public void ShowAgentBubbleLoading(EPresetAgentScene scene) { }

	// RVA: 0x26C8CA4 Offset: 0x26C8CA4 VA: 0x26C8CA4
	public void SetDepth(int depth) { }

	// RVA: 0x26C85DC Offset: 0x26C85DC VA: 0x26C85DC
	private void InitView() { }

	// RVA: 0x26C8D20 Offset: 0x26C8D20 VA: 0x26C8D20
	private void CheckShowRecommend() { }

	// RVA: 0x26C87C4 Offset: 0x26C87C4 VA: 0x26C87C4
	private void RefreshBubbleArrow(EPresetAgentScene scene) { }

	// RVA: 0x26C7FCC Offset: 0x26C7FCC VA: 0x26C7FCC
	private void UpdateBubbleView(bool isShowRecommend, bool isShowFastMessage) { }

	// RVA: 0x26C8F38 Offset: 0x26C8F38 VA: 0x26C8F38
	private void RefreshFastMessage() { }

	// RVA: 0x26C7D60 Offset: 0x26C7D60 VA: 0x26C7D60
	private void ClearFreezeDelayCall() { }

	// RVA: 0x26C950C Offset: 0x26C950C VA: 0x26C950C
	private void StartNextLoop() { }

	// RVA: 0x26C7E1C Offset: 0x26C7E1C VA: 0x26C7E1C
	private void ClearTypeWriterDelayCall() { }

	// RVA: 0x26C95E8 Offset: 0x26C95E8 VA: 0x26C95E8
	private void OnGotoRecommendClick() { }

	// RVA: 0x26C97D0 Offset: 0x26C97D0 VA: 0x26C97D0
	private void FastChatAudioCDNDownloadCallback(bool success, uint id, AudioClip clip, PresetAgentDetail data, uint recommendId, uint avatarId, List<uint> fastChatIds) { }

	// RVA: 0x26C9C2C Offset: 0x26C9C2C VA: 0x26C9C2C
	public void .ctor() { }

	// RVA: 0x26C9D70 Offset: 0x26C9D70 VA: 0x26C9D70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26C9D78 Offset: 0x26C9D78 VA: 0x26C9D78
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x26C9D80 Offset: 0x26C9D80 VA: 0x26C9D80
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 18245
{

	// Fields
	public UIPresetAgentBubbleController <>4__this; // 0x10
	public PresetAgentDetail detailData; // 0x18
	public uint recommendId; // 0x20
	public uint avatarId; // 0x24
	public List<uint> fastChatIds; // 0x28

	// Methods

	// RVA: 0x26C8AF0 Offset: 0x26C8AF0 VA: 0x26C8AF0
	public void .ctor() { }

	// RVA: 0x26C9D88 Offset: 0x26C9D88 VA: 0x26C9D88
	internal void <RefreshReFastChatData>b__0(bool success, uint id, AudioClip clip) { }
}
