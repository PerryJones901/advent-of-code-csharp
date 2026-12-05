using AdventOfCodeCommon;

namespace AdventOfCode2026.Days
{
    internal class Day05(bool isTest) : DayBase(5, isTest)
    {
        private const int MAX_VALUE = 9999;
        public override string Part1()
        {
            var input = GetInput()
                .Replace("[", "")
                .Replace("]", "")
                .Split(" ")
                .Select(GetCallbackFromOpString)
                .ToArray();

            var setOfResults = new HashSet<int> { 0 };

            foreach(var ops in GetAllPossibilities(input))
            {
                var number = 0;
                foreach (var op in ops)
                {
                    number = op(arg: number);
                    setOfResults.Add(number);
                }
            }

            var result = setOfResults.Select(Convert.ToInt64).Sum();

            return result.ToString();
        }

        public override string Part2()
        {
            var input = GetInput()
                .Replace("[", "")
                .Replace("]", "")
                .Split(" ")
                .Select(GetCallbackFromOpString)
                .ToArray();

            var setOfProcessedNumbers = new HashSet<int>();
            var numbersToProcess = new HashSet<int> { 0 };

            while (numbersToProcess.Count != 0)
            {
                var currentNumber = numbersToProcess.First();

                foreach(var op in input)
                {
                    var newNumber = op(currentNumber);
                    if (setOfProcessedNumbers.Contains(newNumber))
                        continue;
                    if (numbersToProcess.Contains(newNumber))
                        continue;
                    if (newNumber > MAX_VALUE)
                        continue;

                    numbersToProcess.Add(newNumber);
                }

                setOfProcessedNumbers.Add(currentNumber);
                numbersToProcess.Remove(currentNumber);
            }

            var result = setOfProcessedNumbers.Select(Convert.ToInt64).Sum();

            return result.ToString();
        }

        private Func<int, int> GetCallbackFromOpString(string op)
        {
            if (op[0] == '*')
                return (int input) => MultiplyOp(int.Parse(op[1..]), input);
            if (op[0] == '/')
                return (int input) => DivideOp(int.Parse(op[1..]), input);
            if (op.Contains("->"))
            {
                var parts = op.Split("->");
                return (int input) => ReplaceOp(parts[0], parts[1], input);
            }
            if (op == "oct")
                return OctOp;
            if (op == "bksp")
                return BackspaceOp;

            return (int input) => NumberOp(int.Parse(op), input);

        }

        private int NumberOp(int number, int input)
            => input == 0
                ? number
                : int.Parse($"{input}{number}");
        private int MultiplyOp(int number, int input) => input * number;
        private int DivideOp(int number, int input) => input / number;
        private int ReplaceOp(string oldNum, string newNum, int input)
            => int.Parse(
                input.ToString()
                    .Replace(oldNum, newNum));
        private int OctOp(int input)
            => int.Parse(Convert.ToString(input, 8));
        private int BackspaceOp(int input) => input / 10;

        private IEnumerable<IEnumerable<Func<int, int>>> GetAllPossibilities(Func<int, int>[] input)
        {
            for (var index1 = 0; index1 < input.Length; index1++)
                for (var index2 = 0; index2 < input.Length; index2++)
                    for (var index3 = 0; index3 < input.Length; index3++)
                    {
                        var op1 = input[index1];
                        var op2 = input[index2];
                        var op3 = input[index3];

                        yield return new List<Func<int, int>>([op1, op2, op3]);
                    }
        }

        private string GetInput()
            => FileInputAssistant.GetStringFromFile(TextInputFilePath);
    }
}
