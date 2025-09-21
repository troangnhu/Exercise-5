using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise5._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // ---- Bài 1: Nhập 10 số nguyên và sắp xếp bằng Bubble Sort ----
            int[] a = ReadTenIntegers();          // nhập 10 số từ bàn phím
            Console.WriteLine("Before (10 ints): " + string.Join(", ", a));

            int[] sorted = BubbleSortCopy(a);     // sắp xếp (trả về mảng mới, không sửa mảng gốc)
            Console.WriteLine("After  (Bubble):  " + string.Join(", ", sorted));

            // ---- Bài 2: Linear Search từ trong câu ----
            Console.Write("\nEnter a sentence: ");
            string sentence = Console.ReadLine();

            Console.Write("Enter a word to search: ");
            string word = Console.ReadLine();

            LinearSearchWord(sentence, word);     // in kết quả tìm thấy hay không
        }

        // Nhập đúng 10 số nguyên từ người dùng
        static int[] ReadTenIntegers()
        {
            int[] a = new int[10];
            Console.WriteLine("Please enter 10 integers:");

            for (int i = 0; i < 10; i++)
            {
                while (true)
                {
                    Console.Write($"a[{i}] = ");
                    string s = Console.ReadLine();
                    int v;
                    if (int.TryParse(s, out v))
                    {
                        a[i] = v;
                        break;
                    }
                    Console.WriteLine("Invalid integer. Try again.");
                }
            }
            return a;
        }

        // Bubble Sort (tạo bản sao và sắp xếp, KHÔNG sửa mảng gốc)
        static int[] BubbleSortCopy(int[] a)
        {
            int n = (a == null) ? 0 : a.Length;
            int[] b = new int[n];
            for (int i = 0; i < n; i++) b[i] = a[i];  // copy

            // bubble sort tăng dần
            for (int pass = 0; pass < n - 1; pass++)
            {
                bool swapped = false;
                for (int i = 0; i < n - 1 - pass; i++)
                {
                    if (b[i] > b[i + 1])
                    {
                        int tmp = b[i];
                        b[i] = b[i + 1];
                        b[i + 1] = tmp;
                        swapped = true;
                    }
                }
                if (!swapped) break; // đã có thứ tự, dừng sớm
            }
            return b;
        }

        // Linear Search theo "từ" trong câu (không phân biệt hoa/thường)
        // - Cắt câu thành các từ theo dấu cách đơn giản
        // - So sánh word theo lower-case
        static void LinearSearchWord(string sentence, string word)
        {
            if (string.IsNullOrEmpty(sentence))
            {
                Console.WriteLine("Sentence is empty.");
                return;
            }
            if (string.IsNullOrEmpty(word))
            {
                Console.WriteLine("Search word is empty.");
                return;
            }

            // tách từ đơn giản theo khoảng trắng
            string s = sentence.ToLower();
            string w = word.ToLower();

            string[] tokens = s.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            bool found = false;
            for (int i = 0; i < tokens.Length; i++)
            {
                if (tokens[i] == w)
                {
                    if (!found) Console.WriteLine("\nFound positions (0-based word index):");
                    Console.WriteLine(i);
                    found = true;
                    // nếu chỉ cần vị trí đầu tiên, có thể break ở đây
                }
            }

            if (!found)
                Console.WriteLine("\nNot found.");
        }
    }
}
