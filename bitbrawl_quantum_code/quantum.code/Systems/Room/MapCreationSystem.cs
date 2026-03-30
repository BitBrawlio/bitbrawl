using System.Collections.Generic;

namespace Quantum.Systems.Room
{
    public unsafe class MapCreationSystem : SystemSignalsOnly, ISignalOnMapChangeRequest
    {
        public void OnMapChangeRequest(Frame f)
        {
            var prevMap = f.Global->Map;
            var levelsContainer = f.FindAsset<LevelsContainer>(f.RuntimeConfig.Levels.Id);

            // RANDOM MAP
            var randomMapIndex = f.Global->RngSession.Next(0, levelsContainer.Levels.Length);
            //var randomMapIndex = 5;

            // Map information set to global frame to easily access throughout quantum
            f.Global->Map = levelsContainer.Levels[randomMapIndex].Map;
            f.Global->LevelIndex = randomMapIndex;
            f.Global->MapBounds = levelsContainer.Levels[randomMapIndex].MapBounds; // Used by some prefab spawning logic
            
            // Inform Unity of map change
            f.Events.MapChanged(prevMap, f.Global->Map, f.Global->LevelIndex);
            
            // Set collider information of runtime configuration (not sure why saved here but well guess it works since it uses "frame" as data containers
            f.RuntimeConfig.Platforms = new List<MapPlatformInfo>();
            
            var map = f.FindAsset<Map>(f.Global->Map.Id);
            foreach (var collider in map.StaticColliders2D)
            {
                if (collider.StaticData.Layer == f.Layers.GetLayerIndex("Platform") && 
                    collider.ShapeType == Shape2DType.Box)
                {
                    f.RuntimeConfig.Platforms.Add(new MapPlatformInfo(collider.Position.X - collider.BoxExtents.X, collider.Position.X + collider.BoxExtents.X, collider.Position.Y + collider.BoxExtents.Y));
                }
            }
        }
    }
}
