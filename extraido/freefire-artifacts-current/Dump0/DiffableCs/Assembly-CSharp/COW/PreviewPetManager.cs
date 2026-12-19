// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PreviewPetManager // TypeDefIndex: 13804
{

	// Fields
	public static HashSet<uint> AsyncLoadPetTickets; // 0x0
	private static bool IsInSingleAssetBundle; // 0x8

	// Methods

	// RVA: 0x6A294C8 Offset: 0x6A294C8 VA: 0x6A294C8
	public static bool CheckPetActionResABReadyByPetID(uint petID) { }

	// RVA: 0x6A296E0 Offset: 0x6A296E0 VA: 0x6A296E0
	public static bool IsPetResABReady(uint itemID) { }

	// RVA: 0x6A298A0 Offset: 0x6A298A0 VA: 0x6A298A0
	public static uint CreatePetAvatar(uint petId, uint skinId, Nullable<Vector3> scale, Nullable<Vector3> pos, int avatarlighttype = 1, Quaternion rotation, FrontEndPreviewComponent frontEndPreviewComponent, bool playPetLoopIdleSound = false, bool closeLight = false, bool needPlaneShadow = false, Action<uint, UIPetAvatar> callback) { }

	// RVA: 0x6A29A90 Offset: 0x6A29A90 VA: 0x6A29A90
	public void .ctor() { }

	// RVA: 0x6A29A98 Offset: 0x6A29A98 VA: 0x6A29A98
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 13803
{

	// Fields
	public Nullable<Vector3> scale; // 0x10
	public Nullable<Vector3> pos; // 0x20
	public Quaternion rotation; // 0x30
	public bool closeLight; // 0x40
	public int avatarlighttype; // 0x44
	public Action<uint, UIPetAvatar> callback; // 0x48

	// Methods

	// RVA: 0x6A29A88 Offset: 0x6A29A88 VA: 0x6A29A88
	public void .ctor() { }

	// RVA: 0x6A29B3C Offset: 0x6A29B3C VA: 0x6A29B3C
	internal void <CreatePetAvatar>b__0(uint ticket, UIPetAvatar petavatar) { }
}
