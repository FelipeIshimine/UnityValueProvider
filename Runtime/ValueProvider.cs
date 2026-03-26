using System;
using UnityEngine;

namespace Kodachi
{
    /// <summary>
    /// Non-generic base class used exclusively for PropertyDrawer targeting.
    /// Do not use directly — use <see cref="ValueProvider{T}"/> instead.
    /// </summary>
    [Serializable]
    public abstract class ValueProviderBase { }

    /// <summary>
    /// A serialized field that holds either an inline value of type <typeparamref name="T"/>
    /// or a reference to a <see cref="ScriptableDataAsset{T}"/> asset.
    ///
    /// The asset wins when assigned. Calling <see cref="Set(T)"/> clears the asset
    /// and switches to inline mode. A PropertyDrawer makes both modes visible and
    /// switchable directly in the Unity inspector.
    /// </summary>
    [Serializable]
    public class ValueProvider<T> : ValueProviderBase where T : class, new()
    {
        [SerializeField] private UnityEngine.Object _asset;
        [SerializeField] private T                  _inline;

        /// <summary>
        /// Returns the asset's data when an asset is assigned; otherwise returns the inline value,
        /// initializing it to a new instance on first access if null.
        /// </summary>
        public T Value => (_asset is ScriptableDataAsset<T> typedAsset)
            ? typedAsset.Data
            : (_inline ??= new T());

        /// <summary>Assign a ScriptableObject asset as the source. Asset wins over inline.</summary>
        public void Set(ScriptableDataAsset<T> asset) => _asset = asset;

        /// <summary>Assign an inline value. Clears any assigned asset.</summary>
        public void Set(T value) { _inline = value; _asset = null; }

        public static implicit operator T(ValueProvider<T> provider) => provider?.Value;
    }
}
