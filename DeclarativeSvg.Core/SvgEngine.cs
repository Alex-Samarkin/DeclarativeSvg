using Svg.Skia;
using DeclarativeSvg.Core.Demo;
using DeclarativeSvg.Core.Parsing;

namespace DeclarativeSvg.Core;

public class SvgEngine
{
    private readonly MarkdownSlideParser _parser = new();

    public string BuildSvg(string input)
    {
        string cmd = input?.Trim() ?? string.Empty;

        return cmd.ToLowerInvariant() switch
        {
            "test01" => DemoScenes.Test01(),
            "test02" => DemoScenes.Test02(),
            "test03" => DemoScenes.Test03(),
            "test04" => DemoScenes.Test04(),
            "test05" => DemoScenes.Test05(),
            "test06" => DemoScenes.Test06(),
            _ => _parser.Parse(input ?? string.Empty).DrawAll()
        };
    }

    public RenderedScene Compile(string svgMarkup)
    {
        var svg = new SKSvg();
        svg.FromSvg(svgMarkup);
        return new RenderedScene(svg);
    }
}
