void numbers()
{
    int a = 124 % 2;
    int b = 24525 / 4;
    Console.WriteLine(a);
    Console.WriteLine(b);

    decimal min = decimal.MinValue;
    decimal max = decimal.MaxValue;
    Console.WriteLine($"The range of the decimal type is {min} to {max}");

    int maxInt = int.MaxValue;
    int minInt = int.MinValue;
    Console.WriteLine($"The range of the int type is {minInt} to {maxInt}");

    int what = maxInt + 3;
    Console.WriteLine($"A classical Overflow. {what}");

    uint myUnsignedInt = uint.MaxValue;
    uint anotherUnsignedInt = 0;
    Console.WriteLine($"HELLOOOOOO UNSIGNED!!!!! {myUnsignedInt + 3}");
    Console.WriteLine($"Flagrant arithmetic violation: {anotherUnsignedInt - 3}");

    Console.WriteLine($"Char: {sizeof(char)}, Byte: {sizeof(byte)}");
}

numbers();