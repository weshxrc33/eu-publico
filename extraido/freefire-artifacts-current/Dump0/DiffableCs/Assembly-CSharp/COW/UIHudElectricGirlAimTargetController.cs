// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudElectricGirlAimTargetController : UIBaseController // TypeDefIndex: 21336
{

	// Fields
	private UIHudElectricGirlAimTargetView m_View; // 0xB0
	private Camera m_GameCamera; // 0xB8
	private Transform m_GameCameraTrans; // 0xC0
	private Transform CachedTransform; // 0xC8
	private JNHPMNJDKEN m_HitObjectInfoCache; // 0xD0
	private Nullable<bool> m_LastCanFind; // 0xD8
	private Nullable<bool> m_LastNeedFind; // 0xDA
	private uint m_AimedPlayerId; // 0xDC
	private Queue<HMGPJFPFGNN> m_NeedCheckPlayerQueue; // 0xE0
	private HMGPJFPFGNN m_NearestPlayerId; // 0xE8
	private Vector3 m_NearestPlayerScreenPos; // 0x100
	private float m_NearestPlayerDisSqr; // 0x10C
	private float m_CfgPlayerMaxDisSqr; // 0x110
	private BDHMHBIEDIL m_ElectricGirlSkill; // 0x118
	private bool m_CalNearestPlayerInScreenFrameInterval; // 0x120

	// Methods

	// RVA: 0x34DF648 Offset: 0x34DF648 VA: 0x34DF648
	public static ResourceID GetResourceID() { }

	// RVA: 0x34DF6F4 Offset: 0x34DF6F4 VA: 0x34DF6F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34DF898 Offset: 0x34DF898 VA: 0x34DF898 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x34DF9FC Offset: 0x34DF9FC VA: 0x34DF9FC Slot: 40
	public override void Hide() { }

	// RVA: 0x34DFABC Offset: 0x34DFABC VA: 0x34DFABC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x34DFB50 Offset: 0x34DFB50 VA: 0x34DFB50
	public void SetData(BDHMHBIEDIL skill) { }

	// RVA: 0x34DFBCC Offset: 0x34DFBCC VA: 0x34DFBCC
	private void LateUpdate() { }

	// RVA: 0x34DFC2C Offset: 0x34DFC2C VA: 0x34DFC2C
	private void FindPlayerToShowUI() { }

	// RVA: 0x34E0424 Offset: 0x34E0424 VA: 0x34E0424
	private void FindNearestTeammateInScreen() { }

	// RVA: 0x34E0018 Offset: 0x34E0018 VA: 0x34E0018
	private Nullable<Vector2> GetPlayerPosInUI(HMGPJFPFGNN playerId, bool checkDisAndObstacle) { }

	// RVA: 0x34E0958 Offset: 0x34E0958 VA: 0x34E0958
	public void .ctor() { }

	// RVA: 0x34E0A10 Offset: 0x34E0A10 VA: 0x34E0A10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34E0A18 Offset: 0x34E0A18 VA: 0x34E0A18
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x34E0A20 Offset: 0x34E0A20 VA: 0x34E0A20
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x34E0A28 Offset: 0x34E0A28 VA: 0x34E0A28
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
