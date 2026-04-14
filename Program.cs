// Versión 4: Clasificador Múltiple
Console.WriteLine("-------------------------------------------------------");
Console.WriteLine("++++++++++++++++++ 3D SERVICES S.A. +++++++++++++++++++");
Console.WriteLine("++++++++++ SISTEMA DE CÁLCULO DE MATERIALES V4+++++++++++");
Console.WriteLine("-------------------------------------------------------");

Console.Write("Ingrese el volumen de la pieza (ml): ");
double volumen = double.Parse(Console.ReadLine());
if (volumen > 500)
{
Console.WriteLine("Categoría: RECHAZADA. Excede la capacidad (500 ml).");
}
else if (volumen > 300)
{
Console.WriteLine("Categoría: PIEZA GRANDE. Tiempo de impresión estimado: Alto.");
}
else if (volumen > 100)
{
Console.WriteLine("Categoría: PIEZA MEDIANA. Tiempo de impresión estimado: Medio.");
}
else
{
Console.WriteLine("Categoría: PIEZA PEQUEÑA. Tiempo de impresión estimado: Bajo.");
}
if (volumen <= 500)
{
Console.Write("\nIngrese el costo de la resina por ml ($): ");
double costo_ml = double.Parse(Console.ReadLine());
double costo_total = volumen * costo_ml;
Console.WriteLine($"El costo total será: ${costo_total:F2}");
}