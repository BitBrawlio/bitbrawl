using System;

namespace Core.Network.Regions
{
    [Serializable]
    public struct RegionInfo
    {
        public string Name;
        public string Code;

        public RegionInfo(string name, string code)
        {
            Name = name;
            Code = code;
        }

        public void Deconstruct(out string name, out string code)
        {
            name = Name;
            code = Code;
        }
    }
}