// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLevelSphereTrigger : LevelUGCCustomizeTrigger, OMGMDMOGEMB // TypeDefIndex: 32771
{

	// Fields
	public Transform right; // 0x150
	public Transform center; // 0x158
	public Transform left; // 0x160
	public SphereCollider sphereCollider; // 0x168
	private float m_radius; // 0x170

	// Methods

	// RVA: 0x57129B8 Offset: 0x57129B8 VA: 0x57129B8 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x5712A40 Offset: 0x5712A40 VA: 0x5712A40 Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x5712F5C Offset: 0x5712F5C VA: 0x5712F5C
	public void SetSphereRadius(float radius) { }

	// RVA: 0x5712C14 Offset: 0x5712C14 VA: 0x5712C14
	public void SetSize() { }

	// RVA: 0x57130BC Offset: 0x57130BC VA: 0x57130BC
	public void .ctor() { }

	// RVA: 0x57130D4 Offset: 0x57130D4 VA: 0x57130D4
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x571315C Offset: 0x571315C VA: 0x571315C
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}
