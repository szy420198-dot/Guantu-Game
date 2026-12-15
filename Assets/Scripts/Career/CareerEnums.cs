namespace Guantu
{
    // 行政层级
    public enum AdministrativeLevel
    {
        Township = -1,    // 乡镇
        County = 0,       // 县区
        Prefecture = 1,  // 地市
        Province = 2,    // 省级
        Central = 3      // 中央
    }

    // 职务：代表实际担任的领导岗位
    public enum OfficialPosition
    {
        None = 0,
        Clerk = 1,              // 科员岗位
        DeputySectionChief = 2,// 副科级领导职务
        SectionChief = 3,       // 正科级领导职务
        DeputyCountyChief = 4,  // 副县级领导职务
        CountyChief = 5,        // 正县级领导职务
        DeputyMayor = 6,        // 副市级领导职务
        Mayor = 7,              // 正市级领导职务
        DeputyGovernor = 8,     // 副省级领导职务
        Governor = 9            // 正省级领导职务
    }

    // 职级：与实际职务分开记录
    public enum OfficialRank
    {
        None = 0,
        FirstLevelClerk = 1,
        FourthLevelSectionMember = 2,
        ThirdLevelSectionMember = 3,
        SecondLevelSectionMember = 4,
        FirstLevelSectionMember = 5,
        FourthLevelResearcher = 6,
        ThirdLevelResearcher = 7,
        SecondLevelResearcher = 8,
        FirstLevelResearcher = 9
    }

    // 任职变动类型
    public enum CareerChangeType
    {
        InitialAppointment = 0,
        Promotion = 1,
        Transfer = 2,
        Demotion = 3,
        Removal = 4,
        RankAdjustment = 5
    }
}
