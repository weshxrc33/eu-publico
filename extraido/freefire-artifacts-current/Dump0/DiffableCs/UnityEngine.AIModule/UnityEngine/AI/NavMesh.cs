// Dll : UnityEngine.AIModule.dll
// Namespace: UnityEngine.AI
[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/NavMeshManager.h")]
[StaticAccessor("NavMeshBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , )]
public static class NavMesh // TypeDefIndex: 44549
{

	// Fields
	public static NavMesh.OnNavMeshPreUpdate onPreUpdate; // 0x0

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8D0763C Offset: 0x8D0763C VA: 0x8D0763C
	private static void Internal_CallOnNavMeshPreUpdate() { }
}

// Dll : UnityEngine.AIModule.dll
// Namespace: 
public sealed class OnNavMeshPreUpdate : MulticastDelegate // TypeDefIndex: 44548
{

	// Methods

	// RVA: 0x8D076FC Offset: 0x8D076FC VA: 0x8D076FC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D0779C Offset: 0x8D0779C VA: 0x8D0779C Slot: 13
	public virtual void Invoke();
}
