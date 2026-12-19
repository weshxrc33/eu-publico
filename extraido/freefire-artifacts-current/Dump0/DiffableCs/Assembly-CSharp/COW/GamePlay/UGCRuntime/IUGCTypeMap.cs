// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCTypeMap // TypeDefIndex: 38404
{

	// Methods

	//  Slot: 0
	public abstract void InitCustomTypeMap(JIFCJJNJCAO customTypeMap);

	//  Slot: 1
	public abstract long TypeNameToID(string typeName);

	//  Slot: 2
	public abstract string TypeIDToName(long typeID);

	//  Slot: 3
	public abstract Tuple2<KBLOFKHCFEF, bool> FindType(long typeID);

	//  Slot: 4
	public abstract Tuple2<KBLOFKHCFEF, bool> FindTypeByName(string typeName);

	//  Slot: 5
	public abstract bool IsSubClassOf(long targetBaseTypeID, long typeID);

	//  Slot: 6
	public abstract bool IsSubclassOfByName(string targetBaseTypeName, string typeName);

	//  Slot: 7
	public abstract List<long> GetType2ObjectBaseTypes(long targetTypeID);

	//  Slot: 8
	public abstract List<long> ExpandTypeID2Components(long typeID);

	//  Slot: 9
	public abstract bool ContainsDeclare(int declare, BIKLMDGKLJI keyword);

	//  Slot: 10
	public abstract Tuple2<long, bool> GetEnumConstType(long targetTypeID);

	//  Slot: 11
	public abstract bool IsEnumConstType(long enumTypeID, long targetTypeID);

	//  Slot: 12
	public abstract bool IsTypeAccept(long hostTypeID, long targetTypeID);

	//  Slot: 13
	public abstract UGCComponentProp GetComponentProp(long propID);

	//  Slot: 14
	public abstract List<UGCComponentProp> GetComponentProps(long cmpTypeID);

	//  Slot: 15
	public abstract ECmpPropAccessType GetPropAccessType(long propID);

	//  Slot: 16
	public abstract long GetPropType(long propID);

	//  Slot: 17
	public abstract long GetPropOwnerComponentID(long propID);

	//  Slot: 18
	public abstract long ConvertSyncID2PropID(int syncID);

	//  Slot: 19
	public abstract bool IsReadOnly(long prop);

	//  Slot: 20
	public abstract bool IsObservable(long prop);

	//  Slot: 21
	public abstract bool IsCustomType(long typeID);

	//  Slot: 22
	public abstract BFONPJJLDNE FindComponent(long typeID);

	//  Slot: 23
	public abstract bool IsEntityType(long typeID);

	//  Slot: 24
	public abstract UGCComponentProp GetComPropByName(long componentType, string propName);

	//  Slot: 25
	public abstract long GetComPropIDByName(long componentType, string propName);
}
