using UnityEngine;

public abstract class Animal
{
    public string name;
    public int age;
    public string favoriteFood;
    public Animal(string name, int age, string favoriteFood)
    {
        ///<summary>
        /// 姓名
        ///</summary>
        this.name = name;
        ///<summary>
        /// 年龄
        ///</summary>
        this.age = age;
        ///<summary>
        /// 喜欢的食物
        ///</summary>
        this.favoriteFood = favoriteFood;
    }

    public abstract void describeEatingHabits();

    public virtual void Describe()
    {
        string info;
        info = $"我叫{name}，";
        Debug.Log(info);
    }
    
    public void move()
    {
        string info;
        info = $"父类的——动物的主要特征是会动";
        Debug.Log(info);
    }
}
class HumanClass : Animal
{
    public float hight;
    public HumanClass(string name, int age, string favoriteFood, float hight) : base(name, age, favoriteFood)
    {
        ///<summary>
        /// 姓名
        ///</summary>
        this.name = name;
        ///<summary>
        /// 年龄
        ///</summary>
        this.age = age;
        ///<summary>
        /// 身高
        ///</summary>
        this.hight = hight;
    }

    public override void describeEatingHabits()
    {
        string info;
        info = $"推荐的菜品是: {favoriteFood}。";
        Debug.Log(info);
    }


    public void check()
    {
        base.Describe();
        string info;
        if (age >= 18)
        {
            info = $"身高{hight}，今年{age}，什么都可以看。";
        }
        else if (age >= 16)
        {
            info = $"身高{hight}，今年{age}，大多可以看。";
        }
        else
        {
            info = $"身高{hight}，今年{age}，什么都不能看。";
        }
        Debug.Log(info);
    }
}
class DogClass : Animal
{
    public DogClass(string name, int age, string favoriteFood) : base(name, age, favoriteFood)
    {
        ///<summary>
        /// 姓名
        ///</summary>
        this.name = name;
        ///<summary>
        /// 年龄
        ///</summary>
        this.age = age;
    }

    public override void describeEatingHabits()
    {
        base.Describe();
        string info;
        info = $"喜欢的食物是: {favoriteFood}。";
        Debug.Log(info);
    }

    public void move(string w)
    {
        Debug.Log("进入子类");
        base.move();
        string info;
        info = $"子类的——动物的主要特征是会动";
        Debug.Log(info);
    }
}
struct HumanStruct
{
    public string Name;
    public int Age;
    public float Hight;
    public HumanStruct(string name, int age, float hight)
    {
        ///<summary>
        /// 姓名
        ///</summary>
        Name = name;
        ///<summary>
        /// 年龄
        ///</summary>
        Age = age;
        ///<summary>
        /// 身高
        ///</summary>
        Hight = hight;
    }

    public void check()
    {
        string info;
        if (Age >= 18)
        {
            info = $"我叫{Name}，身高{Hight}，今年{Age}，什么都可以看。";
        }
        else if (Age >= 16)
        {
            info = $"我叫{Name}，身高{Hight}，今年{Age}，大多可以看。";
        }
        else
        {
            info = $"我叫{Name}，身高{Hight}，今年{Age}，什么都不能看。";
        }
        Debug.Log(info);
    }
}
enum Weekday
{
    ///<summary>
    /// 周一
    ///</summary>
    Monday,
    ///<summary>
    /// 周二
    ///</summary>
    Tuesday,
    ///<summary>
    /// 周三
    ///</summary>
    Wednesday,
    ///<summary>
    /// 周四
    ///</summary>
    Thursday,
    ///<summary>
    /// 周五
    ///</summary>
    Friday,
    ///<summary>
    /// 周六
    ///</summary>
    Saturday,
    ///<summary>
    /// 周ri
    ///</summary>
    Sunday
}

namespace ShapeName
{
    enum ShapeType
    {
        Circle,
        Square,
        Oblong,
        OtherTriangle,
        IsoscelesTriangle,
        EquilateralTriangle
    }
    }


