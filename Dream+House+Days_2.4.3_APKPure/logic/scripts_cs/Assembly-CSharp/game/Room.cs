using data;
using java.io;
using java.util;
using main;

namespace game;

public class Room
{
	public class Block
	{
		public Vector mapchips_;

		public Vector combinations_;

		public Vector oldCombinations_;

		public MapChip centerChip_;

		public MapChip GetCenterChip()
		{
			return null;
		}

		public int GetMergeFloorFrame(int xi, int yi)
		{
			return 0;
		}
	}

	private static AppData apdat_;

	public int left_;

	public int top_;

	public int right_;

	public int bottom_;

	public Vector humans_;

	public Vector entranceOutside_;

	public Vector entranceInside_;

	public Vector buildings_;

	public bool dark_;

	public Vector blocks_;

	public int roomData_;

	public int flag_;

	public const int FLAG_PET = 1;

	public const int FLAG_MULTI = 2;

	public const int FLAG_CHILD = 4;

	public const int FLAG_FIND_RESEARCH_MULTI = 8;

	public const int FLAG_FIND_RESEARCH_CHILD = 16;

	public int[] recordIncome_;

	public int[] recordRent_;

	public int[] recordUpkeep_;

	public int humanLimit_;

	public Vector leaveBuffer_;

	private int rent_;

	private int bonusRent_;

	private int comfortable_;

	private int bonusComfortable_;

	private int upkeep_;

	private int noroiRent_;

	private int noroiComfortable_;

	private int noroiUpkeep_;

	public int[] noroiData_;

	public int[] modelTable_;

	private static Vector _babies;

	private Vector deserializeHumans_;

	private Vector deserializeBuildings_;

	public Room()
	{
	}

	public Room(Vector mapchips)
	{
	}

	public void Setup()
	{
	}

	public void UpdateEntrancies()
	{
	}

	private void _init()
	{
	}

	public void Update()
	{
	}

	public void CalcBlocks()
	{
	}

	public void CalcConnectEntrance(Block block)
	{
	}

	public void AttachHuman(Human h)
	{
	}

	public void DetachHuman(Human h)
	{
	}

	public void AttachBuilding(Building b)
	{
	}

	public void DetachBuilding(Building b)
	{
	}

	public void DetachAllHumans()
	{
	}

	public int GetUpKeep()
	{
		return 0;
	}

	public bool InRoom(float x, float y)
	{
		return false;
	}

	public bool InRoom(int xi, int yi)
	{
		return false;
	}

	public bool InRoom(MapChip mc)
	{
		return false;
	}

	public bool InDoor(int xi, int yi)
	{
		return false;
	}

	public bool InDoor(MapChip mc)
	{
		return false;
	}

	public void UpdateDark()
	{
	}

	public MapChip GetRandomChip()
	{
		return null;
	}

	public MapChip GetRandomChip(Block block)
	{
		return null;
	}

	public int GetBuildRestCount()
	{
		return 0;
	}

	public int GetDoorRestCount()
	{
		return 0;
	}

	public int GetBuildiLimit()
	{
		return 0;
	}

	public int GetBuildingCount()
	{
		return 0;
	}

	public string GetName()
	{
		return null;
	}

	public int GetRent()
	{
		return 0;
	}

	public int GetRent(bool bonus)
	{
		return 0;
	}

	public int GetComfortable()
	{
		return 0;
	}

	public int GetComfortable(bool bonus)
	{
		return 0;
	}

	public int GetBrain()
	{
		return 0;
	}

	public int GetBrain(bool bonus)
	{
		return 0;
	}

	public int GetTaste()
	{
		return 0;
	}

	public int GetTaste(bool bonus)
	{
		return 0;
	}

	public int GetMotion()
	{
		return 0;
	}

	public int GetMotion(bool bonus)
	{
		return 0;
	}

	public int GetPopular()
	{
		return 0;
	}

	public int GetPopular(bool bonus)
	{
		return 0;
	}

	public int GetAverageBrain(bool bonus)
	{
		return 0;
	}

	public int GetAverageTaste(bool bonus)
	{
		return 0;
	}

	public int GetAverageMotion(bool bonus)
	{
		return 0;
	}

	public int GetAveragePopular(bool bonus)
	{
		return 0;
	}

	public int GetAverageBrain2(bool bonus)
	{
		return 0;
	}

	public int GetAverageTaste2(bool bonus)
	{
		return 0;
	}

	public int GetAverageMotion2(bool bonus)
	{
		return 0;
	}

	public int GetAveragePopular2(bool bonus)
	{
		return 0;
	}

	public void LeaveResidents()
	{
	}

	public void LeaveResident(Human human)
	{
	}

	public void ChangeRoomResidents(Room target)
	{
	}

	public Vector GetBabies()
	{
		return null;
	}

	public Building GetAvailableBabyBed()
	{
		return null;
	}

	public void SetRoomData(RoomData data)
	{
	}

	public bool ExistPet()
	{
		return false;
	}

	public Human GetRandomPet()
	{
		return null;
	}

	public Human GetRandomHuman(Human exclusion)
	{
		return null;
	}

	public Block GetBlock(int xi, int yi)
	{
		return null;
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize2()
	{
	}

	public int GetThisYearIncome()
	{
		return 0;
	}

	public int GetThisYearUpkeep()
	{
		return 0;
	}

	public int GetHappy()
	{
		return 0;
	}

	public bool ExistBaby()
	{
		return false;
	}

	public Vector GetResidentList(bool pet)
	{
		return null;
	}

	public int GetResidentNum(bool pet)
	{
		return 0;
	}

	public void AvailableMulti()
	{
	}

	public void AvailableChild()
	{
	}

	public void AvailablePet()
	{
	}

	public void ResetCacheValue()
	{
	}

	public void UpdateModelTable()
	{
	}

	public void UpdateNoroi()
	{
	}

	public int GetNoroiCount()
	{
		return 0;
	}

	public bool IsMarriage()
	{
		return false;
	}
}
