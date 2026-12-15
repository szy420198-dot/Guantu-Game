using System;
using UnityEngine;
namespace Guantu
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public PlayerData Data { get; private set; }
        public event Action OnDataChanged;
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Data = SaveService.Load() ?? new PlayerData();
if (Data.npcDatabase == null)
    Data.npcDatabase = new NPCDatabase();
Data.npcDatabase.Initialize();
            NPCLifeSystem.Initialize(Data);
            if (Data.organization == null)
                Data.organization = new OrganizationData();
            OrganizationSystem.Initialize(Data.organization);
            AdministrativeHierarchySystem.Initialize(Data.organization);
            WorldMapSystem.Initialize(Data);
            PersonnelSystem.Initialize(Data);
            FactionSystem.Initialize(Data);
            PowerNetworkSystem.Initialize(Data);
            PolicySystem.Initialize(Data);
            EconomySystem.Initialize(Data);
            LivelihoodSystem.Initialize(Data);
            CrisisSystem.Initialize(Data);
            AssetSystem.Initialize(Data);
            SocialSystem.Initialize(Data);
            FamilySystem.Initialize(Data);
            LifestyleSystem.Initialize(Data);
            HomeSystem.Initialize(Data);
            CommunitySystem.Initialize(Data);
            TransportSystem.Initialize(Data);
            CommerceSystem.Initialize(Data);
            TourismSystem.Initialize(Data);
            if (Data.careerPolitics == null)
                Data.careerPolitics = new CareerPoliticsData();
        }
        public void NewGame(string playerName, string background)
        {
            Data = new PlayerData { playerName = string.IsNullOrWhiteSpace(playerName) ? "新干部" : playerName, birthBackground = background };
            NPCLifeSystem.Initialize(Data);
            if (Data.organization == null)
                Data.organization = new OrganizationData();
            OrganizationSystem.Initialize(Data.organization);
            AdministrativeHierarchySystem.Initialize(Data.organization);
            WorldMapSystem.Initialize(Data);
            PersonnelSystem.Initialize(Data);
            FactionSystem.Initialize(Data);
            PowerNetworkSystem.Initialize(Data);
            PolicySystem.Initialize(Data);
            EconomySystem.Initialize(Data);
            LivelihoodSystem.Initialize(Data);
        CrisisSystem.Initialize(Data);
            AssetSystem.Initialize(Data);
            SocialSystem.Initialize(Data);
            FamilySystem.Initialize(Data);
            LifestyleSystem.Initialize(Data);
            HomeSystem.Initialize(Data);
            CommunitySystem.Initialize(Data);
            TransportSystem.Initialize(Data);
            CommerceSystem.Initialize(Data);
            TourismSystem.Initialize(Data);
            Save();
            OnDataChanged?.Invoke();
        }
        public void AdvanceDay()
{
    Data.daysPassed++;
            GameTaskSystem.Advance(Data);
        CrisisSystem.AdvanceDay(Data);
            if (Data.activeEvent == null &&
            (Data.crisisData == null || Data.crisisData.activeCrisis == null) &&
            Data.daysPassed % 7 == 0)
                Data.activeEvent = GameEventSystem.CreateRandomEvent();
    Data.energy = Mathf.Max(0, Data.energy - 5);

    int oldMonth = Data.month;
    int oldYear = Data.year;

    DateTime date = new DateTime(Data.year, Data.month, Data.day).AddDays(1);
    Data.year = date.Year;
    Data.month = date.Month;
    Data.day = date.Day;
    WorldMapSystem.AdvanceDay(Data);

    if (Data.day == 1)
    {
        Data.money += 3500;
    }

    if (Data.month != oldMonth || Data.year != oldYear)
    {
        if (Data.career != null)
            CareerTimeSystem.AdvanceMonth(Data.career);

        if (Data.city == null)
            Data.city = new CityData();

        CityGovernanceSystem.AdvanceMonth(Data.city);
                PolicySystem.AdvanceMonth(Data);
                EconomySystem.AdvanceMonth(Data);
                LivelihoodSystem.AdvanceMonth(Data);
                NPCLifeSystem.AdvanceMonth(Data);
                AssetSystem.AdvanceMonth(Data);
                FamilySystem.AdvanceMonth(Data);
                HomeSystem.AdvanceMonth(Data);
                CommunitySystem.AdvanceMonth(Data);
            TransportSystem.AdvanceMonth(Data);
                BusinessSystem.AdvanceMonth(Data);
                CommerceSystem.AdvanceMonth(Data);
            TourismSystem.AdvanceMonth(Data);
    }

    if (Data.month == 1 && Data.day == 1)
    {
        Data.age++;
                CareerPoliticsSystem.RunAnnualReview(Data, Data.year);
                NPCLifeSystem.AdvanceYear(Data, Data.year);
                FamilySystem.AdvanceYear(Data);
        if (Data.city != null)
            Data.city.developmentYear = Data.year;
    }

    Save();
    OnDataChanged?.Invoke();
}


        public bool BuyProperty(string name, int price, int rent)
        {
            if (Data == null) return false;
            bool result = AssetSystem.BuyProperty(Data, name, price, rent);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }

        public bool SetPropertyStatus(string id, int status)
        {
            if (Data == null) return false;
            bool result = AssetSystem.SetPropertyStatus(Data, id, status);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }

        public bool SellProperty(string id)
        {
            if (Data == null) return false;
            bool result = AssetSystem.SellProperty(Data, id);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }

        public bool BuyVehicle(string name, int price, int maintenance)
        {
            if (Data == null) return false;
            bool result = AssetSystem.BuyVehicle(Data, name, price, maintenance);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }

        public bool SellVehicle(string id)
        {
            if (Data == null) return false;
            bool result = AssetSystem.SellVehicle(Data, id);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }


    public bool FamilyMarry(string spouseName)
    {
        if (Data == null) return false;
        bool result = FamilySystem.Marry(Data, spouseName);
        if (result) { Save(); OnDataChanged?.Invoke(); }
        return result;
    }

    public bool FamilyHaveChild(string childName)
    {
        if (Data == null) return false;
        bool result = FamilySystem.HaveChild(Data, childName);
        if (result) { Save(); OnDataChanged?.Invoke(); }
        return result;
    }

    public void FamilyImproveRelationship()
    {
        if (Data == null) return;
        FamilySystem.ImproveRelationship(Data);
        Save();
        OnDataChanged?.Invoke();
    }


    public bool SocialInteract(string npcId, int action)
    {
        if (Data == null) return false;
        bool result = SocialSystem.Interact(Data, npcId, action);
        if (result) { Save(); OnDataChanged?.Invoke(); }
        return result;
    }

        public bool StartLocalTransport(int mode, string destination, int distanceKm, string vehicleId = "")
        {
            if (Data == null) return false;
            bool result = TransportSystem.Travel(Data, mode, destination, distanceKm, vehicleId);
            if (result)
            {
                Save();
                OnDataChanged?.Invoke();
            }
            return result;
        }

    public bool StartWorldTravel(string destinationUnitId)
        {
            if (Data == null) return false;
            bool result = WorldMapSystem.StartTravel(Data, destinationUnitId);
            if (result)
            {
                Save();
                OnDataChanged?.Invoke();
            }
            return result;
        }

public void ChooseEventOption(int choice)
        {
            if (Data == null || Data.activeEvent == null) return;
            if (Data.city == null) Data.city = new CityData();
            GameEventSystem.ApplyChoice(Data, choice);
            Save();
            OnDataChanged?.Invoke();
        }

        public bool ResolveCrisis(int response)
    {
        if (Data == null) return false;
        bool result = CrisisSystem.Resolve(Data, response);
        if (result)
        {
            Save();
            OnDataChanged?.Invoke();
        }
        return result;
    }

    public bool ApplyCareerPromotion()
        {
            if (Data == null) return false;
            bool result = CareerPoliticsSystem.ApplyPromotion(Data);
            Save();
            OnDataChanged?.Invoke();
            return result;
        }


        public bool ApplyCareerRankAdjustment()
        {
            if (Data == null) return false;
            bool result = CareerPoliticsSystem.ApplyRankAdjustment(Data);
            Save();
            OnDataChanged?.Invoke();
            return result;
        }

        public void RunCareerAssessment()
        {
            if (Data == null) return;
            CareerPoliticsSystem.RunAnnualReview(Data, Data.year);
            Save();
            OnDataChanged?.Invoke();
        }


        public bool PersonnelAppointPlayer(OfficialPosition position, string department)
        {
            var d = OrganizationSystem.FindDepartment(Data.organization, department);
            return d != null && PersonnelAppointPlayer(position, d.unitName, department);
        }

        public bool PersonnelAppointPlayer(OfficialPosition position, string unit, string department)
        {
            bool ok = PersonnelSystem.AppointPlayer(Data, position, unit, department, "人事管理面板任命");
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool PersonnelTransfer(string personId, string department)
        {
            var d = OrganizationSystem.FindDepartment(Data.organization, department);
            return d != null && PersonnelTransfer(personId, d.unitName, department);
        }

        public bool PersonnelTransfer(string personId, string unit, string department)
        {
            bool ok = personId == "PLAYER"
                ? PersonnelSystem.TransferPlayer(Data, unit, department, "人事管理面板调动")
                : PersonnelSystem.TransferNPC(Data, personId, unit, department, "人事管理面板调动");
            if (ok)
            {
                OrganizationSystem.RebuildOccupancy(
                    Data.organization, Data.personnel);
                Save();
                OnDataChanged?.Invoke();
            }
            return ok;
        }


        public bool OrganizationAddDepartment(
            string unit, string name, int positions,
            string parentDepartmentId, string description)
        {
            if (Data == null || Data.organization == null) return false;
            string government = OrganizationSystem.ResolveGovernmentName(
                Data.organization, unit);
            var adminUnit = Data.organization.administrativeUnits.Find(
                x => x != null && x.governmentName == government);
            if (adminUnit == null) return false;

            bool ok = OrganizationSystem.AddDepartment(
                Data.organization, name, government, adminUnit.level,
                positions, parentDepartmentId, description);
            if (ok)
            {
                OrganizationSystem.RebuildOccupancy(
                    Data.organization, Data.personnel);
                Save();
                OnDataChanged?.Invoke();
            }
            return ok;
        }

        public bool OrganizationAdjustPositions(
            string unit, string department, int positions)
        {
            if (Data == null || Data.organization == null) return false;
            bool ok = OrganizationSystem.AdjustPositions(
                Data.organization, unit, department, positions);
            if (ok)
            {
                OrganizationSystem.RebuildOccupancy(
                    Data.organization, Data.personnel);
                Save();
                OnDataChanged?.Invoke();
            }
            return ok;
        }

        public bool OrganizationRemoveDepartment(
            string unit, string department)
        {
            if (Data == null || Data.organization == null) return false;
            bool ok = OrganizationSystem.RemoveDepartment(
                Data.organization, Data.personnel, unit, department);
            if (ok)
            {
                Save();
                OnDataChanged?.Invoke();
            }
            return ok;
        }

        public bool OrganizationMergeDepartments(
            string unit, string source, string target)
        {
            if (Data == null || Data.organization == null) return false;
            bool ok = OrganizationSystem.MergeDepartments(
                Data.organization, Data.personnel,
                unit, source, unit, target);
            if (ok)
            {
                Save();
                OnDataChanged?.Invoke();
            }
            return ok;
        }

        public bool PersonnelRemove(string personId)
        {
            bool ok = personId == "PLAYER"
                ? PersonnelSystem.RemovePlayer(Data, "人事管理面板免职")
                : PersonnelSystem.RemoveNPC(Data, personId, "人事管理面板免职");
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool PersonnelAppointNPC(string personId, string department)
        {
            var d = OrganizationSystem.FindDepartment(Data.organization, department);
            return d != null && PersonnelAppointNPC(personId, d.unitName, department);
        }

        public bool PersonnelAppointNPC(string personId, string unit, string department)
        {
            bool ok = PersonnelSystem.AppointNPC(Data, personId, "科员", unit, department, "人事管理面板任命");
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool CreateFaction(string name)
        {
            bool ok = FactionSystem.Create(Data, name, "PLAYER");
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool JoinFaction(string factionId)
        {
            bool ok = FactionSystem.Join(Data, factionId, "PLAYER");
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool LeaveFaction(string factionId)
        {
            bool ok = FactionSystem.Leave(Data, factionId, "PLAYER");
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool StartPolicy(int policyType)
        {
            if (Data == null) return false;
            bool ok = PolicySystem.Start(Data, policyType);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool StartInvestmentProject(int projectType)
        {
            if (Data == null) return false;
            bool ok = EconomySystem.StartProject(Data, projectType);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }


        public bool StartPersonalBusiness(int type)
        {
            if (Data == null) return false;
            bool ok = BusinessSystem.StartBusiness(Data, type, "");
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool HireBusinessEmployee(int index)
        {
            if (Data == null) return false;
            bool ok = BusinessSystem.HireEmployee(Data, index);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool ExpandPersonalBusiness(int index)
        {
            if (Data == null) return false;
            bool ok = BusinessSystem.ExpandBusiness(Data, index);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool ApplyLivelihoodAction(int actionType)
        {
            if (Data == null) return false;
            bool ok = LivelihoodSystem.Apply(Data, actionType);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }


        public bool LifestyleSpend(int type)
        {
            if (Data == null) return false;
            bool ok = LifestyleSystem.Spend(Data, type);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool LifestyleBuyItem(int type)
        {
            if (Data == null) return false;
            bool ok = LifestyleSystem.BuyItem(Data, type);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool LifestyleLeisure(int type)
        {
            if (Data == null) return false;
            bool ok = LifestyleSystem.Leisure(Data, type);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }


            public bool VisitTourismAttraction(int type)
        {
            if (Data == null) return false;
            bool ok = TourismSystem.Visit(Data, type);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool UpgradeTourismAttraction(int type)
        {
            if (Data == null) return false;
            bool ok = TourismSystem.Upgrade(Data, type);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool CommerceShop(int type)
        {
            if (Data == null) return false;
            bool ok = CommerceSystem.Shop(Data, type);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

        public bool UpgradeCommerceFacility(int index)
        {
            if (Data == null) return false;
            bool ok = CommerceSystem.UpgradeFacility(Data, index);
            if (ok) { Save(); OnDataChanged?.Invoke(); }
            return ok;
        }

public bool HomeUpgradeRenovation(string id)
    {
        if (Data == null) return false;
        bool result = HomeSystem.UpgradeRenovation(Data, id);
        if (result) { Save(); OnDataChanged?.Invoke(); }
        return result;
    }

    public bool HomeAddRoom(string id, int type)
    {
        if (Data == null) return false;
        bool result = HomeSystem.AddRoom(Data, id, type);
        if (result) { Save(); OnDataChanged?.Invoke(); }
        return result;
    }

    public bool HomeBuyFurniture(string id, int roomType, int furnitureType)
    {
        if (Data == null) return false;
        bool result = HomeSystem.BuyFurniture(Data, id, roomType, furnitureType);
        if (result) { Save(); OnDataChanged?.Invoke(); }
        return result;
    }

    public bool HomeSetPrimaryResidence(string id)
    {
        if (Data == null) return false;
        bool result = HomeSystem.SetPrimaryResidence(Data, id);
        if (result) { Save(); OnDataChanged?.Invoke(); }
        return result;
    }

public void Save() => SaveService.Save(Data);
        private void OnApplicationPause(bool pause) { if (pause && Data != null) Save(); }
        private void OnApplicationQuit() { if (Data != null) Save(); }

        public bool SetCommunityTenant(string id, string name)
        {
            bool result = CommunitySystem.SetTenant(Data, id, name);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }

        public bool RemoveCommunityTenant(string id)
        {
            bool result = CommunitySystem.RemoveTenant(Data, id);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }

        public bool UpgradeCommunity(string id, int type)
        {
            bool result = CommunitySystem.Upgrade(Data, id, type);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }

        public bool RepairCommunity(string id)
        {
            bool result = CommunitySystem.Repair(Data, id);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }

        public bool AddCommunityNeighbor(string id,string name)
        {
            bool result = CommunitySystem.AddNeighbor(Data,id,name);
            if(result){Save(); OnDataChanged?.Invoke();}
            return result;
        }

        public bool VisitCommunityNeighbor(string id, int index)
        {
            bool result = CommunitySystem.VisitNeighbor(Data, id, index);
            if (result) { Save(); OnDataChanged?.Invoke(); }
            return result;
        }

    }
}
