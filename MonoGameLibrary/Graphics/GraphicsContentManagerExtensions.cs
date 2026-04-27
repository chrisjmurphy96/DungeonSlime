using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;

namespace Microsoft.Xna.Framework.Content;

public static class ContentManagerExtensions
{
    /// <summary>
    /// Creates a new texture atlas based on a texture atlas xml configuration file.
    /// TODO: this particular method is also bloated. Region and Animation at least
    /// could be factored out.
    /// </summary>
    /// <param name="contentManager">The content manager used to load the texture for the atlas.</param>
    /// <param name="fileName">The path to the xml file, relative to the content root directory.</param>
    /// <returns>The texture atlas created by this method.</returns>
    public static TextureAtlas LoadTextureAtlas(this ContentManager contentManager, string fileName)
    {
        string filePath = Path.Combine(contentManager.RootDirectory, fileName);

        using Stream stream = TitleContainer.OpenStream(filePath);
        using XmlReader reader = XmlReader.Create(stream);
        XDocument doc = XDocument.Load(reader);
        XElement root = doc.Root ?? throw new ArgumentException($"{fileName} is not valid XML");

        // The <Texture> element contains the content path for the Texture2D to load.
        // So we will retrieve that value then use the content manager to load the texture.
        string? texturePath = root.Element("Texture")?.Value;
        if (string.IsNullOrEmpty(texturePath))
            throw new ArgumentException($"No Texture node in {fileName}");
        TextureAtlas atlas = new()
        {
            Texture = contentManager.Load<Texture2D>(texturePath)
        };

        // The <Regions> element contains individual <Region> elements, each one describing
        // a different texture region within the atlas.  
        //
        // Example:
        // <Regions>
        //      <Region name="spriteOne" x="0" y="0" width="32" height="32" />
        //      <Region name="spriteTwo" x="32" y="0" width="32" height="32" />
        // </Regions>
        //
        // So we retrieve all of the <Region> elements then loop through each one
        // and generate a new TextureRegion instance from it and add it to this atlas.
        IEnumerable<XElement>? regions = root.Element("Regions")?.Elements("Region");

        if (regions is not null)
        {
            foreach (XElement region in regions)
            {
                string name = region.Attribute("name")?.Value ?? throw new ArgumentException($"Found region with no name in {fileName}");
                int x = int.Parse(region.Attribute("x")?.Value ?? "0");
                int y = int.Parse(region.Attribute("y")?.Value ?? "0");
                int width = int.Parse(region.Attribute("width")?.Value ?? "0");
                int height = int.Parse(region.Attribute("height")?.Value ?? "0");
                atlas.AddRegion(name, x, y, width, height);
            }
        }

        // The <Animations> element contains individual <Animation> elements, each one describing
        // a different animation within the atlas.
        //
        // Example:
        // <Animations>
        //      <Animation name="animation" delay="100">
        //          <Frame region="spriteOne" />
        //          <Frame region="spriteTwo" />
        //      </Animation>
        // </Animations>
        //
        // So we retrieve all of the <Animation> elements then loop through each one
        // and generate a new Animation instance from it and add it to this atlas.
        var animationElements = root.Element("Animations")?.Elements("Animation");

        if (animationElements is not null)
        {
            foreach (XElement animationElement in animationElements)
            {
                string name = animationElement.Attribute("name")?.Value ?? throw new ArgumentException($"Found animation with no name in {fileName}");
                TimeSpan delay = Animation.DefaultDelay;
                if (float.TryParse(animationElement.Attribute("delay")?.Value, out float delayInMilliseconds))
                    delay = TimeSpan.FromMilliseconds(delayInMilliseconds);

                List<TextureRegion> frames = [];

                IEnumerable<XElement> frameElements = animationElement.Elements("Frame");

                if (frameElements != null)
                {
                    foreach (XElement frameElement in frameElements)
                    {
                        string regionName = frameElement?.Attribute("region")?.Value ?? throw new ArgumentException($"Found region with no name in {fileName} -> {name}");
                        TextureRegion region = atlas.GetRegion(regionName);
                        frames.Add(region);
                    }
                }

                Animation animation = new()
                {
                    Frames = frames,
                    Delay = delay
                };
                atlas.AddAnimation(name, animation);
            }
        }

        return atlas;
    }

    /// <summary>
    /// Creates a new tilemap based on a tilemap xml configuration file.
    /// </summary>
    /// <param name="content">The content manager used to load the texture for the tileset.</param>
    /// <param name="fileName">The path to the xml file, relative to the content root directory.</param>
    /// <returns>The tilemap created by this method.</returns>
    public static Tilemap LoadTilemap(this ContentManager content, string fileName)
    {
        string filePath = Path.Combine(content.RootDirectory, fileName);

        using Stream stream = TitleContainer.OpenStream(filePath);
        using XmlReader reader = XmlReader.Create(stream);
        XDocument doc = XDocument.Load(reader);
        XElement root = doc.Root ?? throw new ArgumentException($"{fileName} is not valid XML");

        // The <Tileset> element contains the information about the tileset
        // used by the tilemap.
        //
        // Example
        // <Tileset region="0 0 100 100" tileWidth="10" tileHeight="10">contentPath</Tileset>
        //
        // The region attribute represents the x, y, width, and height
        // components of the boundary for the texture region within the
        // texture at the contentPath specified.
        //
        // the tileWidth and tileHeight attributes specify the width and
        // height of each tile in the tileset.
        //
        // the contentPath value is the contentPath to the texture to
        // load that contains the tileset
        XElement tilesetElement = root.Element("Tileset") ?? throw new ArgumentException($"no Tileset element in {fileName}");

        if (!int.TryParse(tilesetElement.Attribute("regionXOrigin")?.Value, out int xOrigin))
            throw new ArgumentException($"invalid regionXOrigin in {fileName}");
        if (!int.TryParse(tilesetElement.Attribute("regionYOrigin")?.Value, out int yOrigin))
            throw new ArgumentException($"invalid regionYOrigin in {fileName}");
        if (!int.TryParse(tilesetElement.Attribute("regionWidth")?.Value, out int width) || width is 0)
            throw new ArgumentException($"invalid regionWidth in {fileName}");
        if (!int.TryParse(tilesetElement.Attribute("regionHeight")?.Value, out int height) || height is 0)
            throw new ArgumentException($"invalid regionHeight in {fileName}");

        if (!int.TryParse(tilesetElement.Attribute("tileWidth")?.Value, out int tileWidth) || tileWidth is 0)
            throw new ArgumentException($"invalid tileWidth in {fileName}");
        if (!int.TryParse(tilesetElement.Attribute("tileHeight")?.Value, out int tileHeight) || tileHeight is 0)
            throw new ArgumentException($"invalid tileHeight in {fileName}");
        string contentPath = tilesetElement.Value;

        // Load the texture 2d at the content path
        Texture2D texture = content.Load<Texture2D>(contentPath);

        // Create the texture region from the texture
        TextureRegion textureRegion = new()
        {
            Texture = texture,
            SourceRectangle = new Rectangle
            {
                X = xOrigin,
                Y = yOrigin,
                Width = width,
                Height = height
            }
        };

        // Create the tileset using the texture region
        Tileset tileset = new(textureRegion, tileWidth, tileHeight);

        // The <Tiles> element contains lines of strings where each line
        // represents a row in the tilemap.  Each line is a space
        // separated string where each element represents a column in that
        // row. The value of the column is the id of the tile in the
        // tileset to draw for that location.
        // TODO: I could alternatively require something more structured,
        // e.g. 
        // <Row>
        //     <Tile textureId="00" /><Tile textureId="01" /><Tile textureId="01" /><Tile textureId="02" />
        // </Row>
        // This is definitely more cumbersome to write, but much less likely to be written incorrectly, I would think.
        // The strength of XML IS the structure, after all.
        // Another option could be parsing directly to a config class, or even using JSON.
        //
        // Example:
        // <Tiles>
        //      00 01 01 02
        //      03 04 04 05
        //      03 04 04 05
        //      06 07 07 08
        // </Tiles>
        XElement tilesElement = root.Element("Tiles") ?? throw new ArgumentException($"no Tiles element in {fileName}");

        // Split the value of the tiles data into rows by splitting on
        // the new line character
        string[] rows = tilesElement.Value.Trim().Split('\n', StringSplitOptions.RemoveEmptyEntries);

        // Split the value of the first row to determine the total number of columns
        int columnCount = rows.First().Split(" ", StringSplitOptions.RemoveEmptyEntries).Length;

        // Create the tilemap
        Tilemap tilemap = new(tileset, columnCount, rows.Length);

        // Process each row
        for (int row = 0; row < rows.Length; row++)
        {
            // Split the row into individual columns
            string[] columns = rows[row].Trim().Split(" ", StringSplitOptions.RemoveEmptyEntries);

            // Process each column of the current row
            for (int column = 0; column < columnCount; column++)
            {
                // Get the tileset ID for this location
                int tilesetId = int.Parse(columns[column]);

                // Add that region to the tilemap at the row and column location
                tilemap.SetTile(column, row, tilesetId);
            }
        }

        return tilemap;
    }
}