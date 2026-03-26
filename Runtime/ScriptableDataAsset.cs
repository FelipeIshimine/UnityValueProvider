using UnityEngine;

namespace Kodachi
{
    /// <summary>
    /// Abstract base for ScriptableObjects that act as asset containers for a plain data record.
    /// Inherit to create a typed asset (e.g. MapSnapshot : ScriptableDataAsset&lt;MapSnapshotData&gt;).
    /// Concrete classes should also define an implicit operator to their data type for ergonomic callsites.
    /// </summary>
    public abstract class ScriptableDataAsset<T> : ScriptableObject
    {
        public abstract T Data { get; }
    }
}