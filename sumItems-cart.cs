class SumItemsCart
{
    public int SumItems(int[] items)
    {
        int sum = 0;
        foreach (var item in items)
        {
            sum += item;
        }
        return sum;
    }
}