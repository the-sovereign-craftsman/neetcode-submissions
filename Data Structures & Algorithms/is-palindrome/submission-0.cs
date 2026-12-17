public class Solution {
    public bool IsPalindrome(string s) {
        
        var charArr = new List<char>();

        foreach (var c in s) {
            if (char.IsLetterOrDigit(c)){
                charArr.Add(c);
            }
        }

        var l = 0;
        var r = charArr.Count - 1;

        while (l < r) {
            if (char.ToUpper(charArr[l]) != char.ToUpper(charArr[r])) {
                Console.WriteLine("chars : " + char.ToUpper(charArr[l]) + " - " + char.ToUpper(charArr[r]));
                return false;
            }

            l++;
            r--;
        }

        return true;
    }
}
