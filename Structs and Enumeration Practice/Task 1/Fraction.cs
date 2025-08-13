using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Задание 1
// Создайте структуру «Дробь»
// Она должна иметь поля для хранения числителя и знаменателя

// Реализуйте следующую функциональность:
// ■ Сложение дробей
// ■ Вычитание дробей
// ■ Умножение дробей
// ■ Деление дробей

namespace Structs_and_Enumeration_Practice.Task_1
{
    internal struct Fraction (int numerator, int denominator)
    {
        int Numerator { get; set; } = numerator;
        int Denominator { get; set; } = denominator;

        public static Fraction operator+(Fraction left, Fraction right)
        {
            int newNumerator = (left.Numerator * right.Denominator) + (left.Denominator + right.Numerator);
            int newDenominator = left.Denominator * right.Denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        public static Fraction operator -(Fraction left, Fraction right)
        {
            int newNumerator = (left.Numerator * right.Denominator) - (left.Denominator + right.Numerator);
            int newDenominator = left.Denominator * right.Denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        public static Fraction operator *(Fraction left, Fraction right) => new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

        public static Fraction operator /(Fraction left, Fraction right) => new(left.Numerator * right.Denominator, left.Denominator * right.Numerator);
    }
}
