// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHDStandLobbyManager : MonoBehaviour, IUIModelDataChangeObserver // TypeDefIndex: 16882
{

	// Fields
	[SerializeField]
	private GameObject _root; // 0x20
	[SerializeField]
	private UIHDWeaponRack m_WeaponRack; // 0x28
	[SerializeField]
	private UIHDCarDisplay m_CarDisplay; // 0x30
	[SerializeField]
	private UIHDIceWallDisplay m_IceWallDisplay; // 0x38
	[SerializeField]
	private UIHDSkyboardDisplay m_SkyBoardDisplay; // 0x40
	[SerializeField]
	private Transform m_FloorVFXRoot; // 0x48
	[SerializeField]
	private Transform m_BehindSkyRoot; // 0x50
	[SerializeField]
	private Transform m_FloorLaceVFXRoot; // 0x58
	[SerializeField]
	private Transform m_LobbyLEDScreenVFXRoot; // 0x60
	private bool m_LobbyShow; // 0x68
	private bool m_FirstEnter; // 0x69
	private Vector3 m_deltaPosition; // 0x6C
	private Vector3 m_avatarLocalPosition; // 0x78
	private Animator m_CameraAnimator; // 0x88
	private bool m_IsCameraMoving; // 0x90
	public static bool IsStartToCloseUI; // 0x0
	public static UIHDStandLobbyManager.HDLobbyState CurrentState; // 0x4
	private float m_ShadowDistance; // 0x94
	public const float LOBBYSHADOWDISTANCE = 5;
	public const float LOBBY_DISPLAY_ITEM_SHADOW_DISTANCE = 7;
	private ResourceID m_currentFloorVFx; // 0x98
	private UIModelGroup m_ModelGroup; // 0xA0
	private GameObject m_HindSkyObj; // 0xA8
	private GameObject m_FloorLaceVFXObj; // 0xB0
	private GameObject m_LobbyLEDScreenVFXObj; // 0xB8
	private Renderer FloorRender; // 0xC0
	private const string FLOOR_MATERIAL_NAME = "UIFX_HD_LOBBY_Logo (Instance)";
	private bool m_HideForGroupAnim; // 0xC8
	private ulong m_GroupBgAccountId; // 0xD0

	// Methods

	// RVA: 0x1F7DCE8 Offset: 0x1F7DCE8 VA: 0x1F7DCE8
	private void Awake() { }

	// RVA: 0x1F7F758 Offset: 0x1F7F758 VA: 0x1F7F758
	private void ReplaceFloorLogo() { }

	// RVA: 0x1F802C4 Offset: 0x1F802C4 VA: 0x1F802C4
	private void Start() { }

	// RVA: 0x1F803AC Offset: 0x1F803AC VA: 0x1F803AC
	private void OnDestroy() { }

	// RVA: 0x1F810D8 Offset: 0x1F810D8 VA: 0x1F810D8
	private void OnLobbyEnter(UiLobbyEnterContext ctx) { }

	[IteratorStateMachine]
	// RVA: 0x1F81204 Offset: 0x1F81204 VA: 0x1F81204
	private IEnumerator LobbyEnter() { }

	// RVA: 0x1F812B8 Offset: 0x1F812B8 VA: 0x1F812B8
	private void OnLobbyControllerVisibleChanged(bool visible) { }

	// RVA: 0x1F815F4 Offset: 0x1F815F4 VA: 0x1F815F4
	private void OnLobbyVisibleChangedForGroupAnim(UiHdLobbyVisibleChangedContext ctx) { }

	// RVA: 0x1F81790 Offset: 0x1F81790 VA: 0x1F81790
	private void OnLobbyVisibleChanged(bool visible) { }

	// RVA: 0x1F81884 Offset: 0x1F81884 VA: 0x1F81884
	private void OnLobbyYardVisibilityChanged(bool isVisible) { }

	// RVA: 0x1F81B7C Offset: 0x1F81B7C VA: 0x1F81B7C
	private void OnWeaponRackUIOpen() { }

	// RVA: 0x1F81D28 Offset: 0x1F81D28 VA: 0x1F81D28
	private void OnWeaponRackUINavigationShow() { }

	// RVA: 0x1F81EB4 Offset: 0x1F81EB4 VA: 0x1F81EB4
	private void OnVehicleDisplayUIOpen() { }

	// RVA: 0x1F81FF4 Offset: 0x1F81FF4 VA: 0x1F81FF4
	private void OnIceDisplayUIOpen() { }

	// RVA: 0x1F82134 Offset: 0x1F82134 VA: 0x1F82134
	private void OnSkyboardDisplayUIOpen() { }

	// RVA: 0x1F82274 Offset: 0x1F82274 VA: 0x1F82274
	private void OnLobbyItemClose() { }

	// RVA: 0x1F8230C Offset: 0x1F8230C VA: 0x1F8230C
	private void OnVehicleDisplayUINavigationShow() { }

	// RVA: 0x1F82498 Offset: 0x1F82498 VA: 0x1F82498
	private void OnIceDisplayUINavigationShow() { }

	// RVA: 0x1F82624 Offset: 0x1F82624 VA: 0x1F82624
	private void OnSkyboardDisplayUINavigationShow() { }

	// RVA: 0x1F827B0 Offset: 0x1F827B0 VA: 0x1F827B0
	private void OnMallEnter() { }

	// RVA: 0x1F8288C Offset: 0x1F8288C VA: 0x1F8288C
	private void OnCameraMoveEnd(int data) { }

	// RVA: 0x1F82DE4 Offset: 0x1F82DE4 VA: 0x1F82DE4
	private void OnBeginToLeaveWeaponUI() { }

	// RVA: 0x1F82FB4 Offset: 0x1F82FB4 VA: 0x1F82FB4
	private void OnBeginToLeaveCarPlatUI() { }

	// RVA: 0x1F831DC Offset: 0x1F831DC VA: 0x1F831DC
	private void OnBeginToLeaveIcePlatUI() { }

	// RVA: 0x1F83404 Offset: 0x1F83404 VA: 0x1F83404
	private void OnBeginToLeaveSkyboardPlatUI() { }

	// RVA: 0x1F82BBC Offset: 0x1F82BBC VA: 0x1F82BBC
	private void ResetToLobbyState() { }

	// RVA: 0x1F7D474 Offset: 0x1F7D474 VA: 0x1F7D474
	public bool IsCameraAnimatorEnabled() { }

	// RVA: 0x1F8362C Offset: 0x1F8362C VA: 0x1F8362C
	private void MoveIdleEnterGroup() { }

	// RVA: 0x1F836F4 Offset: 0x1F836F4 VA: 0x1F836F4
	private void ResetLobbyIdle() { }

	// RVA: 0x1F7FB94 Offset: 0x1F7FB94 VA: 0x1F7FB94
	private void OnEnterCaptainLobby() { }

	// RVA: 0x1F83754 Offset: 0x1F83754 VA: 0x1F83754
	private void OnLeaveCaptainLobby() { }

	// RVA: 0x1F7F604 Offset: 0x1F7F604 VA: 0x1F7F604
	public ResourceID GetHDLobbyFloorRes() { }

	// RVA: 0x1F7F944 Offset: 0x1F7F944 VA: 0x1F7F944
	public ResourceID GetHDLobbyHindSkyRes() { }

	// RVA: 0x1F83954 Offset: 0x1F83954 VA: 0x1F83954
	private void OnMaxLobbyResUpdate() { }

	// RVA: 0x1F83D70 Offset: 0x1F83D70 VA: 0x1F83D70
	private Vector3 ParseVector3String(string str, Vector3 defaultValue) { }

	// RVA: 0x1F80054 Offset: 0x1F80054 VA: 0x1F80054
	private void SetLobbySkin() { }

	// RVA: 0x1F83EE8 Offset: 0x1F83EE8 VA: 0x1F83EE8
	private void SetLobbyScreenVFX() { }

	// RVA: 0x1F842EC Offset: 0x1F842EC VA: 0x1F842EC
	private void SetLobbyFloorLaceVFX() { }

	// RVA: 0x1F8460C Offset: 0x1F8460C VA: 0x1F8460C
	private void SetLineColor() { }

	[IDTag(0)]
	// RVA: 0x1F847C4 Offset: 0x1F847C4 VA: 0x1F847C4
	private void OnClothesChange(UiAvatarClothUpdateContext ctx) { }

	[IDTag(1)]
	// RVA: 0x1F84EE4 Offset: 0x1F84EE4 VA: 0x1F84EE4
	private void OnClothesChange(UiAvatarUpdateContext ctx) { }

	// RVA: 0x1F84848 Offset: 0x1F84848 VA: 0x1F84848
	private void OnClothesChangeInternal() { }

	// RVA: 0x1F84FA8 Offset: 0x1F84FA8 VA: 0x1F84FA8 Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F85060 Offset: 0x1F85060 VA: 0x1F85060 Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F850EC Offset: 0x1F850EC VA: 0x1F850EC
	public void OnDownloadSucc(ResultTextureInfo resultInfo) { }

	// RVA: 0x1F854D4 Offset: 0x1F854D4 VA: 0x1F854D4
	public void OnDownloadFailed(CDNDownloadFailedInfo info) { }

	// RVA: 0x1F855BC Offset: 0x1F855BC VA: 0x1F855BC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F85648 Offset: 0x1F85648 VA: 0x1F85648
	private void <ReplaceFloorLogo>b__30_0(ResultTextureInfo resultInfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HDLobbyState // TypeDefIndex: 16879
{

	// Fields
	public int value__; // 0x0
	public const UIHDStandLobbyManager.HDLobbyState Lobby = 0;
	public const UIHDStandLobbyManager.HDLobbyState Yard = 1;
	public const UIHDStandLobbyManager.HDLobbyState WeaponRack = 2;
	public const UIHDStandLobbyManager.HDLobbyState VehicleDisplay = 3;
	public const UIHDStandLobbyManager.HDLobbyState IceDisplay = 4;
	public const UIHDStandLobbyManager.HDLobbyState SkyboardDisplay = 5;
	public const UIHDStandLobbyManager.HDLobbyState Others = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HDDefaultItemType // TypeDefIndex: 16880
{

	// Fields
	public int value__; // 0x0
	public const UIHDStandLobbyManager.HDDefaultItemType Item = 1;
	public const UIHDStandLobbyManager.HDDefaultItemType Skin = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LobbyEnter>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16881
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHDStandLobbyManager <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1F8564C Offset: 0x1F8564C VA: 0x1F8564C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1F85678 Offset: 0x1F85678 VA: 0x1F85678 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1F8567C Offset: 0x1F8567C VA: 0x1F8567C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1F85958 Offset: 0x1F85958 VA: 0x1F85958 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1F85960 Offset: 0x1F85960 VA: 0x1F85960 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1F859A0 Offset: 0x1F859A0 VA: 0x1F859A0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
