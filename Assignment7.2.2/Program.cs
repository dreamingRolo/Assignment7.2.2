/* Given a string s, reverse only all the vowels in the string and return it.
The vowels are 'a', 'e', 'i', 'o', and 'u', and they can appear in both lower 
and upper cases, more than once.
Example 1:
Input: s = "hello"
Output: "holle"
Example 2:
Input: s = "avacado"
Output: "ovacada"
Example 3: “intelligent”-à   i , e, i, e
Output: entillegint
*/


class Program
{
    static string ReverseVowels(string word)
    {
        string vowels = "aeiouAEIOU";  // define which chars are vowels

        char[] chars = word.ToCharArray(); // convert string to char array to be able to modify

        int left = 0;                   // first pointer
        int right = chars.Length - 1;   // second pointer

        while (left < right)
        {
            while (left < right && !vowels.Contains(chars[left]))  // move left pointer until vowel
                left++;

            while (left < right && !vowels.Contains((char)chars[right])) // move right pointer until vowel
                right--;

            if (left < right)         // three way swap with the vowels
            {
                char temp = chars[left];       // store the original value of first vowel
                chars[left] = chars[right];    // overwrite left with rights value
                chars[right] = temp;           // put the original value of left into right

                left++;
                right--;
            }
        }
        return new string(chars);  // convert the array back to a string

    }

    static void Main()
    {
        Console.WriteLine(ReverseVowels("hello"));

        Console.WriteLine(ReverseVowels("avocado"));

        Console.WriteLine(ReverseVowels("intelligent"));
    }
}