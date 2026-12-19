// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public interface Timeline // TypeDefIndex: 41839
{

	// Properties
	public abstract int PropertyId { get; }

	// Methods

	//  Slot: 0
	public abstract void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixBlend blend, MixDirection direction);

	//  Slot: 1
	public abstract int get_PropertyId();
}
