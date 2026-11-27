//Q1
int pages = 464;
if (pages > 300)
{
    Console.WriteLine("Long Book");
}
else
{
    Console.WriteLine("Short Book");
}

//===================================================================
//===================================================================

//Q2
bool isAvailable = true;
if(pages > 300 && isAvailable == true)
{
    Console.WriteLine("You can borrow this book");
}

//===================================================================
//===================================================================

//Q3
string title = "Refactoring";
switch (title)
{
    case "Clean Code": Console.WriteLine("Great Choice");
        break;
    case "Refactoring":
        Console.WriteLine("Nice Pick");
        break;
    default: Console.WriteLine("Never heard of it");
        break;
}

//===================================================================
//===================================================================

//Q4
string sizeLabel = pages>300 ?  sizeLabel= "Long book" : sizeLabel = "shoet book";
Console.WriteLine(sizeLabel);

//===================================================================
//===================================================================

//Q5
string[] books = {"Clean Code", "The Pragmatic Programmer", "Refactoring"};
for (int i = 0; i < 3; i++)
{
    Console.WriteLine(i+1 + ". " + books[i]);
}

//===================================================================
//===================================================================

//Q6
int x = 0;
while (x < 3)
{
    Console.WriteLine(books[x]);
    x++;
}

//===================================================================
//===================================================================

//Q7
int y = 0;
do 
{
    Console.WriteLine("Checking book...");
    y++;
}
while (y < 3);

//===================================================================
//===================================================================

//Q8
foreach (string book in books)
{
    Console.WriteLine(book);
}

//===================================================================
//===================================================================

//Q9
for (int i = 0; i < 3; i++)
{
    if (books[i] == "Refactoring")
    {
        break;
    }
    Console.WriteLine(books[i]);

}

//===================================================================
//===================================================================

//Q10
for (int i = 0; i < 3; i++)
{
    if (books[i] == "The Pragmatic Programmer")
    {
        continue;
    }
    Console.WriteLine(books[i]);

}

//===================================================================
//===================================================================

//Q11
void PrintFirstBook ()
{
    if (books != null)
    {
        Console.WriteLine(books[0]);
    }
    else
    {
        return;
    }
}

PrintFirstBook();