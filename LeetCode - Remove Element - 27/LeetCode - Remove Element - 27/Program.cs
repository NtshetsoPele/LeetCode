
// Uncomment the following line and comment out the subsequent code to run benchmarks
//BenchmarkRunner.Run<RemoveElementBenchmarks>();

Console.WriteLine("Attempt 1");
int returned = RemoveElement.RemoveElementAttempt1(nums: [3, 2, 2, 3], val: 3);
Console.WriteLine(returned);
returned = RemoveElement.RemoveElementAttempt1(nums: [0, 1, 2, 2, 3, 0, 4, 2], val: 2);
Console.WriteLine(returned);

Console.WriteLine("Attempt 2");
returned = RemoveElement.RemoveElementAttempt2(nums: [3, 2, 2, 3], val: 3);
Console.WriteLine(returned);
returned = RemoveElement.RemoveElementAttempt2(nums: [0, 1, 2, 2, 3, 0, 4, 2], val: 2);
Console.WriteLine(returned);

Console.WriteLine("Attempt 3");
returned = RemoveElement.RemoveElementAttempt3(nums: [3, 2, 2, 3], val: 3);
Console.WriteLine(returned);
returned = RemoveElement.RemoveElementAttempt3(nums: [0, 1, 2, 2, 3, 0, 4, 2], val: 2);
Console.WriteLine(returned);

Console.WriteLine("Attempt 4");
returned = RemoveElement.RemoveElementAttempt4(nums: [3, 2, 2, 3], val: 3);
Console.WriteLine(returned);
returned = RemoveElement.RemoveElementAttempt4(nums: [0, 1, 2, 2, 3, 0, 4, 2], val: 2);
Console.WriteLine(returned);

// Dry run examples:

// First example:
// val = 3
//         0  1  2  3
// nums = [3, 2, 2, 3]
//         i        j
//         i     j
// nums = [2, 2, 3, 3]
//            i  j
//               i
//               j

// Second example:
// val = 2
//         0  1  2  3  4  5  6  7
// nums = [0, 1, 2, 2, 3, 0, 4, 2]
//         i                    j
//            i                 j
//               i              j
//               i           j
//        [0, 1, 4, 2, 3, 0, 2, 2]
//                  i        j
//                  i     j
//        [0, 1, 4, 0, 3, 2, 2, 2]
//                     i  j
//                        i
//                        j