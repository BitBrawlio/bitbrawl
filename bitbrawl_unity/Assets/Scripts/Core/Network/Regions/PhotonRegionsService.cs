using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Realtime;

//using Fusion.Photon.Realtime;

namespace Core.Network.Regions
{
    public interface IRegionsService
    {
        RegionInfo CurrentRegion { get; }
        IReadOnlyList<RegionInfo> AvailableRegions { get; }
        bool SetRegion(RegionInfo region);
    }

    public class PhotonRegionsService : IRegionsService
    {
        public RegionInfo CurrentRegion { get; private set; }
        public IReadOnlyList<RegionInfo> AvailableRegions { get; }

        private readonly AppSettings _photonSettings;

        public PhotonRegionsService(IReadOnlyList<RegionInfo> regionsInfo)
            : this(regionsInfo, PhotonServerSettings.Instance)
        {
        }

        public PhotonRegionsService(IReadOnlyList<RegionInfo> regionsInfo, PhotonServerSettings settings)
        {
            _photonSettings = settings.AppSettings;
            AvailableRegions = regionsInfo;

            try
            {
                CurrentRegion = AvailableRegions.First(x => x.Code == _photonSettings.FixedRegion);
            }
            catch (InvalidOperationException)
            {
                CurrentRegion = new RegionInfo("Unrecognized", _photonSettings.FixedRegion);
            }
        }

        public bool SetRegion(RegionInfo region)
        {
            if (!AvailableRegions.Contains(region)) return false;

            CurrentRegion = region;
            _photonSettings.FixedRegion = region.Code;
            return true;
        }
    }
}