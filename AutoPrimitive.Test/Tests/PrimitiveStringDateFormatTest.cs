namespace AutoPrimitive.Test.Tests
{
    [TestClass]
    public class PrimitiveStringDateFormatTest
    {
        [DataTestMethod]
        // yyyy/M/d H:mm
        [DataRow("2024/1/5 9:30", 2024, 1, 5, 9, 30, 0)]
        [DataRow("2024/1/5 09:30", 2024, 1, 5, 9, 30, 0)]
        // yyyy-MM-dd HH:mm
        [DataRow("2024-01-05 09:30", 2024, 1, 5, 9, 30, 0)]
        // yyyy-M-d H:mm
        [DataRow("2024-1-5 9:30", 2024, 1, 5, 9, 30, 0)]
        // yyyy/MM/dd HH:mm
        [DataRow("2024/01/05 09:30", 2024, 1, 5, 9, 30, 0)]
        // yyyy/MM/dd HH:mm:ss
        [DataRow("2024/01/05 09:30:45", 2024, 1, 5, 9, 30, 45)]
        // yyyy-MM-dd HH:mm:ss
        [DataRow("2024-01-05 09:30:45", 2024, 1, 5, 9, 30, 45)]
        // yyyy/MM/dd
        [DataRow("2024/01/05", 2024, 1, 5, 0, 0, 0)]
        // yyyy/M/dd
        [DataRow("2024/1/05", 2024, 1, 5, 0, 0, 0)]
        // yyyy/M/d
        [DataRow("2024/1/5", 2024, 1, 5, 0, 0, 0)]
        // yyyy-MM-dd
        [DataRow("2024-01-05", 2024, 1, 5, 0, 0, 0)]
        // yyyy年MM月dd日
        [DataRow("2024年01月05日", 2024, 1, 5, 0, 0, 0)]
        // yyyy年M月d日
        [DataRow("2024年1月5日", 2024, 1, 5, 0, 0, 0)]
        // yyyy年M月d号
        [DataRow("2024年1月5号", 2024, 1, 5, 0, 0, 0)]
        // yyyy年MM月dd号
        [DataRow("2024年01月05号", 2024, 1, 5, 0, 0, 0)]
        public void 字符串日期格式_转DateTime(string input, int year, int month, int day, int hour, int minute, int second)
        {
            DateTime d = input.ToPrimitive();
            Assert.AreEqual(new DateTime(year, month, day, hour, minute, second), d, input);
        }

        [DataTestMethod]
        [DataRow("45292", 2024, 1, 1, 0, 0, 0)]
        [DataRow("45658", 2025, 1, 1, 0, 0, 0)]
        [DataRow("45292.5", 2024, 1, 1, 12, 0, 0)]
        public void Excel日期序列号_字符串(string input, int year, int month, int day, int hour, int minute, int second)
        {
            DateTime d = input.ToPrimitive();
            Assert.AreEqual(new DateTime(year, month, day, hour, minute, second), d);
        }

        [TestMethod]
        public void Excel日期序列号_数值()
        {
            {
                int serial = 45292;
                DateTime d = serial.ToPrimitive();
                Assert.AreEqual(new DateTime(2024, 1, 1), d);
            }

            {
                long serial = 45658;
                DateTime d = serial.ToPrimitive();
                Assert.AreEqual(new DateTime(2025, 1, 1), d);
            }

            {
                double serial = 45292.5;
                DateTime d = serial.ToPrimitive();
                Assert.AreEqual(new DateTime(2024, 1, 1, 12, 0, 0), d);
            }
        }

        [DataTestMethod]
        //Excel 1900 日期系统边界
        [DataRow("1", 1900, 1, 1, 0, 0, 0)]
        [DataRow("59", 1900, 2, 28, 0, 0, 0)]
        [DataRow("61", 1900, 3, 1, 0, 0, 0)]
        [DataRow("2958465", 9999, 12, 31, 0, 0, 0)]
        public void Excel日期序列号_边界(string input, int year, int month, int day, int hour, int minute, int second)
        {
            DateTime d = input.ToPrimitive();
            Assert.AreEqual(new DateTime(year, month, day, hour, minute, second), d);
        }

        [DataTestMethod]
        [DataRow("0")]
        [DataRow("-1")]
        [DataRow("60")] //Excel 不存在的 1900-02-29
        [DataRow("2958466")] //超出 Excel 最大日期
        public void Excel日期序列号_无效值返回默认值(string input)
        {
            DateTime d = input.ToPrimitive();
            Assert.AreEqual(default(DateTime), d);
        }

        [TestMethod]
        public void Excel日期序列号_可空数值()
        {
            {
                int? serial = 45292;
                DateTime d = serial.ToPrimitive();
                Assert.AreEqual(new DateTime(2024, 1, 1), d);

                DateTime? d2 = serial.ToPrimitive();
                Assert.AreEqual(new DateTime(2024, 1, 1), d2);
            }

            {
                long? serial = 45658;
                DateTime d = serial.ToPrimitive();
                Assert.AreEqual(new DateTime(2025, 1, 1), d);
            }
        }

        [TestMethod]
        public void 字符串日期格式_可空DateTime()
        {
            {
                DateTime? d = "2024年1月5号".ToPrimitive();
                Assert.AreEqual(new DateTime(2024, 1, 5), d);
            }

            {
                DateTime? d = "45292".ToPrimitive();
                Assert.AreEqual(new DateTime(2024, 1, 1), d);
            }
        }

        [TestMethod]
        public void Excel日期序列号_默认值回退路径()
        {
            {
                DateTime fallback = new DateTime(2000, 1, 1);
                DateTime d = "45292".ToPrimitive(fallback);
                Assert.AreEqual(new DateTime(2024, 1, 1), d);
            }

            {
                DateTime fallback = new DateTime(2000, 1, 1);
                DateTime d = 45292.ToPrimitive(fallback);
                Assert.AreEqual(new DateTime(2024, 1, 1), d);
            }
        }
    }
}