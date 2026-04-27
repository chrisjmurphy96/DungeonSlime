using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace MonoGameLibrary.Scenes;

/// <summary>
/// The idea of scenes is nice, however, the way it currently plays
/// with ContentManager is less nice. In lieu of a better solution,
/// I have a list of Assets I keep track of so I can unload them all
/// when we're done, similar to subscription tracking in Angular.
/// </summary>
public abstract class Scene(ContentManager contentManager)
{
    /// <summary>
    /// This should be the same as the Game's ContentManager.
    /// Perhaps setting up proper DI would make this less messy.
    /// I'll be damned if I go the route the tutorial suggested.
    /// </summary>
    protected ContentManager Content => contentManager;

    private List<string> Assets { get; } = [];

    public virtual void Initialize()
    {
        LoadContent();
    }

    public virtual void LoadContent() { }

    /// <summary>
    /// This could break if more than one scene is alive and share assets.
    /// Then when one of the scenes is unloaded, the references will break.
    /// If that ends up being an issue, could look at changing to something like
    /// a dictionary that holds a list of current subscribers?
    /// </summary>
    public virtual void UnloadContent()
    {
        Content.UnloadAssets(Assets);
    }

    /// <summary>
    /// Use this instead of calling the ContentManager directly.
    /// This allows each asset to be stored for cleanup after the scene is done.
    /// </summary>
    /// <param name="assetName"></param>
    /// <param name="loader">Callback to load the asset</param>
    protected T LoadAsset<T>(string assetName, Func<string, T> loader)
    {
        Assets.Add(assetName);
        return loader(assetName);
    }

    public virtual void Update(GameTime gameTime) { }

    public virtual void Draw(GameTime gameTime) { }
}
