using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ShapeName
{
    public abstract class Shape
    {
        public const double Pi = 3.14;
        public string Color;

        public Shape(string Color)
        {
            this.Color = Color;
        }

        /// <summary>
        /// 计算面积
        /// </summary>
        /// <returns></returns>
        public abstract double CollectionsArea();
        /// <summary>
        /// 计算周长
        /// </summary>
        public abstract double CollectionsPerimeter();

        public virtual String GetInfo()
        {
            return $"类型: {GetType().Name}, 颜色: {Color}";
        }
    }
    public class Circle : Shape
    {
        // public string Color;
        // Radius是半径
        // 计算面积：π * r * r 
        public double Radius;

        public Circle(String Color, double Radius) : base(Color)
        {
            this.Radius = Radius;
        }
        /// <summary>
        /// 计算面积
        /// 计算面积：π * r * r
        /// </summary>
        /// <returns></returns>
        public override double CollectionsArea()
        {
            return Pi * Radius * Radius;
        }
        /// <summary>
        /// 计算周长
        /// 计算周长：2 * π * r
        /// </summary>
        /// <returns></returns>
        public override double CollectionsPerimeter()
        {
            return 2 * Pi * Radius;
        }

        public override String GetInfo()
        {
            string baseinfo = base.GetInfo();
            return $"{baseinfo}, 半径: {Radius}, 面积: {CollectionsArea()}, 周长: {CollectionsPerimeter()}";
        }
    }

    public class Rectangle : Shape
    {
        // public string Color;
        // Width是宽度，Height是高度
        // 计算面积：w * h
        // 计算周长：2 * (w + h)
        public double Width;
        public double Height;

        public Rectangle(String Color, double Width, double Height) : base(Color)
        {
            this.Width = Width;
            this.Height = Height;
        }

        /// <summary>
        /// 计算面积
        /// 计算面积: w * h
        /// </summary>
        /// <returns></returns>
        public override double CollectionsArea()
        {
            return Width * Height;
        }

        /// <summary>
        /// 计算周长
        /// 计算周长：2 * (w + h)
        /// </summary>
        /// <returns></returns>
        public override double CollectionsPerimeter()
        {
            return 2 * (Width + Height);
        }

        public override String GetInfo()
        {
            string baseinfo = base.GetInfo();
            return $"{baseinfo}, 宽度: {Width}, 高度: {Height}, 面积: {CollectionsArea()}, 周长: {CollectionsPerimeter()}";
        }
    }
    public class Square : Rectangle
    {

        public Square(String Color, double Side) : base(Color, Side, Side)
        {
        }

        public override String GetInfo()
        {
            return $"{base.GetInfo()}, 这是一个正方形";
        }
    }

    public class Oblong : Rectangle
    {
        public Oblong(String Color, double Width, double Height) : base(Color, Width, Height)
        {
            
            if (Height == Width) Debug.LogWarning("长方形的长和宽不能相等");
        }

        public override String GetInfo()
        {
            return $"{base.GetInfo()}, 这是一个长方形";
        }
    }

    public class Triangle : Shape
    {
        public double SideA;
        public double SideB;
        public double SideC;
        public bool isValidTriangle = false;

        public Triangle(string color, double sideA, double sideB, double sideC) : base(color)
        {
            // 验证三角形的边长是否有效
            if (!IsValidTriangle(sideA, sideB, sideC))
            {
                Debug.LogError("输入的边长不能构成一个三角形");
            }

            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        private bool IsValidTriangle(double a, double b, double c)
        {
            if (a + b > c && a + c > b && b + c > a)
            {
                isValidTriangle = true;
                return true;
            }
            else
            {
                return false;
            }
        }

        public override double CollectionsArea()
        {
            if (isValidTriangle == false)
            {
                Debug.LogError("无法计算面积，因为输入的边长不能构成一个三角形");
                return double.NaN;
            }
            double s = (SideA + SideB + SideC) / 2;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }

        /// <summary>
        /// 计算周长
        /// 计算周长：a + b + c
        /// </summary>
        /// <returns></returns>
        public override double CollectionsPerimeter()
        {
            if (isValidTriangle == false)
            {
                Debug.LogError("无法计算周长，因为输入的边长不能构成一个三角形");
                return double.NaN;
            }
            return SideA + SideB + SideC;
        }

        public override String GetInfo()
        {
            string baseinfo = base.GetInfo();
            return $"{baseinfo}, A边: {SideA}, B边: {SideB}, C边: {SideC}, 面积: {CollectionsArea()}, 周长: {CollectionsPerimeter()}";
        }

        public class isValid
        {
            public bool boolIsValid { get; private set; }
            double SideA;
            double SideB;
            double SideC;

            public isValid(double sideA, double sideB, double sideC)
            {
                boolIsValid = sideA + sideB > sideC && sideA + sideC > sideB && sideB + sideC > sideA;
                SideA = sideA;
                SideB = sideB;
                SideC = sideC;
            }
            public override string ToString()
            {
                return boolIsValid ? $"当三条边分别是: {SideA}, {SideB}, {SideC}时,这是一个有效的三角形" : $"当三条边分别是: {SideA}, {SideB}, {SideC}时,这是一个无效的三角形";
            }
        }
    }

    public class IsoscelesTriangle : Triangle
    {
        public IsoscelesTriangle(string color, double equalSide, double baseSide)
            : base(color, equalSide, equalSide, baseSide)
        {
            if (equalSide == baseSide)
            {
                Debug.LogWarning("当三条边都相等时，应使用等边三角形");
            }
        }

        public override String GetInfo()
        {
            return $"{base.GetInfo()}, 这是一个等腰三角形";
        }
    }

    public class EquilateralTriangle : Triangle
    {
        public EquilateralTriangle(string color, double equalSide)
            : base(color, equalSide, equalSide, equalSide)
        {
        }

        public override String GetInfo()
        {
            return $"{base.GetInfo()}, 这是一个等边三角形";
        }
    }
    public class OtherTriangle : Triangle, IGetinfo
{
    public OtherTriangle(string color, double SideA, double SideB, double SideC)
        : base(color, SideA, SideB, SideC)
    {
    }

    public override String GetInfo()
    {
        return $"{base.GetInfo()}, 这是一个三条边都不相等的三角形";
    }
}
}