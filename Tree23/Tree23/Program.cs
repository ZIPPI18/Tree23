using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace TwoThreeTreeBenchmark
{
    class Program
    {
        static void Main(string[] args)
        {
            TwoThreeTree tree = new TwoThreeTree();
            Random random = new Random();

            int[] numbers = new int[10000];
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(1, 100000);
            }

            Console.WriteLine("=== ДОБАВЛЕНИЕ ЭЛЕМЕНТОВ ===\n");

            List<OperationResult> insertResults = new List<OperationResult>();

            foreach (int number in numbers)
            {
                Stopwatch sw = Stopwatch.StartNew();
                long operations = tree.Insert(number);
                sw.Stop();

                insertResults.Add(new OperationResult
                {
                    Value = number,
                    Operations = operations,
                    TimeTicks = sw.ElapsedTicks
                });
            }

            PrintStatistics(insertResults, "Добавление");

            Console.WriteLine("\n=== ПОИСК ЭЛЕМЕНТОВ ===\n");

            List<OperationResult> searchResults = new List<OperationResult>();

            for (int i = 0; i < 100; i++)
            {
                int value = numbers[random.Next(numbers.Length)];

                Stopwatch sw = Stopwatch.StartNew();
                SearchResult result = tree.Search(value);
                sw.Stop();

                searchResults.Add(new OperationResult
                {
                    Value = value,
                    Operations = result.Operations,
                    TimeTicks = sw.ElapsedTicks
                });
            }

            PrintStatistics(searchResults, "Поиск");

            Console.WriteLine("\n=== УДАЛЕНИЕ ЭЛЕМЕНТОВ ===\n");

            List<OperationResult> deleteResults = new List<OperationResult>();

            for (int i = 0; i < 1000; i++)
            {
                int value = numbers[random.Next(numbers.Length)];

                Stopwatch sw = Stopwatch.StartNew();
                long operations = tree.Delete(value);
                sw.Stop();

                deleteResults.Add(new OperationResult
                {
                    Value = value,
                    Operations = operations,
                    TimeTicks = sw.ElapsedTicks
                });
            }

            PrintStatistics(deleteResults, "Удаление");

            Console.WriteLine("\nРабота программы завершена.");
        }
        static void PrintStatistics(List<OperationResult> results, string operationName)
        {
            Console.WriteLine($"Операция: {operationName}");
            Console.WriteLine($"Количество операций: {results.Count}");
            Console.WriteLine($"Среднее количество шагов: {results.Average(r => r.Operations):F2}");
            Console.WriteLine($"Максимальное количество шагов: {results.Max(r => r.Operations)}");
            Console.WriteLine($"Минимальное количество шагов: {results.Min(r => r.Operations)}");
            Console.WriteLine($"Среднее время (ticks): {results.Average(r => r.TimeTicks):F2}");
        }
    }
    class OperationResult
    {
        public int Value { get; set; }
        public long Operations { get; set; }
        public long TimeTicks { get; set; }
    }
    class SearchResult
    {
        public bool Found { get; set; }
        public long Operations { get; set; }
    }
    class Node
    {
        public List<int> Keys = new List<int>();
        public List<Node> Children = new List<Node>();

        public bool IsLeaf => Children.Count == 0;
    }
    class TwoThreeTree
    {
        private Node root;

        public long Insert(int value)
        {
            long operations = 0;

            if (root == null)
            {
                root = new Node();
                root.Keys.Add(value);
                operations++;
                return operations;
            }

            Node newChild = null;
            int promotedKey = 0;

            bool split = InsertInternal(root, value, ref promotedKey, ref newChild, ref operations);

            if (split)
            {
                Node newRoot = new Node();
                newRoot.Keys.Add(promotedKey);
                newRoot.Children.Add(root);
                newRoot.Children.Add(newChild);
                root = newRoot;
                operations++;
            }

            return operations;
        }
        private bool InsertInternal(Node node, int value, ref int promotedKey,
            ref Node newChild, ref long operations)
        {
            operations++;

            if (node.IsLeaf)
            {
                node.Keys.Add(value);
                node.Keys.Sort();
                operations += node.Keys.Count;

                if (node.Keys.Count <= 2)
                    return false;

                return SplitNode(node, ref promotedKey, ref newChild, ref operations);
            }

            int index = 0;
            while (index < node.Keys.Count && value > node.Keys[index])
            {
                index++;
                operations++;
            }

            int childPromoted = 0;
            Node childNewNode = null;

            bool childSplit = InsertInternal(node.Children[index], value,
                ref childPromoted, ref childNewNode, ref operations);

            if (!childSplit)
                return false;

            node.Keys.Insert(index, childPromoted);
            node.Children.Insert(index + 1, childNewNode);
            operations += 2;

            if (node.Keys.Count <= 2)
                return false;

            return SplitNode(node, ref promotedKey, ref newChild, ref operations);
        }
        private bool SplitNode(Node node, ref int promotedKey,
            ref Node newChild, ref long operations)
        {
            operations++;

            promotedKey = node.Keys[1];

            Node rightNode = new Node();
            rightNode.Keys.Add(node.Keys[2]);

            node.Keys.RemoveAt(2);
            node.Keys.RemoveAt(1);

            if (!node.IsLeaf)
            {
                rightNode.Children.Add(node.Children[2]);
                rightNode.Children.Add(node.Children[3]);

                node.Children.RemoveRange(2, 2);
            }

            newChild = rightNode;
            return true;
        }
        public SearchResult Search(int value)
        {
            long operations = 0;
            bool found = SearchInternal(root, value, ref operations);

            return new SearchResult
            {
                Found = found,
                Operations = operations
            };
        }
        private bool SearchInternal(Node node, int value, ref long operations)
        {
            operations++;

            if (node == null)
                return false;

            int i = 0;

            while (i < node.Keys.Count)
            {
                operations++;

                if (value == node.Keys[i])
                    return true;

                if (value < node.Keys[i])
                    break;

                i++;
            }

            if (node.IsLeaf)
                return false;

            return SearchInternal(node.Children[i], value, ref operations);
        }
        public long Delete(int value)
        {
            long operations = 0;

            DeleteInternal(root, value, ref operations);

            if (root != null && root.Keys.Count == 0 && root.Children.Count > 0)
            {
                root = root.Children[0];
            }

            return operations;
        }
        private bool DeleteInternal(Node node, int value, ref long operations)
        {
            operations++;

            if (node == null)
                return false;

            int i = 0;

            while (i < node.Keys.Count && value > node.Keys[i])
            {
                i++;
                operations++;
            }

            if (i < node.Keys.Count && node.Keys[i] == value)
            {
                operations++;

                if (node.IsLeaf)
                {
                    node.Keys.RemoveAt(i);
                    return true;
                }

                if (i + 1 >= node.Children.Count)
                    return false;

                Node successorNode = node.Children[i + 1];

                while (!successorNode.IsLeaf)
                {
                    if (successorNode.Children.Count == 0)
                        break;

                    successorNode = successorNode.Children[0];
                    operations++;
                }

                if (successorNode.Keys.Count == 0)
                    return false;

                int successor = successorNode.Keys[0];
                node.Keys[i] = successor;

                return DeleteInternal(node.Children[i + 1], successor, ref operations);
            }

            if (node.IsLeaf)
                return false;

            return DeleteInternal(node.Children[i], value, ref operations);
        }
    }
}