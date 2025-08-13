using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Задание 2
// Создайте структуру «Комплексное число»
// Определите внутри неё необходимые поля и методы

// Реализуйте следующую функциональность:
// ■ Сложение комплексных чисел
// ■ Вычитание комплексных чисел
// ■ Умножение комплексных чисел
// ■ Деление комплексных чисел

namespace Structs_and_Enumeration_Practice.Task_2
{
    internal class ComplexNumber(double real, double imaginary)
    {
        public double Real { get; } = real;
        public double Imaginary { get; } = imaginary;


        public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right) => new(left.Real + right.Real, left.Imaginary + right.Imaginary);
        public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right) => new(left.Real - right.Real, left.Imaginary - right.Imaginary);
        public static ComplexNumber operator *(ComplexNumber left, ComplexNumber right) => 
            new(left.Real * right.Real - left.Imaginary * right.Imaginary,
                left.Real * right.Imaginary + left.Imaginary * right.Real);

        public static ComplexNumber operator /(ComplexNumber left, ComplexNumber right)
        {
            double denominator = right.Real * right.Real + right.Imaginary * right.Imaginary;
            if (denominator == 0)
                throw new DivideByZeroException("Division into zero integrated number");

            return new ComplexNumber(
                (left.Real * right.Real + left.Imaginary * right.Imaginary) / denominator,
                (left.Imaginary * right.Real - left.Real * right.Imaginary) / denominator
                );
        }

        public override string ToString() =>
            $"{Real} {(Imaginary >= 0 ? "+" : "-")} {Math.Abs(Imaginary)}i";
    }
}
