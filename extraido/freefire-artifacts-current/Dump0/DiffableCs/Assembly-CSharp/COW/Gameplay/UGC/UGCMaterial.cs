// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCMaterial : UGCResource // TypeDefIndex: 33287
{

	// Fields
	private JCKNPABLGIJ m_resMaterialData; // 0x50
	private Material m_material; // 0x58
	private List<UGCTexture> m_dependTexture; // 0x60
	private List<Action<bool>> m_onAllTextureLoaded; // 0x68
	private int m_needLoadTextureCount; // 0x70
	private int m_loadedTextureCount; // 0x74

	// Properties
	public bool IsAllTextureLoaded { get; }

	// Methods

	// RVA: 0x58F5384 Offset: 0x58F5384 VA: 0x58F5384
	private void RecordDependTexture(UGCTexture tex) { }

	// RVA: 0x58F554C Offset: 0x58F554C VA: 0x58F554C
	private void ClearOtherResDependence() { }

	// RVA: 0x58F56E4 Offset: 0x58F56E4 VA: 0x58F56E4 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x58F3734 Offset: 0x58F3734 VA: 0x58F3734
	public Material GetUnityMaterial() { }

	// RVA: 0x58F62A8 Offset: 0x58F62A8 VA: 0x58F62A8
	public static Material GetTemporaryUnityMat() { }

	// RVA: 0x58F639C Offset: 0x58F639C VA: 0x58F639C
	private void OnTextureChanged(UGCResource res) { }

	// RVA: 0x58F6584 Offset: 0x58F6584 VA: 0x58F6584 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x58F6728 Offset: 0x58F6728 VA: 0x58F6728 Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x58F67A4 Offset: 0x58F67A4 VA: 0x58F67A4
	public bool get_IsAllTextureLoaded() { }

	// RVA: 0x58F6804 Offset: 0x58F6804 VA: 0x58F6804
	public bool AddTextureLoadedCallback(Action<bool> callback) { }

	// RVA: 0x58F69C8 Offset: 0x58F69C8 VA: 0x58F69C8
	private void AfterOneTextureLoaded() { }

	// RVA: 0x58F58F8 Offset: 0x58F58F8 VA: 0x58F58F8
	private void UpdateMaterialFromData(bool changeShader) { }

	// RVA: 0x58F6B18 Offset: 0x58F6B18 VA: 0x58F6B18
	public void .ctor() { }

	// RVA: 0x58F6B20 Offset: 0x58F6B20 VA: 0x58F6B20
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x58F6B28 Offset: 0x58F6B28 VA: 0x58F6B28
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x58F6B30 Offset: 0x58F6B30 VA: 0x58F6B30
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 33286
{

	// Fields
	public NCFPLCLNBJP p; // 0x10
	public UGCMaterial <>4__this; // 0x18

	// Methods

	// RVA: 0x58F6B10 Offset: 0x58F6B10 VA: 0x58F6B10
	public void .ctor() { }

	// RVA: 0x58F6B38 Offset: 0x58F6B38 VA: 0x58F6B38
	internal void <UpdateMaterialFromData>b__0(bool succ, UGCTexture resObj) { }
}
