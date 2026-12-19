// Dll : Assembly-CSharp.dll
// Namespace: 
[Extension]
public static class UGCGameObjectHelper // TypeDefIndex: 428
{

	// Fields
	private static List<Renderer> TmpRenderers; // 0x0
	private static List<UIRect> TmpUIRenderers; // 0x8
	private static List<Collider> cachedColliders; // 0x10

	// Methods

	[Extension]
	// RVA: 0x352B4C0 Offset: 0x352B4C0 VA: 0x352B4C0
	public static void ChangeColor(GameObject go, string name, Color color) { }

	[Extension]
	// RVA: 0x352BB14 Offset: 0x352BB14 VA: 0x352BB14
	public static void ChangeTexture(GameObject go, string name, Texture texture, string texCustomRef, bool isReloaded) { }

	[Extension]
	// RVA: 0x352BD48 Offset: 0x352BD48 VA: 0x352BD48
	public static void SetColor(GameObject go, string name, Color color) { }

	[Extension]
	// RVA: 0x352C028 Offset: 0x352C028 VA: 0x352C028
	public static void SetTexture(GameObject go, string name, string texName) { }

	// RVA: 0x352C1B4 Offset: 0x352C1B4 VA: 0x352C1B4
	private static void ApplyTexture(GameObject go, string name, Texture texture) { }

	[Extension]
	// RVA: 0x352B7C8 Offset: 0x352B7C8 VA: 0x352B7C8
	public static List<Renderer> GetMeshRenderers(Transform root) { }

	[Extension]
	// RVA: 0x352C474 Offset: 0x352C474 VA: 0x352C474
	public static void SetVisible(GameObject go, bool visible) { }

	// RVA: 0x352CE98 Offset: 0x352CE98 VA: 0x352CE98
	public static void SetRenderersEnable(Transform trs, bool visible) { }

	// RVA: 0x352C938 Offset: 0x352C938 VA: 0x352C938
	public static void SetUIRenderersEnable(Transform trs, bool visible) { }

	[Extension]
	// RVA: 0x352D438 Offset: 0x352D438 VA: 0x352D438
	public static void SetExtraRenderLayer(GameObject go, int layer) { }

	[Extension]
	// RVA: 0x352E700 Offset: 0x352E700 VA: 0x352E700
	public static void SetColliderEnable(GameObject go, bool enableCollider) { }

	[Extension]
	// RVA: 0x352ECA4 Offset: 0x352ECA4 VA: 0x352ECA4
	public static void SetColliderLayer(GameObject go, uint layer, bool shouldModifyTrigger) { }

	[Extension]
	// RVA: 0x352ED9C Offset: 0x352ED9C VA: 0x352ED9C
	public static void SetColliderExtraLayer(GameObject go, uint layer, bool shouldModifyTrigger) { }

	[Extension]
	// RVA: 0x352EE94 Offset: 0x352EE94 VA: 0x352EE94
	public static void SetSelfExtraLayer(GameObject go, uint layer) { }

	// RVA: 0x352EF4C Offset: 0x352EF4C VA: 0x352EF4C
	private static void SetColliderLayerHandler(Collider c, uint layer) { }

	// RVA: 0x352EF84 Offset: 0x352EF84 VA: 0x352EF84
	private static void SetColliderExtraLayerHandler(Collider c, uint layer) { }

	// RVA: 0x352E7F4 Offset: 0x352E7F4 VA: 0x352E7F4
	private static void OperationOnAllColliders(GameObject go, bool shouldModifyTrigger, Action<Collider> op) { }

	// RVA: 0x352EFBC Offset: 0x352EFBC VA: 0x352EFBC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 424
{

	// Fields
	public bool enableCollider; // 0x10

	// Methods

	// RVA: 0x352E7EC Offset: 0x352E7EC VA: 0x352E7EC
	public void .ctor() { }

	// RVA: 0x352F050 Offset: 0x352F050 VA: 0x352F050
	internal void <SetColliderEnable>b__0(Collider c) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 425
{

	// Fields
	public uint layer; // 0x10

	// Methods

	// RVA: 0x352ED94 Offset: 0x352ED94 VA: 0x352ED94
	public void .ctor() { }

	// RVA: 0x352F074 Offset: 0x352F074 VA: 0x352F074
	internal void <SetColliderLayer>b__0(Collider c) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 426
{

	// Fields
	public uint layer; // 0x10

	// Methods

	// RVA: 0x352EE8C Offset: 0x352EE8C VA: 0x352EE8C
	public void .ctor() { }

	// RVA: 0x352F110 Offset: 0x352F110 VA: 0x352F110
	internal void <SetColliderExtraLayer>b__0(Collider c) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 427
{

	// Fields
	public GameObject go; // 0x10
	public string name; // 0x18

	// Methods

	// RVA: 0x352C1AC Offset: 0x352C1AC VA: 0x352C1AC
	public void .ctor() { }

	// RVA: 0x352F1AC Offset: 0x352F1AC VA: 0x352F1AC
	internal void <SetTexture>b__0(bool succ, bool isReloaded, Texture2D tex) { }
}
