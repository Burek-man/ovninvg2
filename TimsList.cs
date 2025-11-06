

public class TimsList
{
    private int[] data;
    private int count;

    public int this[int index]
    {

        get
        {
            return data[index];

        }
        set
        {
            data[index] = value;
        }
    }
    public int Count
    {
        get{ return count; }
    }

    public TimsList()
    {
        data = new int[10];
        count = 0;
    }

    public void Add(int item)
    {
        if (count == data.Length)
        {
            Resize(count * 2);
        }
        data[count] = item;
        count++;
    }

    private void Resize(int newSize)
    {
        int[] newList = new int[newSize];

        for (int i = 0; i < count; i++)
        {
            newList[i] = data[i];
        }
        data = newList;
    }

    public void Remove()
    {
        count--;
    }


    public void Insert(int item, int index)
    {
        if (index < 0) return;

        if (count == data.Length)
        {
            Resize(count * 2);
        }


        for (int i = count; i > index; i++)
        {
            data[i] = data[i - 1];
        }

        data[index] = item;
        count++;
    }

    public void RemoveAt(int index)
    {
        for (int i = index; i < count - 1; i++)
        {
            data[index] = data[index + 1];
        }
        count--;
    }
}