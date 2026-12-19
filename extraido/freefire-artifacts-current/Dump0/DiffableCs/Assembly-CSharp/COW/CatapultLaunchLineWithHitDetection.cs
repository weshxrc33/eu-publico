// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CatapultLaunchLineWithHitDetection : CatapultLaunchLineWithHitDetectionBase // TypeDefIndex: 13590
{

	// Fields
	[CompilerGenerated]
	private static CatapultLaunchLineWithHitDetection <MainLine>k__BackingField; // 0x0
	private LevelCatapult m_CachedCatapult; // 0xE0

	// Properties
	internal static CatapultLaunchLineWithHitDetection MainLine { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x61AC014 Offset: 0x61AC014 VA: 0x61AC014
	internal static CatapultLaunchLineWithHitDetection get_MainLine() { }

	[CompilerGenerated]
	// RVA: 0x61AC060 Offset: 0x61AC060 VA: 0x61AC060
	private static void set_MainLine(CatapultLaunchLineWithHitDetection value) { }

	// RVA: 0x61AC0BC Offset: 0x61AC0BC VA: 0x61AC0BC
	private void OnEnable() { }

	// RVA: 0x61AC170 Offset: 0x61AC170 VA: 0x61AC170 Slot: 5
	protected override void OnDisable() { }

	// RVA: 0x61AC380 Offset: 0x61AC380 VA: 0x61AC380
	internal bool TryGetLandingPoint(Player trackingPlayer, out Vector3 landingPoint) { }

	// RVA: 0x61AC9BC Offset: 0x61AC9BC VA: 0x61AC9BC Slot: 4
	internal override bool TryGetLaunchData(Player trackingPlayer, out Vector3 throwPos, out Vector3 throwVel) { }

	// RVA: 0x61ACC80 Offset: 0x61ACC80 VA: 0x61ACC80
	public void .ctor() { }

	// RVA: 0x61ACD80 Offset: 0x61ACD80 VA: 0x61ACD80
	public void <>iFixBaseProxy_OnDisable() { }
}
