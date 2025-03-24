using System;
using System.Collections.Generic;
using System.Text;

namespace RGuang.Kit
{
    /// <summary>
    /// 随机类
    /// 
    /// </summary>
    public static class RandomKit
    {
        #region 洗牌
        /// <summary>
        ///  洗牌
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="lst"></param>
        public static void RandomArray<T>(List<T> lst)
        {
            if (lst == null) throw new ArgumentNullException();

            System.Random rand = new System.Random();
            for (int i = lst.Count - 1; i >= 0; i--)
            {
                int j = rand.Next(i + 1);
                T tmp = lst[i];
                lst[i] = lst[j];
                lst[j] = tmp;
                //if (i % 100 == 0) GC.Collect();
            }

        }

        /// <summary>
        ///  洗牌
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="arr"></param>
        public static void RandomArray<T>(T[] arr)
        {
            if (arr == null) throw new ArgumentNullException();

            System.Random rand = new System.Random();
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                int j = rand.Next(i + 1);
                T tmp = arr[i];
                arr[i] = arr[j];
                arr[j] = tmp;
                //if (i % 100 == 0) GC.Collect();
            }

        }
        #endregion

        #region 随机名字
        //姓
        private static readonly List<string> m_Surnames = new List<string>
        {
            "王", "李", "张", "刘", "陈", "杨", "赵", "黄", "周", "吴",
            "徐", "孙", "马", "朱", "胡", "林", "郭", "何", "罗", "梁",
            "许", "郑", "冯", "曹", "曾", "彭", "萧", "韩", "潘", "袁",
            "于", "蒋", "谢", "唐", "傅", "余", "邓", "卢", "钟", "韦",
            "贾", "叶", "程", "夏", "顾", "童", "梅", "熊", "翁", "蓝",
            "曹", "田", "范", "彭", "陆", "霍", "丘", "江", "史", "陶",
            "黎", "贺", "顾", "毛", "郝", "金", "万", "段", "雷", "钱",
            "汤", "尹", "黎", "易", "常", "武", "乔", "贺", "赖", "龚",
            "文", "庞", "支", "沈", "兰", "百里", "施", "迟", "裘", "卫",
            "司马", "司空", "公羊", "公孙", "乐正", "欧阳", "公良", "拓跋", "宇文", "诸葛"
        };
        //名
        private static readonly List<string> m_Names = new List<string>()
        {
            "浩", "翔", "轩", "宇", "瑞", "杰", "强", "超", "鹏", "飞",
            "阳", "云", "雷", "雨", "雪", "风", "林", "山", "石", "涛",
            "海", "涛", "波", "泽", "润", "华", "光", "辉", "智", "慧",
            "英", "勇", "武", "文", "信", "义", "诚", "敬", "孝", "忠",
            "廉", "正", "直", "公", "平", "和", "安", "乐", "宜", "欣",
            "悦", "怡", "静", "雅", "丽", "美", "媛", "婷", "芳", "菲",
            "琪", "琳", "蓉", "婉", "娴", "颖", "露", "霜", "梅", "兰",
            "竹", "菊", "蓉", "萍", "红", "绿", "紫", "金", "银", "一",
            "铁", "好", "重", "环", "立", "国", "霸", "峰", "川", "晴",
            "白", "百", "鹤", "虎", "灵", "剑", "奎", "月", "麟", "心"
        };

        /// <summary>
        /// 随机生成一个名字
        /// </summary>
        /// <param name="nameAmount">名字总字数</param>
        /// <returns></returns>
        public static string RandomName(int nameAmount = 2)
        {
            return RandomName(GetRandomByCrypto(), nameAmount);
        }
        /// <summary>
        /// 随机生成一个名字
        /// </summary>
        /// <param name="randomSeed">随机种子</param>
        /// <param name="nameAmount">名字总字数</param>
        public static string RandomName(int randomSeed, int nameAmount = 2)
        {
            nameAmount = Math.Clamp(nameAmount, 2, 4);
            StringBuilder sb = new StringBuilder();

            System.Random r = new System.Random(randomSeed);
            while (true)
            {
                int surnameIdx = r.Next(m_Surnames.Count);
                if (nameAmount == 2 && m_Surnames[surnameIdx].Length > 1)
                {
                    continue;
                }

                sb.Append(m_Surnames[surnameIdx]);
                nameAmount -= m_Surnames[surnameIdx].Length;
                break;
            }

            while (nameAmount > 0)
            {
                int nameIdx = r.Next(m_Names.Count);
                sb.Append(m_Names[nameIdx]);
                nameAmount--;
            }

            return sb.ToString();
        }
        /// <summary>
        /// 随机生成一个名字
        /// </summary>
        /// <param name="randomSeed">随机种子</param>
        /// <param name="surnames">姓氏列表</param>
        /// <param name="names">名列表</param>
        /// <param name="nameAmount">名字总字数</param>
        public static string RandomName(int randomSeed, string[] surnames, string[] names, int nameAmount = 2)
        {
            nameAmount = Math.Clamp(nameAmount, 2, 4);
            StringBuilder sb = new StringBuilder();

            System.Random r = new System.Random(randomSeed);
            while (true)
            {
                int surnameIdx = r.Next(surnames.Length);
                if (nameAmount == 2 && surnames[surnameIdx].Length > 1)
                {
                    continue;
                }

                sb.Append(surnames[surnameIdx]);
                nameAmount -= surnames[surnameIdx].Length;
                break;
            }

            while (nameAmount > 0)
            {
                int nameIdx = r.Next(names.Length);
                sb.Append(names[nameIdx]);
                nameAmount--;
            }

            return sb.ToString();
        }
        #endregion


        /// <summary>
        /// 获得一串随机字符串【字符串包含大小写字母和数字】
        /// </summary>
        /// <param name="str_len">参数str_len指定获取的长度</param>
        public static string GetRandStrByLength(uint str_len)
        {
            System.Random r = new System.Random(GetRandomByCrypto());

            string str = null;
            str += "0123456789";
            str += "abcdefghijklmnopqrstuvwxyz";
            str += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            string s = null;

            for (int i = 0; i < str_len; i++)
            {
                s += str.Substring(r.Next(0, str.Length - 1), 1);
            }
            return s;
        }

        /// <summary>
        /// 利用安全加密算法的伪随机，比普通Random更复杂的随机
        /// </summary>
        /// <returns>返回一个随机后的整数，可做为随机种子</returns>
        public static int GetRandomByCrypto()
        {
            byte[] b = new byte[4];
            new System.Security.Cryptography.RNGCryptoServiceProvider().GetBytes(b);
            return System.BitConverter.ToInt32(b, 0);
        }



    }

}
