// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHud3DHint : MonoBehaviour // TypeDefIndex: 21069
{

	// Fields
	public MeshRenderer m_MeshRenderer; // 0x20
	public Transform m_VFXContainer; // 0x28
	private HMGPJFPFGNN m_TargetPlayer; // 0x30
	private ResourceID m_ResID; // 0x48
	private float m_StartTime; // 0x4C
	private Vector3 m_Pos; // 0x50
	private VisualInstanceHolder m_VFXHolder; // 0x60
	private GameObject m_VFX; // 0x68
	private InGameHint3DManager.EHint3DType m_Hint3DType; // 0x70
	private WarningHintData m_hintData; // 0x78
	private bool m_LongLast; // 0x80
	private bool m_PosFixed; // 0x81
	private bool m_IsValid; // 0x82

	// Properties
	public float StartTime { get; }
	public HMGPJFPFGNN TargePlayer { get; }
	public ResourceID ResID { get; }
	public Vector3 Pos { get; }
	public GameObject VFX { get; }
	public InGameHint3DManager.EHint3DType Hint3DType { get; }
	public float ExpireTime { get; }
	public bool LongLast { get; }
	public bool PosFixed { get; }
	public bool IsValid { get; set; }

	// Methods

	// RVA: 0x33C309C Offset: 0x33C309C VA: 0x33C309C
	public float get_StartTime() { }

	// RVA: 0x33C30FC Offset: 0x33C30FC VA: 0x33C30FC
	public HMGPJFPFGNN get_TargePlayer() { }

	// RVA: 0x33C3168 Offset: 0x33C3168 VA: 0x33C3168
	public ResourceID get_ResID() { }

	// RVA: 0x33C31C0 Offset: 0x33C31C0 VA: 0x33C31C0
	public Vector3 get_Pos() { }

	// RVA: 0x33C3220 Offset: 0x33C3220 VA: 0x33C3220
	public GameObject get_VFX() { }

	// RVA: 0x33C3278 Offset: 0x33C3278 VA: 0x33C3278
	public InGameHint3DManager.EHint3DType get_Hint3DType() { }

	[IDTag(0)]
	// RVA: 0x33C32D0 Offset: 0x33C32D0 VA: 0x33C32D0
	public void SetHitHintInfo(HMGPJFPFGNN player, ResourceID resId, InGameHint3DManager.EHint3DType hint3DType) { }

	[IDTag(1)]
	// RVA: 0x33C33E4 Offset: 0x33C33E4 VA: 0x33C33E4
	public void SetHitHintInfo(HMGPJFPFGNN player, ResourceID resId, InGameHint3DManager.EHint3DType hint3DType, Vector3 fixedPos) { }

	// RVA: 0x33C34D0 Offset: 0x33C34D0 VA: 0x33C34D0
	public void ResetHitHintInfo() { }

	// RVA: 0x33C368C Offset: 0x33C368C VA: 0x33C368C
	public float get_ExpireTime() { }

	// RVA: 0x33C3710 Offset: 0x33C3710 VA: 0x33C3710
	public bool get_LongLast() { }

	// RVA: 0x33C3770 Offset: 0x33C3770 VA: 0x33C3770
	public bool get_PosFixed() { }

	// RVA: 0x33C37D0 Offset: 0x33C37D0 VA: 0x33C37D0
	public void ResetExpireTime() { }

	// RVA: 0x33C387C Offset: 0x33C387C VA: 0x33C387C
	public void SetFireHintInfo(HMGPJFPFGNN player, WarningHintData hintData, bool longLast, bool postionFixed, ResourceID resId, Vector3 pos) { }

	// RVA: 0x33C39E0 Offset: 0x33C39E0 VA: 0x33C39E0
	public void ResetFireHintInfo() { }

	// RVA: 0x33C3B30 Offset: 0x33C3B30 VA: 0x33C3B30
	public bool get_IsValid() { }

	// RVA: 0x33C3B90 Offset: 0x33C3B90 VA: 0x33C3B90
	public void set_IsValid(bool value) { }

	[IDTag(0)]
	// RVA: 0x33C3BF8 Offset: 0x33C3BF8 VA: 0x33C3BF8
	public void SetGrenadeHintInfo(ResourceID resId, bool isValid, HMGPJFPFGNN playerId) { }

	[IDTag(1)]
	// RVA: 0x33C3CB8 Offset: 0x33C3CB8 VA: 0x33C3CB8
	public void SetGrenadeHintInfo(ResourceID resId, bool isValid, Vector3 pos) { }

	// RVA: 0x33C3D78 Offset: 0x33C3D78 VA: 0x33C3D78
	public void RefreshGrenadeHintInfo(bool isValid, Vector3 pos) { }

	// RVA: 0x33C3E18 Offset: 0x33C3E18 VA: 0x33C3E18
	public void ResetGrenadeHintInfo() { }

	// RVA: 0x33C3F50 Offset: 0x33C3F50 VA: 0x33C3F50
	public void SetEnemyReviveHintInfo(ResourceID resId) { }

	// RVA: 0x33C3FC0 Offset: 0x33C3FC0 VA: 0x33C3FC0
	public void ResetEnemyReviveHintInfo() { }

	// RVA: 0x33C406C Offset: 0x33C406C VA: 0x33C406C
	public void SetEnemyChargeHintInfo(HMGPJFPFGNN player, ResourceID resId, float startTime) { }

	// RVA: 0x33C4138 Offset: 0x33C4138 VA: 0x33C4138
	public void ResetEnemyChargeHintInfo() { }

	// RVA: 0x33C422C Offset: 0x33C422C VA: 0x33C422C
	private VisualInstanceHolder EnsureVisualInstanceHolder() { }

	// RVA: 0x33C3608 Offset: 0x33C3608 VA: 0x33C3608
	private void TryReleasePreviousHolder() { }

	// RVA: 0x33C42E4 Offset: 0x33C42E4 VA: 0x33C42E4
	public void CreateVFXOBJ(ResourceID resourceID, Vector3 scale) { }

	// RVA: 0x33C45F8 Offset: 0x33C45F8 VA: 0x33C45F8
	private void OnVFXLoaded(GameObject go) { }

	// RVA: 0x33C4660 Offset: 0x33C4660 VA: 0x33C4660
	public void .ctor() { }
}
