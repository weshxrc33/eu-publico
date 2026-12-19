// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseShareController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15819
{

	// Fields
	private const int MaxShareRewards = 3;
	private const int ShareImageCount = 4;
	private const float ShareReadyTimeoutSeconds = 8;
	private const string DiamondIconSprite = "UI_Icon_bigdiamond";
	private UIHudAdminAbuseShareView m_View; // 0xF0
	private UIHudAdminAbuseGMBannerController m_GameMasterBanner; // 0xF8
	private List<UIStandardItemMiniController> m_ItemMiniControllers; // 0x100
	private AdminAbuseShareScene m_AvatarRenderer; // 0x108
	private Action<int> m_OnShareImageSaved; // 0x110
	private bool m_IsShowInFrontEndScene; // 0x118
	private bool m_IsShareImagesReady; // 0x119
	private bool m_IsAvatarsReady; // 0x11A
	private bool m_IsGameMasterIconsReady; // 0x11B
	private bool m_IsRewardsReady; // 0x11C
	private bool m_AvatarBuildStarted; // 0x11D
	private int m_PendingRewardIcons; // 0x120
	private int m_PendingShareImages; // 0x124
	private uint m_ShareReadyTimeoutCall; // 0x128
	private uint m_CaptureDelayCall; // 0x12C
	private AdminAbuseMatchResultData m_PendingProfileData; // 0x130
	private List<ulong> m_PendingProfileAccountIds; // 0x138
	private Coroutine m_CaptureCoroutine; // 0x140
	private RenderTexture m_CaptureTexture; // 0x148
	public static readonly Vector3 OffscreenLocalPosition; // 0x0

	// Methods

	// RVA: 0x1AF2B0C Offset: 0x1AF2B0C VA: 0x1AF2B0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AF2BB8 Offset: 0x1AF2BB8 VA: 0x1AF2BB8 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1AF2C10 Offset: 0x1AF2C10 VA: 0x1AF2C10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AF2E64 Offset: 0x1AF2E64 VA: 0x1AF2E64
	private void SetPopupCamerasEnabled(bool enabled) { }

	// RVA: 0x1AF2FCC Offset: 0x1AF2FCC VA: 0x1AF2FCC
	public void ShareAdminAbuse(MatchStats stats, AdminAbuseMatchResultData data, Action<int> onShareImageSaved, bool isShowInFrontEndScene) { }

	// RVA: 0x1AF3298 Offset: 0x1AF3298 VA: 0x1AF3298
	private void RefreshView(MatchStats stats, AdminAbuseMatchResultData data) { }

	// RVA: 0x1AF3850 Offset: 0x1AF3850 VA: 0x1AF3850
	private void RefreshMatchInfo(MatchStats stats, AdminAbuseMatchResultData data) { }

	// RVA: 0x1AF39EC Offset: 0x1AF39EC VA: 0x1AF39EC
	private void RefreshAdminInfo(AdminAbuseMatchResultData data) { }

	// RVA: 0x1AF4564 Offset: 0x1AF4564 VA: 0x1AF4564
	private void RefreshEventLabel(AdminAbuseMatchResultData data) { }

	// RVA: 0x1AF4724 Offset: 0x1AF4724 VA: 0x1AF4724
	private string BuildShareEventLabel(AdminAbuseMatchResultData data, out List<ResourceID> spriteResList) { }

	// RVA: 0x1AF4DFC Offset: 0x1AF4DFC VA: 0x1AF4DFC
	private static bool IsBodyShaped(AdminAbuseMatchResultData data) { }

	// RVA: 0x1AF4A64 Offset: 0x1AF4A64 VA: 0x1AF4A64
	private string BuildBountyRewardDisplayText(AdminAbuseMatchResultData data, out List<ResourceID> spriteResList) { }

	// RVA: 0x1AF4EFC Offset: 0x1AF4EFC VA: 0x1AF4EFC
	private List<ResourceID> CreateDiamondSpriteResList() { }

	// RVA: 0x1AF50EC Offset: 0x1AF50EC VA: 0x1AF50EC
	private static string BuildColoredItemRewardText(uint itemId) { }

	// RVA: 0x1AF3B50 Offset: 0x1AF3B50 VA: 0x1AF3B50
	private void RefreshTeammateNames(AdminAbuseMatchResultData data) { }

	// RVA: 0x1AF3F38 Offset: 0x1AF3F38 VA: 0x1AF3F38
	private void RefreshRewards(List<BaseItemInfo> rewards) { }

	// RVA: 0x1AF54E4 Offset: 0x1AF54E4 VA: 0x1AF54E4
	private void OnRewardIconReady() { }

	// RVA: 0x1AF33F8 Offset: 0x1AF33F8 VA: 0x1AF33F8
	private void SetupShareImages() { }

	// RVA: 0x1AF556C Offset: 0x1AF556C VA: 0x1AF556C
	private void LoadShareImage(UINetworkTexture texture, AdminAbuseCDNSubType subType) { }

	// RVA: 0x1AF5818 Offset: 0x1AF5818 VA: 0x1AF5818
	private void OnShareImageLoaded() { }

	// RVA: 0x1AF3690 Offset: 0x1AF3690 VA: 0x1AF3690
	private void RequestMissingTeammateProfiles(AdminAbuseMatchResultData data) { }

	// RVA: 0x1AF5A50 Offset: 0x1AF5A50 VA: 0x1AF5A50 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1AF5CF4 Offset: 0x1AF5CF4 VA: 0x1AF5CF4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1AF5C04 Offset: 0x1AF5C04 VA: 0x1AF5C04
	private void FinishTeammateProfiles() { }

	// RVA: 0x1AF58A0 Offset: 0x1AF58A0 VA: 0x1AF58A0
	private void TryBuildAvatars(AdminAbuseMatchResultData data) { }

	// RVA: 0x1AF5DF4 Offset: 0x1AF5DF4 VA: 0x1AF5DF4
	private void OnGameMasterIconsReady() { }

	// RVA: 0x1AF3578 Offset: 0x1AF3578 VA: 0x1AF3578
	private void StartShareReadyTimeout() { }

	// RVA: 0x1AF5E68 Offset: 0x1AF5E68 VA: 0x1AF5E68
	private void CancelShareReadyTimeout() { }

	// RVA: 0x1AF5F1C Offset: 0x1AF5F1C VA: 0x1AF5F1C
	private void OnShareReadyTimeout() { }

	// RVA: 0x1AF621C Offset: 0x1AF621C VA: 0x1AF621C
	private void OnAvatarsReady(bool success) { }

	// RVA: 0x1AF537C Offset: 0x1AF537C VA: 0x1AF537C
	private void TryStartCapture() { }

	// RVA: 0x1AF650C Offset: 0x1AF650C VA: 0x1AF650C
	private void StartCapture() { }

	// RVA: 0x1AF6644 Offset: 0x1AF6644 VA: 0x1AF6644
	private void SetCaptureCameras(bool enabled, RenderTexture target) { }

	[IteratorStateMachine]
	// RVA: 0x1AF659C Offset: 0x1AF659C VA: 0x1AF659C
	private IEnumerator CaptureFinalImage() { }

	// RVA: 0x1AF68D8 Offset: 0x1AF68D8 VA: 0x1AF68D8
	private void StopCapture() { }

	// RVA: 0x1AF5D54 Offset: 0x1AF5D54 VA: 0x1AF5D54
	private void NotifyShareImageSaved(int result) { }

	// RVA: 0x1AF69D4 Offset: 0x1AF69D4 VA: 0x1AF69D4 Slot: 40
	public override void Hide() { }

	// RVA: 0x1AF6A38 Offset: 0x1AF6A38 VA: 0x1AF6A38
	private void CancelAvatarBuild() { }

	// RVA: 0x1AF6BD0 Offset: 0x1AF6BD0 VA: 0x1AF6BD0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1AF6C44 Offset: 0x1AF6C44 VA: 0x1AF6C44
	public void .ctor() { }

	// RVA: 0x1AF6C4C Offset: 0x1AF6C4C VA: 0x1AF6C4C
	private static void .cctor() { }

	// RVA: 0x1AF6CA8 Offset: 0x1AF6CA8 VA: 0x1AF6CA8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1AF6CB0 Offset: 0x1AF6CB0 VA: 0x1AF6CB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AF6CB8 Offset: 0x1AF6CB8 VA: 0x1AF6CB8
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1AF6CC0 Offset: 0x1AF6CC0 VA: 0x1AF6CC0
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 15817
{

	// Fields
	public UIHudAdminAbuseShareController <>4__this; // 0x10
	public UINetworkTexture texture; // 0x18

	// Methods

	// RVA: 0x1AF5810 Offset: 0x1AF5810 VA: 0x1AF5810
	public void .ctor() { }

	// RVA: 0x1AF6CC8 Offset: 0x1AF6CC8 VA: 0x1AF6CC8
	internal void <LoadShareImage>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureFinalImage>d__57 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15818
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAdminAbuseShareController <>4__this; // 0x20
	private int <width>5__2; // 0x28
	private int <height>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1AF68AC Offset: 0x1AF68AC VA: 0x1AF68AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AF6D84 Offset: 0x1AF6D84 VA: 0x1AF6D84 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AF6D88 Offset: 0x1AF6D88 VA: 0x1AF6D88 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1AF733C Offset: 0x1AF733C VA: 0x1AF733C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AF7344 Offset: 0x1AF7344 VA: 0x1AF7344 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AF7384 Offset: 0x1AF7384 VA: 0x1AF7384 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
