using AdventOfCodeCommon;

namespace AdventOfCode2026.Days
{
    internal class Day04(bool isTest) : DayBase(4, isTest)
    {
        private const char WILDCARD_CHAR = '?';

        public override string Part1() => GetResult(isPart2: false);
        public override string Part2() => GetResult(isPart2: true);

        private string GetResult(bool isPart2)
        {
            var rawInput = GetInput();
            string[] input;
            input = isPart2
                ? [rawInput.Replace("\r\n", "")]
                : [..rawInput.Split("\r\n")];

            var result = 0;

            foreach (var barcodeOutput in input)
            {
                for (var instructionLength = 1; instructionLength <= barcodeOutput.Length; instructionLength++)
                {
                    var modGroupToCurrentChar = Enumerable
                        .Repeat((char?)null, instructionLength)
                        .ToList();
                    var isValidInstruction = true;

                    for (var barcodeIndex = 0; barcodeIndex < barcodeOutput.Length; barcodeIndex++)
                    {
                        var barcodeChar = barcodeOutput[barcodeIndex];
                        if (barcodeChar == WILDCARD_CHAR)
                            continue;

                        var modGroup = barcodeIndex % instructionLength;
                        var currentCharForModGroup = modGroupToCurrentChar[modGroup];

                        if (currentCharForModGroup != null && barcodeChar != currentCharForModGroup)
                        {
                            isValidInstruction = false;
                            break;
                        }

                        if (currentCharForModGroup == null)
                            modGroupToCurrentChar[modGroup] = barcodeChar;
                    }

                    if (isValidInstruction)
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
