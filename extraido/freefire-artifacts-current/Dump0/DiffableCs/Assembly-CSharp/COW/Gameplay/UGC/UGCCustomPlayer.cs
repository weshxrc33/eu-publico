// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCCustomPlayer // TypeDefIndex: 32954
{

	// Fields
	[CompilerGenerated]
	private int <CustomPlayerState>k__BackingField; // 0x10
	public string UGCEntityID; // 0x18
	public Transform Obj; // 0x20
	internal Player BindedPlayer; // 0x28
	private UGCEntityDataStore m_DataStore; // 0x30

	// Properties
	public int CustomPlayerState { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B4A10 Offset: 0x57B4A10 VA: 0x57B4A10
	public int get_CustomPlayerState() { }

	[CompilerGenerated]
	// RVA: 0x57B4A18 Offset: 0x57B4A18 VA: 0x57B4A18
	private void set_CustomPlayerState(int value) { }

	// RVA: 0x57B4A20 Offset: 0x57B4A20 VA: 0x57B4A20
	internal void .ctor(string ugcEntityID, Player bindedPlayer, GameObject obj, UGCEntityDataStore dataStore) { }

	// RVA: 0x57B4B98 Offset: 0x57B4B98 VA: 0x57B4B98
	public void Destroy() { }

	// RVA: 0x57B4CF4 Offset: 0x57B4CF4 VA: 0x57B4CF4
	public void SetCustomPlayerState(int state) { }

	// RVA: 0x57B4E58 Offset: 0x57B4E58 VA: 0x57B4E58
	public void SetVisualPosition(Vector3 pos) { }

	// RVA: 0x57B4F3C Offset: 0x57B4F3C VA: 0x57B4F3C
	public void SetVisualRotation(Quaternion rot) { }
}
