// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class AnimationStateData // TypeDefIndex: 41872
{

	// Fields
	internal SkeletonData skeletonData; // 0x10
	private readonly Dictionary<AnimationStateData.AnimationPair, float> animationToMixTime; // 0x18
	internal float defaultMix; // 0x20

	// Properties
	public SkeletonData SkeletonData { get; }
	public float DefaultMix { get; set; }

	// Methods

	// RVA: 0x1412CD4 Offset: 0x1412CD4 VA: 0x1412CD4
	public SkeletonData get_SkeletonData() { }

	// RVA: 0x1412CDC Offset: 0x1412CDC VA: 0x1412CDC
	public float get_DefaultMix() { }

	// RVA: 0x1412CE4 Offset: 0x1412CE4 VA: 0x1412CE4
	public void set_DefaultMix(float value) { }

	// RVA: 0x1412CEC Offset: 0x1412CEC VA: 0x1412CEC
	public void .ctor(SkeletonData skeletonData) { }

	// RVA: 0x1412E28 Offset: 0x1412E28 VA: 0x1412E28
	public void SetMix(string fromName, string toName, float duration) { }

	// RVA: 0x1412F48 Offset: 0x1412F48 VA: 0x1412F48
	public void SetMix(Animation from, Animation to, float duration) { }

	// RVA: 0x1413114 Offset: 0x1413114 VA: 0x1413114
	public float GetMix(Animation from, Animation to) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class AnimationPair // TypeDefIndex: 41870
{

	// Fields
	public readonly Animation a1; // 0x10
	public readonly Animation a2; // 0x18

	// Methods

	// RVA: 0x14130C4 Offset: 0x14130C4 VA: 0x14130C4
	public void .ctor(Animation a1, Animation a2) { }

	// RVA: 0x1413280 Offset: 0x1413280 VA: 0x1413280 Slot: 3
	public override string ToString() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class AnimationPairComparer : IEqualityComparer<AnimationStateData.AnimationPair> // TypeDefIndex: 41871
{

	// Fields
	public static readonly AnimationStateData.AnimationPairComparer Instance; // 0x0

	// Methods

	// RVA: 0x14132E8 Offset: 0x14132E8 VA: 0x14132E8 Slot: 4
	private bool System.Collections.Generic.IEqualityComparer<Spine.AnimationStateData.AnimationPair>.Equals(AnimationStateData.AnimationPair x, AnimationStateData.AnimationPair y) { }

	// RVA: 0x1413330 Offset: 0x1413330 VA: 0x1413330 Slot: 5
	private int System.Collections.Generic.IEqualityComparer<Spine.AnimationStateData.AnimationPair>.GetHashCode(AnimationStateData.AnimationPair obj) { }

	// RVA: 0x14133A0 Offset: 0x14133A0 VA: 0x14133A0
	public void .ctor() { }

	// RVA: 0x14133A8 Offset: 0x14133A8 VA: 0x14133A8
	private static void .cctor() { }
}
