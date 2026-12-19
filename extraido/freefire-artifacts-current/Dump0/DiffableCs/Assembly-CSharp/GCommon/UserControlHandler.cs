// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class UserControlHandler : IEventContext // TypeDefIndex: 38800
{

	// Fields
	private UserControlMapping m_UserControlMapping; // 0x10
	private InputManagerActionMap m_InputManagerActionMap; // 0x18
	private UGCInputSystemActionHandler m_UGCInputSystemActionHandler; // 0x20
	private float[] m_RawDataCache; // 0x28
	private bool m_EnableRotateInputCheck; // 0x30
	private Dictionary<string, int> m_RawKeyCodeCache; // 0x38
	private Dictionary<string, int> m_LastRawRawKeyCodeDataCache; // 0x40
	private Dictionary<string, double> m_LastKeyCodePressTime; // 0x48
	private static readonly Dictionary<int, string> m_GameControlToKeyAction; // 0x0
	public const uint IS_BUTTONENABLE_PLAYERSTATUS = 1;
	public const uint IS_BUTTONENABLE_CAMERAMODE = 2;
	public const uint IS_BUTTONENABLE_FREEVIEW = 4;
	private BitArrayBoolean m_IsButtonEnable; // 0x50
	private BitArrayBoolean m_IsInputEnable; // 0x58
	public const uint IS_MOVE_INPUT_PLAYER = 1;
	public const uint IS_MOVE_INPUT_CAMERAMODE = 2;
	private BitArrayBoolean m_IsMoveInputEnable; // 0x60
	public const uint IS_ROTATE_INPUT_CAMERAMODE = 1;
	private BitArrayBoolean m_IsRotateInputEnable; // 0x68
	private UserControlAxisData[] m_AxisData; // 0x70
	private float[] m_LastRawDataCache; // 0x78
	private bool m_IsUserControlChanged; // 0x80
	public bool IsUGCInteractWithHUD; // 0x81
	private UserControlTouchData m_CurrentTouchData; // 0x88
	private bool m_EnableRecordTouchInfo; // 0x90
	private bool m_EnableFixStationaryAxisMoving; // 0x91
	private float m_FixStationaryAxisMovingThreshold; // 0x94
	private int m_FingerInDashArea; // 0x98
	private bool m_LockFingerInDashArea; // 0x9C
	private float m_MistakenlyTouchCheckTime; // 0xA0
	[CompilerGenerated]
	private bool <DashByMovingJoystick>k__BackingField; // 0xA4
	public const int SPEEDUP_LOCK_THRESHOLD = 3;
	public static float m_resolutionResetScale; // 0x8
	private float[] m_aimInputSampleX; // 0xA8
	private float[] m_aimInputSampleY; // 0xB0
	private int m_aimInputSampleHead; // 0xB8
	private int m_aimInputSampleFilled; // 0xBC
	private int m_aimInputSampleTickCounter; // 0xC0
	private int m_LastButtonChangedFc; // 0xC4
	private bool m_UseCachedButtons; // 0xC8
	private bool m_AllowForceCheckBtnChange; // 0xC9
	private CrossPlatformInputManager.VirtualButton[] m_CachedButtons; // 0xD0
	private Vector2 m_MouseInputRawPosition; // 0xD8
	private Dictionary<int, Vector2> m_FingerRawPosDict; // 0xE0
	private Dictionary<int, bool> m_FingerRawPosConflictWithButtonDict; // 0xE8
	public bool UsingPreNormailizeDirection; // 0xF0
	public bool UsingFixDirection; // 0xF1
	public bool EnableZAxis; // 0xF2
	private UIModelSetting m_ModelSetting; // 0xF8
	private bool m_HasAxisHandled; // 0x100
	private Dictionary<int, TouchHitInfo> m_HitInfosCache; // 0x108
	private ObjectPool<TouchHitInfo> m_TouchInfoPool; // 0x110

	// Properties
	public float[] RawDataCache { get; set; }
	public bool DashByMovingJoystick { get; set; }

	// Methods

	// RVA: 0x7156BCC Offset: 0x7156BCC VA: 0x7156BCC
	private void HandleAction(float gameTime = 0, float deltaTime = 0) { }

	// RVA: 0x7156BD0 Offset: 0x7156BD0 VA: 0x7156BD0
	public float[] get_RawDataCache() { }

	// RVA: 0x7156BD8 Offset: 0x7156BD8 VA: 0x7156BD8
	private void set_RawDataCache(float[] value) { }

	[CompilerGenerated]
	// RVA: 0x7156BDC Offset: 0x7156BDC VA: 0x7156BDC
	public bool get_DashByMovingJoystick() { }

	[CompilerGenerated]
	// RVA: 0x7156BE4 Offset: 0x7156BE4 VA: 0x7156BE4
	public void set_DashByMovingJoystick(bool value) { }

	// RVA: 0x7156BEC Offset: 0x7156BEC VA: 0x7156BEC
	public void .ctor() { }

	// RVA: 0x7157F30 Offset: 0x7157F30 VA: 0x7157F30
	public void .ctor(bool isLocalPlayerAndUGCMode) { }

	// RVA: 0x7157FB8 Offset: 0x7157FB8 VA: 0x7157FB8
	public void CacheButtons() { }

	// RVA: 0x71581F4 Offset: 0x71581F4 VA: 0x71581F4
	public void SetRecordTouchInfoEnable(bool enable) { }

	// RVA: 0x715844C Offset: 0x715844C VA: 0x715844C
	public void SetFixStationaryAxisMoving(bool enable, float threshold) { }

	// RVA: 0x7158458 Offset: 0x7158458 VA: 0x7158458
	public void SetButtonEnable(uint flag, bool enable) { }

	// RVA: 0x7158474 Offset: 0x7158474 VA: 0x7158474
	public bool IsLockPlayerMovement() { }

	// RVA: 0x715847C Offset: 0x715847C VA: 0x715847C
	public bool IsLockCameraRotation() { }

	// RVA: 0x7158484 Offset: 0x7158484 VA: 0x7158484
	public bool IsLockKeyAction(string kcMapName) { }

	// RVA: 0x715848C Offset: 0x715848C VA: 0x715848C
	public void SetInputEnable(EInputEnableReason reason, bool enable) { }

	[Obsolete("Please Use SetInputEnable(EInputEnableReason, bool)", false)]
	// RVA: 0x71586A0 Offset: 0x71586A0 VA: 0x71586A0
	public void SetInputEnable(bool enable) { }

	// RVA: 0x715850C Offset: 0x715850C VA: 0x715850C
	public void ClearAllAxisInput() { }

	// RVA: 0x7158998 Offset: 0x7158998 VA: 0x7158998
	public bool GetInputState() { }

	// RVA: 0x71589A4 Offset: 0x71589A4 VA: 0x71589A4
	public void EnableMoveInput(uint flag, bool enable) { }

	// RVA: 0x71589C0 Offset: 0x71589C0 VA: 0x71589C0
	public void EnableRotateInput(uint flag, bool enable) { }

	// RVA: 0x7158AA8 Offset: 0x7158AA8 VA: 0x7158AA8
	public bool IsRotateInputEnable() { }

	// RVA: 0x71588F8 Offset: 0x71588F8 VA: 0x71588F8
	public void ResetButton(int key) { }

	// RVA: 0x7158CEC Offset: 0x7158CEC VA: 0x7158CEC
	public void EnableRotateInputCheck(bool enable) { }

	// RVA: 0x7158AB4 Offset: 0x7158AB4 VA: 0x7158AB4
	private void VerifyRotateInputCheckBuf() { }

	// RVA: 0x7158BD0 Offset: 0x7158BD0 VA: 0x7158BD0
	private void SetRotateInputCheckBuf() { }

	// RVA: 0x7158DD4 Offset: 0x7158DD4 VA: 0x7158DD4
	public void ResetPressedDirty() { }

	// RVA: 0x7158E14 Offset: 0x7158E14 VA: 0x7158E14
	public void ResetButtonClick() { }

	// RVA: 0x7158E54 Offset: 0x7158E54 VA: 0x7158E54
	public void AddAxisData(int hKey, int vKey, float acturallyMovedDist, UserControlAxisData.EAxisDataType t) { }

	// RVA: 0x7159318 Offset: 0x7159318 VA: 0x7159318
	public void RefreshAxisData() { }

	// RVA: 0x7159550 Offset: 0x7159550 VA: 0x7159550
	public void UpdateAxis(float gameTime = 0, float deltaTime = 0) { }

	// RVA: 0x715AA24 Offset: 0x715AA24 VA: 0x715AA24
	public void UpdateRawDataCache(int axisIndex) { }

	// RVA: 0x715AB78 Offset: 0x715AB78 VA: 0x715AB78
	public void Update(float gameTime = 0, float deltaTime = 0) { }

	// RVA: 0x715CD58 Offset: 0x715CD58 VA: 0x715CD58
	public void UpdateRightAxis() { }

	// RVA: 0x715CAC8 Offset: 0x715CAC8 VA: 0x715CAC8
	public void SampleAimInput() { }

	// RVA: 0x715CFA8 Offset: 0x715CFA8 VA: 0x715CFA8
	public void FillAimInputSamples(List<float> dst) { }

	// RVA: 0x715C4E4 Offset: 0x715C4E4 VA: 0x715C4E4
	private void RecordTouchInfo() { }

	// RVA: 0x715D6D0 Offset: 0x715D6D0 VA: 0x715D6D0
	public bool IsButtonDown(int key) { }

	// RVA: 0x715D72C Offset: 0x715D72C VA: 0x715D72C
	public bool IsButtonDown(string kcMapName) { }

	// RVA: 0x715D734 Offset: 0x715D734 VA: 0x715D734
	public bool IsButtonReleased(int key) { }

	// RVA: 0x715D73C Offset: 0x715D73C VA: 0x715D73C
	public bool IsButtonReleased(int key, bool checkPressedDirty) { }

	// RVA: 0x715D8E8 Offset: 0x715D8E8 VA: 0x715D8E8
	public bool IsKeyActionReleased(string kcMapName) { }

	// RVA: 0x715D9DC Offset: 0x715D9DC VA: 0x715D9DC
	public bool IsButtonPressed(int key) { }

	// RVA: 0x715DC08 Offset: 0x715DC08 VA: 0x715DC08
	private bool IsUseButtonClick(int key) { }

	// RVA: 0x715DCEC Offset: 0x715DCEC VA: 0x715DCEC
	public bool IsButtonClick(int key) { }

	// RVA: 0x715DD30 Offset: 0x715DD30 VA: 0x715DD30
	public bool IsKeyActionPressed(string kcMapName) { }

	// RVA: 0x715DF80 Offset: 0x715DF80 VA: 0x715DF80
	public bool IsKeyActionDoubleClick(string kcMapName) { }

	// RVA: 0x715E18C Offset: 0x715E18C VA: 0x715E18C
	public bool HaveRecoredTouchPosition() { }

	// RVA: 0x715E348 Offset: 0x715E348 VA: 0x715E348
	public Vector3 GetRecordedTouchPosition() { }

	// RVA: 0x715E4B8 Offset: 0x715E4B8 VA: 0x715E4B8
	public bool IsUserControlChanged() { }

	// RVA: 0x715E4C0 Offset: 0x715E4C0 VA: 0x715E4C0
	public Vector3 GetDirectionLeft() { }

	// RVA: 0x715E570 Offset: 0x715E570 VA: 0x715E570
	public Vector3 GetAxisDeltaLeft() { }

	// RVA: 0x715E5A8 Offset: 0x715E5A8 VA: 0x715E5A8
	public Vector3 GetDirectionRight() { }

	// RVA: 0x715E65C Offset: 0x715E65C VA: 0x715E65C
	public Vector3 GetAxisDeltaRight() { }

	// RVA: 0x715CEF4 Offset: 0x715CEF4 VA: 0x715CEF4
	public Vector3 GetCurrentScreenPosRight() { }

	// RVA: 0x715CEBC Offset: 0x715CEBC VA: 0x715CEBC
	public bool IsTouchedRight() { }

	// RVA: 0x715E710 Offset: 0x715E710 VA: 0x715E710
	public Vector3 GetDirectionWeaponSlider() { }

	// RVA: 0x715E898 Offset: 0x715E898 VA: 0x715E898
	public Vector3 GetAxisDeltaWeaponSlider() { }

	// RVA: 0x715E8D4 Offset: 0x715E8D4 VA: 0x715E8D4
	public UserControlAxisData GetAxisData(int axisIndex) { }

	// RVA: 0x715E908 Offset: 0x715E908 VA: 0x715E908
	public Vector3 GetShiftedDirectionWithCamera(Camera camera, int axisIndex = 0) { }

	// RVA: 0x715C904 Offset: 0x715C904 VA: 0x715C904
	private bool IsAxisChanged(Vector3 curVec, Vector3 lastVec) { }

	// RVA: 0x715F47C Offset: 0x715F47C VA: 0x715F47C
	private bool CheckMistakenlyTouchMovingJoystick(Vector3 pos, UserControlAxisData axisData) { }

	// RVA: 0x715F5D0 Offset: 0x715F5D0 VA: 0x715F5D0
	private bool CheckMovingJoystickConflictWithButton(UserControlAxisData axisData, Vector2 rawPos, int fingerId) { }

	// RVA: 0x7159CAC Offset: 0x7159CAC VA: 0x7159CAC
	private void UpdateInputRawPosition() { }

	// RVA: 0x7159EB4 Offset: 0x7159EB4 VA: 0x7159EB4
	private void UpdateSingleAxis(int axisIndex, Dictionary<int, TouchHitInfo> hitInfosCache, ref bool inited) { }

	// RVA: 0x715FD20 Offset: 0x715FD20 VA: 0x715FD20
	private bool OnTouchBegin(UserControlAxisData axisData) { }

	// RVA: 0x715FE50 Offset: 0x715FE50 VA: 0x715FE50
	private bool OnTouchMove(UserControlAxisData axisData) { }

	// RVA: 0x7160104 Offset: 0x7160104 VA: 0x7160104
	private bool OnTouchStationary(UserControlAxisData axisData) { }

	// RVA: 0x715FF94 Offset: 0x715FF94 VA: 0x715FF94
	private bool OnTouchEnd(UserControlAxisData axisData) { }

	// RVA: 0x7160860 Offset: 0x7160860 VA: 0x7160860
	private void UpdateSpeedUpStates(UserControlAxisData axisData, TouchPhase tp) { }

	// RVA: 0x71602C8 Offset: 0x71602C8 VA: 0x71602C8
	public void CleanupTouchData(UserControlAxisData axisData) { }

	// RVA: 0x7160BF4 Offset: 0x7160BF4 VA: 0x7160BF4
	public void SetFingerDashArea(int area) { }

	// RVA: 0x715F5B0 Offset: 0x715F5B0 VA: 0x715F5B0
	public bool IsFingerInDashArea() { }

	// RVA: 0x7160BFC Offset: 0x7160BFC VA: 0x7160BFC
	public void SetLockFingerInDashArea(bool isLock) { }

	// RVA: 0x7160C04 Offset: 0x7160C04 VA: 0x7160C04
	public bool IsActionAcitve(CHHDNNGALJF action) { }

	// RVA: 0x715C434 Offset: 0x715C434 VA: 0x715C434
	private float GetUGCMoveActionValue(CHHDNNGALJF action, Vector2 direction) { }

	// RVA: 0x715A7D4 Offset: 0x715A7D4 VA: 0x715A7D4
	private bool IsKeyInputOverride(int keyCode) { }

	// RVA: 0x7160C14 Offset: 0x7160C14 VA: 0x7160C14
	public void OnDestroy() { }

	// RVA: 0x715871C Offset: 0x715871C VA: 0x715871C
	public void ClearAxisData(int axisIndex) { }

	// RVA: 0x7160C24 Offset: 0x7160C24 VA: 0x7160C24
	private static void .cctor() { }
}
