// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResParticles : UGCResource // TypeDefIndex: 33388
{

	// Fields
	private KLKIHEGPAIM m_ResData; // 0x50
	private UGCTexture m_ShapeTexture; // 0x58
	private UGCMesh m_ShapeMesh; // 0x60
	private UGCMaterial m_RenderMaterial; // 0x68
	private UGCMesh m_RenderMesh; // 0x70

	// Properties
	public KLKIHEGPAIM ResData { get; }
	public UGCTexture ShapeTexture { get; }
	public UGCMesh ShapeMesh { get; }
	public UGCMaterial RenderMaterial { get; }
	public UGCMesh RenderMesh { get; }

	// Methods

	// RVA: 0x5925578 Offset: 0x5925578 VA: 0x5925578
	public KLKIHEGPAIM get_ResData() { }

	// RVA: 0x59255D8 Offset: 0x59255D8 VA: 0x59255D8
	public UGCTexture get_ShapeTexture() { }

	// RVA: 0x5925638 Offset: 0x5925638 VA: 0x5925638
	public UGCMesh get_ShapeMesh() { }

	// RVA: 0x5925698 Offset: 0x5925698 VA: 0x5925698
	public UGCMaterial get_RenderMaterial() { }

	// RVA: 0x59256F8 Offset: 0x59256F8 VA: 0x59256F8
	public UGCMesh get_RenderMesh() { }

	// RVA: 0x5925758 Offset: 0x5925758 VA: 0x5925758
	private void ClearOtherResDependence() { }

	// RVA: 0x5925848 Offset: 0x5925848 VA: 0x5925848 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x5925C50 Offset: 0x5925C50 VA: 0x5925C50 Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x5925CCC Offset: 0x5925CCC VA: 0x5925CCC Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x5925E70 Offset: 0x5925E70 VA: 0x5925E70
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x5925E78 Offset: 0x5925E78 VA: 0x5925E78
	private void <LoadFromData>b__16_0(bool succ, UGCTexture resObj) { }

	[CompilerGenerated]
	// RVA: 0x5925EB4 Offset: 0x5925EB4 VA: 0x5925EB4
	private void <LoadFromData>b__16_1(bool succ, UGCMesh resObj) { }

	[CompilerGenerated]
	// RVA: 0x5925EF0 Offset: 0x5925EF0 VA: 0x5925EF0
	private void <LoadFromData>b__16_2(bool succ, UGCMaterial resObj) { }

	[CompilerGenerated]
	// RVA: 0x5925F2C Offset: 0x5925F2C VA: 0x5925F2C
	private void <LoadFromData>b__16_3(bool succ, UGCMesh resObj) { }

	// RVA: 0x5925F68 Offset: 0x5925F68 VA: 0x5925F68
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x5925F70 Offset: 0x5925F70 VA: 0x5925F70
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }

	// RVA: 0x5925F78 Offset: 0x5925F78 VA: 0x5925F78
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }
}
