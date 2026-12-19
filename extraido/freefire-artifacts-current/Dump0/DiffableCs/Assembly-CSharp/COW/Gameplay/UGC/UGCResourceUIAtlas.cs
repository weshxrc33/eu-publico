// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceUIAtlas : UGCResource // TypeDefIndex: 33382
{

	// Fields
	private AtlasIconCDNResource cdnAtlasRes; // 0x50
	private UIAtlas m_atlas; // 0x58
	private GameObject m_atlasResObj; // 0x60
	private UGCMaterial m_material; // 0x68
	private static readonly int kAlphaTexId; // 0x0
	private Material m_noZMaterial; // 0x70
	private UIAtlas m_noZAtlas; // 0x78
	private static Dictionary<string, List<Action<UGCResourceUIAtlas, string>>> s_CDNLoadingCallbacks; // 0x8
	public static string S_ItemIconPrefix; // 0x10

	// Properties
	public UIAtlas Atlas { get; }

	// Methods

	// RVA: 0x591F0B8 Offset: 0x591F0B8 VA: 0x591F0B8
	public UIAtlas get_Atlas() { }

	// RVA: 0x591F110 Offset: 0x591F110 VA: 0x591F110
	private Material GetNoZMaterial() { }

	// RVA: 0x591F480 Offset: 0x591F480 VA: 0x591F480
	public UIAtlas GetNoZAtlas() { }

	// RVA: 0x591F684 Offset: 0x591F684 VA: 0x591F684
	private void ClearOtherResDependence() { }

	// RVA: 0x591F7D4 Offset: 0x591F7D4 VA: 0x591F7D4 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x591FC94 Offset: 0x591FC94 VA: 0x591FC94 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x591FDD4 Offset: 0x591FDD4 VA: 0x591FDD4 Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x5920048 Offset: 0x5920048 VA: 0x5920048
	public static string GetAtlasResAndSprite(string atlasAndSpriteStr, Action<UGCResourceUIAtlas, string> callback, bool acquireAtlasRef = false) { }

	// RVA: 0x59205AC Offset: 0x59205AC VA: 0x59205AC
	public static string GetBuiltInCDNAtlas(ResourceID resourceID, Action<UGCResourceUIAtlas, string> callback) { }

	[IDTag(1)]
	// RVA: 0x5920BC0 Offset: 0x5920BC0 VA: 0x5920BC0
	public static string SetAtlasAndSprite(UISprite sp, string atlasAndSpriteStr, Action<UIAtlas, string> callback) { }

	[IDTag(0)]
	// RVA: 0x59211D4 Offset: 0x59211D4 VA: 0x59211D4
	public static string SetAtlasAndSprite(UISprite sp, string atlasAndSpriteStr, Action<UIAtlas, string, string> callback) { }

	// RVA: 0x592183C Offset: 0x592183C VA: 0x592183C
	public static string GetAtlasAndSprite(string atlasAndSpriteStr, Action<UIAtlas, string> callback) { }

	// RVA: 0x5921D34 Offset: 0x5921D34 VA: 0x5921D34
	public static string GetUGCAtlasOfSprite(string atlasAndSpriteStr) { }

	// RVA: 0x5921E14 Offset: 0x5921E14 VA: 0x5921E14
	public void .ctor() { }

	// RVA: 0x5921E1C Offset: 0x5921E1C VA: 0x5921E1C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x5921F0C Offset: 0x5921F0C VA: 0x5921F0C
	private void <LoadFromData>b__12_0(bool succ, UGCMaterial resObj) { }

	// RVA: 0x5921F7C Offset: 0x5921F7C VA: 0x5921F7C
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x5921F84 Offset: 0x5921F84 VA: 0x5921F84
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x5921F8C Offset: 0x5921F8C VA: 0x5921F8C
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 33371
{

	// Fields
	public Action<UGCResourceUIAtlas, string> callback; // 0x10
	public string spriteName; // 0x18

	// Methods

	// RVA: 0x59205A4 Offset: 0x59205A4 VA: 0x59205A4
	public void .ctor() { }

	// RVA: 0x5921F94 Offset: 0x5921F94 VA: 0x5921F94
	internal void <GetAtlasResAndSprite>b__0(bool succ, UGCResourceUIAtlas resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 33372
{

	// Fields
	public UGCResourceUIAtlas virtualAtlas; // 0x10
	public string virtualResUUID; // 0x18
	public AtlasIconCDNResource tempRes; // 0x20

	// Methods

	// RVA: 0x5920BB8 Offset: 0x5920BB8 VA: 0x5920BB8
	public void .ctor() { }

	// RVA: 0x5921FCC Offset: 0x5921FCC VA: 0x5921FCC
	internal void <GetBuiltInCDNAtlas>b__0(bool succ) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 33373
{

	// Fields
	public Action<UIAtlas, string> callback; // 0x10
	public UISprite sp; // 0x18

	// Methods

	// RVA: 0x59211BC Offset: 0x59211BC VA: 0x59211BC
	public void .ctor() { }

	// RVA: 0x5922348 Offset: 0x5922348 VA: 0x5922348
	internal void <SetAtlasAndSprite>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_1 // TypeDefIndex: 33374
{

	// Fields
	public string spriteName; // 0x10
	public UGCResourceUIAtlas.<>c__DisplayClass19_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x59211C4 Offset: 0x59211C4 VA: 0x59211C4
	public void .ctor() { }

	// RVA: 0x592237C Offset: 0x592237C VA: 0x592237C
	internal void <SetAtlasAndSprite>b__0(bool succ, UGCResourceUIAtlas resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_2 // TypeDefIndex: 33375
{

	// Fields
	public string spriteName; // 0x10
	public ResourceID resID; // 0x18
	public UGCResourceUIAtlas.<>c__DisplayClass19_0 CS$<>8__locals2; // 0x20

	// Methods

	// RVA: 0x59211CC Offset: 0x59211CC VA: 0x59211CC
	public void .ctor() { }

	// RVA: 0x5922414 Offset: 0x5922414 VA: 0x5922414
	internal void <SetAtlasAndSprite>b__2(uint tid, bool ret, Object ffRes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 33376
{

	// Fields
	public Action<UIAtlas, string, string> callback; // 0x10
	public string atlasAndSpriteStr; // 0x18
	public UISprite sp; // 0x20

	// Methods

	// RVA: 0x5921824 Offset: 0x5921824 VA: 0x5921824
	public void .ctor() { }

	// RVA: 0x59225AC Offset: 0x59225AC VA: 0x59225AC
	internal void <SetAtlasAndSprite>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_1 // TypeDefIndex: 33377
{

	// Fields
	public string spriteName; // 0x10
	public UGCResourceUIAtlas.<>c__DisplayClass20_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x592182C Offset: 0x592182C VA: 0x592182C
	public void .ctor() { }

	// RVA: 0x59227BC Offset: 0x59227BC VA: 0x59227BC
	internal void <SetAtlasAndSprite>b__0(bool succ, UGCResourceUIAtlas resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_2 // TypeDefIndex: 33378
{

	// Fields
	public string spriteName; // 0x10
	public ResourceID resID; // 0x18
	public UGCResourceUIAtlas.<>c__DisplayClass20_0 CS$<>8__locals2; // 0x20

	// Methods

	// RVA: 0x5921834 Offset: 0x5921834 VA: 0x5921834
	public void .ctor() { }

	// RVA: 0x5922860 Offset: 0x5922860 VA: 0x5922860
	internal void <SetAtlasAndSprite>b__2(uint tid, bool ret, Object ffRes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 33379
{

	// Fields
	public Action<UIAtlas, string> callback; // 0x10

	// Methods

	// RVA: 0x5921D1C Offset: 0x5921D1C VA: 0x5921D1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_1 // TypeDefIndex: 33380
{

	// Fields
	public string spriteName; // 0x10
	public UGCResourceUIAtlas.<>c__DisplayClass21_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x5921D24 Offset: 0x5921D24 VA: 0x5921D24
	public void .ctor() { }

	// RVA: 0x59229FC Offset: 0x59229FC VA: 0x59229FC
	internal void <GetAtlasAndSprite>b__0(bool succ, UGCResourceUIAtlas resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_2 // TypeDefIndex: 33381
{

	// Fields
	public string spriteName; // 0x10
	public ResourceID resID; // 0x18
	public UGCResourceUIAtlas.<>c__DisplayClass21_0 CS$<>8__locals2; // 0x20

	// Methods

	// RVA: 0x5921D2C Offset: 0x5921D2C VA: 0x5921D2C
	public void .ctor() { }

	// RVA: 0x5922A94 Offset: 0x5922A94 VA: 0x5922A94
	internal void <GetAtlasAndSprite>b__1(uint tid, bool ret, Object ffRes) { }
}
