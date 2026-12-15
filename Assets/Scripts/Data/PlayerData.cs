using System;
namespace Guantu
{
    [Serializable]
    public class PlayerData
    {
        public CityData city = new CityData();
        public PolicyData policyData = new PolicyData();
        public EconomyData economyData = new EconomyData();
        public BusinessData businessData = new BusinessData();
        public LivelihoodData livelihoodData = new LivelihoodData();
        public OrganizationData organization = new OrganizationData();
        public PersonnelData personnel = new PersonnelData();
        public FactionData factionData = new FactionData();
        public PowerRelationData powerRelations = new PowerRelationData();
    public NPCDatabase npcDatabase = new NPCDatabase();
        public int npcLifeSystemVersion = 1;
        public GameEventData activeEvent;
        public System.Collections.Generic.List<GameEventData> eventHistory = new System.Collections.Generic.List<GameEventData>();
        public GameTaskData activeTask;
        public CrisisData crisisData = new CrisisData();
        public WorldMapData worldMapData = new WorldMapData();
        public AssetPortfolioData assets = new AssetPortfolioData();
        public FamilyData family = new FamilyData();
        public SocialData socialData = new SocialData();
        public LifestyleData lifestyle = new LifestyleData();
        public HomePortfolioData homeData = new HomePortfolioData();
        public CommunityPortfolioData communityData = new CommunityPortfolioData();
        public TransportData transportData = new TransportData();
        public CommerceData commerceData = new CommerceData();
        public TourismData tourismData = new TourismData();

        public CareerData career = CareerSystem.CreateCareer();
        public CareerPoliticsData careerPolitics = new CareerPoliticsData();

        public string playerName = "新干部";
        public string birthBackground = "普通家庭";
        public int age = 22;
        public string position = "基层工作人员";
        public string department = "综合办公室";
        public string cityName = "青岚市";
        public int money = 12000;
        public int health = 100;
        public int energy = 100;
        public int ability = 50;
        public int daysPassed = 0;
        public int year = 2026;
        public int month = 1;
        public int day = 1;
    }
}
