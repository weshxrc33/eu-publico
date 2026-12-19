// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLevelScalableObject : BaseAutoGenIDLevelObject // TypeDefIndex: 32753
{

	// Fields
	private readonly List<Renderer> m_MeshRenderers; // 0x138

	// Methods

	// RVA: 0x5701B0C Offset: 0x5701B0C VA: 0x5701B0C Slot: 64
	public override bool CreateDynamicallyForUGC(string entityID) { }

	// RVA: 0x5701B84 Offset: 0x5701B84 VA: 0x5701B84 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x5701C0C Offset: 0x5701C0C VA: 0x5701C0C Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x5701F64 Offset: 0x5701F64 VA: 0x5701F64 Slot: 59
	public override void SetUGCStatic(bool isStatic) { }

	// RVA: 0x5701FE0 Offset: 0x5701FE0 VA: 0x5701FE0 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x57020B0 Offset: 0x57020B0 VA: 0x57020B0 Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x5702224 Offset: 0x5702224 VA: 0x5702224
	private void OnDiffuseTextureChange(string newVal) { }

	// RVA: 0x57024F4 Offset: 0x57024F4 VA: 0x57024F4
	private void OnDiffuseColorChange(int newVal) { }

	// RVA: 0x570286C Offset: 0x570286C VA: 0x570286C
	public void .ctor() { }

	// RVA: 0x57028F8 Offset: 0x57028F8 VA: 0x57028F8
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x5702900 Offset: 0x5702900 VA: 0x5702900
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x5702908 Offset: 0x5702908 VA: 0x5702908
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x5702910 Offset: 0x5702910 VA: 0x5702910
	public void <>iFixBaseProxy_SetUGCStatic(bool P0) { }

	// RVA: 0x5702918 Offset: 0x5702918 VA: 0x5702918
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x5702920 Offset: 0x5702920 VA: 0x5702920
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 32752
{

	// Fields
	public UGCLevelScalableObject <>4__this; // 0x10
	public string newVal; // 0x18

	// Methods

	// RVA: 0x5702864 Offset: 0x5702864 VA: 0x5702864
	public void .ctor() { }

	// RVA: 0x5702928 Offset: 0x5702928 VA: 0x5702928
	internal void <OnDiffuseTextureChange>b__0(bool succ, bool isReloaded, Texture2D tex) { }
}
