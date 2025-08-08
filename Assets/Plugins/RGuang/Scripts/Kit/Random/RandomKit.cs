using System;
using System.Collections.Generic;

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
        /// <summary>
        /// 单姓氏库
        /// </summary>
        public static readonly List<string> SingleSurname = new List<string>
        {
            "王", "李", "张", "刘", "陈", "杨", "赵", "黄", "周", "吴",
            "徐", "孙", "胡", "朱", "高", "林", "何", "郭", "马", "罗",
            "梁", "宋", "郑", "谢", "韩", "唐", "冯", "于", "董", "萧",
            "程", "曹", "袁", "邓", "许", "傅", "沈", "曾", "彭", "吕",

            "苏", "卢", "蒋", "蔡", "贾", "丁", "魏", "薛", "叶", "阎",
            "余", "潘", "杜", "戴", "夏", "钟", "田", "任", "姜", "范",
            "方", "石", "姚", "谭", "廖", "邹", "熊", "金", "陆", "郝",
            "孔", "白", "崔", "康", "毛", "邱", "秦", "江", "史", "顾",

            "侯", "邵", "孟", "龙", "万", "段", "雷", "钱", "汤", "尹",
            "黎", "易", "常", "武", "乔", "贺", "赖", "龚", "文", "韦",
            "童", "翁", "蓝", "庞", "兰", "施", "迟", "裘", "卫", "墨",
        };
        /// <summary>
        /// 复姓氏库 
        /// </summary>
        public static readonly List<string> CompoundSurname = new List<string>
        {
            "欧阳", "上官", "皇甫", "司徒", "宇文", "长孙", "诸葛", "司马", "夏侯", "尉迟",
            "公孙", "慕容", "独孤", "南宫", "轩辕", "令狐", "端木", "百里", "司空", "东方",
            "羊舌", "澹台", "公羊", "公冶", "宗政", "濮阳", "淳于", "单于", "太叔", "闻人",
        };

        /// <summary>
        ///常用男字库 
        /// </summary>
        public static readonly List<string> ManCharacters = new List<string>
        {
            "伟", "勇", "军", "杰", "涛", "明", "超", "强", "磊", "洋",
            "俊", "博", "文", "健", "建", "华", "志", "国", "子", "德",
            "民", "晨", "宇", "浩", "阳", "飞", "鹏", "斌", "龙", "林",
            "泽", "轩", "睿", "祺", "峰", "川", "凯", "波", "云", "羽",

            "昊", "傲", "天", "灵", "常", "成", "一", "铁", "新", "梓",
            "郎", "空", "英", "少", "邵", "兵", "武", "世", "士", "豪",
            "古", "甲", "烈", "壮", "威", "雄", "刚", "毅", "卿", "业",
            "义", "翔", "辉", "正", "白", "安", "虎", "剑", "儿", "敬",

            "霸", "忠", "公", "信", "诚", "乐", "晓", "孝", "智", "山",
            "海", "立", "法", "东", "和", "赞", "言", "礼", "力", "宏",
        };
        /// <summary>
        /// 常用女字库 
        /// </summary>
        public static List<string> LadyCharacters = new List<string>
        {
            "芳", "娜", "敏", "静", "丽", "艳", "娟", "英", "慧", "秀",
            "玲", "雪", "莹", "洁", "颖", "丹", "红", "雯", "佳", "玉",
            "婷", "欣", "悦", "璐", "瑶", "琳", "萍", "月", "美", "嫣",
            "琴", "惠", "雅", "真", "淑", "珍", "贤", "瑾", "岚", "霞",

            "倩", "宁", "菲", "薇", "兰", "晶", "蕾", "韵", "冰", "花",
            "妹", "宣", "妃", "燕", "彩", "梦", "妍", "媛", "婵", "珠",
            "蝶", "樱", "凤", "儿", "心", "芹", "言", "乐", "翠", "紫",
            "文", "安", "环", "盈", "灵", "蓉", "莺", "白", "菊", "银",
        };
        /// <summary>
        /// 随机一个带姓氏的中文名字
        /// </summary>
        /// <param name="NameCount">除姓氏外的名字字数【默认1个】</param>
        /// <param name="isLady">true随机女士名，false随机男士名，默认false</param>
        /// <returns></returns>
        public static string RandomNameWithSurname(int NameCount = 1, bool isLady = false)
        {
            string surname = GetRandomSurname(GetRandomByCrypto());
            string character = isLady ?
                                GetRandomCharacter(LadyCharacters, GetRandomByCrypto())
                              : GetRandomCharacter(ManCharacters, GetRandomByCrypto());
            return surname + character;
        }
        /// <summary>
        /// 获取随机姓氏（单姓或复姓）
        /// </summary>
        public static string GetRandomSurname(int randomSeed = 0)
        {
            randomSeed = randomSeed == 0 ? GetRandomByCrypto() : randomSeed;
            System.Random random = new System.Random(GetRandomByCrypto());

            // 70%概率使用单姓，30%概率使用复姓
            return random.Next(10) < 7 ? GetRandomSingleSurname(randomSeed) : GetRandomCompoundSurname(randomSeed);
        }
        /// <summary>
        /// 获取随机单姓
        /// </summary>
        public static string GetRandomSingleSurname(int randomSeed = 0) => GetRandomCharacter(SingleSurname, randomSeed);
        /// <summary>
        /// 获取随机复姓
        /// </summary>
        public static string GetRandomCompoundSurname(int randomSeed = 0) => GetRandomCharacter(CompoundSurname, randomSeed);
        /// <summary>
        /// 从指定字符列表中获取随机字符
        /// </summary>
        public static string GetRandomCharacter(List<string> characters, int randomSeed = 0)
        {
            if (characters == null || characters.Count == 0)
            {
                return string.Empty;
            }

            randomSeed = randomSeed == 0 ? GetRandomByCrypto() : randomSeed;
            System.Random random = new System.Random(randomSeed);

            int index = random.Next(0, characters.Count);
            return characters[index];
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
