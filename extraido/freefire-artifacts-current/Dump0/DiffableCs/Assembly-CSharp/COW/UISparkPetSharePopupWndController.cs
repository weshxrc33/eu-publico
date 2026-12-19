// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetSharePopupWndController : UIPopupWindowController // TypeDefIndex: 19202
{

	// Fields
	private UISparkPetSharePopupWndView m_View; // 0xF0
	private UIModelSparkPet m_ModelSparkPet; // 0xF8
	private UIModelFriends m_ModelFriends; // 0x100
	private bool m_IsBGLoadSuccess; // 0x108
	private bool m_IsSelfSparkPetCreated; // 0x109
	private uint m_ScreenShotDelayCall; // 0x10C
	private UIWaitingForRequestCircleController m_WaitingCircleController; // 0x110
	private UISparkPetAvatar m_SelfSparkPetAvatar; // 0x118
	private uint m_AsyncCreateSelfSparkPetTicket; // 0x120
	private RenderTexture m_OffscreenRT; // 0x128
	private bool m_IsSingleSparkPet; // 0x130
	private uint m_PlayerSparkStage; // 0x134
	private uint m_BuddySparkStage; // 0x138
	private string m_PlayerSharePose; // 0x140
	private string m_BuddySharePose; // 0x148
	private const string LOG_TAG = "[UISparkPetSharePopupWndController]";
	private static readonly bool ENABLE_SECOND_SPARKPET_AVATAR; // 0x0
	private bool m_IsSecondSparkPetCreated; // 0x150
	private UISparkPetAvatar m_SecondSparkPetAvatar; // 0x158
	private uint m_AsyncCreateSecondSparkPetTicket; // 0x160

	// Methods

	// RVA: 0x2AA6388 Offset: 0x2AA6388 VA: 0x2AA6388
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AA643C Offset: 0x2AA643C VA: 0x2AA643C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AA6698 Offset: 0x2AA6698 VA: 0x2AA6698 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2AA69C0 Offset: 0x2AA69C0 VA: 0x2AA69C0 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2AA6A20 Offset: 0x2AA6A20 VA: 0x2AA6A20 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2AA01D4 Offset: 0x2AA01D4 VA: 0x2AA01D4
	public void ShareSparkPetPoster() { }

	// RVA: 0x2AA6A84 Offset: 0x2AA6A84 VA: 0x2AA6A84
	private void RefreshShareMode() { }

	// RVA: 0x2AA6F44 Offset: 0x2AA6F44 VA: 0x2AA6F44
	private void InitSparkDuoShareStages() { }

	// RVA: 0x2AA6B84 Offset: 0x2AA6B84 VA: 0x2AA6B84
	private void RefreshSharePanelInfo() { }

	// RVA: 0x2AA7ABC Offset: 0x2AA7ABC VA: 0x2AA7ABC
	private void RefreshLeftPanelInfo() { }

	// RVA: 0x2AA7CCC Offset: 0x2AA7CCC VA: 0x2AA7CCC
	private void RefreshDuoPanelInfo() { }

	// RVA: 0x2AA766C Offset: 0x2AA766C VA: 0x2AA766C
	private void CreateSparkPetAvatars(uint sparkPetStage) { }

	// RVA: 0x2AA828C Offset: 0x2AA828C VA: 0x2AA828C
	private void OnSparkPetCreated(uint ticket, UISparkPetAvatar sparkPetAvatar, uint sparkAvatarType) { }

	// RVA: 0x2AA8358 Offset: 0x2AA8358 VA: 0x2AA8358
	private void PositionSparkPet() { }

	// RVA: 0x2AA8BF0 Offset: 0x2AA8BF0 VA: 0x2AA8BF0
	private void TryGetDuoShareTransform(bool isLeft, out Vector3 position, out Vector3 rotationEuler, out Vector3 scale) { }

	// RVA: 0x2AA75F4 Offset: 0x2AA75F4 VA: 0x2AA75F4
	private void PrepareSparkPetAvatars(bool needSecondeSparkPet = false) { }

	// RVA: 0x2AA685C Offset: 0x2AA685C VA: 0x2AA685C
	private void CleanupSparkPetAvatars() { }

	// RVA: 0x2AA8F40 Offset: 0x2AA8F40 VA: 0x2AA8F40
	private void ResetSecondSparkPetAvatarReadyState() { }

	// RVA: 0x2AA8FE8 Offset: 0x2AA8FE8 VA: 0x2AA8FE8
	private void MarkSecondSparkPetAvatarCreated() { }

	// RVA: 0x2AA7824 Offset: 0x2AA7824 VA: 0x2AA7824
	private void CreateSecondSparkPetAvatar(uint sparkPetStage) { }

	// RVA: 0x2AA904C Offset: 0x2AA904C VA: 0x2AA904C
	private void OnSecondSparkPetCreated(uint ticket, UISparkPetAvatar sparkPetAvatar, uint sparkAvatarType) { }

	// RVA: 0x2AA91A0 Offset: 0x2AA91A0 VA: 0x2AA91A0
	private void PositionSecondSparkPet() { }

	// RVA: 0x2AA8DE8 Offset: 0x2AA8DE8 VA: 0x2AA8DE8
	private void CleanupSecondSparkPetAvatar() { }

	// RVA: 0x2AA6BFC Offset: 0x2AA6BFC VA: 0x2AA6BFC
	private void SetupBGTexture() { }

	// RVA: 0x2AA80E8 Offset: 0x2AA80E8 VA: 0x2AA80E8
	private void TryScreenShot() { }

	// RVA: 0x2AA9668 Offset: 0x2AA9668 VA: 0x2AA9668
	public void .ctor() { }

	// RVA: 0x2AA9670 Offset: 0x2AA9670 VA: 0x2AA9670
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2AA96C0 Offset: 0x2AA96C0 VA: 0x2AA96C0
	private void <SetupBGTexture>b__43_0() { }

	[CompilerGenerated]
	// RVA: 0x2AA96CC Offset: 0x2AA96CC VA: 0x2AA96CC
	private void <TryScreenShot>b__44_0() { }

	// RVA: 0x2AA9C9C Offset: 0x2AA9C9C VA: 0x2AA9C9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2AA9CA4 Offset: 0x2AA9CA4 VA: 0x2AA9CA4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2AA9CAC Offset: 0x2AA9CAC VA: 0x2AA9CAC
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x2AA9CB4 Offset: 0x2AA9CB4 VA: 0x2AA9CB4
	public void <>iFixBaseProxy_OnUIOpen() { }
}
