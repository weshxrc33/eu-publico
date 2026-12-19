// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAirdropWeaponMarkController : UIHudNameBaseController // TypeDefIndex: 21103
{

	// Fields
	private LevelAirdrop m_Target; // 0x108
	private UIHudAirdropWeaponMarkView m_View; // 0x110
	private Vector3 m_bindWorldPosition; // 0x118
	private uint m_MainItemID; // 0x124
	private uint m_HideOnBeHitDelayCall; // 0x128
	private uint m_CurrentShowMarkAirdropID; // 0x12C
	private int m_LastAirdropMarkUpdateFrameCount; // 0x130

	// Methods

	// RVA: 0x33E958C Offset: 0x33E958C VA: 0x33E958C
	public static ResourceID GetResourceID() { }

	// RVA: 0x33E9640 Offset: 0x33E9640 VA: 0x33E9640 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33E9A18 Offset: 0x33E9A18 VA: 0x33E9A18 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33E9BC4 Offset: 0x33E9BC4 VA: 0x33E9BC4 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x33E9C20 Offset: 0x33E9C20 VA: 0x33E9C20 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x33E9C80 Offset: 0x33E9C80 VA: 0x33E9C80 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x33E9D54 Offset: 0x33E9D54 VA: 0x33E9D54 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x33E9EE8 Offset: 0x33E9EE8 VA: 0x33E9EE8 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x33EA694 Offset: 0x33EA694 VA: 0x33EA694
	private void Bind(LevelAirdrop target) { }

	// RVA: 0x33E9990 Offset: 0x33E9990 VA: 0x33E9990
	private void CustomSetVisible(bool visible) { }

	// RVA: 0x33EA730 Offset: 0x33EA730 VA: 0x33EA730
	private void UpdateItemIcon() { }

	// RVA: 0x33EAAC8 Offset: 0x33EAAC8 VA: 0x33EAAC8
	private void ShowAirdropWeaponMark(LevelAirdrop target) { }

	// RVA: 0x33EA598 Offset: 0x33EA598 VA: 0x33EA598
	private void HideAirdropWeaponMark(uint airdropId) { }

	// RVA: 0x33EA0C4 Offset: 0x33EA0C4 VA: 0x33EA0C4
	private void UpdateAirdropWeaponMark() { }

	// RVA: 0x33EABBC Offset: 0x33EABBC VA: 0x33EABBC
	private void OnPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x33EAC24 Offset: 0x33EAC24 VA: 0x33EAC24
	private void TempHideAirdropWeaponMark() { }

	// RVA: 0x33EAEA8 Offset: 0x33EAEA8 VA: 0x33EAEA8
	public void .ctor() { }

	// RVA: 0x33EAF18 Offset: 0x33EAF18 VA: 0x33EAF18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33EAF20 Offset: 0x33EAF20 VA: 0x33EAF20
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x33EAF28 Offset: 0x33EAF28 VA: 0x33EAF28
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x33EAF30 Offset: 0x33EAF30 VA: 0x33EAF30
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x33EAF38 Offset: 0x33EAF38 VA: 0x33EAF38
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x33EAF40 Offset: 0x33EAF40 VA: 0x33EAF40
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x33EAF48 Offset: 0x33EAF48 VA: 0x33EAF48
	public void <>iFixBaseProxy_LateUpdate() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21102
{

	// Fields
	public static readonly UIHudAirdropWeaponMarkController.<>c <>9; // 0x0
	public static Action <>9__22_0; // 0x8

	// Methods

	// RVA: 0x33EAF50 Offset: 0x33EAF50 VA: 0x33EAF50
	private static void .cctor() { }

	// RVA: 0x33EAFB4 Offset: 0x33EAFB4 VA: 0x33EAFB4
	public void .ctor() { }

	// RVA: 0x33EAFBC Offset: 0x33EAFBC VA: 0x33EAFBC
	internal void <TempHideAirdropWeaponMark>b__22_0() { }
}
