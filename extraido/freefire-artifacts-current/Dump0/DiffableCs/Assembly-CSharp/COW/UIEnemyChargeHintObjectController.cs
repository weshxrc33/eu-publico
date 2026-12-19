// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIEnemyChargeHintObjectController : UIBaseController // TypeDefIndex: 20437
{

	// Fields
	private UIEnemyChargeHintObjectView m_View; // 0xB0
	private HMGPJFPFGNN m_TargetPlayerID; // 0xB8
	private float m_distance; // 0xD0
	private bool m_IsFireAndNoBlood; // 0xD4
	private float m_StartTime; // 0xD8

	// Properties
	public HMGPJFPFGNN TargePlayerID { get; }
	public float StartTime { get; }

	// Methods

	// RVA: 0x3096430 Offset: 0x3096430 VA: 0x3096430
	public static ResourceID GetResourceID() { }

	// RVA: 0x30964DC Offset: 0x30964DC VA: 0x30964DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3096678 Offset: 0x3096678 VA: 0x3096678
	public HMGPJFPFGNN get_TargePlayerID() { }

	// RVA: 0x30966EC Offset: 0x30966EC VA: 0x30966EC
	public float get_StartTime() { }

	// RVA: 0x309674C Offset: 0x309674C VA: 0x309674C
	public void SetInfo(HMGPJFPFGNN playerID, float distance, float startTime, bool isFireAndNoBlood) { }

	// RVA: 0x3096824 Offset: 0x3096824 VA: 0x3096824
	public void UpdateStatus(float distance) { }

	// RVA: 0x3096AAC Offset: 0x3096AAC VA: 0x3096AAC
	public void ResetIconRotation() { }

	// RVA: 0x3096B58 Offset: 0x3096B58 VA: 0x3096B58
	public void .ctor() { }

	// RVA: 0x3096C0C Offset: 0x3096C0C VA: 0x3096C0C
	public void <>iFixBaseProxy_OnUIInit() { }
}
