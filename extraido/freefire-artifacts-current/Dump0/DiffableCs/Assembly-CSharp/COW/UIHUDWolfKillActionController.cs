// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDWolfKillActionController : UIBaseController // TypeDefIndex: 24042
{

	// Fields
	private UIHUDWolfKillActionView m_View; // 0xB0
	private HMGPJFPFGNN m_TargetID; // 0xB8
	private bool m_IsInCD; // 0xD0
	private float m_CDEndTime; // 0xD4

	// Methods

	// RVA: 0x424BCCC Offset: 0x424BCCC VA: 0x424BCCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x424BD78 Offset: 0x424BD78 VA: 0x424BD78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x424C078 Offset: 0x424C078 VA: 0x424C078 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x424C198 Offset: 0x424C198 VA: 0x424C198
	private void Update() { }

	// RVA: 0x424C334 Offset: 0x424C334 VA: 0x424C334
	private void UpdateValid() { }

	// RVA: 0x424C7B4 Offset: 0x424C7B4 VA: 0x424C7B4
	private void ChooseNewTarget() { }

	// RVA: 0x424C650 Offset: 0x424C650 VA: 0x424C650
	private bool IsPlayerValidTarget(Player player) { }

	// RVA: 0x424CBCC Offset: 0x424CBCC VA: 0x424CBCC
	private bool CheckInKillRange(Vector3 targetPos) { }

	// RVA: 0x424C200 Offset: 0x424C200 VA: 0x424C200
	private void UpdateCD() { }

	// RVA: 0x424CD54 Offset: 0x424CD54 VA: 0x424CD54
	private void StopCD() { }

	// RVA: 0x424C5D4 Offset: 0x424C5D4 VA: 0x424C5D4
	private void OnActionEnable(bool isEnable) { }

	// RVA: 0x424CDD4 Offset: 0x424CDD4 VA: 0x424CDD4
	private void Kill() { }

	// RVA: 0x424D204 Offset: 0x424D204 VA: 0x424D204
	private void PlayKillEffect(Vector3 beginPos, Vector3 targetPos) { }

	// RVA: 0x424D524 Offset: 0x424D524 VA: 0x424D524
	private void OnKillCd(int value) { }

	// RVA: 0x424D5C8 Offset: 0x424D5C8 VA: 0x424D5C8
	public UIButton GetTutorialBtn() { }

	// RVA: 0x424D688 Offset: 0x424D688 VA: 0x424D688
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x424D750 Offset: 0x424D750 VA: 0x424D750
	public void .ctor() { }

	// RVA: 0x424D808 Offset: 0x424D808 VA: 0x424D808
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x424D810 Offset: 0x424D810 VA: 0x424D810
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 24041
{

	// Fields
	public GameObject flyEffect; // 0x10
	public Vector3 targetPos; // 0x18

	// Methods

	// RVA: 0x424D51C Offset: 0x424D51C VA: 0x424D51C
	public void .ctor() { }

	// RVA: 0x424D818 Offset: 0x424D818 VA: 0x424D818
	internal void <PlayKillEffect>b__0() { }
}
