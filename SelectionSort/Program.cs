Console.WriteLine("inserisci la grandezza dell'array");
int c=int.Parse(Console.ReadLine());
Random rnd = new Random();

int[] v = new int[c];
for(int k = 0; k < v.Length; k++)
{
    v[k] = rnd.Next(0,255);
}
int min, minP;
for(int i=0; i<v.Length-1; i++)
{
    min=v[i];
    minP = i;
    for(int j=i+1; j<v.Length; j++)
    {
        if (v[j] < min)
        {
            min = v[j];
            minP = j;
        }
    }
    v[minP] = v[i];
    v[i] = min;
}
for(int l=0; l<v.Length; l++)
{
    Console.WriteLine(v[l]);
}

