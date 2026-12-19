// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCameraEmotePanelController : UIBaseController // TypeDefIndex: 16107
{

	// Fields
	public const uint VISIBILITY_STATE_CAMERAZOOMING = 268435456;
	public const uint VISIBILITY_STATE_VEDIO_REC = 268435456;
	protected UIHudCameraEmotePanelView m_View; // 0xB0
	protected List<UIHudCameraEmoteItemController> m_EmoteItemControllerList; // 0xB8
	protected List<UIHudCameraEmoteItemController> m_EmoteItemControllerPlayList; // 0xC0
	protected int m_CurPlayingIndex; // 0xC8
	protected float m_CurPlayingIndexStartTime; // 0xCC
	[CompilerGenerated]
	private bool <CurIsPlaying>k__BackingField; // 0xD0
	private bool m_IsAnimFinishComplete; // 0xD1
	private bool m_IsTransformerBeforeAnimFinishComplete; // 0xD2
	private bool m_IsStopEmoteInitiative; // 0xD3

	// Properties
	protected bool CurIsPlaying { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1C302BC Offset: 0x1C302BC VA: 0x1C302BC
	protected bool get_CurIsPlaying() { }

	[CompilerGenerated]
	// RVA: 0x1C302C4 Offset: 0x1C302C4 VA: 0x1C302C4
	protected void set_CurIsPlaying(bool value) { }

	// RVA: 0x1C302CC Offset: 0x1C302CC VA: 0x1C302CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C30370 Offset: 0x1C30370 VA: 0x1C30370 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C30EB8 Offset: 0x1C30EB8 VA: 0x1C30EB8 Slot: 56
	protected virtual void RegisterEvents() { }

	// RVA: 0x1C31178 Offset: 0x1C31178 VA: 0x1C31178 Slot: 40
	public override void Hide() { }

	// RVA: 0x1C31464 Offset: 0x1C31464 VA: 0x1C31464 Slot: 57
	protected virtual bool HasBp() { }

	// RVA: 0x1C31654 Offset: 0x1C31654 VA: 0x1C31654 Slot: 58
	protected virtual uint GetTransfromId() { }

	// RVA: 0x1C30784 Offset: 0x1C30784 VA: 0x1C30784
	protected void InitEmoteItems() { }

	// RVA: 0x1C317EC Offset: 0x1C317EC VA: 0x1C317EC Slot: 39
	public override void Show() { }

	// RVA: 0x1C318FC Offset: 0x1C318FC VA: 0x1C318FC Slot: 59
	protected virtual bool NeedRefreshEmoteItemsOnShow() { }

	// RVA: 0x1C31890 Offset: 0x1C31890 VA: 0x1C31890
	protected void RefreshEmoteItems() { }

	// RVA: 0x1C319A4 Offset: 0x1C319A4 VA: 0x1C319A4
	private void ClearEmoteItems() { }

	// RVA: 0x1C31B28 Offset: 0x1C31B28 VA: 0x1C31B28
	private int SortEmoteItemGrid(Transform trA, Transform trB) { }

	// RVA: 0x1C31D30 Offset: 0x1C31D30 VA: 0x1C31D30 Slot: 60
	public virtual void AddToPlayList(UIHudCameraEmoteItemController item, bool isItemClick = false) { }

	// RVA: 0x1C2EE30 Offset: 0x1C2EE30 VA: 0x1C2EE30
	public void RemoveFromPlayList(UIHudCameraEmoteItemController item, bool isItemClick = false) { }

	// RVA: 0x1C312D4 Offset: 0x1C312D4 VA: 0x1C312D4
	public void ClearPlayList(bool needRealStop = true) { }

	// RVA: 0x1C32008 Offset: 0x1C32008 VA: 0x1C32008 Slot: 61
	protected virtual void StopEmote(int index, bool needRealStop = true) { }

	// RVA: 0x1C3213C Offset: 0x1C3213C VA: 0x1C3213C Slot: 62
	protected virtual bool PlayEmote(int index, bool IsItemClick = false) { }

	// RVA: 0x1C32478 Offset: 0x1C32478 VA: 0x1C32478
	private void DelayPlayNextEmote(bool isSuccess) { }

	// RVA: 0x1C325C8 Offset: 0x1C325C8 VA: 0x1C325C8 Slot: 63
	protected virtual void Update() { }

	// RVA: 0x1C3276C Offset: 0x1C3276C VA: 0x1C3276C Slot: 64
	public virtual void OnBtnCloseClick() { }

	// RVA: 0x1C32E3C Offset: 0x1C32E3C VA: 0x1C32E3C
	private void OnBtnReplayClick() { }

	// RVA: 0x1C32FE4 Offset: 0x1C32FE4 VA: 0x1C32FE4 Slot: 65
	protected virtual void BeforeDoEmoteListReplay() { }

	// RVA: 0x1C33038 Offset: 0x1C33038 VA: 0x1C33038 Slot: 66
	protected virtual void DoEmoteListReplay() { }

	// RVA: 0x1C33120 Offset: 0x1C33120 VA: 0x1C33120
	private void OnTransformerBeforeAnimFinish() { }

	// RVA: 0x1C3317C Offset: 0x1C3317C VA: 0x1C3317C
	private void OnAnimEmotionFinish() { }

	// RVA: 0x1C332B0 Offset: 0x1C332B0 VA: 0x1C332B0
	private void OnCameraModeZooming(bool isZooming) { }

	// RVA: 0x1C3331C Offset: 0x1C3331C VA: 0x1C3331C
	private void OnVedioRecordBeforeStart(int sec) { }

	// RVA: 0x1C333F4 Offset: 0x1C333F4 VA: 0x1C333F4
	private void OnVedioRecordBeforeStartEnd(bool isSuccessStart) { }

	// RVA: 0x1C33508 Offset: 0x1C33508 VA: 0x1C33508
	private void OnCameraStateChanged(int state) { }

	// RVA: 0x1C335F4 Offset: 0x1C335F4 VA: 0x1C335F4
	private void OnVideoTemplateStartPlay(float duration) { }

	// RVA: 0x1C33674 Offset: 0x1C33674 VA: 0x1C33674
	public List<int> GetCurPlaylistIDs() { }

	// RVA: 0x1C31F20 Offset: 0x1C31F20 VA: 0x1C31F20
	private bool IsDuoEmote(int index) { }

	// RVA: 0x1C33908 Offset: 0x1C33908 VA: 0x1C33908
	public void .ctor() { }

	// RVA: 0x1C33990 Offset: 0x1C33990 VA: 0x1C33990
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C33998 Offset: 0x1C33998 VA: 0x1C33998
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1C339A0 Offset: 0x1C339A0 VA: 0x1C339A0
	public void <>iFixBaseProxy_Show() { }
}
