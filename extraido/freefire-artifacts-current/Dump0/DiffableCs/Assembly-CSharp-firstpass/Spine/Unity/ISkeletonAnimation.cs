// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public interface ISkeletonAnimation // TypeDefIndex: 41987
{

	// Properties
	public abstract Skeleton Skeleton { get; }

	// Methods

	[CompilerGenerated]
	//  Slot: 0
	public abstract void add_UpdateLocal(UpdateBonesDelegate value);

	[CompilerGenerated]
	//  Slot: 1
	public abstract void remove_UpdateLocal(UpdateBonesDelegate value);

	[CompilerGenerated]
	//  Slot: 2
	public abstract void add_UpdateWorld(UpdateBonesDelegate value);

	[CompilerGenerated]
	//  Slot: 3
	public abstract void remove_UpdateWorld(UpdateBonesDelegate value);

	[CompilerGenerated]
	//  Slot: 4
	public abstract void add_UpdateComplete(UpdateBonesDelegate value);

	[CompilerGenerated]
	//  Slot: 5
	public abstract void remove_UpdateComplete(UpdateBonesDelegate value);

	//  Slot: 6
	public abstract Skeleton get_Skeleton();
}
