Console.WriteLine("With Trailing New Line:");
var linesFromFileWithTrailingNewLine = File.ReadAllLines("WithTrailingNewLine.txt");
for (int i = 0; i < linesFromFileWithTrailingNewLine.Length; i++)
{
    Console.WriteLine($"Line {i + 1}: '{string.Join(',', linesFromFileWithTrailingNewLine[i].Select(l => ((int)l).ToString()))}'");
}

Console.WriteLine("Without Trailing New Line:");
var linesFromFileWithoutTrailingNewLine = File.ReadAllLines("WithoutTrailingNewLine.txt");
for (int i = 0; i < linesFromFileWithoutTrailingNewLine.Length; i++)
{
    Console.WriteLine($"Line {i + 1}: '{string.Join(',', linesFromFileWithoutTrailingNewLine[i].Select(l => ((int)l).ToString()))}'");
}