// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class AccumulatedDamageInfo // TypeDefIndex: 14708
{

	// Fields
	public static AccumulateDamageEvent AccumulateDmgEvent; // 0x0
	public int TotalDamage; // 0x10
	public int TotalShieldDamage; // 0x14
	public float FirstHitTime; // 0x18
	public float LastHitTIme; // 0x1C
	public int WeaponID; // 0x20
	public FIDHDOHBNGM ColliderType; // 0x24
	public MAHEPLMGPFC SpecialDamageType; // 0x28
	public bool IsHealing; // 0x2C
	public bool IsDecreaseByPetSkill; // 0x2D
	public bool IsGSDamage; // 0x2E
	public string DamageIconName; // 0x30
	public Color DamageIconColor; // 0x38
	public bool isShowMissingDamage; // 0x48
	public int PelletCount; // 0x4C
	public int headShotCount; // 0x50
	public uint UniqueID; // 0x54
	public bool Finished; // 0x58

	// Methods

	// RVA: 0x16DFFC0 Offset: 0x16DFFC0 VA: 0x16DFFC0
	public GEvent GetEvent(bool show, float fireInterval) { }

	// RVA: 0x16E01A0 Offset: 0x16E01A0 VA: 0x16E01A0
	public void Reset() { }

	// RVA: 0x16E0268 Offset: 0x16E0268 VA: 0x16E0268
	public void .ctor() { }

	// RVA: 0x16E0278 Offset: 0x16E0278 VA: 0x16E0278
	private static void .cctor() { }
}
