// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public interface IPropertyCollector // TypeDefIndex: 43683
{

	// Methods

	//  Slot: 0
	public abstract void PushActiveGameObject(GameObject gameObject);

	//  Slot: 1
	public abstract void PopActiveGameObject();

	//  Slot: 2
	public abstract void AddFromClip(AnimationClip clip);

	//  Slot: 3
	public abstract void AddFromClips(IEnumerable<AnimationClip> clips);

	//  Slot: 4
	public abstract void AddFromName<T>(string name);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IPropertyCollector.AddFromName<object>
	*/

	//  Slot: 5
	public abstract void AddFromName(string name);

	//  Slot: 6
	public abstract void AddFromClip(GameObject obj, AnimationClip clip);

	//  Slot: 7
	public abstract void AddFromClips(GameObject obj, IEnumerable<AnimationClip> clips);

	//  Slot: 8
	public abstract void AddFromName<T>(GameObject obj, string name);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IPropertyCollector.AddFromName<object>
	*/

	//  Slot: 9
	public abstract void AddFromName(GameObject obj, string name);

	//  Slot: 10
	public abstract void AddFromName(Component component, string name);

	//  Slot: 11
	public abstract void AddFromComponent(GameObject obj, Component component);

	//  Slot: 12
	public abstract void AddObjectProperties(Object obj, AnimationClip clip);
}
