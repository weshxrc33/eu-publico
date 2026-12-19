// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudEmotionBaseItemController : UIBaseController // TypeDefIndex: 21339
{

	// Fields
	private UIHudEmotionItem m_View; // 0xB0
	private uint m_EmotionID; // 0xB8
	private int m_SlotID; // 0xBC
	private bool m_IsLocked; // 0xC0
	private UINewDownloadInfoController m_DownloaderCtrl; // 0xC8
	private const string FOLLOW_EMOTE_PAID_LEADER_TIPS = "T_54_SY_FOLLOWEMOTE_FALSE";

	// Methods

	// RVA: 0x34E25BC Offset: 0x34E25BC VA: 0x34E25BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34E27A8 Offset: 0x34E27A8 VA: 0x34E27A8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x34E287C Offset: 0x34E287C VA: 0x34E287C
	private void InitUI() { }

	// RVA: 0x34E29E0 Offset: 0x34E29E0 VA: 0x34E29E0
	public void InitInfo(uint emotionID, int slotID) { }

	// RVA: 0x34E2B3C Offset: 0x34E2B3C VA: 0x34E2B3C
	public void RefreshDownloadState() { }

	// RVA: 0x34E360C Offset: 0x34E360C VA: 0x34E360C
	private void CloseDownloader() { }

	// RVA: 0x34E3174 Offset: 0x34E3174 VA: 0x34E3174
	private void SetDownloadState(bool needDownload) { }

	// RVA: 0x34E2C90 Offset: 0x34E2C90 VA: 0x34E2C90
	private void SetSlotRotation() { }

	// RVA: 0x34E38D8 Offset: 0x34E38D8 VA: 0x34E38D8
	protected void SetRotation(int index, Transform slotTransform, float rotateValue) { }

	// RVA: 0x34E3998 Offset: 0x34E3998 VA: 0x34E3998
	private void OnBtnEmotionClick() { }

	// RVA: 0x34E419C Offset: 0x34E419C VA: 0x34E419C
	private bool HandleFollowEmotePassengerClick(Player localPlayer, EmoteData emotionData) { }

	// RVA: 0x34E46FC Offset: 0x34E46FC VA: 0x34E46FC
	private void PlayMoveEmoteInFollowQueue(Player localPlayer, uint playEmotionID, bool isFollowDanceAnim) { }

	// RVA: 0x34E4920 Offset: 0x34E4920 VA: 0x34E4920
	private void PlayMoveEmoteInFollowQueueInternal(Player localPlayer, uint playEmotionID, bool isFollowDanceAnim) { }

	// RVA: 0x34E435C Offset: 0x34E435C VA: 0x34E435C
	private void OnBtnEmotionClickInternal() { }

	// RVA: 0x34E3F24 Offset: 0x34E3F24 VA: 0x34E3F24
	private bool TryShowSocialLobbyDownloadPopup() { }

	// RVA: 0x34E3020 Offset: 0x34E3020 VA: 0x34E3020
	private List<ResourceID> GetNeedDownloadRes() { }

	// RVA: 0x34E32EC Offset: 0x34E32EC VA: 0x34E32EC
	private void OpenOrRefreshDownloader(List<ResourceID> needDownloadRes) { }

	// RVA: 0x34E36F4 Offset: 0x34E36F4 VA: 0x34E36F4
	private void RefreshDownloadIconSprite(bool showDownloadIcon) { }

	// RVA: 0x34E4AB4 Offset: 0x34E4AB4 VA: 0x34E4AB4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34E4B18 Offset: 0x34E4B18 VA: 0x34E4B18
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34E4BA0 Offset: 0x34E4BA0 VA: 0x34E4BA0
	private void <OnBtnEmotionClick>b__15_0(bool _) { }

	[CompilerGenerated]
	// RVA: 0x34E4BA4 Offset: 0x34E4BA4 VA: 0x34E4BA4
	private void <OpenOrRefreshDownloader>b__22_0() { }

	// RVA: 0x34E4BA8 Offset: 0x34E4BA8 VA: 0x34E4BA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34E4BB0 Offset: 0x34E4BB0 VA: 0x34E4BB0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x34E4BB8 Offset: 0x34E4BB8 VA: 0x34E4BB8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 21338
{

	// Fields
	public UIHudEmotionBaseItemController <>4__this; // 0x10
	public uint playEmotionID; // 0x18
	public bool isFollowDanceAnim; // 0x1C

	// Methods

	// RVA: 0x34E4918 Offset: 0x34E4918 VA: 0x34E4918
	public void .ctor() { }

	// RVA: 0x34E4BC0 Offset: 0x34E4BC0 VA: 0x34E4BC0
	internal void <PlayMoveEmoteInFollowQueue>b__0(bool _) { }
}
