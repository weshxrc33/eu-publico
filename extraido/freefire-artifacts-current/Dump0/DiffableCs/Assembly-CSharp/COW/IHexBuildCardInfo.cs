// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IHexBuildCardInfo // TypeDefIndex: 11540
{

	// Properties
	public abstract uint CardId { get; }
	public abstract string CardName { get; }
	public abstract string Desc { get; }
	public abstract string[] Params { get; }
	public abstract uint BuildGroupId { get; }
	public abstract uint CardGroupType { get; }
	public abstract string[] Tags { get; }
	public abstract ResourceID BuildIcon { get; }
	public abstract string[] PriorityTags { get; }

	// Methods

	//  Slot: 0
	public abstract uint get_CardId();

	//  Slot: 1
	public abstract string get_CardName();

	//  Slot: 2
	public abstract string get_Desc();

	//  Slot: 3
	public abstract string[] get_Params();

	//  Slot: 4
	public abstract uint get_BuildGroupId();

	//  Slot: 5
	public abstract uint get_CardGroupType();

	//  Slot: 6
	public abstract string[] get_Tags();

	//  Slot: 7
	public abstract ResourceID get_BuildIcon();

	//  Slot: 8
	public abstract string[] get_PriorityTags();
}
