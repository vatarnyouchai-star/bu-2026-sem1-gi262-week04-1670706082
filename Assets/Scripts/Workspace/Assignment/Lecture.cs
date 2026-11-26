using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Assignment
{
    public class Lecture : MonoBehaviour
    {
        public void Start()
        {
            // LCT01_SyntaxList();
            LCT02_SyntaxLinkedList();
            // LCT03_SyntaxHashTable();
            // LCT04_SyntaxDictionary();
        }

        #region Lecture

        public void LCT01_SyntaxList()
        {
            LinkedList<string> linkedList = new LinkedList<string>();
        }

        public void LCT02_SyntaxLinkedList()
        {
            LinkedList<string> linkedList = new LinkedList<string>();

            //"Node 1"
            linkedList.AddLast("Node 1");

            //"Node 1"->"Node 2"
            linkedList.AddLast("Node 2");

            //["Node 1"->"Node 2"]
            linkedList.AddFirst("Node 0");

            PrintLinkedList(linkedList);

            LinkedListNode<string> firstNode = linkedList.First;

            //string firstNode2 = linkedList.First; เก็บข้อมูลในโหนด
            Debug.Log("first: " + firstNode.Value);

            LinkedListNode<string> lastNode = linkedList.Last;
            Debug.Log("Last: " + lastNode.Value);

            LinkedListNode<string> node1 = linkedList.Find("Node 1");
            Debug.Log("node: " + node1.Value);

            Debug.Log(node1.Previous.Value);
            Debug.Log(node1.Next.Value);

            //Debug.Log(node1.Next.Next.Next.Next);

            if (firstNode.Previous == null)
            {
                Debug.Log("first.Previous is null");
            }

            if (lastNode.Next == null)
            {
                Debug.Log("lastNode.Next is null");
            }

            linkedList.AddAfter(node1, "Node 1.5");
            linkedList.AddBefore(node1, "Node 0.5");

            PrintLinkedList(linkedList);

            linkedList.RemoveFirst();
            PrintLinkedList(linkedList);

            linkedList.Remove("Node 2");
            // แก้ Node 2 มากกว่า 1 มันจะลบตัวแรกที่เจอ
            // linkedList.Remove(node1); ลบตัวที่ node ผ่านตัวแปร

            PrintLinkedList(linkedList);

            linkedList.Clear();
            PrintLinkedList(linkedList);
        }

        void PrintLinkedList(LinkedList<string> linkedList)
        {
            foreach (string s in linkedList)
            {
                Debug.Log(s);
            }
        }

        public void LCT03_SyntaxHashTable()
        {
            Hashtable hashtable = new Hashtable();

            hashtable.Add(1, "Apple");
            hashtable.Add(2, "Banana");
            hashtable.Add(3, "Cherry");

            // ตรวจสอบว่ามี Key หรือไม่
            int keyToCheck = 1;

            bool hasKey = hashtable.ContainsKey(keyToCheck);

            Debug.Log($"has key: {keyToCheck}: {hasKey}");

            if (hasKey)
            {
                Debug.Log(hashtable[keyToCheck]);
            }

            // แสดง Key ทั้งหมด
            foreach (object key in hashtable.Keys)
            {
                Debug.Log(key);
            }

            // แสดง Value ทั้งหมด
            foreach (object value in hashtable.Values)
            {
                Debug.Log(value);
            }

            // ลบ Key 1
            hashtable.Remove(1);

            foreach (object value in hashtable.Values)
            {
                Debug.Log(value);
            }

            // ล้างข้อมูลทั้งหมด
            hashtable.Clear();

            foreach (object value in hashtable.Values)
            {
                Debug.Log(value);
            }
        }

        public void LCT04_SyntaxDictionary()
        {
            Dictionary<int, string> dictionary = new Dictionary<int, string>();

            dictionary.Add(1, "Apple");
            dictionary.Add(2, "Banana");
            dictionary[3] = "Cherry"; // ตั้งค่าแทน Add

            //Debug.Log(dictionary[4]);

            int keytochec = 1;

            bool hasKey = dictionary.ContainsKey(keytochec);

            Debug.Log($"has key: {keytochec}: {hasKey}");

            if (hasKey)
            {
                Debug.Log(dictionary[keytochec]);
            }

            foreach (int k in dictionary.Keys)
            {
                Debug.Log(k);
            }

            foreach (string s in dictionary.Values)
            {
                Debug.Log(s);
            }

            dictionary.Remove(1);

            foreach (string s in dictionary.Values)
            {
                Debug.Log(s);
            }

            dictionary.Clear();

            foreach (string s in dictionary.Values)
            {
                Debug.Log(s);
            }
        }

        #endregion
    }
}