using StardewValley;
using StardewValley.TerrainFeatures;
using Netcode;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Xml.Serialization;
using StardewValley.Tools;
using System;

namespace WildFlowersReimagined
{
    /// <summary>
    /// Public interface for the FlowerGrass Terrain Feature.
    /// </summary>
    public interface IFlowerGrass
    {
        /// <summary>
        /// Get the underlaying Flower as a crop.
        /// </summary>
        public Crop Crop { get; }

        /// <summary>
        /// Harvest the Flower from the FlowerGrass.
        /// </summary>
        public void Harvest();
    }
}
