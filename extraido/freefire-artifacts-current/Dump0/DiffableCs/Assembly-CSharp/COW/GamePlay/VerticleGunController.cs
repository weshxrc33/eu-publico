// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class VerticleGunController : MonoBehaviour // TypeDefIndex: 37985
{

	// Fields
	public uint GunId; // 0x20
	public Transform[] BulletSpawn; // 0x28
	public bool[] IsHideBulletSpawn; // 0x30
	public float MillisecondBetweenShot; // 0x38
	public float MuzzleVelocity; // 0x3C
	public int BulletsPerMag; // 0x40
	public float ReloadTime; // 0x44
	public float BulletLifeTime; // 0x48
	public float BulletDamage; // 0x4C
	public float SkillRechargeRate; // 0x50
	public string BulletResId; // 0x58
	public string BulletDesctroyEffectId; // 0x60
	public string FireSoundId; // 0x68
	public string BulletDestroySoundId; // 0x70
	public Color LineColor; // 0x78
	[HideInInspector]
	public ResourceID RealFireResId; // 0x88
	[Header("SectorWarningRegion")]
	public bool IsSector; // 0x8C
	public float Angle; // 0x90
	[Header("LineWarningRegion")]
	public float Width; // 0x94
	[Header("SkillGrenade")]
	public bool IsGrenade; // 0x98
	public float ExplosionRange; // 0x9C
	[Header("SkillDash")]
	public bool NeedPlayerFollow; // 0xA0
	public Transform PlayerFollowMuzzle; // 0xA8
	[Header("PassPlayer")]
	public bool IsPassPlayer; // 0xB0
	[Header("SkillMultiShoot")]
	public float FireKeepTime; // 0xB4
	[Header("SkillGroupBullet")]
	public bool UseGroup; // 0xB8
	private float NNNIIALFMPI; // 0xBC
	[HideInInspector]
	public int BulletsRemainingInMag; // 0xC0
	private uint BMJBBFONPIH; // 0xC4
	private float KJADEPJGHAH; // 0xC8
	private float BHLLOCHCNHP; // 0xCC
	[HideInInspector]
	public List<Transform> VisibleMuzzleList; // 0xD0
	private KOLJMDNLMBI CGJLCJNDNOO; // 0xD8
	[HideInInspector]
	public float GunRange; // 0xE0
	private bool HBANHOCKMFE; // 0xE4
	private bool MBCOOEKMIOB; // 0xE5
	[HideInInspector]
	public MIOEMABAGNM GunType; // 0xE8
	private float JFKDEPDPICN; // 0xEC

	// Methods

	// RVA: 0x6E25CA0 Offset: 0x6E25CA0 VA: 0x6E25CA0
	private void Awake() { }

	// RVA: 0x6E26130 Offset: 0x6E26130 VA: 0x6E26130
	public void FillAllAmount() { }

	// RVA: 0x6E26194 Offset: 0x6E26194 VA: 0x6E26194
	public void SetData(uint MLEMDLEGAFG, bool BGPHDONFPOE) { }

	// RVA: 0x6E2620C Offset: 0x6E2620C VA: 0x6E2620C
	public bool CanFire() { }

	// RVA: 0x6E26298 Offset: 0x6E26298 VA: 0x6E26298
	public bool IsShowReloadingTips() { }

	// RVA: 0x6E26300 Offset: 0x6E26300 VA: 0x6E26300
	private bool HKOLABLOPFI() { }

	// RVA: 0x6E26804 Offset: 0x6E26804 VA: 0x6E26804
	public bool OnTriggerHold(float OIJFKOGFEAB = 0) { }

	// RVA: 0x6E2692C Offset: 0x6E2692C VA: 0x6E2692C
	public void GetGrenadeLifeTime(float OIJFKOGFEAB = 0) { }

	// RVA: 0x6E26A00 Offset: 0x6E26A00 VA: 0x6E26A00
	public void OnSyncShoot(float FDDAMKLHCBD, float JFMGIHLNLNP) { }

	// RVA: 0x6E26E1C Offset: 0x6E26E1C VA: 0x6E26E1C
	public float GetGunSqrDist() { }

	// RVA: 0x6E26E7C Offset: 0x6E26E7C VA: 0x6E26E7C
	public void .ctor() { }
}
