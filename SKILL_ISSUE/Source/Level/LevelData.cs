using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SKILL_ISSUE.Level
{
    public class LevelData
    {
        public string Id { get; set; }
        public string Name { get; set; }

        [JsonIgnore]
        public Vector2 SpawnPosition { get; set; }

        [JsonPropertyName("spawnPosition")]
        public SpawnPositionData SpawnPositionData
        {
            get => new SpawnPositionData { X = (int)SpawnPosition.X, Y = (int)SpawnPosition.Y };
            set => SpawnPosition = new Vector2(value.X, value.Y);
        }

        [JsonIgnore]
        public Rectangle ExitBounds { get; set; }

        [JsonPropertyName("exitBounds")]
        public ExitBoundsData ExitBoundsData
        {
            get => new ExitBoundsData { X = ExitBounds.X, Y = ExitBounds.Y, Width = ExitBounds.Width, Height = ExitBounds.Height };
            set => ExitBounds = new Rectangle(value.X, value.Y, value.Width, value.Height);
        }

        public List<PlatformData> Platforms { get; set; }
        public List<HazardData> Hazards { get; set; }
        public List<TrapData> Traps { get; set; }

        public LevelData()
        {
            Id = "";
            Name = "";
            SpawnPosition = Vector2.Zero;
            ExitBounds = Rectangle.Empty;
            Platforms = new List<PlatformData>();
            Hazards = new List<HazardData>();
            Traps = new List<TrapData>();
        }
    }

    public class SpawnPositionData
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class ExitBoundsData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class PlatformData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class HazardData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class TrapData
    {
        public string Type { get; set; }
        public Dictionary<string, object> Parameters { get; set; }

        public TrapData()
        {
            Type = "";
            Parameters = new Dictionary<string, object>();
        }
    }
}
