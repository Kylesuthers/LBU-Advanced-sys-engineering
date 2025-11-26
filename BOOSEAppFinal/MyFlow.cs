namespace BOOSEAppFinal
{
    /// <summary>
    /// Tracks whether commands should be skipped,
    /// used by IF and ELSE.
    /// </summary>
    public static class MyFlow
    {
        /// <summary>
        /// True when commands must be skipped.
        /// </summary>
        public static bool Skip { get; set; }
    }
}
