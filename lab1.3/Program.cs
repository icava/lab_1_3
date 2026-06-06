using System;
using System.Collections.Generic;

namespace OOP_Lab1_3
{
    public class TreeNode
    {
        public string Value { get; set; }
        public List<TreeNode> Children { get; set; }

        public TreeNode(string value){
            Value = value;
            Children = new List<TreeNode>();
        }

        public void PrintTree(){
            Console.WriteLine(Value);
            if (Children.Count == 0){
                Console.WriteLine("\t Бездетный\n");
            }
            else{
                foreach (var child in Children){
                    child.PrintTree();
                }
            }
        }
    }

    class Program{
        static void Main(string[] args){
            TreeNode root = new TreeNode("Корень");

            TreeNode child1 = new TreeNode("  Ребенок 1");
            TreeNode child2 = new TreeNode("  Ребенок 2");

            TreeNode subChild1 = new TreeNode("\tВнук 1");
            TreeNode subChild2 = new TreeNode("\tВнук 2");

            root.Children.Add(child1);
            root.Children.Add(child2);

            child1.Children.Add(subChild1);
            child1.Children.Add(subChild2);

            root.PrintTree();

            Console.ReadLine();
        }
    }
}   