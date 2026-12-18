using System.Globalization;

namespace AutoPrimitive
{
#if DEBUG

    public sealed class DateTimeConverter//单元测试
#else
    internal sealed class DateTimeConverter
#endif
    {
        /// <summary>
        /// 常见字符串日期格式（不依赖系统区域设置）
        /// </summary>
        private static readonly string[] _commonFormats = new string[]
        {
            "yyyy/M/d H:mm",
            "yyyy-MM-dd HH:mm",
            "yyyy-M-d H:mm",
            "yyyy/MM/dd HH:mm",
            "yyyy/MM/dd HH:mm:ss",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy/MM/dd",
            "yyyy/M/dd",
            "yyyy/M/d",
            "yyyy-MM-dd",
            "yyyy年MM月dd日",
            "yyyy年M月d日",
            "yyyy年M月d号",
            "yyyy年MM月dd号",
        };

        /// <summary>
        /// 按常见字符串日期格式解析（不依赖系统区域设置）
        /// </summary>
        public static bool TryParseFormats(string value, out DateTime dateTime)
        {
            dateTime = default;

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            return DateTime.TryParseExact(
                value.Trim(),
                _commonFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dateTime
            );
        }

        /// <summary>
        /// 将 Excel 日期序列号（1900 日期系统）转换为 DateTime
        /// 例：45292 =&gt; 2024-01-01，带小数部分表示时间（45292.5 =&gt; 2024-01-01 12:00:00）
        /// </summary>
        public static bool TryParseExcelSerial(string value, out DateTime dateTime)
        {
            dateTime = default;

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            if (!double.TryParse(value.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var serial))
            {
                return false;
            }

            return TryParseExcelSerial(serial, out dateTime);
        }

        /// <summary>
        /// 将 Excel 日期序列号（1900 日期系统）转换为 DateTime
        /// </summary>
        public static bool TryParseExcelSerial(double serial, out DateTime dateTime)
        {
            dateTime = default;

            if (double.IsNaN(serial) || double.IsInfinity(serial))
            {
                return false;
            }

            // Excel 1900 日期系统范围：1（1900-01-01）~ 2958465（9999-12-31）
            if (serial < 1d || serial >= 2958466d)
            {
                return false;
            }

            // Excel 把 1900-02-29 当作存在的日期，序列号 60 是无效日期
            if (serial >= 60d && serial < 61d)
            {
                return false;
            }

            // 1900-03-01 之前，Excel 序列号比 OLE 自动化日期少 1
            if (serial < 60d)
            {
                serial += 1d;
            }

            try
            {
                // OLE 自动化日期：以 1899-12-30 为基准，整数部分为天数，小数部分为一天内的时间
                var days = (long)Math.Floor(serial);
                var milliseconds = (long)Math.Round((serial - days) * 86400000d);
                if (milliseconds >= 86400000L)
                {
                    days += 1;
                    milliseconds -= 86400000L;
                }

                dateTime = new DateTime(1899, 12, 30).AddDays(days).AddMilliseconds(milliseconds);
                return true;
            }
            catch (ArgumentOutOfRangeException)
            {
                return false;
            }
        }

        /// <summary>
        /// 将数值类型（int/long/double/decimal 等）按 Excel 日期序列号转换为 DateTime
        /// </summary>
        public static bool TryParseExcelSerial(object value, out DateTime dateTime)
        {
            dateTime = default;

            if (value == null)
            {
                return false;
            }

            var type = value.GetType();
            if (type != typeof(sbyte) && type != typeof(byte) &&
                type != typeof(short) && type != typeof(ushort) &&
                type != typeof(int) && type != typeof(uint) &&
                type != typeof(long) && type != typeof(ulong) &&
                type != typeof(float) && type != typeof(double) && type != typeof(decimal))
            {
                return false;
            }

            try
            {
                var serial = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                return TryParseExcelSerial(serial, out dateTime);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 将 yyyymmddhhmmss 格式字符串转换为 DateTime 对象
        /// </summary>
        /// <param name="value">输入字符串（格式：yyyyMMddHHmmss，必须14位数字）</param>
        /// <param name="dateTime">转换成功时返回的 DateTime 对象；失败时返回默认值</param>
        /// <returns>转换成功返回 true，失败返回 false</returns>
        public static bool TryParseYmdHms(string value, out DateTime dateTime)
        {
            // 初始化输出参数（默认值）
            dateTime = default;

            // 验证输入是否为空或长度不符
            if (string.IsNullOrWhiteSpace(value) || value.Length != 14)
            {
                return false;
            }

            // 验证是否为纯数字
            if (!long.TryParse(value, out var value_long) && value_long > 0)
            {
                return false;
            }

            // 使用 TryParseExact 解析（格式：yyyyMMddHHmmss，24小时制）
            return DateTime.TryParseExact(
                value,
                "yyyyMMddHHmmss",
                System.Globalization.CultureInfo.InvariantCulture, //表示一个 “固定不变的文化区域”（与系统当前语言 / 地区无关）
                System.Globalization.DateTimeStyles.None,  //表示不应用任何额外的解析规则（使用默认行为）。
                out dateTime
            );
        }

        /// <summary>
        /// 将 yyyymmdd 格式字符串转换为 DateTime 对象
        /// </summary>
        /// <param name="value">输入字符串（格式：yyyyMMd，必须8位数字）</param>
        /// <param name="dateTime">转换成功时返回的 DateTime 对象；失败时返回默认值</param>
        /// <returns>转换成功返回 true，失败返回 false</returns>
        public static bool TryParseYmd(string value, out DateTime dateTime)
        {
            // 初始化输出参数（默认值）
            dateTime = default;

            // 验证输入是否为空或长度不符
            if (string.IsNullOrWhiteSpace(value) || value.Length != 8)
            {
                return false;
            }

            // 验证是否为纯数字
            if (!int.TryParse(value, out var value_int) && value_int > 0)
            {
                return false;
            }

            // 使用 TryParseExact 解析（格式：yyyyMMddHHmmss，24小时制）
            return DateTime.TryParseExact(
                value,
                "yyyyMMdd",
                System.Globalization.CultureInfo.InvariantCulture, //表示一个 “固定不变的文化区域”（与系统当前语言 / 地区无关）
                System.Globalization.DateTimeStyles.None,  //表示不应用任何额外的解析规则（使用默认行为）。
                out dateTime
            );
        }
    }
}