using NUnit.Framework;

// Tắt chạy song song vì 202 test case chạy tuần tự và phụ thuộc dữ liệu lẫn nhau (B1-B6, P1-P2, HV1-HV4, nv02)
[assembly: Parallelizable(ParallelScope.None)]
[assembly: LevelOfParallelism(1)]
