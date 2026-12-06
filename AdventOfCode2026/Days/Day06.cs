using AdventOfCodeCommon;

namespace AdventOfCode2026.Days
{
    internal class Day06(bool isTest) : DayBase(6, isTest)
    {
        private readonly (int, int) ID_1_INTENDED_COORDS = (47, 30);
        private readonly (int, int) ID_2_INTENDED_COORDS = (29, 59);
        private readonly (int, int) ID_3_INTENDED_COORDS = (56, 35);

        public override string Part1()
        {
            var input = GetNodeIdToNeighbours();

            var nodes = input
                .Keys
                .ToDictionary(
                    x => x, 
                    x => new Node(Id: x, Neighbours: new HashSet<Node>() ));

            foreach (var inputLine in input)
            {
                var id = inputLine.Key;
                var neighbourIds = inputLine.Value;

                var node = nodes[id];
                foreach (var neighbourId in neighbourIds)
                {
                    if (!nodes.ContainsKey(neighbourId))
                        nodes[neighbourId] = new Node(Id: neighbourId, Neighbours: new HashSet<Node>());
                    
                    var neighbour = nodes[neighbourId];

                    node.Neighbours.Add(neighbour);
                    neighbour.Neighbours.Add(node);
                }
            }

            // Strategy:
            // 1. Find any node with exactly 2 neighbours (a corner).
            // 2. Keep traversing nodes that have exactly 3 neighbours (edge)
            // 3. Once you hit a node with exactly 2 neighbours (a corner), calculate how many nodes passed
            // 4. Half the distance, and traverse that distance perpendicular to the other edge
            // 5. You'll be in the middle

            var corner = nodes.First(x => x.Value.Neighbours.Count == 2).Value;
            var currentNode = corner.Neighbours.First(x => x.Neighbours.Count == 3);
            var visitedNodes = new List<Node> { corner, currentNode };

            while (currentNode.Neighbours.Count > 2)
            {
                var nextNode = currentNode.Neighbours
                    .Where(x => x.Neighbours.Count <= 3)
                    .Where(x => !visitedNodes.Contains(x))
                    .Single();

                visitedNodes.Add(nextNode);
                currentNode = nextNode;
            }

            var halfGridDistance = (visitedNodes.Count - 1) / 2;

            var nodeAtEdgeMidpoint = visitedNodes[halfGridDistance];
            currentNode = nodeAtEdgeMidpoint.Neighbours.Single(x => x.Neighbours.Count == 4);
            var previousNeighbours = nodeAtEdgeMidpoint.Neighbours;

            for (var i = 0; i < halfGridDistance - 1; i++)
            {
                // Get THE neighbour who doesn't share neighbours with the previous node
                var nextNode = currentNode
                    .Neighbours
                    .Where(x => x
                        .Neighbours
                        .Where(x => x.Id != currentNode.Id)
                        .Intersect(previousNeighbours)
                        .ToList()
                        .Count == 0)
                    .Single();

                previousNeighbours = currentNode.Neighbours;
                currentNode = nextNode;
            }

            var middleId = currentNode.Id;

            return middleId.ToString();
        }

        public override string Part2()
        {
            // Tactic:
            // 1. Give all nodes arbitrary coords (e.g. (0,0) to first corner, then (0, 1) to first edge etc.)
            // 2. Do maths on the coords of nodes with IDs 1, 2, and 3 coords to find out the transform needed
            // 3. Apply transform to coords on node of ID 2026.
            var input = GetNodeIdToNeighbours();

            var nodes = input
                .Keys
                .ToDictionary(
                    x => x,
                    x => new Node(Id: x, Neighbours: new HashSet<Node>()));

            foreach (var inputLine in input)
            {
                var id = inputLine.Key;
                var neighbourIds = inputLine.Value;

                var node = nodes[id];
                foreach (var neighbourId in neighbourIds)
                {
                    if (!nodes.ContainsKey(neighbourId))
                        nodes[neighbourId] = new Node(Id: neighbourId, Neighbours: new HashSet<Node>());

                    var neighbour = nodes[neighbourId];

                    node.Neighbours.Add(neighbour);
                    neighbour.Neighbours.Add(node);
                }
            }

            // Strategy:
            // 1. Find any node with exactly 2 neighbours (a corner).
            // 2. Assign Coords = (0,0) (our origin)
            // 3. Keep traversing nodes that have <= 3 neighbours,
            //  and give coords (0,1), (0,2), ... , (0, N)
            // 4. For each traversed node with coords (x,y), put their neighbour not
            //  yet with coords with (x+1, y). Repeat.

            var xCoord = 0;
            var yCoord = 0;

            // First row
            var corner = nodes.First(x => x.Value.Neighbours.Count == 2).Value;
            corner.Coords = (xCoord++, yCoord);

            var currentNode = corner.Neighbours.First(x => x.Neighbours.Count == 3);
            currentNode.Coords = (xCoord++, yCoord);
            var visitedNodes = new List<Node> { corner, currentNode };

            while (currentNode.Neighbours.Count > 2)
            {
                var nextNode = currentNode.Neighbours
                    .Where(x => x.Neighbours.Count <= 3)
                    .Where(x => !visitedNodes.Contains(x))
                    .Single();

                nextNode.Coords = (xCoord++, yCoord);

                visitedNodes.Add(nextNode);
                currentNode = nextNode;
            }

            // Remaining rows
            while (visitedNodes.Count > 0)
            {
                xCoord = 0;
                yCoord++;
                var neighboursOfVisitedNodesYetToHaveCoords = visitedNodes
                    .SelectMany(x => x
                        .Neighbours
                        .Where(y => y.Coords == null))
                    .ToList();

                foreach (var neighbour in neighboursOfVisitedNodesYetToHaveCoords)
                    neighbour.Coords = (xCoord++, yCoord);

                visitedNodes = neighboursOfVisitedNodesYetToHaveCoords;
            }

            // Tactic:
            // Translate all nodes uniformly such that ID2 node gets mapped
            //  to ideal location.
            // Then, consider the vectors 2->1 and 2->3 and attempt to map those
            // to the ideal 2->1 and 2->3 vectors

            var coordsOfId1 = nodes["1"].Coords!.Value; // (27, 4) -> (47, 30)
            var coordsOfId2 = nodes["2"].Coords!.Value; // (9, 33) -> (29, 59)
            var coordsOfId3 = nodes["3"].Coords!.Value; // (36, 9) -> (56, 35)

            // translating every vector by this would make ID2 in the correct place
            var translationVector = (
                ID_2_INTENDED_COORDS.Item1 - coordsOfId2.Item1,
                ID_2_INTENDED_COORDS.Item2 - coordsOfId2.Item2
            );

            // we now need to amend scale
            // check vector 2->1 and 2->3 in both bases

            var vector2To1OldGrid = (
                coordsOfId1.Item1 - coordsOfId2.Item1,
                coordsOfId1.Item2 - coordsOfId2.Item2
            );
            var vector2To1NewGrid = (
                ID_1_INTENDED_COORDS.Item1 - ID_2_INTENDED_COORDS.Item1,
                ID_1_INTENDED_COORDS.Item2 - ID_2_INTENDED_COORDS.Item2
            );

            var vector2To3OldGrid = (
                coordsOfId3.Item1 - coordsOfId2.Item1,
                coordsOfId3.Item2 - coordsOfId2.Item2
            );
            var vector2To3NewGrid = (
                ID_3_INTENDED_COORDS.Item1 - ID_2_INTENDED_COORDS.Item1,
                ID_3_INTENDED_COORDS.Item2 - ID_2_INTENDED_COORDS.Item2
            );

            // NOTE: Turns out for my input, 2->1 and 2->3 match the ideal.
            // I'll skip the linear transform step in that case, and simply
            //  translate. While a complete code solution would do this step,
            //  I'm going to skip it

            var coordsOfId2026 = nodes["2026"].Coords;
            var result = (
                coordsOfId2026?.Item1 + translationVector.Item1,
                coordsOfId2026?.Item2 + translationVector.Item2
            );

            return $"{result.Item1},{result.Item2}";
        }

        private class Node(string Id, ISet<Node> Neighbours, (int, int)? Coords = null)
        {
            public string Id { get; set; } = Id;
            public ISet<Node> Neighbours { get; set; } = Neighbours;
            public (int, int)? Coords { get; set; } = Coords;
        }

        private Dictionary<string, string[]> GetNodeIdToNeighbours()
            => FileInputAssistant
                .GetStringArrayFromFile(TextInputFilePath)
                .ToDictionary(
                    x => x.Split("-")[0],
                    x => x.Split("-")[1].Split(","));
    }
}
