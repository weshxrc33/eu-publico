// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLevelBasicSphere : BaseAutoGenIDLevelObject // TypeDefIndex: 32764
{

	// Fields
	public Transform scale; // 0x138
	private List<Renderer> m_MeshRenderers; // 0x140

	// Methods

	// RVA: 0x5707D20 Offset: 0x5707D20 VA: 0x5707D20 Slot: 64
	public override bool CreateDynamicallyForUGC(string entityID) { }

	// RVA: 0x5707D98 Offset: 0x5707D98 VA: 0x5707D98 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x5707E20 Offset: 0x5707E20 VA: 0x5707E20 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x57081B4 Offset: 0x57081B4 VA: 0x57081B4 Slot: 59
	public override void SetUGCStatic(bool isStatic) { }

	// RVA: 0x5708230 Offset: 0x5708230 VA: 0x5708230 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x5708300 Offset: 0x5708300 VA: 0x5708300
	public void SetSphereRadius(float radius) { }

	// RVA: 0x5708438 Offset: 0x5708438 VA: 0x5708438
	private void OnDiffuseTextureChange(string newVal) { }

	// RVA: 0x5708708 Offset: 0x5708708 VA: 0x5708708
	private void OnDiffuseColorChange(int newVal) { }

	// RVA: 0x5708A28 Offset: 0x5708A28 VA: 0x5708A28 Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x5708BB0 Offset: 0x5708BB0 VA: 0x5708BB0
	public void .ctor() { }

	// RVA: 0x5708BB8 Offset: 0x5708BB8 VA: 0x5708BB8
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x5708BC0 Offset: 0x5708BC0 VA: 0x5708BC0
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x5708BC8 Offset: 0x5708BC8 VA: 0x5708BC8
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x5708BD0 Offset: 0x5708BD0 VA: 0x5708BD0
	public void <>iFixBaseProxy_SetUGCStatic(bool P0) { }

	// RVA: 0x5708BD8 Offset: 0x5708BD8 VA: 0x5708BD8
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x5708BE0 Offset: 0x5708BE0 VA: 0x5708BE0
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 32763
{

	// Fields
	public UGCLevelBasicSphere <>4__this; // 0x10
	public string newVal; // 0x18

	// Methods

	// RVA: 0x5708700 Offset: 0x5708700 VA: 0x5708700
	public void .ctor() { }

	// RVA: 0x5708BE8 Offset: 0x5708BE8 VA: 0x5708BE8
	internal void <OnDiffuseTextureChange>b__0(bool succ, bool isReloaded, Texture2D tex) { }
}
