namespace CrestCore.Application;

/// When an accepted session revision must be on disk. Every accepted revision
/// is saved; a durability that waits for disk saves it before the revision is
/// published and the call returns, for commits whose effects outside the core
/// depend on the file: sync commits, whose journal an upload follows, and Space
/// deletion, before and after the engine erases the profile's data. Any other
/// is saved by the storage worker, which gathers what follows it for `Delay`
/// and writes the newest of it once.
public sealed class Durability {
    #region Static Variables

    /// Saved by the storage worker after the revision is published. A page
    /// load reports its address, title and icon in quick succession, and each
    /// would otherwise encode and commit the whole session on its own.
    public static readonly Durability WriteBehind = new(waitsForDisk: false, delay: TimeSpan.FromMilliseconds(500));
    /// Saved by the storage worker a while after, or with the first revision
    /// that waits less: for what a page reports about the document it already
    /// shows, which some pages do without end.
    public static readonly Durability Deferred = new(waitsForDisk: false, delay: TimeSpan.FromSeconds(10));
    /// Saved before the revision is published; a failed save refuses the commit.
    public static readonly Durability BeforeReturn = new(waitsForDisk: true, delay: TimeSpan.Zero);
    public static IReadOnlyList<Durability> All { get; } = [WriteBehind, Deferred, BeforeReturn];

    #endregion

    #region Variables

    public bool WaitsForDisk { get; }

    /// How long the storage worker may leave a revision unwritten.
    public TimeSpan Delay { get; }

    #endregion

    #region Constructors

    private Durability(bool waitsForDisk, TimeSpan delay) {
        WaitsForDisk = waitsForDisk;
        Delay = delay;
    }

    #endregion
}
