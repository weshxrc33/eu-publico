// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class WeaponPropertyUtil // TypeDefIndex: 24023
{

	// Methods

	// RVA: 0x42377CC Offset: 0x42377CC VA: 0x42377CC
	public static void GetWeaponProperty(uint wpid, uint skinId, EWeaponScoreID scoreId, int score, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4238734 Offset: 0x4238734 VA: 0x4238734
	public static void GetWeaponPveProperty(uint wpid, uint skinId, EWeaponScoreID scoreId, int score, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4237B20 Offset: 0x4237B20 VA: 0x4237B20
	private static void GetWeaponDamageNew(JLKLCBKGBAO weaponData, DNGJAEDMAAE propertyData, bool sameProperty, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4237C14 Offset: 0x4237C14 VA: 0x4237C14
	private static void GetWeaponRateOfFire(JLKLCBKGBAO weaponData, DNGJAEDMAAE propertyData, bool sameProperty, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4237CE4 Offset: 0x4237CE4 VA: 0x4237CE4
	private static void GetWeaponRange(JLKLCBKGBAO weaponData, DNGJAEDMAAE propertyData, bool sameProperty, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4237DB8 Offset: 0x4237DB8 VA: 0x4237DB8
	private static void GetWeaponReloadSpeed(JLKLCBKGBAO weaponData, DNGJAEDMAAE propertyData, bool sameProperty, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4237E70 Offset: 0x4237E70 VA: 0x4237E70
	private static void GetWeaponAmmoClipSize(JLKLCBKGBAO weaponData, DNGJAEDMAAE propertyData, bool sameProperty, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4237F28 Offset: 0x4237F28 VA: 0x4237F28
	private static void GetWeaponAccuracy(JLKLCBKGBAO weaponData, DNGJAEDMAAE propertyData, bool sameProperty, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x423806C Offset: 0x423806C VA: 0x423806C
	private static void GetWeaponRecoilProperty(uint weaponId, JLKLCBKGBAO weaponData, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4239578 Offset: 0x4239578 VA: 0x4239578
	public static bool ShouldReplaceAccuracyWithRecoil(uint weaponId) { }

	// RVA: 0x4238FDC Offset: 0x4238FDC VA: 0x4238FDC
	private static void GetAttachmentsProperty(JLKLCBKGBAO weaponData, out int attachmentSightAmplifyRatio, out float attachmentShrinkSpeed) { }

	// RVA: 0x42381F4 Offset: 0x42381F4 VA: 0x42381F4
	private static void GetWeaponBiteAmmor(JLKLCBKGBAO weaponData, DNGJAEDMAAE propertyData, bool sameProperty, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4238310 Offset: 0x4238310 VA: 0x4238310
	private static void GetWeaponMovementSpeed(JLKLCBKGBAO weaponData, DNGJAEDMAAE propertyData, bool sameProperty, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x42383C8 Offset: 0x42383C8 VA: 0x42383C8
	private static void GetWeaponExplodeRange(JLKLCBKGBAO weaponData, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4238498 Offset: 0x4238498 VA: 0x4238498
	private static void GetHealing(JLKLCBKGBAO weaponData, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4238568 Offset: 0x4238568 VA: 0x4238568
	private static void GetGlooRange(int score, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4238604 Offset: 0x4238604 VA: 0x4238604
	private static void GetGlooHeight(int score, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x42386A0 Offset: 0x42386A0 VA: 0x42386A0
	private static void GetGlooClimb(int score, out float defaultProperty, out float skinProperty) { }

	// RVA: 0x4238A20 Offset: 0x4238A20 VA: 0x4238A20
	public static float DamageFormulaNew(int damage, int oneAmmo) { }

	// RVA: 0x4238B34 Offset: 0x4238B34 VA: 0x4238B34
	public static float SkinDamageFormulaNew(int weaponDamage, int skinDamageDelta, int oneAmmo, float weaponDamageScore) { }

	// RVA: 0x4238C54 Offset: 0x4238C54 VA: 0x4238C54
	public static float RateOfFireFormula(uint fireType, float fireInterval, float repeatFireInterval) { }

	// RVA: 0x4238D60 Offset: 0x4238D60 VA: 0x4238D60
	public static float RangeFormula(float fullDamageDistance, float minDamageDistance, float range) { }

	// RVA: 0x4238E80 Offset: 0x4238E80 VA: 0x4238E80
	public static float ReloadSpeedFormula(float reloadSpeed) { }

	// RVA: 0x4238F28 Offset: 0x4238F28 VA: 0x4238F28
	public static float AmmoClipSizeFormula(int ammoClipSize) { }

	// RVA: 0x4239684 Offset: 0x4239684 VA: 0x4239684
	public static float MovementSpeedFormula(float playerSpeedFactor) { }

	// RVA: 0x423962C Offset: 0x423962C VA: 0x423962C
	public static float BiteArmorFormula(float biteArmor) { }

	// RVA: 0x423914C Offset: 0x423914C VA: 0x423914C
	public static float AccuracyFormula(float scatterNum, float scatterSpeed, float scatterMax, float aimAssistLockDecreaseTime, float aimAssistLockDecreaseTimeSight, float sightAmplifyRatio, float shrinkSpeed) { }

	// RVA: 0x42392B0 Offset: 0x42392B0 VA: 0x42392B0
	public static float RecoilFormula(float[] pitchCurve, float[] yawCurve, uint fireType, float fireInterval, float repeatFireInterval, float recoilBarFullValue) { }

	// RVA: 0x42398AC Offset: 0x42398AC VA: 0x42398AC
	private static float Median(float a, float b, float c) { }

	// RVA: 0x4239750 Offset: 0x4239750 VA: 0x4239750
	private static float ExplodeRangeFormula(float range) { }

	// RVA: 0x42397F8 Offset: 0x42397F8 VA: 0x42397F8
	private static float HealingFormula(int healing) { }
}
