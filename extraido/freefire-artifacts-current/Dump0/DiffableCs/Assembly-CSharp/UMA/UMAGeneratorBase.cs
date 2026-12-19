// Dll : Assembly-CSharp.dll
// Namespace: UMA
public abstract class UMAGeneratorBase : MonoBehaviour // TypeDefIndex: 1135
{

	// Fields
	public bool fitAtlas; // 0x20
	[HideInInspector]
	public TextureMerge textureMerge; // 0x28
	[Tooltip("Convert this to a normal texture.")]
	public bool convertRenderTexture; // 0x30
	[Tooltip("Create Mipmaps for the generated texture. Checking this is a good idea.")]
	public bool convertMipMaps; // 0x31
	[Tooltip("Initial size of the texture atlas (square)")]
	public int atlasResolution; // 0x34
	protected static UMAGeneratorBase Instance; // 0x0

	// Methods

	//  Slot: 4
	public abstract void addDirtyUMA(UMAData umaToAdd);

	//  Slot: 5
	public abstract void addDirtyUMA(UMAData umaToAdd, bool highPriority);

	//  Slot: 6
	public abstract bool IsIdle();

	//  Slot: 7
	public abstract int QueueSize();

	//  Slot: 8
	public abstract void Work();

	//  Slot: 9
	public abstract void WorkSync(UMAData umadata);

	//  Slot: 10
	public abstract void RemoveData(UMAData umadata);

	// RVA: 0x1AB9880 Offset: 0x1AB9880 VA: 0x1AB9880
	public static UMAGeneratorBase GetInstanceNoFind() { }

	// RVA: 0x1AB98CC Offset: 0x1AB98CC VA: 0x1AB98CC
	public static UMAGeneratorBase FindInstance() { }

	// RVA: 0x1AB9A20 Offset: 0x1AB9A20 VA: 0x1AB9A20 Slot: 11
	public virtual void OnDestroy() { }

	// RVA: 0x1AB9AFC Offset: 0x1AB9AFC VA: 0x1AB9AFC Slot: 12
	public virtual void UpdateAvatar(UMAData umaData) { }

	// RVA: 0x1AB9F00 Offset: 0x1AB9F00 VA: 0x1AB9F00
	public static void SetAvatar(UMAData umaData, Animator animator) { }

	// RVA: 0x1ABA888 Offset: 0x1ABA888 VA: 0x1ABA888
	public static Avatar CreateAvatar(UMAData umaData, UmaTPose umaTPose) { }

	// RVA: 0x1ABA8EC Offset: 0x1ABA8EC VA: 0x1ABA8EC
	public static Avatar CreateGenericAvatar(UMAData umaData) { }

	// RVA: 0x1ABA930 Offset: 0x1ABA930 VA: 0x1ABA930
	public static HumanDescription CreateHumanDescription(UMAData umaData, UmaTPose umaTPose) { }

	// RVA: 0x1ABA984 Offset: 0x1ABA984 VA: 0x1ABA984
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AnimatorState // TypeDefIndex: 1134
{

	// Fields
	private int[] stateHashes; // 0x10
	private float[] stateTimes; // 0x18
	private AnimatorControllerParameter[] parameters; // 0x20

	// Methods

	// RVA: 0x1ABA040 Offset: 0x1ABA040 VA: 0x1ABA040
	public void SaveAnimatorState(Animator animator) { }

	// RVA: 0x1ABA34C Offset: 0x1ABA34C VA: 0x1ABA34C
	public void RestoreAnimatorState(Animator animator) { }

	// RVA: 0x1AB9FA0 Offset: 0x1AB9FA0 VA: 0x1AB9FA0
	public void .ctor() { }
}
