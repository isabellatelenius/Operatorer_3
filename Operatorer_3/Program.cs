// ==============================
// OPERATORS
// ==============================

// Operators (operatorer) är specialtecken i C# som används
// för att utföra en operation på en eller flera operander.


// ==============================
// ARITHMETIC OPERATORS
// ==============================

// Aritmetiska operatorer används för vanliga räkneoperationer.

Console.WriteLine("Aritmetiska operationer:");

Console.WriteLine(5 + 3); // Addition
Console.WriteLine(5 - 3); // Subtraktion
Console.WriteLine(5 * 3); // Multiplikation
Console.WriteLine(5 / 3); // Division
Console.WriteLine(5 % 3); // Modulus - resten efter division


// ==============================
// INTEGER AND FLOATING-POINT DIVISION
// ==============================

// Delar man två heltal får man heltalsdivision.
// Decimaldelen tas då bort.
//
// Med modulus (%) kan man få fram resten.

Console.WriteLine("\nDivision med heltal och flyttal:");

Console.WriteLine(9 / 4);
Console.WriteLine(9 % 4);     // Modulus (remainder / rest)
Console.WriteLine(9 / 4.0);
Console.WriteLine(9.0 / 4);
Console.WriteLine(9.0 / 4.0);


// ==============================
// ASSIGNMENT OPERATOR
// ==============================

// Assignment operator (tilldelningsoperator)
// används för att tilldela ett värde till en variabel.

int myInt = 5;


// ==============================
// COMPARISON OPERATORS
// ==============================

// Comparison operators (jämförelseoperatorer)
// används för att jämföra två värden.
//
// Resultatet blir alltid true eller false.

Console.WriteLine("\nJämförelseoperatorer:");

Console.WriteLine(myInt == 5); // Lika med
Console.WriteLine(myInt != 5); // Inte lika med
Console.WriteLine(myInt > 5);  // Större än
Console.WriteLine(myInt < 5);  // Mindre än
Console.WriteLine(myInt >= 5); // Större än eller lika med
Console.WriteLine(myInt <= 5); // Mindre än eller lika med


// ==============================
// LOGICAL OPERATORS
// ==============================

// Logiska operatorer används för att kombinera
// eller ändra boolska uttryck.

Console.WriteLine("\nLogiska operatorer:");


// NOT
// ! vänder på ett bool-värde.

Console.WriteLine("\nNOT: !");

Console.WriteLine(!true);
Console.WriteLine(!false);


// AND
// && blir true endast om båda uttrycken är true.

Console.WriteLine("\nAND: &&");

Console.WriteLine(false && false);
Console.WriteLine(false && true);
Console.WriteLine(true && false);
Console.WriteLine(true && true);


// OR
// || blir true om minst ett av uttrycken är true.

Console.WriteLine("\nOR: ||");

Console.WriteLine(false || false);
Console.WriteLine(false || true);
Console.WriteLine(true || false);
Console.WriteLine(true || true);


// ==============================
// COMBINING OPERATORS
// ==============================

// Flera operatorer kan kombineras till längre uttryck.

Console.WriteLine("\nFlera operatorer kan kombineras till längre uttryck:");

Console.WriteLine((myInt > 2) && (myInt < 7));
Console.WriteLine((5 > 2) && (10 < 7));
Console.WriteLine(5 > 2 || 10 < 7);
Console.WriteLine((1 != 0) && true);
Console.WriteLine(1 + 2 * 3);
Console.WriteLine((1 + 2) * 3);


// ==============================
// COMPOUND ASSIGNMENT OPERATORS
// ==============================

// Dessa operatorer är kortare sätt att ändra
// värdet i en befintlig variabel.
//
// +=
// -=
// *=
// /=
// %=
// ++
// --

Console.WriteLine("\n+=, -=, *=, /=, %=, ++, --");

int x = 10;

Console.WriteLine(x);

x = x + 5;
Console.WriteLine(x);

x += 5;
Console.WriteLine(x);

x += 1;
Console.WriteLine(x);

x++;
Console.WriteLine(x);

x *= 3;
Console.WriteLine(x);

x--;
Console.WriteLine(x);

x -= 60;
Console.WriteLine(x);


// Samma operationer skrivna på två olika sätt:
//
// x += y  <=>  x = x + y;
// x -= y  <=>  x = x - y;
// x *= y  <=>  x = x * y;
// x /= y  <=>  x = x / y;
// x %= y  <=>  x = x % y;
// x++     <=>  x = x + 1;
// x--     <=>  x = x - 1;


// ==============================
// PRACTICAL EXAMPLE
// ==============================

// Exempel på hur logiska operatorer kan användas
// i if-satser.

// bool hasPassport = true;
// bool hasDriverLicense = false;
// bool isSober = true;

// if (hasDriverLicense && isSober)
// {
//     Console.WriteLine("You are allowed to drive!");
// }

// if (hasDriverLicense || hasPassport)
// {
//     Console.WriteLine("You are allowed to open a bank account!");
// }