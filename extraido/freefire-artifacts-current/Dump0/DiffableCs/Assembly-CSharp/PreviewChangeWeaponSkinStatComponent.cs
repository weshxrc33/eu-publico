// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("")]
public class PreviewChangeWeaponSkinStatComponent : MonoBehaviour // TypeDefIndex: 498
{

	// Fields
	public GameObject WeaponA; // 0x20
	public GameObject WeaponB; // 0x28
	public GameObject WeaponC; // 0x30
	private GameObject m_GameObject; // 0x38
	private uint m_SkinA; // 0x40
	private uint m_SkinB; // 0x44
	private uint m_SkinC; // 0x48
	private int m_CurIndex; // 0x4C
	private const float SWITCH_INTERVAL = 4;
	private uint m_loopTimes; // 0x50
	private bool m_TickStart; // 0x54
	private bool m_TickInit; // 0x55
	private float m_TickTime; // 0x58
	private bool m_PlayAnim; // 0x5C
	private double m_AnimTime; // 0x60
	private double m_AnimInternal; // 0x68

	// Methods

	// RVA: 0x3FA1840 Offset: 0x3FA1840 VA: 0x3FA1840
	private void Awake() { }

	// RVA: 0x3FA1964 Offset: 0x3FA1964 VA: 0x3FA1964
	private void OnDestroy() { }

	// RVA: 0x3FA1A88 Offset: 0x3FA1A88 VA: 0x3FA1A88
	private void OnChildModelCreated(WeaponskinswitchChildModelCreatedContext ctx) { }

	// RVA: 0x3FA1BEC Offset: 0x3FA1BEC VA: 0x3FA1BEC
	public void StartToLoopPerview(GameObject goA, GameObject goB, GameObject goC, uint skinA, uint skinB, uint skinC) { }

	// RVA: 0x3FA235C Offset: 0x3FA235C VA: 0x3FA235C
	public void StartToLoopPreviewOnce(GameObject goA, GameObject goB, bool skipAnim = false) { }

	// RVA: 0x3FA25B0 Offset: 0x3FA25B0 VA: 0x3FA25B0
	public void StartToLoopPreviewOnceInMulti(GameObject goA, GameObject goB, GameObject goC, bool skipAnim = false) { }

	// RVA: 0x3FA28F0 Offset: 0x3FA28F0 VA: 0x3FA28F0
	public uint GetCurrentShowingWeaponSkinId() { }

	// RVA: 0x3FA2928 Offset: 0x3FA2928 VA: 0x3FA2928
	private void Update() { }

	// RVA: 0x3FA2088 Offset: 0x3FA2088 VA: 0x3FA2088
	private void SetWeaponCVisible(bool isVisible) { }

	// RVA: 0x3FA1FC8 Offset: 0x3FA1FC8 VA: 0x3FA1FC8
	private void SetWeaponBVisible(bool isVisible) { }

	// RVA: 0x3FA1F08 Offset: 0x3FA1F08 VA: 0x3FA1F08
	private void SetWeaponAVisible(bool isVisible) { }

	// RVA: 0x3FA2148 Offset: 0x3FA2148 VA: 0x3FA2148
	public void CheckAnim(bool needSkipAnim = false, bool isFindInChildren = true) { }

	// RVA: 0x3FA2B98 Offset: 0x3FA2B98 VA: 0x3FA2B98
	private void OnEnable() { }

	// RVA: 0x3FA2BA4 Offset: 0x3FA2BA4 VA: 0x3FA2BA4
	private void OnDisable() { }

	// RVA: 0x3FA2BAC Offset: 0x3FA2BAC VA: 0x3FA2BAC
	public void .ctor() { }
}
