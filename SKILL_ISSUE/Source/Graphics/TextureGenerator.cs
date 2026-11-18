using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SKILL_ISSUE.Graphics
{
    /// <summary>
    /// Generates procedural textures for placeholder graphics.
    /// Provides improved pixel-art style placeholders until real assets are integrated.
    /// </summary>
    public static class TextureGenerator
    {
        /// <summary>
        /// Create a solid color texture with optional border.
        /// </summary>
        public static Texture2D CreateSolidTexture(GraphicsDevice device, int width, int height, Color fillColor, Color? borderColor = null, int borderWidth = 1)
        {
            Texture2D texture = new Texture2D(device, width, height);
            Color[] data = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    bool isBorder = borderColor.HasValue &&
                                  (x < borderWidth || x >= width - borderWidth ||
                                   y < borderWidth || y >= height - borderWidth);

                    data[index] = isBorder ? borderColor.Value : fillColor;
                }
            }

            texture.SetData(data);
            return texture;
        }

        /// <summary>
        /// Create player texture with simple face.
        /// </summary>
        public static Texture2D CreatePlayerTexture(GraphicsDevice device)
        {
            int size = 16;
            Texture2D texture = new Texture2D(device, size, size);
            Color[] data = new Color[size * size];

            Color body = new Color(255, 244, 232); // Off-white
            Color outline = new Color(33, 26, 43); // Dark outline
            Color eye = new Color(33, 26, 43); // Dark for eyes
            Color transparent = Color.Transparent;

            // Fill with transparent
            for (int i = 0; i < data.Length; i++)
                data[i] = transparent;

            // Draw body (rounded square)
            for (int y = 2; y < 14; y++)
            {
                for (int x = 2; x < 14; x++)
                {
                    // Skip corners for rounded look
                    if ((x == 2 || x == 13) && (y == 2 || y == 13))
                        continue;

                    int index = y * size + x;
                    data[index] = body;
                }
            }

            // Draw outline
            for (int y = 2; y < 14; y++)
            {
                for (int x = 2; x < 14; x++)
                {
                    // Skip rounded corners
                    if ((x == 2 || x == 13) && (y == 2 || y == 13))
                        continue;

                    bool isEdge = (x == 2 || x == 13 || y == 2 || y == 13);
                    if (isEdge)
                    {
                        int index = y * size + x;
                        data[index] = outline;
                    }
                }
            }

            // Draw eyes (2 pixels each)
            data[5 * size + 5] = eye; // Left eye
            data[5 * size + 10] = eye; // Right eye

            // Draw simple mouth (3 pixels)
            data[10 * size + 6] = eye;
            data[10 * size + 7] = eye;
            data[10 * size + 8] = eye;

            texture.SetData(data);
            return texture;
        }

        /// <summary>
        /// Create platform texture with pixel-art styling.
        /// </summary>
        public static Texture2D CreatePlatformTexture(GraphicsDevice device, int width, int height)
        {
            Texture2D texture = new Texture2D(device, width, height);
            Color[] data = new Color[width * height];

            Color top = new Color(184, 50, 74); // Crimson
            Color side = new Color(118, 38, 61); // Dark crimson
            Color outline = new Color(33, 26, 43); // Near-black
            Color highlight = new Color(241, 214, 181); // Cream highlight

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;

                    // Top edge (2 pixels)
                    if (y < 2)
                    {
                        if (y == 0)
                            data[index] = outline; // Top outline
                        else
                            data[index] = top; // Top surface
                    }
                    // Side edges
                    else if (x == 0 || x == width - 1)
                    {
                        data[index] = outline;
                    }
                    // Bottom edge
                    else if (y == height - 1)
                    {
                        data[index] = outline;
                    }
                    // Interior
                    else
                    {
                        data[index] = side;
                    }

                    // Add subtle highlight on top edge
                    if (y == 1 && x % 4 == 0 && x > 0 && x < width - 1)
                    {
                        data[index] = highlight;
                    }
                }
            }

            texture.SetData(data);
            return texture;
        }

        /// <summary>
        /// Create spike texture for traps.
        /// </summary>
        public static Texture2D CreateSpikeTexture(GraphicsDevice device, int width, int height)
        {
            Texture2D texture = new Texture2D(device, width, height);
            Color[] data = new Color[width * height];

            Color spike = new Color(184, 50, 74); // Crimson
            Color outline = new Color(33, 26, 43); // Dark outline
            Color transparent = Color.Transparent;

            // Fill with transparent
            for (int i = 0; i < data.Length; i++)
                data[i] = transparent;

            // Draw triangular spikes
            int spikeWidth = 8;
            int spikeCount = width / spikeWidth;

            for (int s = 0; s < spikeCount; s++)
            {
                int baseX = s * spikeWidth;

                for (int y = 0; y < height; y++)
                {
                    // Triangle shape: narrower at top, wider at bottom
                    int leftEdge = baseX + (spikeWidth / 2) - (y * spikeWidth / 2 / height);
                    int rightEdge = baseX + (spikeWidth / 2) + (y * spikeWidth / 2 / height);

                    for (int x = leftEdge; x <= rightEdge && x < width; x++)
                    {
                        if (x >= 0)
                        {
                            int index = y * width + x;

                            // Outline on edges
                            if (x == leftEdge || x == rightEdge)
                                data[index] = outline;
                            else
                                data[index] = spike;
                        }
                    }
                }
            }

            texture.SetData(data);
            return texture;
        }

        /// <summary>
        /// Create saw blade texture.
        /// </summary>
        public static Texture2D CreateSawTexture(GraphicsDevice device, int radius)
        {
            int size = radius * 2;
            Texture2D texture = new Texture2D(device, size, size);
            Color[] data = new Color[size * size];

            Color blade = new Color(118, 38, 61); // Dark crimson
            Color center = new Color(33, 26, 43); // Dark center
            Color tooth = new Color(184, 50, 74); // Crimson teeth
            Color transparent = Color.Transparent;

            // Fill with transparent
            for (int i = 0; i < data.Length; i++)
                data[i] = transparent;

            int centerX = radius;
            int centerY = radius;

            // Draw circular blade
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int dx = x - centerX;
                    int dy = y - centerY;
                    float distance = (float)System.Math.Sqrt(dx * dx + dy * dy);

                    int index = y * size + x;

                    // Center circle
                    if (distance < radius * 0.3f)
                    {
                        data[index] = center;
                    }
                    // Blade body
                    else if (distance < radius * 0.9f)
                    {
                        data[index] = blade;
                    }
                    // Teeth (8 teeth around perimeter)
                    else if (distance < radius)
                    {
                        float angle = (float)System.Math.Atan2(dy, dx);
                        float normalizedAngle = (angle + (float)System.Math.PI) / (2 * (float)System.Math.PI);
                        float toothPosition = normalizedAngle * 8; // 8 teeth

                        if (toothPosition % 1.0f < 0.3f) // Tooth width
                        {
                            data[index] = tooth;
                        }
                        else
                        {
                            data[index] = blade;
                        }
                    }
                }
            }

            texture.SetData(data);
            return texture;
        }

        /// <summary>
        /// Create exit door texture.
        /// </summary>
        public static Texture2D CreateExitTexture(GraphicsDevice device, int width, int height)
        {
            Texture2D texture = new Texture2D(device, width, height);
            Color[] data = new Color[width * height];

            Color frame = new Color(241, 214, 181); // Cream
            Color accent = new Color(184, 50, 74); // Crimson
            Color door = new Color(118, 38, 61); // Dark crimson
            Color outline = new Color(33, 26, 43); // Dark outline

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;

                    // Outer outline
                    if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                    {
                        data[index] = outline;
                    }
                    // Frame (3 pixels thick)
                    else if (x < 3 || x >= width - 3 || y < 3 || y >= height - 3)
                    {
                        data[index] = frame;
                    }
                    // Door interior
                    else
                    {
                        data[index] = door;

                        // Add accent stripe in middle
                        if (x == width / 2 || x == width / 2 - 1)
                        {
                            data[index] = accent;
                        }
                    }
                }
            }

            texture.SetData(data);
            return texture;
        }

        /// <summary>
        /// Create bait/collectible texture.
        /// </summary>
        public static Texture2D CreateBaitTexture(GraphicsDevice device, int size)
        {
            Texture2D texture = new Texture2D(device, size, size);
            Color[] data = new Color[size * size];

            Color gold = new Color(242, 196, 92); // Warning yellow
            Color highlight = new Color(241, 214, 181); // Cream
            Color outline = new Color(33, 26, 43); // Dark
            Color transparent = Color.Transparent;

            // Fill with transparent
            for (int i = 0; i < data.Length; i++)
                data[i] = transparent;

            int centerX = size / 2;
            int centerY = size / 2;
            int radius = size / 2 - 1;

            // Draw diamond shape
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int dx = System.Math.Abs(x - centerX);
                    int dy = System.Math.Abs(y - centerY);

                    if (dx + dy <= radius)
                    {
                        int index = y * size + x;

                        // Outline on edges
                        if (dx + dy == radius)
                        {
                            data[index] = outline;
                        }
                        // Highlight on top-left
                        else if (x < centerX && y < centerY)
                        {
                            data[index] = highlight;
                        }
                        // Gold body
                        else
                        {
                            data[index] = gold;
                        }
                    }
                }
            }

            texture.SetData(data);
            return texture;
        }

        /// <summary>
        /// Create falling block texture.
        /// </summary>
        public static Texture2D CreateFallingBlockTexture(GraphicsDevice device, int size)
        {
            Texture2D texture = new Texture2D(device, size, size);
            Color[] data = new Color[size * size];

            Color stone = new Color(56, 40, 63); // Dark purple
            Color crack = new Color(33, 26, 43); // Darker cracks
            Color highlight = new Color(118, 38, 61); // Slight red tint

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;

                    // Base stone color
                    data[index] = stone;

                    // Add cracks (diagonal lines)
                    if (x == y || x == size - y - 1)
                    {
                        data[index] = crack;
                    }

                    // Add highlights on edges
                    if (x < 2 && y < 2)
                    {
                        data[index] = highlight;
                    }

                    // Outline
                    if (x == 0 || x == size - 1 || y == 0 || y == size - 1)
                    {
                        data[index] = crack;
                    }
                }
            }

            texture.SetData(data);
            return texture;
        }
    }
}
