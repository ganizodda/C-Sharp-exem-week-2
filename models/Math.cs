using System.IO.Compression;

public class Math
{
    public  double Abs(double velue)
    {
        if( velue < 0)
        {
            return velue * -velue;
        }
        else
        {
            return velue;
        }
    }
    public  float Abs(float velue)
    {
        if( velue < 0)
        {
            return velue * -velue;
        }
        else
        {
            return velue;
        }
    }
    public int Abs(int velue)
    {
        if( velue < 0)
        {
            return velue * -velue;
        }
        else
        {
            return velue;
        }
    }
    public int Max(int val1, int val2)
    {
        if (val1 > val2)
        {
            return val1;
        }
        else
        {
            return val2;
        }
    }
    public int Min(int val1, int val2)
    {
        if(val1 < val2)
        {
            return val1;
        }
        else
        {
            return val2;
        }
    }
}


