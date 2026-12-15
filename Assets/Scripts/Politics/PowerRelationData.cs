using System;
using System.Collections.Generic;

namespace Guantu
{
    [Serializable]
    public class PowerRelationRecord
    {
        public string fromId;
        public string toId;
        public int trust = 50;
        public int support = 50;
        public string relation = "普通关系";
    }

    [Serializable]
    public class PowerRelationData
    {
        public List<PowerRelationRecord> relations =
            new List<PowerRelationRecord>();
    }
}
