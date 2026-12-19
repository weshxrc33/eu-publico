// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public abstract class SoundInstancePool<T> : ISoundInstanceOwner // TypeDefIndex: 39540
{

	// Fields
	protected readonly List<T> m_RunningInstances; // 0x0
	protected readonly Queue<T> m_FreeInstances; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public List<T> FindSoundInstances(Predicate<T> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F2F50 Offset: 0x85F2F50 VA: 0x85F2F50
	|-SoundInstancePool<object>.FindSoundInstances
	*/

	// RVA: -1 Offset: -1
	public void OnSoundInstanceSpawn(T instance) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F3350 Offset: 0x85F3350 VA: 0x85F3350
	|-SoundInstancePool<object>.OnSoundInstanceSpawn
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void OnSoundInstanceStopped(SoundInstance instance) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F345C Offset: 0x85F345C VA: 0x85F345C
	|-SoundInstancePool<object>.OnSoundInstanceStopped
	*/

	// RVA: -1 Offset: -1 Slot: 5
	internal virtual void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F35B4 Offset: 0x85F35B4 VA: 0x85F35B4
	|-SoundInstancePool<object>.Clear
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F364C Offset: 0x85F364C VA: 0x85F364C
	|-SoundInstancePool<object>..ctor
	*/
}
