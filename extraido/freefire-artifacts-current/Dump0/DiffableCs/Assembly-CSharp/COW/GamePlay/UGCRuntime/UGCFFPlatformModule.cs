// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCFFPlatformModule : IUGCModule, IUIModelDataChangeObserver // TypeDefIndex: 38372
{

	// Fields
	private UGCRuntime m_ugcRuntime; // 0x10
	private bool m_ShowSocialChooseBox; // 0x18
	private bool m_ShowMapInteractionUI; // 0x19
	private bool m_Liked; // 0x1A
	private bool m_Commented; // 0x1B
	private bool m_Subscribed; // 0x1C
	private bool m_HideOpenButtonWhenClosed; // 0x1D
	private object m_GameContext; // 0x20
	private string m_ShareCode; // 0x28
	private UIModelSceneEdit m_SceneEditModel; // 0x30
	private bool m_HasLocalLikeMutation; // 0x38
	private bool m_HasInitializedSubscription; // 0x39
	private bool m_HasRequestedSubscriptionSlotInfo; // 0x3A
	private const uint SubscriptionPropMask = 16420;

	// Properties
	public static bool IsDebugging { get; }
	public bool ShouldShowMapInteractionUI { get; }
	public bool Liked { get; }
	public bool Commented { get; }
	public bool Subscribed { get; }
	public bool HideOpenButtonWhenClosed { get; }
	public bool IsCurrentContext { get; }
	public bool IsInteractionContextValid { get; }

	// Methods

	// RVA: 0x6F91494 Offset: 0x6F91494 VA: 0x6F91494
	public static bool get_IsDebugging() { }

	// RVA: 0x6F9152C Offset: 0x6F9152C VA: 0x6F9152C Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6F91A9C Offset: 0x6F91A9C VA: 0x6F91A9C Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6F91594 Offset: 0x6F91594 VA: 0x6F91594
	private void InitializeFromCurrentGame() { }

	// RVA: 0x6F91B04 Offset: 0x6F91B04 VA: 0x6F91B04
	private void DetachSceneEditModel() { }

	// RVA: 0x6F91B84 Offset: 0x6F91B84 VA: 0x6F91B84
	private void ResetState() { }

	// RVA: 0x6F91E40 Offset: 0x6F91E40 VA: 0x6F91E40 Slot: 6
	public void Destroy() { }

	// RVA: 0x6F91F54 Offset: 0x6F91F54 VA: 0x6F91F54
	public UGCFFPlatformModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6F91FCC Offset: 0x6F91FCC VA: 0x6F91FCC
	public bool IsShowSocialChooseBox(ulong user_id) { }

	// RVA: 0x6F9202C Offset: 0x6F9202C VA: 0x6F9202C
	public bool get_ShouldShowMapInteractionUI() { }

	// RVA: 0x6F92084 Offset: 0x6F92084 VA: 0x6F92084
	public bool get_Liked() { }

	// RVA: 0x6F920DC Offset: 0x6F920DC VA: 0x6F920DC
	public bool get_Commented() { }

	// RVA: 0x6F9213C Offset: 0x6F9213C VA: 0x6F9213C
	public bool get_Subscribed() { }

	// RVA: 0x6F92194 Offset: 0x6F92194 VA: 0x6F92194
	public bool get_HideOpenButtonWhenClosed() { }

	// RVA: 0x6F921EC Offset: 0x6F921EC VA: 0x6F921EC
	public bool get_IsCurrentContext() { }

	// RVA: 0x6F92360 Offset: 0x6F92360 VA: 0x6F92360
	public bool get_IsInteractionContextValid() { }

	// RVA: 0x6F923C0 Offset: 0x6F923C0 VA: 0x6F923C0
	private bool IsInteractionContextReady() { }

	// RVA: 0x6F92244 Offset: 0x6F92244 VA: 0x6F92244
	private bool IsCurrentContextReady() { }

	// RVA: 0x6F924B0 Offset: 0x6F924B0 VA: 0x6F924B0
	public bool OpenMapInteractionUI(bool hideOpenButtonWhenClosed) { }

	// RVA: 0x6F91C6C Offset: 0x6F91C6C VA: 0x6F91C6C
	public bool CanOpenMapInteractionUI() { }

	// RVA: 0x6F925E4 Offset: 0x6F925E4 VA: 0x6F925E4
	public void CloseMapInteractionUI(bool hideOpenButtonWhenClosed) { }

	// RVA: 0x6F92708 Offset: 0x6F92708 VA: 0x6F92708
	public bool SetLiked(bool value, bool dispatchEvent, bool sendToServer = true) { }

	// RVA: 0x6F929F0 Offset: 0x6F929F0 VA: 0x6F929F0
	private void SendInteractionState() { }

	// RVA: 0x6F92ACC Offset: 0x6F92ACC VA: 0x6F92ACC
	public Action CreateCommentSuccessCallback() { }

	// RVA: 0x6F92BD8 Offset: 0x6F92BD8 VA: 0x6F92BD8
	private void ApplyCommentSuccess() { }

	// RVA: 0x6F92DA0 Offset: 0x6F92DA0 VA: 0x6F92DA0
	public void ApplyRecoveredInteraction(bool liked, bool commented) { }

	// RVA: 0x6F92F0C Offset: 0x6F92F0C VA: 0x6F92F0C
	public void OnMatchEnd() { }

	// RVA: 0x6F92FD8 Offset: 0x6F92FD8 VA: 0x6F92FD8
	public bool SetSubscribed(bool value, bool dispatchEvent) { }

	// RVA: 0x6F93250 Offset: 0x6F93250 VA: 0x6F93250 Slot: 7
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x6F93394 Offset: 0x6F93394 VA: 0x6F93394 Slot: 8
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x6F93408 Offset: 0x6F93408 VA: 0x6F93408
	public void .ctor() { }
}
