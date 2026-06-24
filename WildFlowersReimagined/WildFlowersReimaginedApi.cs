using StardewModdingAPI;
using StardewValley;
using StardewValley.GameData.Crops;
using StardewValley.ItemTypeDefinitions;
using StardewValley.TerrainFeatures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WildFlowersReimagined


{
    /// <summary>
    /// WildFlowersReimagined API
    /// </summary>
    public interface IWildFlowersReimaginedApi
    {
        /// <summary>
        /// Returns the List of known flowers
        /// </summary>
        /// <returns>List of ItemMetadata objects that are known to be valid flowers</returns>
        public List<ItemMetadata> GetKnownFlowers();

        /// <summary>
        /// Cast a Grass TerrainFeature and attempts to down cast it to the GrassFlower IGrassFlower interface
        /// </summary>
        /// <param name="candidate"></param>
        /// <returns>IFlowerGrass if it's a FlowerGrass, null otherwise</returns>
        public IFlowerGrass? AsFlowerGrass(Grass candidate);
    }

    public class WildFlowersReimaginedApi: IWildFlowersReimaginedApi
    {
        private readonly SeedMap seedMap;

        internal WildFlowersReimaginedApi(SeedMap seedMap)
        {
            this.seedMap = seedMap;
        }

        public List<ItemMetadata> GetKnownFlowers()
        {
            return this.seedMap.GetFlowerConfigMap().Keys.ToList();
        }

        public IFlowerGrass? AsFlowerGrass(Grass candidate)
        {
            if (candidate == null)
            {
                return null;
            }
            if (candidate is FlowerGrass)
            {
                return (IFlowerGrass)candidate;
            }
            return null;
        }
    }
}
