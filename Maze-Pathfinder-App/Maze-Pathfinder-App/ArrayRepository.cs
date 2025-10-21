public static class ArrayRepository
{
    public static T[][] CreateTwoDimArray<T>(int rows, int columns)
    {
        T[][] array = new T[rows][];
        for (int i = 0; i < rows; i++)
        {
            array[i] = new T[columns];
        }
        return array;
    }
}