public class Solution {
    public int NumOfSubarrays(int[] arr, int k, int threshold) {
        int numOfSubArrays = 0;
        int subArraySum = 0;

        var l = 0;
        for (var r = 0; r < arr.Length; r++) {
            //Console.WriteLine("L = " + l);
            //Console.WriteLine("R = " + r);
            subArraySum += arr[r];
            //Console.WriteLine("subarray sum : " + subArraySum);
            if (r - l + 1 == k) {
                var average = subArraySum / k;
                if (average >= threshold) {
                    //Console.WriteLine("average : " + average);
                    numOfSubArrays++;
                }

                subArraySum -= arr[l];
                l++;
            }
        }

        return numOfSubArrays;
    }
}