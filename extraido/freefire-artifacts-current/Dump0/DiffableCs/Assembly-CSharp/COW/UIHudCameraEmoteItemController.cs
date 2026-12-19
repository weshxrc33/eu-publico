// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCameraEmoteItemController : UIBaseController // TypeDefIndex: 16106
{

	// Fields
	private UIHudCameraEmoteItemView m_View; // 0xB0
	private UIHudCameraEmotePanelController m_EmotePanelController; // 0xB8
	[CompilerGenerated]
	private uint <Type>k__BackingField; // 0xC0
	[CompilerGenerated]
	private uint <EmotionID>k__BackingField; // 0xC4
	[CompilerGenerated]
	private uint <SlotID>k__BackingField; // 0xC8
	[CompilerGenerated]
	private uint <TransformerID>k__BackingField; // 0xCC
	[CompilerGenerated]
	private bool <IsDuoEmote>k__BackingField; // 0xD0
	[CompilerGenerated]
	private UIHudCameraEmoteItemController.EEmoteItemState <EState>k__BackingField; // 0xD4
	[CompilerGenerated]
	private int <ChooseIndex>k__BackingField; // 0xD8
	[CompilerGenerated]
	private bool <IsPlaying>k__BackingField; // 0xDC
	private bool m_IsABReady; // 0xDD
	private TransformData m_TransformData; // 0xE0
	[CompilerGenerated]
	private EmoteData <EmotionData>k__BackingField; // 0xE8
	private EAvatarModelIngameType m_TransformerType; // 0xF0

	// Properties
	public uint Type { get; set; }
	public uint EmotionID { get; set; }
	public uint SlotID { get; set; }
	public uint TransformerID { get; set; }
	public bool IsDuoEmote { get; set; }
	public UIHudCameraEmoteItemController.EEmoteItemState EState { get; set; }
	public int ChooseIndex { get; set; }
	public bool IsPlaying { get; set; }
	public EmoteData EmotionData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1C2D5F8 Offset: 0x1C2D5F8 VA: 0x1C2D5F8
	public uint get_Type() { }

	[CompilerGenerated]
	// RVA: 0x1C2D600 Offset: 0x1C2D600 VA: 0x1C2D600
	private void set_Type(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1C2D608 Offset: 0x1C2D608 VA: 0x1C2D608
	public uint get_EmotionID() { }

	[CompilerGenerated]
	// RVA: 0x1C2D610 Offset: 0x1C2D610 VA: 0x1C2D610
	private void set_EmotionID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1C2D618 Offset: 0x1C2D618 VA: 0x1C2D618
	public uint get_SlotID() { }

	[CompilerGenerated]
	// RVA: 0x1C2D620 Offset: 0x1C2D620 VA: 0x1C2D620
	private void set_SlotID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1C2D628 Offset: 0x1C2D628 VA: 0x1C2D628
	public uint get_TransformerID() { }

	[CompilerGenerated]
	// RVA: 0x1C2D630 Offset: 0x1C2D630 VA: 0x1C2D630
	private void set_TransformerID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1C2D638 Offset: 0x1C2D638 VA: 0x1C2D638
	public bool get_IsDuoEmote() { }

	[CompilerGenerated]
	// RVA: 0x1C2D640 Offset: 0x1C2D640 VA: 0x1C2D640
	private void set_IsDuoEmote(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1C2D648 Offset: 0x1C2D648 VA: 0x1C2D648
	public UIHudCameraEmoteItemController.EEmoteItemState get_EState() { }

	[CompilerGenerated]
	// RVA: 0x1C2D650 Offset: 0x1C2D650 VA: 0x1C2D650
	private void set_EState(UIHudCameraEmoteItemController.EEmoteItemState value) { }

	[CompilerGenerated]
	// RVA: 0x1C2D658 Offset: 0x1C2D658 VA: 0x1C2D658
	public int get_ChooseIndex() { }

	[CompilerGenerated]
	// RVA: 0x1C2D660 Offset: 0x1C2D660 VA: 0x1C2D660
	private void set_ChooseIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x1C2D668 Offset: 0x1C2D668 VA: 0x1C2D668
	public bool get_IsPlaying() { }

	[CompilerGenerated]
	// RVA: 0x1C2D670 Offset: 0x1C2D670 VA: 0x1C2D670
	private void set_IsPlaying(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1C2D678 Offset: 0x1C2D678 VA: 0x1C2D678
	public EmoteData get_EmotionData() { }

	[CompilerGenerated]
	// RVA: 0x1C2D680 Offset: 0x1C2D680 VA: 0x1C2D680
	private void set_EmotionData(EmoteData value) { }

	// RVA: 0x1C2D688 Offset: 0x1C2D688 VA: 0x1C2D688
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C2D72C Offset: 0x1C2D72C VA: 0x1C2D72C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C2DA74 Offset: 0x1C2DA74 VA: 0x1C2DA74 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1C2DBA0 Offset: 0x1C2DBA0 VA: 0x1C2DBA0
	public void InitInfoByEmote(uint emotionID, uint slotID) { }

	// RVA: 0x1C2DEBC Offset: 0x1C2DEBC VA: 0x1C2DEBC
	public void InitInfoByTransformer(uint transformerId) { }

	// RVA: 0x1C2E594 Offset: 0x1C2E594 VA: 0x1C2E594
	public void SetTransformerType(EAvatarModelIngameType transformerType) { }

	// RVA: 0x1C2DD5C Offset: 0x1C2DD5C VA: 0x1C2DD5C
	private void RefreshDownloadState() { }

	// RVA: 0x1C2E6CC Offset: 0x1C2E6CC VA: 0x1C2E6CC
	private void OnTransformerAvatarChangeFinish(uint playerID) { }

	// RVA: 0x1C2E058 Offset: 0x1C2E058 VA: 0x1C2E058
	private void RefreshMultipleTransformState() { }

	// RVA: 0x1C2E5F4 Offset: 0x1C2E5F4 VA: 0x1C2E5F4
	public bool IsEmote() { }

	// RVA: 0x1C2E66C Offset: 0x1C2E66C VA: 0x1C2E66C
	public bool IsTransformer() { }

	// RVA: 0x1C2E810 Offset: 0x1C2E810 VA: 0x1C2E810
	private void OnBtnClick() { }

	// RVA: 0x1C2EB74 Offset: 0x1C2EB74 VA: 0x1C2EB74
	private bool IsLocalPlayerInHorseCombatState() { }

	// RVA: 0x1C2EC88 Offset: 0x1C2EC88 VA: 0x1C2EC88
	private void ShowTipMessage(string locKey) { }

	// RVA: 0x1C2F0B8 Offset: 0x1C2F0B8 VA: 0x1C2F0B8
	public void Choose(int playIndex) { }

	// RVA: 0x1C2F184 Offset: 0x1C2F184 VA: 0x1C2F184
	public void UnChoose() { }

	// RVA: 0x1C2F1F0 Offset: 0x1C2F1F0 VA: 0x1C2F1F0
	public void Stop(bool needRealStop = true) { }

	// RVA: 0x1C2F420 Offset: 0x1C2F420 VA: 0x1C2F420
	private void StopInGame(bool needRealStop) { }

	// RVA: 0x1C2F2D0 Offset: 0x1C2F2D0 VA: 0x1C2F2D0
	private void StopFrontEndGame(bool needRealStop) { }

	// RVA: 0x1C2F630 Offset: 0x1C2F630 VA: 0x1C2F630
	public void PlayInGame(Action<bool> callback) { }

	// RVA: 0x1C2F870 Offset: 0x1C2F870 VA: 0x1C2F870
	public bool PlayFrontEndGame() { }

	// RVA: 0x1C2FDA4 Offset: 0x1C2FDA4 VA: 0x1C2FDA4
	private bool PlayFrontEndGame_Transformer() { }

	// RVA: 0x1C2F9A4 Offset: 0x1C2F9A4 VA: 0x1C2F9A4
	private bool PlayFrontEndGame_Emote() { }

	// RVA: 0x1C3017C Offset: 0x1C3017C VA: 0x1C3017C
	public void HidePlayVFX() { }

	// RVA: 0x1C30224 Offset: 0x1C30224 VA: 0x1C30224
	public void .ctor() { }

	// RVA: 0x1C302AC Offset: 0x1C302AC VA: 0x1C302AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C302B4 Offset: 0x1C302B4 VA: 0x1C302B4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEmoteItemState // TypeDefIndex: 16105
{

	// Fields
	public int value__; // 0x0
	public const UIHudCameraEmoteItemController.EEmoteItemState Normal = 0;
	public const UIHudCameraEmoteItemController.EEmoteItemState Choose = 1;
	public const UIHudCameraEmoteItemController.EEmoteItemState Playing = 2;
}
