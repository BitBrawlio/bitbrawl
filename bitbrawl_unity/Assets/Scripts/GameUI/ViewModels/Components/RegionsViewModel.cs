using System.Collections.Generic;
using Core.Network.Regions;
using UniRx;

namespace GameUI.ViewModels.Components
{
    public class RegionsViewModel
    {
        private readonly IRegionsService _regionsService;

        public IReactiveProperty<RegionInfo> SelectedRegion { get; }
        public IReadOnlyList<RegionInfo> RegionsList { get; }

        public RegionsViewModel(IRegionsService regionsService)
        {
            _regionsService = regionsService;

            SelectedRegion = new ReactiveProperty<RegionInfo>(regionsService.CurrentRegion);
            SelectedRegion.Subscribe(region => _regionsService.SetRegion(region));

            RegionsList = regionsService.AvailableRegions;
        }
    }
}