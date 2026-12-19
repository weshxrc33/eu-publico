// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLevelCapsuleTrigger : LevelUGCCustomizeTrigger, OMGMDMOGEMB // TypeDefIndex: 32766
{

	// Fields
	public Transform top; // 0x150
	public Transform bottom; // 0x158
	public Transform middle; // 0x160
	public Transform parent; // 0x168
	public CapsuleCollider capsuleCollider; // 0x170
	public float radius; // 0x178
	public float height; // 0x17C
	private float m_prop_radius; // 0x180
	private float m_prop_height; // 0x184

	// Methods

	// RVA: 0x5708F34 Offset: 0x5708F34 VA: 0x5708F34 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x5708FBC Offset: 0x5708FBC VA: 0x5708FBC Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x5709688 Offset: 0x5709688 VA: 0x5709688
	public void SetCapsuleRH(float radius, float height) { }

	// RVA: 0x57092F0 Offset: 0x57092F0 VA: 0x57092F0
	public void SetSize() { }

	// RVA: 0x5709808 Offset: 0x5709808 VA: 0x5709808
	private Vector3 GetAdjustAxle(Vector3 scale) { }

	// RVA: 0x570992C Offset: 0x570992C VA: 0x570992C
	public void .ctor() { }

	// RVA: 0x5709948 Offset: 0x5709948 VA: 0x5709948
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x57099D0 Offset: 0x57099D0 VA: 0x57099D0
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}
