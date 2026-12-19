// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class AdminAbuseShareScene // TypeDefIndex: 15680
{

	// Fields
	private static readonly string[] m_AvatarLayers; // 0x0
	private static readonly Vector3 m_OffscreenOrigin; // 0x8
	private const float ClothReadyTimeoutSeconds = 8;
	private const float ClothExtraAmbient = 0.25;
	private const float SkinExtraAmbient = 0.1;
	private const float ShadowDistance = 20;
	private const int NoShadowSlotIndex = 2;
	private const int TiltedShadowPlaneSlotIndex = 0;
	private const float TiltedShadowPlaneAngleX = 76;
	private readonly MonoBehaviour m_CoroutineHost; // 0x10
	private AdminAbuseShareDisplaySettings m_Settings; // 0x18
	private GameObject m_Root; // 0x20
	private GameObject m_CameraObject; // 0x28
	private Camera m_Camera; // 0x30
	private List<Light> m_Lights; // 0x38
	private List<Light> m_ShadowLightTemplates; // 0x40
	private MeshRenderer m_ShadowPlaneTemplate; // 0x48
	private UIMaleAvatar[] m_Avatars; // 0x50
	private AdminAbuseSharePlayerData[] m_SlotPlayers; // 0x58
	private Coroutine m_BuildCoroutine; // 0x60
	private AdminAbuseMatchResultData m_BuiltData; // 0x68
	private Action<bool> m_OnReady; // 0x70
	private readonly List<Shader> m_RaisedShaders; // 0x78
	private bool m_IsRenderStateOverridden; // 0x80
	private float m_SavedClothAmbient; // 0x84
	private float m_SavedSkinAmbient; // 0x88
	private float m_SavedShadowDistance; // 0x8C

	// Properties
	public bool IsBuilding { get; }
	public Camera SceneCamera { get; }

	// Methods

	// RVA: 0x1A464C8 Offset: 0x1A464C8 VA: 0x1A464C8
	public bool get_IsBuilding() { }

	// RVA: 0x1A46528 Offset: 0x1A46528 VA: 0x1A46528
	public Camera get_SceneCamera() { }

	// RVA: 0x1A46580 Offset: 0x1A46580 VA: 0x1A46580
	public void SetLightsEnabled(bool enabled) { }

	// RVA: 0x1A4674C Offset: 0x1A4674C VA: 0x1A4674C
	public void .ctor(MonoBehaviour coroutineHost, AdminAbuseShareDisplaySettings settings) { }

	// RVA: 0x1A46808 Offset: 0x1A46808 VA: 0x1A46808
	public void SetDisplaySettings(AdminAbuseShareDisplaySettings settings) { }

	// RVA: 0x1A46870 Offset: 0x1A46870 VA: 0x1A46870
	public bool Build(AdminAbuseMatchResultData data, Action<bool> onReady) { }

	// RVA: 0x1A46C50 Offset: 0x1A46C50 VA: 0x1A46C50
	public Vector3 GetNamePosition(int playerIndex) { }

	// RVA: 0x1A46AE0 Offset: 0x1A46AE0 VA: 0x1A46AE0
	public void CancelBuild() { }

	// RVA: 0x1A471EC Offset: 0x1A471EC VA: 0x1A471EC
	public void Cleanup() { }

	// RVA: 0x1A47254 Offset: 0x1A47254 VA: 0x1A47254
	private void CompleteBuild(bool success) { }

	// RVA: 0x1A47310 Offset: 0x1A47310 VA: 0x1A47310
	private void AbortBuild(string reason) { }

	[IteratorStateMachine]
	// RVA: 0x1A46B84 Offset: 0x1A46B84 VA: 0x1A46B84
	private IEnumerator BuildScene(List<AdminAbuseSharePlayerData> players) { }

	// RVA: 0x1A47470 Offset: 0x1A47470 VA: 0x1A47470
	private bool ValidatePlayers(List<AdminAbuseSharePlayerData> players) { }

	// RVA: 0x1A478EC Offset: 0x1A478EC VA: 0x1A478EC
	private void TryAttachWeaponModel(UIMaleAvatar avatar, uint weaponId, uint weaponSkinId) { }

	// RVA: 0x1A47E10 Offset: 0x1A47E10 VA: 0x1A47E10
	private bool AreAvatarsCriticallyReady() { }

	// RVA: 0x1A47F78 Offset: 0x1A47F78 VA: 0x1A47F78
	private bool AreAvatarsReady() { }

	// RVA: 0x1A48054 Offset: 0x1A48054 VA: 0x1A48054
	private void SampleCameraAnimation() { }

	// RVA: 0x1A481E8 Offset: 0x1A481E8 VA: 0x1A481E8
	private void FitCameraToUIRoot() { }

	// RVA: 0x1A48344 Offset: 0x1A48344 VA: 0x1A48344
	private void CreateShadowLights(int layer) { }

	// RVA: 0x1A48580 Offset: 0x1A48580 VA: 0x1A48580
	private void RaiseShaderLod(UIMaleAvatar avatar) { }

	// RVA: 0x1A488C4 Offset: 0x1A488C4 VA: 0x1A488C4
	private void CreateShadowPlane(UIMaleAvatar avatar, int layer, int slotIndex) { }

	// RVA: 0x1A48A90 Offset: 0x1A48A90 VA: 0x1A48A90
	private void ApplyShape(UIMaleAvatar avatar, AdminAbuseSharePlayerData player) { }

	// RVA: 0x1A46EAC Offset: 0x1A46EAC VA: 0x1A46EAC
	private void CleanupScene() { }

	// RVA: 0x1A48D84 Offset: 0x1A48D84 VA: 0x1A48D84
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BuildScene>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15679
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AdminAbuseShareScene <>4__this; // 0x20
	public List<AdminAbuseSharePlayerData> players; // 0x28
	private float <clothWaitStart>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1A47444 Offset: 0x1A47444 VA: 0x1A47444
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1A48EEC Offset: 0x1A48EEC VA: 0x1A48EEC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A48EF0 Offset: 0x1A48EF0 VA: 0x1A48EF0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1A4A4B4 Offset: 0x1A4A4B4 VA: 0x1A4A4B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1A4A4BC Offset: 0x1A4A4BC VA: 0x1A4A4BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1A4A4FC Offset: 0x1A4A4FC VA: 0x1A4A4FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
