// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudWarningHint : MonoBehaviour // TypeDefIndex: 27793
{

	// Fields
	public UISprite m_NearArc; // 0x20
	public UISprite m_NearIcon; // 0x28
	public UISprite m_FarArc; // 0x30
	public UISprite m_FarIcon; // 0x38
	private HMGPJFPFGNN m_TargetPlayer; // 0x40
	private WarningHintData m_hintData; // 0x58
	private float m_distance; // 0x60
	private float m_ExpireTime; // 0x64
	private bool m_LongLast; // 0x68
	private bool m_PosFixed; // 0x69
	private bool m_NeedCalDelta; // 0x6A
	private bool m_IsFireAndNoBlood; // 0x6B
	private bool m_IconFixRotation; // 0x6C
	private uint m_ForceFieldID; // 0x70

	// Properties
	public uint ForceFieldID { get; set; }
	public bool PosFixed { get; }
	public float ExpireTime { get; }
	public int Priority { get; }
	public int HintType { get; }
	public HMGPJFPFGNN TargePlayer { get; }
	public bool LongLast { get; }
	public bool IconFixRotation { get; }

	// Methods

	// RVA: 0x4F888C8 Offset: 0x4F888C8 VA: 0x4F888C8
	public uint get_ForceFieldID() { }

	// RVA: 0x4F88928 Offset: 0x4F88928 VA: 0x4F88928
	public void set_ForceFieldID(uint value) { }

	// RVA: 0x4F88990 Offset: 0x4F88990 VA: 0x4F88990
	public bool get_PosFixed() { }

	// RVA: 0x4F889F0 Offset: 0x4F889F0 VA: 0x4F889F0
	public float get_ExpireTime() { }

	// RVA: 0x4F88A50 Offset: 0x4F88A50 VA: 0x4F88A50
	public int get_Priority() { }

	// RVA: 0x4F88AB8 Offset: 0x4F88AB8 VA: 0x4F88AB8
	public int get_HintType() { }

	// RVA: 0x4F88B20 Offset: 0x4F88B20 VA: 0x4F88B20
	public HMGPJFPFGNN get_TargePlayer() { }

	// RVA: 0x4F88B94 Offset: 0x4F88B94 VA: 0x4F88B94
	public bool get_LongLast() { }

	// RVA: 0x4F88BF4 Offset: 0x4F88BF4 VA: 0x4F88BF4
	public bool get_IconFixRotation() { }

	// RVA: 0x4F88C54 Offset: 0x4F88C54 VA: 0x4F88C54
	public void SetInfo(HMGPJFPFGNN player, WarningHintData hinData, float distance, bool longLast, bool posFixed = false, bool needCalDelta = false, bool isFireAndNoBlood = false, bool iconFixRotation = false) { }

	// RVA: 0x4F892A8 Offset: 0x4F892A8 VA: 0x4F892A8
	public void ResetExpireTime() { }

	// RVA: 0x4F88DEC Offset: 0x4F88DEC VA: 0x4F88DEC
	public void UpdateStatus(float distance) { }

	// RVA: 0x4F89364 Offset: 0x4F89364 VA: 0x4F89364
	public void SetLocalRotation(Quaternion quaternion) { }

	// RVA: 0x4F89548 Offset: 0x4F89548 VA: 0x4F89548
	public void .ctor() { }
}
