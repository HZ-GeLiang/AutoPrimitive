#if NETSTANDARD1_1_OR_GREATER || NETCOREAPP1_0_OR_GREATER
using System.Numerics;
#endif

namespace AutoPrimitive
{
    public readonly struct Primitive<T> where T : struct
    {
        public Primitive(T val)
        {
            Value = val;
        }

        public T Value { get; }

        public static implicit operator Primitive<T>(T val) => new(val);

        //数值类型: short ushort int uint char float double long ulong decimal
        //其他类型: bool byte sbyte
        //其他:string

        //数值类型:
        public static implicit operator short(Primitive<T> primitive) => Convert.ToInt16(primitive.Value);

        public static implicit operator ushort(Primitive<T> primitive) => Convert.ToUInt16(primitive.Value);

        public static implicit operator int(Primitive<T> primitive) => Convert.ToInt32(primitive.Value);

        public static implicit operator uint(Primitive<T> primitive) => Convert.ToUInt32(primitive.Value);

        public static implicit operator char(Primitive<T> primitive) => Convert.ToChar(primitive.Value);

        public static implicit operator float(Primitive<T> primitive) => Convert.ToSingle(primitive.Value);

        public static implicit operator double(Primitive<T> primitive) => Convert.ToDouble(primitive.Value);

        public static implicit operator long(Primitive<T> primitive) => Convert.ToInt64(primitive.Value);

        public static implicit operator ulong(Primitive<T> primitive) => Convert.ToUInt64(primitive.Value);

        public static implicit operator decimal(Primitive<T> primitive) => Convert.ToDecimal(primitive.Value);

        //新增大数值/半精度/128位整数(经 decimal/double 中转, 窄化截断规则与现有数值运算符一致)
#if NETSTANDARD1_1_OR_GREATER || NETCOREAPP1_0_OR_GREATER
        public static implicit operator BigInteger(Primitive<T> primitive) => (BigInteger)Convert.ToDecimal(primitive.Value);
#endif

#if NET5_0_OR_GREATER
        public static implicit operator Half(Primitive<T> primitive) => (Half)Convert.ToDouble(primitive.Value);
#endif

#if NET7_0_OR_GREATER
        public static implicit operator Int128(Primitive<T> primitive) => (Int128)Convert.ToDecimal(primitive.Value);

        public static implicit operator UInt128(Primitive<T> primitive) => (UInt128)Convert.ToDecimal(primitive.Value);
#endif

        //其他类型: bool、byte、sbyte
        public static implicit operator bool(Primitive<T> primitive)
        {//非零即真
            if (bool.TryParse(primitive.Value.ToString(), out var result1) && result1 == true)
            {
                return true;
            }
            if (int.TryParse(primitive.Value.ToString(), out var result2) && result2 != 0)
            {
                return true;
            }
            return false;
        }

        public static implicit operator byte(Primitive<T> primitive) => Convert.ToByte(primitive.Value);

        public static implicit operator sbyte(Primitive<T> primitive) => Convert.ToSByte(primitive.Value);

        //string
        public static implicit operator string(Primitive<T> primitive) => primitive.Value.ToString();

        //日期：DateTime
        public static implicit operator DateTime(Primitive<T> primitive)
        {
            var t_type = typeof(T);

            {
                //普通日期
                if (DateTime.TryParse(primitive, out var dt))
                {
                    return dt;
                }
            }

            {
                //Excel 日期序列号, 如 45292 => 2024-01-01（需要在 JS 时间戳之前解析）
                if (DateTimeConverter.TryParseExcelSerial(primitive.Value, out var dt))
                {
                    return dt;
                }
            }

            {
                //JS时间戳
                if (JsTimeConverter._JS_timestamp.Contains(t_type))
                {
                    if (JsTimeConverter.Convert_JS_timestamp(primitive, out DateTime? dt))
                    {
                        return dt.Value;
                    }
                }
            }

            {
                //yyyymmddhhmmss 格式的字符串
                if (DateTimeConverter.TryParseYmdHms(primitive, out var dt))
                {
                    return dt;
                }
            }

            {
                //yyyymmdd 格式的字符串
                if (DateTimeConverter.TryParseYmd(primitive, out var dt))
                {
                    return dt;
                }
            }

            {
                //JS日期对象
                if (JsTimeConverter.Convert_JS_DateObject(primitive, out var dt))
                {
                    return dt.Value;
                }
            }

            return Convert.ToDateTime(primitive.Value);
        }

        public override string ToString()
        {
            return Value.ToString();
        }

        /// <summary>
        /// 注:如果用 object.Equals来比较的, 请确保 参数1为  Primitive类型
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false; //因为T是Struct
            }

            if (obj is Primitive<T>)
            {
                return Equals(((Primitive<T>)obj).Value, Value);
            }

            //else

            if (obj.GetType() == Value.GetType())
            {
                return Equals(obj, Value);
            }

            //return object.Equals(obj, ChangeType(this.Value, obj.GetType())); //ok(使用自定义的 ChangeType)

            return Equals(obj, Convert.ChangeType(Value, obj.GetType())); //使用内置的 ChangeType
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        #region 运算符重载

        //https://learn.microsoft.com/zh-cn/dotnet/csharp/language-reference/operators/operator-overloading

        #region Add

        //public static Primitive<T> operator +(Primitive<T> a, Primitive<T> b) => new Primitive<T>((dynamic)a.Value + b.Value);//优先级太低.测试发现,不会进来

        //short ushort int uint char float double long ulong decimal string
        public static Primitive<T> operator +(Primitive<T> a, Primitive<short> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, Primitive<ushort> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, Primitive<int> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, Primitive<uint> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, Primitive<char> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, Primitive<float> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, Primitive<double> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, Primitive<long> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, Primitive<ulong> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, Primitive<decimal> b) => Add(a.Value, b.Value);

        public static Primitive<T> operator +(Primitive<T> a, PrimitiveString b) => Add(a.Value, b.Value);

        private static Primitive<T> Add(dynamic aValue, dynamic bValue)
        {
            dynamic v1 = Convert.ChangeType(aValue, typeof(T));
            dynamic v2 = Convert.ChangeType(bValue, typeof(T));
            return new Primitive<T>(v1 + v2);
        }

        #endregion

        #region Subtract

        //short ushort int uint char float double long ulong decimal string

        public static Primitive<T> operator -(Primitive<T> a, Primitive<short> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, Primitive<ushort> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, Primitive<int> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, Primitive<uint> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, Primitive<char> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, Primitive<float> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, Primitive<double> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, Primitive<long> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, Primitive<ulong> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, Primitive<decimal> b) => Subtract(a.Value, b.Value);

        public static Primitive<T> operator -(Primitive<T> a, PrimitiveString b) => Subtract(a.Value, b.Value);

        private static Primitive<T> Subtract(dynamic aValue, dynamic bValue)
        {
            dynamic v1 = Convert.ChangeType(aValue, typeof(T));
            dynamic v2 = Convert.ChangeType(bValue, typeof(T));
            return new Primitive<T>(v1 - v2);
        }

        #endregion

        #region Multiply

        //short ushort int uint char float double long ulong decimal string

        public static Primitive<T> operator *(Primitive<T> a, Primitive<short> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, Primitive<ushort> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, Primitive<int> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, Primitive<uint> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, Primitive<char> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, Primitive<float> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, Primitive<double> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, Primitive<long> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, Primitive<ulong> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, Primitive<decimal> b) => Multiply(a.Value, b.Value);

        public static Primitive<T> operator *(Primitive<T> a, PrimitiveString b) => Multiply(a.Value, b.Value);

        private static Primitive<T> Multiply(dynamic aValue, dynamic bValue)
        {
            dynamic v1 = Convert.ChangeType(aValue, typeof(T));
            dynamic v2 = Convert.ChangeType(bValue, typeof(T));
            return new Primitive<T>(v1 * v2);
        }

        #endregion

        #region Divide

        //short ushort int uint char float double long ulong decimal string

        public static Primitive<T> operator /(Primitive<T> a, Primitive<short> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, Primitive<ushort> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, Primitive<int> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, Primitive<uint> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, Primitive<char> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, Primitive<float> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, Primitive<double> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, Primitive<long> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, Primitive<ulong> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, Primitive<decimal> b) => Divide(a.Value, b.Value);

        public static Primitive<T> operator /(Primitive<T> a, PrimitiveString b) => Divide(a.Value, b.Value);

        private static Primitive<T> Divide(dynamic aValue, dynamic bValue)
        {
            dynamic v1 = Convert.ChangeType(aValue, typeof(T));
            dynamic v2 = Convert.ChangeType(bValue, typeof(T));
            return new Primitive<T>(v1 / v2);
        }

        #endregion

        #endregion
    }
}