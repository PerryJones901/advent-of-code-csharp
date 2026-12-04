using AdventOfCodeCommon;

namespace AdventOfCode2026.Days
{
    internal class Day04(bool isTest) : DayBase(4, isTest)
    {
        private const char WILDCARD_CHAR = '?';
        private const string NEW_LINE = "\r\n";

        public override string Part1() => GetResult(isPart2: false);
        public override string Part2() => GetResult(isPart2: true);

        private string GetResult(bool isPart2)
        {
            string[] input = isPart2
                ? [GetInput().Replace(NEW_LINE, "")] // singleton array with all lines concat'd
                : [.. GetInput().Split(NEW_LINE)]; // treat each line individually

            var result = 0;

            foreach (var barcode in input)
            {
                for (var instructionLength = 1; instructionLength <= barcode.Length; instructionLength++)
                {
                    var modRemainderToChar = Enumerable
                        .Repeat((char?)null, instructionLength)
                        .ToList();
                    var isValid = true;

                    for (var barcodeIndex = 0; barcodeIndex < barcode.Length; barcodeIndex++)
                    {
                        var barcodeChar = barcode[barcodeIndex];
                        if (barcodeChar == WILDCARD_CHAR)
                            continue;

                        var remainder = barcodeIndex % instructionLength;
                        var prevCharForRemainder = modRemainderToChar[remainder];

                        if (prevCharForRemainder != null
                            && barcodeChar != prevCharForRemainder)
                        {
                            isValid = false;
                            break;
                        }

                        if (prevCharForRemainder == null)
                            modRemainderToChar[remainder] = barcodeChar;
                    }

                    if (isValid)
                    {
                        result += instructionLength;
                        break;
                    }
                }
            }

            return result.ToString();
        }

        private string GetInput()
            => FileInputAssistant.GetStringFromFile(TextInputFilePath);
    }
}
