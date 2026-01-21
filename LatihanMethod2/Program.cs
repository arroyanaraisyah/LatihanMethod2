// See https://aka.ms/new-console-template for more information


int jumlaItem, hrgaItem;
decimal diskon, totalBayar;

decimal hitungDiskon(int jumlaItem)
{
    if (jumlaItem == 5)
    return 50000;
    else if (jumlaItem == 10)
    return 75000;
    else
    return 0;
}

decimal hitungTotalBayar (int jumla_Item, int hrga_Item, decimal diskon)
{
    return jumlaItem * hrgaItem - diskon;
}

System.Console.WriteLine("masukkan jumlah item:");
jumlaItem = int.Parse(Console.ReadLine());

System.Console.WriteLine("masukkan harga item: Rp");
hrgaItem = int.Parse(Console.ReadLine());

diskon = hitungDiskon(jumlaItem);

totalBayar = hitungTotalBayar(jumlaItem, hrgaItem, diskon);
System.Console.WriteLine($"total bayar : Rp {totalBayar}");
