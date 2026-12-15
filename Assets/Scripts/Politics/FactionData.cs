using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class FactionMemberData
    {
        public string personId;
        public string personName;
        public string role = "普通成员";
        public int loyalty = 50;
    }

    [Serializable]
    public class FactionRecord
    {
        public string factionId;
        public string factionName;
        public string leaderId;
        public int influence = 20;
        public string description = "";
        public List<FactionMemberData> members = new List<FactionMemberData>();
    }

    [Serializable]
    public class FactionData
    {
        public List<FactionRecord> factions = new List<FactionRecord>();
    }
}
