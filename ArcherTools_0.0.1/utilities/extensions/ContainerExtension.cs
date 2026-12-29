using ArcherTools_0._0._1.classes;

namespace ArcherTools_0._0._1.utilities.strings
{
    public static class ContainerExtension
    {
        public static string ProjectReleases(this List<Release> releases) => string.Join(", ", releases.Select(x => x.ToString()).ToList());
    }
}
