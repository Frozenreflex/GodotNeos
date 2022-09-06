namespace GodotNeos.Connectors
{
    public static class UniqueNameGenerator
    {
        private static ulong _id = 0;
        public static string GetUniqueName(this string name) => $"{++_id}#{name}";
    }
}