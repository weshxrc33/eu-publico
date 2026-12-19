// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTexture : UGCResource // TypeDefIndex: 33394
{

	// Fields
	private Texture m_texture; // 0x50
	private bool m_isDynamicCreatedTexture; // 0x58
	[CompilerGenerated]
	private TextureLoadParams <LoadParams>k__BackingField; // 0x59

	// Properties
	public TextureLoadParams LoadParams { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5926E9C Offset: 0x5926E9C VA: 0x5926E9C
	public TextureLoadParams get_LoadParams() { }

	[CompilerGenerated]
	// RVA: 0x5926EA4 Offset: 0x5926EA4 VA: 0x5926EA4
	private void set_LoadParams(TextureLoadParams value) { }

	// RVA: 0x5926EAC Offset: 0x5926EAC VA: 0x5926EAC Slot: 4
	public override void SetLoadParams(IUGCResourceLoadParams loadParams) { }

	// RVA: 0x5926F8C Offset: 0x5926F8C VA: 0x5926F8C
	public Texture2D GetTexture2D() { }

	// RVA: 0x5927030 Offset: 0x5927030 VA: 0x5927030 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x5927394 Offset: 0x5927394 VA: 0x5927394 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x5927534 Offset: 0x5927534 VA: 0x5927534 Slot: 9
	public override void ReleaseUnityResRef() { }

	[Obsolete("GetTextureFromString has a resource leak risk, it is recommended to use GetTextureResFromString")]
	// RVA: 0x592765C Offset: 0x592765C VA: 0x592765C
	public static void GetTextureFromString(string resIDOrUUID, Action<bool, bool, Texture2D> callback) { }

	// RVA: 0x59279A0 Offset: 0x59279A0 VA: 0x59279A0
	public static void GetTextureResFromString(string resIDOrUUID, Action<bool, Texture2D, UGCTexture> callback) { }

	// RVA: 0x5927CCC Offset: 0x5927CCC VA: 0x5927CCC
	public void .ctor() { }

	// RVA: 0x5927CD4 Offset: 0x5927CD4 VA: 0x5927CD4
	public void <>iFixBaseProxy_SetLoadParams(IUGCResourceLoadParams P0) { }

	// RVA: 0x5927CDC Offset: 0x5927CDC VA: 0x5927CDC
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x5927CE4 Offset: 0x5927CE4 VA: 0x5927CE4
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x5927CEC Offset: 0x5927CEC VA: 0x5927CEC
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 33392
{

	// Fields
	public Action<bool, bool, Texture2D> callback; // 0x10
	public UGCResource.OnUGCResourceChanged <>9__1; // 0x18

	// Methods

	// RVA: 0x5927998 Offset: 0x5927998 VA: 0x5927998
	public void .ctor() { }

	// RVA: 0x5927CF4 Offset: 0x5927CF4 VA: 0x5927CF4
	internal void <GetTextureFromString>b__0(bool succ, UGCTexture resObj) { }

	// RVA: 0x5927EE8 Offset: 0x5927EE8 VA: 0x5927EE8
	internal void <GetTextureFromString>b__1(UGCResource res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 33393
{

	// Fields
	public Action<bool, Texture2D, UGCTexture> callback; // 0x10

	// Methods

	// RVA: 0x5927CC4 Offset: 0x5927CC4 VA: 0x5927CC4
	public void .ctor() { }

	// RVA: 0x5928078 Offset: 0x5928078 VA: 0x5928078
	internal void <GetTextureResFromString>b__0(bool succ, UGCTexture resObj) { }
}
