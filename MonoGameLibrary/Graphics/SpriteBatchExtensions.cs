using MonoGameLibrary.Graphics;

namespace Microsoft.Xna.Framework.Graphics;

public static class SpriteBatchExtensions
{
    /// <summary>
    /// Submit an <see cref="AnimatedSprite"> for drawing in the current batch.
    /// </summary>
    /// <param name="spriteBatch">The SpriteBatch instance used for batching draw calls.</param>
    /// <param name="animatedSprite"></param>
    /// <param name="position">The xy-coordinate location to draw this texture region on the screen.</param>
    public static void Draw(this SpriteBatch spriteBatch, AnimatedSprite animatedSprite, Vector2 position)
    {
        spriteBatch.Draw(
            animatedSprite.CurrentFrame,
            position,
            animatedSprite.Color,
            animatedSprite.Rotation,
            animatedSprite.Origin, 
            animatedSprite.Scale, 
            animatedSprite.Effects,
            animatedSprite.LayerDepth);
    }


    /// <summary>
    /// Submit a <see cref="Sprite"> for drawing in the current batch.
    /// </summary>
    /// <param name="spriteBatch">The SpriteBatch instance used for batching draw calls.</param>
    /// <param name="sprite"></param>
    /// <param name="position">The xy-coordinate location to draw this texture region on the screen.</param>
    public static void Draw(this SpriteBatch spriteBatch, Sprite sprite, Vector2 position)
    {
        spriteBatch.Draw(
            sprite.TextureRegion,
            position,
            sprite.Color,
            sprite.Rotation,
            sprite.Origin, 
            sprite.Scale, 
            sprite.Effects,
            sprite.LayerDepth);
    }

    /// <summary>
    /// Submit this texture region for drawing in the current batch.
    /// </summary>
    /// <param name="spriteBatch">The spritebatch instance used for batching draw calls.</param>
    /// <param name="position">The xy-coordinate location to draw this texture region on the screen.</param>
    /// <param name="color">The color mask to apply when drawing this texture region on screen.</param>
    /// <param name="rotation">The amount of rotation, in radians, to apply when drawing this texture region on screen.</param>
    /// <param name="origin">The center of rotation, scaling, and position when drawing this texture region on screen.</param>
    /// <param name="scale">The amount of scaling to apply to the x- and y-axes when drawing this texture region on screen.</param>
    /// <param name="effects">Specifies if this texture region should be flipped horizontally, vertically, or both when drawing on screen.</param>
    /// <param name="layerDepth">The depth of the layer to use when drawing this texture region on screen.</param>
    public static void Draw(
        this SpriteBatch spriteBatch,
        TextureRegion textureRegion,
        Vector2 position,
        Color color,
        float rotation,
        Vector2 origin,
        Vector2 scale,
        SpriteEffects effects,
        float layerDepth)
    {
        spriteBatch.Draw(
            textureRegion.Texture,
            position,
            textureRegion.SourceRectangle,
            color,
            rotation,
            origin,
            scale,
            effects,
            layerDepth
        );
    }

    /// <summary>
    /// Submit this tilemap for drawing in the current batch.
    /// </summary>
    /// <param name="spriteBatch">The spritebatch instance used for batching draw calls.</param>
    /// <param name="tilemap"></param>
    public static void Draw(this SpriteBatch spriteBatch, Tilemap tilemap)
    {
        for (int row = 0; row < tilemap.Rows; row++)
        {
            for (int column = 0; column < tilemap.Columns; column++)
            {
                TextureRegion tile = tilemap.GetTile(column, row);

                float xOffset = column * tilemap.TileWidth;
                float yOffset = row * tilemap.TileHeight;
                Vector2 position = new (xOffset, yOffset);
                spriteBatch.Draw(tile, position, Color.White, rotation: 0.0f, origin: Vector2.Zero, tilemap.Scale, SpriteEffects.None, layerDepth: 1.0f);
            }
        }
    }
}