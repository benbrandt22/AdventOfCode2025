using Core.Shared;
using Core.Shared.Extensions;
using Core.Shared.Modules;
using SkiaSharp;

namespace Core.Day09;

public class MovieTheater : BaseDayModule
{
    public MovieTheater(ITestOutputHelper outputHelper) : base(outputHelper) { }
    
    public override int Day => 9;

    public override string Title => "Movie Theater";

    [Fact] public void Part1_Sample() => ExecutePart1(GetData(InputType.Sample)).ShouldBe(50);
    [Fact] public void Part1() => ExecutePart1(GetData(InputType.Input));

    [Fact] public void Part2_Sample() => ExecutePart2(GetData(InputType.Sample)).ShouldBe(24);
    [Fact] public void Part2() => ExecutePart2(GetData(InputType.Input));

    public long ExecutePart1(string data)
    {
        var tileCoordinates = LoadTiles(data);

        var maxArea = tileCoordinates
            .GetAllPairs()
            .Select(pair => RectangleArea(pair.Item1, pair.Item2))
            .Max();

        var solution = maxArea;
        WriteLine($"Solution: {solution}");
        return solution;
    }
    
    public long ExecutePart2(string data)
    {
        var tileCoordinates = LoadTiles(data);

        var xCompressor = new AxisCoordinateCompressor(tileCoordinates.Select(tc => tc.X));
        var yCompressor = new AxisCoordinateCompressor(tileCoordinates.Select(tc => tc.Y));

        SKPoint ToPixel(TileCoordinate tile) => new SKPoint(xCompressor.Compress(tile.X), yCompressor.Compress(tile.Y));

        // I could dive into polygon geometry algorithms, or I could use image code that does this better than I do.
        using var bitmap = new SKBitmap(xCompressor.ValueCount, yCompressor.ValueCount);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);

        using var pathBuilder = new SKPathBuilder();
        pathBuilder.MoveTo(ToPixel(tileCoordinates[0]));
        tileCoordinates.Skip(1).ToList().ForEach(tc => pathBuilder.LineTo(ToPixel(tc)));
        pathBuilder.Close();
        using var path = pathBuilder.Detach();

        using var fill = new SKPaint { Color = SKColors.CornflowerBlue, IsAntialias = false };
        using var stroke = new SKPaint
        {
            Color = SKColors.Black,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1,
            IsAntialias = false
        };

        canvas.DrawPath(path, fill);
        canvas.DrawPath(path, stroke);

        WriteImageToTestOutput(bitmap, "compressed coordinate map:");

        var maxArea = tileCoordinates
            .GetAllPairs()
            .Where(pair => {
                // check the compressed image for any white in the rectangle (could be more elegant I'm sure)
                var left = xCompressor.Compress(Math.Min(pair.Item1.X, pair.Item2.X));
                var right = xCompressor.Compress(Math.Max(pair.Item1.X, pair.Item2.X));
                var top = yCompressor.Compress(Math.Min(pair.Item1.Y, pair.Item2.Y));
                var bottom = yCompressor.Compress(Math.Max(pair.Item1.Y, pair.Item2.Y));
                var imageRect = new SKRectI(left, top, right, bottom);
                bool isAllInsidePolygon = !HasColor(bitmap, imageRect, SKColors.White);
                return isAllInsidePolygon;
            })
            .Select(pair => RectangleArea(pair.Item1, pair.Item2))
            .Max();


        var solution = maxArea;
        WriteLine($"Solution: {solution}");
        return solution;
    }

    private static bool HasColor(SKBitmap bitmap, SKRectI area, SKColor targetColor)
    {
        // Clamp to the bitmap bounds so out-of-range rectangles don't throw
        area.Intersect(new SKRectI(0, 0, bitmap.Width, bitmap.Height));

        for (int y = area.Top; y < area.Bottom; y++)
        {
            for (int x = area.Left; x < area.Right; x++)
            {
                if (bitmap.GetPixel(x, y) == targetColor)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public record TileCoordinate(long X, long Y);

    private List<TileCoordinate> LoadTiles(string data)
    {
        var coordinates = data
            .ToLines(removeEmptyLines: true)
            .Select(line => {
                var parts = line.Split(',', StringSplitOptions.TrimEntries).Select(long.Parse).ToArray();
                return new TileCoordinate(parts[0], parts[1]);
            })
            .ToList();

        return coordinates;
    }

    private long RectangleArea(TileCoordinate a, TileCoordinate b)
    {
        var width = Math.Abs(b.X - a.X) + 1;
        var height = Math.Abs(b.Y - a.Y) + 1;
        return width * height;
    }

}

