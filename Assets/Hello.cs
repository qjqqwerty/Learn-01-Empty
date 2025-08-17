using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ShapeName;

public class Hello : MonoBehaviour
{
    void Start()
    {
        #region 学习注释时的代码
        /*
        Debug.Log("Hello"); // 测试中文输入
        Debug.LogError("Hello");
        Debug.LogWarning("Hello");
        // Debug.LogWarning("Hello");
        */
        #endregion
        #region 字符串练习

        // string name = "\"小明\"";
        // int age = 18;
        // float hight;
        // hight = 179.4f;
        // float hight1 = 179.5f;
        // float hight2 = 179.6f;
        // bool key = true;
        // hight1 = Convert.ToInt32(hight1);
        // hight2 = Convert.ToInt32(hight2);
        // if (key)
        // {
        //     string info = $"我叫{name}，今年{age}，身高{(int)hight}。";
        //     Debug.Log(info); 
        // }
        // string info2 = $"我叫{name}，今年{age}，身高{hight2}。";

        // // Debug.Log(name); // 测试中文输入
        // // Debug.Log(age); 
        // Debug.Log(hight2); 
        // Debug.Log(info2); 
        #endregion
        #region 判断练习
        // string name_qqm = "秋秋咪";
        // int age_qqm = 18;
        // string info;
        // if (age_qqm >= 18)
        // {
        //     info = $"我叫{name_qqm}，今年{age_qqm}，什么都可以看。";
        // }
        // else if (age_qqm >= 16)
        // {
        //     info = $"我叫{name_qqm}，今年{age_qqm}，大多可以看。";
        // }
        // else
        // {
        //     info = $"我叫{name_qqm}，今年{age_qqm}，什么都不能看。";
        // }
        // Debug.Log(info);
        // string name_mm = "喵喵喵";
        // int age_mm = 11;
        // string info1;
        // if (age_mm >= 18)
        // {
        //     info1 = $"我叫{name_mm}，今年{age_mm}，什么都可以看。";
        // }
        // else if (age_mm >= 16)
        // {
        //     info1 = $"我叫{name_mm}，今年{age_mm}，大多可以看。";
        // }
        // else
        // {
        //     info1 = $"我叫{name_mm}，今年{age_mm}，什么都不能看。";
        // }
        // Debug.Log(info1);
        #endregion
        #region 练习枚举和switch
        // Weekday day = Weekday.Thursday;
        // Debug.Log(day);

        // switch (day)
        // {
        //     case Weekday.Monday:
        //         Debug.Log("今天是周一");
        //         break;
        //     case Weekday.Tuesday:
        //         Debug.Log("今天是周二");
        //         break;
        //     case Weekday.Wednesday:
        //         Debug.Log("今天是周三");
        //         break;
        //     case Weekday.Thursday:
        //         Debug.Log("今天是周四");
        //         break;
        //     case Weekday.Friday:
        //         Debug.Log("今天是周五");
        //         break;
        //     case Weekday.Saturday:
        //         Debug.Log("今天是周六");
        //         break;
        //     case Weekday.Sunday:
        //         Debug.Log("今天是周日");
        //         break;
        //     default:
        //         Debug.LogWarning("星期状态错误");
        //         break;
        // }
        #endregion
        #region 循环
        /*
        int Salary = 0;
        int bonusAmount = 0;
        int totalIncome = 0;
        for (int i = 1; i <= 200; i++)
        {
            Salary = (i * 30);
            // Debug.Log($"取余{i % 7}");
            // Debug.Log($"判断{(i % 7) == 0}");

            if ((i % 7) == 0)
            {
                bonusAmount += i / 7 * 50;
                // Debug.Log($"奖金发生变化{bonusAmount}");
            }
            totalIncome = Salary + bonusAmount;
            // Debug.Log($"{i}日：收入{totalIncome}");    
        }
        Debug.Log($"1到200天的总收入{totalIncome}");

        int day = 201;
        Salary = 0;
        bonusAmount = 0;
        totalIncome = 0;
        while (day <= 300)
        {
            Salary += 30;
            if ((day % 7) == 0)
            {
                bonusAmount += day / 7 * 50;
                // Debug.Log($"奖金发生变化{bonusAmount}");
            }
            totalIncome = Salary + bonusAmount;
            // Debug.Log($"{day}日：收入{totalIncome}");
            day++;
        }
        Debug.Log($"201到300天的总收入{totalIncome}");
        */
        #endregion
        #region 函数
        /*
        int totalIncome = 0;
        int currentDate = 1;
        int Date = 1;
        int targetDate = 200;
        Debug.Log($"连续工作时长：{currentDate}");
        totalIncome = Incomefun(ref currentDate, targetDate, out int basicSalary, out int bonusAmount);
        Debug.Log($"工作从{Date}日到{currentDate}日的工资：{basicSalary}");
        Debug.Log($"工作从{Date}日到{currentDate}日的收入：{bonusAmount}");
        Debug.Log($"工作从{Date}日到{currentDate}日的总收入：{totalIncome}");
        Debug.Log($"连续工作时长：{currentDate}");
        Date = currentDate;
        targetDate = 300;
        totalIncome = Incomefun(ref currentDate, targetDate, out basicSalary, out bonusAmount);
        Debug.Log($"工作从{Date}日到{targetDate}日的工资：{basicSalary}");
        Debug.Log($"工作从{Date}日到{targetDate}日的收入：{bonusAmount}");
        Debug.Log($"工作从{Date}日到{targetDate}日的总收入：{totalIncome}");
        Debug.Log($"连续工作时长：{currentDate}");
        targetDate = 730;
        currentDate = 366;
        Date = currentDate;
        totalIncome = Incomefun(ref currentDate, targetDate, out basicSalary, out bonusAmount);
        Debug.Log($"工作从{Date}日到{targetDate}日的工资：{basicSalary}");
        Debug.Log($"工作从{Date}日到{targetDate}日的收入：{bonusAmount}");
        Debug.Log($"工作从{Date}日到{targetDate}日的总收入：{totalIncome}");
        Debug.Log($"连续工作时长：{currentDate}");
        */
        #endregion
        #region 练习结构体
        // HumanStruct qqm = new HumanStruct("秋秋咪", 18, 179);
        // qqm.check();
        // HumanStruct mmm = new HumanStruct("喵喵喵", 11, 164.5f);
        // mmm.check();

        #endregion
        #region 练习类
        // HumanClass qqm = new("秋秋咪", 18, "枣馒头", 179);
        // qqm.move();
        // qqm.check();
        // qqm.describeEatingHabits();
        // HumanClass mmm = new("喵喵喵", 11, "棒棒糖", 164.5f);
        // mmm.check();
        // mmm.describeEatingHabits();

        // DogClass zeze = new("啧啧", 3, "大骨头");
        // zeze.describeEatingHabits();
        // zeze.move();

        #endregion
        #region 练习里氏转换，类中类， Object类， 命名空间， 复习枚举和switch
        // Square rect_1 = new("绿色", 5);
        // // ToGetInfo(rect_1);
        // Oblong rect_2 = new("黄色", 5, 6);
        // // ToGetInfo(rect_2);
        // ToGetArea(rect_2);
        // OtherTriangle.isValid rect_3_0 = new(3, 4, 5);
        // Debug.Log(rect_3_0);
        // OtherTriangle rect_3 = new("red", 3, 4, 5);
        // ToGetInfo(rect_3);
        // IsoscelesTriangle rect_4 = new("蓝色", 6, 3);
        // ToGetInfo(rect_4);
        // EquilateralTriangle rect_5 = new("白色", 5);
        // ToGetInfo(rect_5);
        #endregion
        #region 练习接口
        // DogClass zeze = new("啧啧", 3, "大骨头");
        // OtherTriangle rect_3 = new("red", 3, 4, 5);
        // UseInterfaceGetInfo(zeze);
        // UseInterfaceGetInfo(rect_3);
        #endregion
        #region 练习属性
        Student student = new("秋秋咪", 18, 99, 79);
 
        Debug.Log(student);
        student.ChangeStudent("喵喵喵", 88, 77, 66);
        Debug.Log(student);
        #endregion
    }
    #region 其他函数
    /// <summary>
    /// 工资计算函数
    /// </summary>
    /// <param name="currentDate">初始日期</param>
    /// <param name="targetDate">目标日期</param>
    /// <param name="Salary">工资</param>
    /// <param name="bonusAmount">奖金</param>
    /// <param name="SalaryDiff">单日工资</param>
    /// <returns>总收入</returns>
    int Incomefun(ref int currentDate, int targetDate, out int Salary, out int bonusAmount, int SalaryDiff = 30)
    {
        Salary = 0;
        bonusAmount = 0;
        int totalIncome = 0;
        for (int i = currentDate; i <= targetDate; i++)
        {
            Salary += SalaryDiff;
            // Debug.Log($"取余{i % 7}");
            // Debug.Log($"判断{(i % 7) == 0}");
            if ((i % 7) == 0)
            {
                bonusAmount += i / 7 * 50;
                // Debug.Log($"奖金发生变化{bonusAmount}");
            }
            totalIncome = Salary + bonusAmount;
            currentDate++;
        }
        return totalIncome;
    }
    public void ToGetInfo(Shape shape)
    {
        Debug.Log(shape.GetInfo());
    }
    public void ToGetArea(Shape shape)
    {
        switch (shape)
        {
            case Circle circle:
                Debug.Log($"这是一个圆形，");
                break;
            case Square square:
                Debug.Log($"这是一个正方形，");
                break;
            case Oblong oblong:
                Debug.Log($"这是一个长方形，");
                break;
            case OtherTriangle otherTriangle:
                Debug.Log($"这是一个一般三角形，");
                break;
            case IsoscelesTriangle isoscelesTriangle:
                Debug.Log($"这是一个等腰三角形，");
                break;
            case EquilateralTriangle equilateralTriangle:
                Debug.Log($"这是一个等边三角形，");
                break;
            default:
                Debug.LogWarning("未知的形状类型！");
                break;
        }
        Debug.Log($"面积是: {shape.CollectionsArea()}");
    }

    public void UseInterfaceGetInfo(IGetinfo i)
    {
        Debug.Log(i.GetInfo());
    }
    #endregion
}
