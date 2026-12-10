using System.Xml.Linq;
using Xunit;

namespace Synchro.Tests;

/// <summary>
/// Shared styles, read from the XAML. Material.Avalonia 3.22.1 binds the ToggleSwitch label's Margin to the switch's
/// Padding inside its template, which wins over a style on the template part: the room between switch and label must
/// come from Padding, or the label runs into the thumb.
/// </summary>
public class AppStylesMarkupTests
{
    private static readonly XNamespace Avalonia = "https://github.com/avaloniaui";

    private static XElement[] Styles()
    {
        var path = Path.Combine(RepositoryRoot(), "src/Synchro.Desktop/Styles/AppStyles.axaml");
        return XDocument.Load(path).Descendants(Avalonia + "Style").ToArray();
    }

    private static string? Setter(XElement style, string property) =>
        style.Elements(Avalonia + "Setter").FirstOrDefault(s => (string?)s.Attribute("Property") == property)
            ?.Attribute("Value")?.Value;

    [Fact]
    public void Switch_labels_get_their_room_from_the_padding()
    {
        var style = Assert.Single(Styles(), s => (string?)s.Attribute("Selector") == "ToggleSwitch");
        Assert.Equal("12,0,0,0", Setter(style, "Padding"));
    }

    [Fact]
    public void No_style_sets_the_margin_of_the_switch_label_part()
    {
        foreach (var style in Styles().Where(s => ((string?)s.Attribute("Selector") ?? "").Contains("PART_ContentPresenter")
                                                  && ((string?)s.Attribute("Selector") ?? "").StartsWith("ToggleSwitch")))
            Assert.Null(Setter(style, "Margin"));
    }

    private static string RepositoryRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Synchromesh.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }
}
