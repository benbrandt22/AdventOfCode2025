using SkiaSharp;

namespace Core.Shared.Modules;

public abstract class BaseDayModule : IDayModule
{
    private InputDataProvider _inputDataProvider;
    private readonly ITestOutputHelper _outputHelper;

    public BaseDayModule(ITestOutputHelper outputHelper)
    {
        _inputDataProvider = new InputDataProvider();
        _outputHelper = outputHelper;

        // the test class gets instantiated once per test, so we can output the header here to make it display at the start of each unit test
        OutputHeader();
    }

    private void OutputHeader()
    {
        WriteHorizontalRule();
        WriteLine($"Advent of Code {Year} - Day {Day}: {Title}");
        WriteHorizontalRule();
    }

    public int Year => 2025;
    public abstract int Day { get; }
    public abstract string Title { get; }
    
    protected string GetData(InputType inputType) => _inputDataProvider.GetInputData(Year, Day, inputType);
    protected string GetData(string inputType) => _inputDataProvider.GetInputData(Year, Day, inputType);   
    internal void WriteLine(string line = "") => _outputHelper.WriteLine(line);
    internal void WriteHorizontalRule(int length = 80) => WriteLine(new string('-', length));

    /// <summary>
    /// Writes the image to a temporary file and outputs a file link to the test output
    /// </summary>
    internal void WriteImageToTestOutput(SKBitmap image, string? caption = null)
    {
        // TODO: explore xunit3 and attaching to test output?

        var path = Path.ChangeExtension(Path.GetTempFileName(), ".png");

        using (var data = SKImage.FromBitmap(image).Encode(SKEncodedImageFormat.Png, 100))
        using (var stream = File.OpenWrite(path))
        {
            data.SaveTo(stream);
        }

        var prefix = string.IsNullOrEmpty(caption) ? "" : $"{caption} ";
        var fileLink = new Uri(path).AbsoluteUri;
        _outputHelper.WriteLine($"{prefix}{fileLink}");
    }
}