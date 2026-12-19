// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UserControlAxisData // TypeDefIndex: 38813
{

	// Fields
	public Vector3 Direction; // 0x10
	public Vector3 DeltaPos; // 0x1C
	public Vector3 LastDirection; // 0x28
	public UserControlTouchInfo TouchInfo; // 0x38
	public UserControlTouchInfo LastTouchInfo; // 0x40
	[CompilerGenerated]
	private bool <IsEnableAxisX>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <IsEnableAxisY>k__BackingField; // 0x49
	private bool m_IsEnable; // 0x4A
	private bool m_IsTouched; // 0x4B
	private bool m_IsActuallyMoved; // 0x4C
	private bool m_IsCheckUpperPanel; // 0x4D
	[CompilerGenerated]
	private Transform <DragInputBlockingRoot>k__BackingField; // 0x50
	private bool m_HasPopupMask; // 0x58
	private bool m_IsInBegin; // 0x59
	private bool m_IsBegan; // 0x5A
	private Vector3 m_CurrentDeltaValue; // 0x5C
	private Vector3 m_StartScreenPos; // 0x68
	private Vector3 m_CurrentScreenPos; // 0x74
	private bool m_UseButtonAreaRange; // 0x80
	private bool m_UseDirectionOriginOverride; // 0x81
	private Vector3 m_DirectionOriginOverride; // 0x84
	private float m_ActuallyMovedDistance; // 0x90
	public Vector3 SwipeDirection; // 0x94
	private UserControlAxisData.EAxisDataType m_AxisDataType; // 0xA0
	private Dictionary<int, UserButtonArea> m_TouchingThroughArea; // 0xA8
	private bool m_ShouldCheckUGCCustomUITouchThrough; // 0xB0
	private CrossPlatformInputManager.VirtualAxis m_HVirtualAxis; // 0xB8
	private CrossPlatformInputManager.VirtualAxis m_VVirtualAxis; // 0xC0
	private string m_HVirtualName; // 0xC8
	private string m_VVirtualName; // 0xD0
	private UIRoot m_UIRoot; // 0xD8
	private bool m_bIsCheckDisableInputInfo; // 0xE0
	private Dictionary<int, Vector2> m_dicDisableInputInfo; // 0xE8

	// Properties
	public bool IsEnableAxisX { get; set; }
	public bool IsEnableAxisY { get; set; }
	public bool IsAxisEnabled { get; }
	public Transform DragInputBlockingRoot { get; set; }
	public bool HasPopupMask { get; set; }
	public bool IsBegan { get; }
	private UIRoot Root { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x71630EC Offset: 0x71630EC VA: 0x71630EC
	private void set_IsEnableAxisX(bool value) { }

	[CompilerGenerated]
	// RVA: 0x71630F4 Offset: 0x71630F4 VA: 0x71630F4
	public bool get_IsEnableAxisX() { }

	[CompilerGenerated]
	// RVA: 0x71630FC Offset: 0x71630FC VA: 0x71630FC
	private void set_IsEnableAxisY(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7163104 Offset: 0x7163104 VA: 0x7163104
	public bool get_IsEnableAxisY() { }

	// RVA: 0x716310C Offset: 0x716310C VA: 0x716310C
	public bool get_IsAxisEnabled() { }

	[CompilerGenerated]
	// RVA: 0x7163114 Offset: 0x7163114 VA: 0x7163114
	public Transform get_DragInputBlockingRoot() { }

	[CompilerGenerated]
	// RVA: 0x716311C Offset: 0x716311C VA: 0x716311C
	public void set_DragInputBlockingRoot(Transform value) { }

	// RVA: 0x7163124 Offset: 0x7163124 VA: 0x7163124
	public bool get_HasPopupMask() { }

	// RVA: 0x716312C Offset: 0x716312C VA: 0x716312C
	public void set_HasPopupMask(bool value) { }

	// RVA: 0x7163134 Offset: 0x7163134 VA: 0x7163134
	public bool get_IsBegan() { }

	// RVA: 0x716313C Offset: 0x716313C VA: 0x716313C
	public UserControlAxisData.EAxisDataType GetAxisDataType() { }

	// RVA: 0x7159030 Offset: 0x7159030 VA: 0x7159030
	public void .ctor(string hName, string vName, float acturallyMovedDist, UserControlAxisData.EAxisDataType t) { }

	// RVA: 0x7159454 Offset: 0x7159454 VA: 0x7159454
	public void RegisterAxis() { }

	// RVA: 0x715FD04 Offset: 0x715FD04 VA: 0x715FD04
	public int GetTouchFinger() { }

	// RVA: 0x7163144 Offset: 0x7163144 VA: 0x7163144
	private UIRoot get_Root() { }

	// RVA: 0x7163258 Offset: 0x7163258 VA: 0x7163258
	private bool UseButtonAreaRange() { }

	// RVA: 0x71603CC Offset: 0x71603CC VA: 0x71603CC
	public bool IsInRange(Vector3 v) { }

	// RVA: 0x7163274 Offset: 0x7163274 VA: 0x7163274
	private bool IsButtonArea(Vector3 v) { }

	// RVA: 0x71635D4 Offset: 0x71635D4 VA: 0x71635D4
	public bool IsStationary() { }

	// RVA: 0x715F758 Offset: 0x715F758 VA: 0x715F758
	public bool CanTouchingThrough(Vector2 pos, int fingerIndex, int touchIndex, Dictionary<int, TouchHitInfo> hitInfosCache) { }

	// RVA: 0x7163738 Offset: 0x7163738 VA: 0x7163738
	public bool CheckCanTouchThroughUGCCustomUI(GameObject hitObject) { }

	// RVA: 0x7159380 Offset: 0x7159380 VA: 0x7159380
	public void RefreshUGCCustomUITouchThroughCheck() { }

	// RVA: 0x7163820 Offset: 0x7163820 VA: 0x7163820
	public void UpdateValue(Vector3 pos, Vector3 deltaValue) { }

	// RVA: 0x7163834 Offset: 0x7163834 VA: 0x7163834
	public Vector3 GetCurrentScreenPos() { }

	// RVA: 0x7163840 Offset: 0x7163840 VA: 0x7163840
	public bool CheckIsInBegin() { }

	// RVA: 0x71607C8 Offset: 0x71607C8 VA: 0x71607C8
	public void OnBegin(Vector3 startPos, Vector3 deltaPos) { }

	// RVA: 0x7160B2C Offset: 0x7160B2C VA: 0x7160B2C
	public void OnEnd() { }

	// RVA: 0x716092C Offset: 0x716092C VA: 0x716092C
	public void OnMove(Vector3 lastPos, Vector3 curPos) { }

	// RVA: 0x7160A90 Offset: 0x7160A90 VA: 0x7160A90
	public void OnStationary(Vector3 lastPos, Vector3 curPos, bool doFix, float threshold) { }

	// RVA: 0x715C31C Offset: 0x715C31C VA: 0x715C31C
	public void UpdateDirection() { }

	// RVA: 0x7163848 Offset: 0x7163848 VA: 0x7163848
	public Vector3 GetDelta() { }

	// RVA: 0x7163854 Offset: 0x7163854 VA: 0x7163854
	public bool IsTouched() { }

	// RVA: 0x716385C Offset: 0x716385C VA: 0x716385C
	public Vector3 GetStartScreenPos() { }

	// RVA: 0x7163868 Offset: 0x7163868 VA: 0x7163868
	public void SetUseButtonAreaRange(bool enable) { }

	// RVA: 0x7163870 Offset: 0x7163870 VA: 0x7163870
	public void SetDirectionOriginOverride(bool enable, Vector3 origin) { }

	// RVA: 0x716039C Offset: 0x716039C VA: 0x716039C
	public void SetVirtualAxes() { }

	// RVA: 0x7163880 Offset: 0x7163880 VA: 0x7163880
	public void AddTouchingThroughArea(int key, UserButtonArea area) { }

	// RVA: 0x7163954 Offset: 0x7163954 VA: 0x7163954
	public void EnableTouchingThroughArea(int key, bool v) { }

	// RVA: 0x71639E0 Offset: 0x71639E0 VA: 0x71639E0
	public void EnableCheckUpperPanel(bool enable) { }

	// RVA: 0x71639E8 Offset: 0x71639E8 VA: 0x71639E8
	public void EnableAxis(bool enable) { }

	// RVA: 0x7163AA4 Offset: 0x7163AA4 VA: 0x7163AA4
	public void EnableAxisX(bool enable) { }

	// RVA: 0x7163AC0 Offset: 0x7163AC0 VA: 0x7163AC0
	public void EnableAxisY(bool enable) { }

	// RVA: 0x716360C Offset: 0x716360C VA: 0x716360C
	private bool CheckDisableInputInfo(int fingerIndex) { }

	// RVA: 0x7163ADC Offset: 0x7163ADC VA: 0x7163ADC
	public void RecordDisableInputInfo(int fingerIndex, Vector2 rawPosition) { }

	// RVA: 0x7163BAC Offset: 0x7163BAC VA: 0x7163BAC
	public void EnableCheckFingerIndexAndRawPosition(bool b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAxisDataType // TypeDefIndex: 38812
{

	// Fields
	public int value__; // 0x0
	public const UserControlAxisData.EAxisDataType Left = 0;
	public const UserControlAxisData.EAxisDataType Right = 1;
	public const UserControlAxisData.EAxisDataType WeaponSlider = 2;
	public const UserControlAxisData.EAxisDataType RouletteSlider = 3;
	public const UserControlAxisData.EAxisDataType MedkitSlider = 4;
	public const UserControlAxisData.EAxisDataType GrenadeSlider = 5;
	public const UserControlAxisData.EAxisDataType AssistMarkSlider = 6;
	public const UserControlAxisData.EAxisDataType BotAgentMarkSlider = 7;
	public const UserControlAxisData.EAxisDataType MapThrowerSlider = 8;
}
