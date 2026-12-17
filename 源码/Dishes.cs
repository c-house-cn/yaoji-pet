namespace Clay
{
    public static class Dishes
    {
        public static string Name(int flavor, int grade)
        {
            switch (flavor * 4 + grade)
            {
                case 0: return "背锅盐焗鸡";
                case 1: return "摸鱼盐焗鸡";
                case 2: return "加薪盐焗鸡";
                case 3: return "期权盐焗鸡";
                case 4: return "内卷蜜汁鸡";
                case 5: return "打卡蜜汁鸡";
                case 6: return "画饼蜜汁鸡";
                case 7: return "年终蜜汁鸡";
                case 8: return "甩锅麻辣鸡";
                case 9: return "加班麻辣鸡";
                case 10: return "绩效麻辣鸡";
                case 11: return "上市麻辣鸡";
                default: return "未知窑鸡";
            }
        }

        public static string Line(int flavor, int grade)
        {
            switch (flavor * 4 + grade)
            {
                case 0: return "这锅我背但我不吃";
                case 1: return "带薪摸鱼小心被炒鸡";
                case 2: return "加薪可以但鸡腿得加钱";
                case 3: return "期权画得香离职全泡汤";
                case 4: return "卷到焦黑也没人加鸡腿";
                case 5: return "打卡下班鸡腿刚好卖完";
                case 6: return "饼画得圆鸡腿却很小";
                case 7: return "年终奖传说只在群公告";
                case 8: return "锅甩得飞快焦香没人爱";
                case 9: return "加班配鸡腿越吃越心酸";
                case 10: return "绩效一上桌鸡腿就缩水";
                case 11: return "敲钟那天鸡翅都变传说";
                default: return "鸡老板正在赶来的路上";
            }
        }
    }
}
