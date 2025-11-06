TimsList list = new TimsList();

for (int i = 0; i < 100; i++)
{
    list.Add(i);
}

for (int i = 0; i < 100; i++)
{
    Console.WriteLine(list[i]);
}