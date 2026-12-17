namespace Clay
{
    public static class Banter
    {
        public static readonly string[] DigBoost =
        {
            "摸顺毛咯，六秒加速",
            "手轻点，我抖土给你",
            "摸舒服了，泥巴哗哗落",
            "六秒真短，加班真长",
            "手速挺快，鸡腿没见"
        };

        public static readonly string[] IdleLines =
        {
            "你不打字，我数鸡毛",
            "歇着呢，快派活吧",
            "键盘一响，鸡就有劲",
            "闲出鸡叫了，打字呀",
            "盯屏幕没用，敲两下"
        };

        public static readonly string[] WaitFireLines =
        {
            "窑搭好了，就差点火",
            "火呢，我这边凉透了",
            "土窑就位，火苗速来",
            "别光看，给个火啊",
            "等火等到鸡毛都干"
        };

        public static readonly string[] CoolDownLines =
        {
            "拿我降温，算你狠",
            "凉快可以，别薅毛",
            "鸡翅牌空调已启动",
            "鸡当空调，工资照扣",
            "降温找我，加薪免谈"
        };

        public static string Say(int type, int index)
        {
            string[] lines;

            switch (type)
            {
                case 0:
                    lines = DigBoost;
                    break;
                case 1:
                    lines = IdleLines;
                    break;
                case 2:
                    lines = WaitFireLines;
                    break;
                case 3:
                    lines = CoolDownLines;
                    break;
                default:
                    lines = IdleLines;
                    break;
            }

            int count = lines.Length;
            int pos = index % count;
            if (pos < 0)
            {
                pos += count;
            }

            return lines[pos];
        }
    }
}

