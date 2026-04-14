//Versión 5: Sistema Avanzado con Resinas Especiales
Console.WriteLine("-------------------------------------------------------");
Console.WriteLine("++++++++++++++++++ 3D SERVICES S.A. +++++++++++++++++++");
Console.WriteLine("++++++++++ SISTEMA DE CÁLCULO DE MATERIALES V5 +++++++++");
Console.WriteLine("-------------------------------------------------------");

Console.Write("Ingrese el volumen de la pieza (ml): ");
double volumen = double.Parse(Console.ReadLine());
// Condición Principal
if (volumen <= 500)
{
Console.Write("Ingrese el costo base de la resina por ml ($): ");
double costo_ml = double.Parse(Console.ReadLine());
double costo_base = volumen * costo_ml;
Console.WriteLine("\nTipos de Resina disponibles:");
Console.WriteLine("1. Estándar (Sin recargo)");
Console.WriteLine("2. Premium (Alta resistencia, +25% de recargo)");
Console.Write("Seleccione el tipo de resina (1 o 2): ");
int tipo_resina = int.Parse(Console.ReadLine());
double costo_final = 0;
// Condición Anidada (Dentro del bloque válido)
if (tipo_resina == 2)
{
costo_final = costo_base * 1.25;
Console.WriteLine("\n-> Resina Premium seleccionada. Se aplicó recargo.");
}
else
{
costo_final = costo_base;
Console.WriteLine("\n-> Resina Estándar seleccionada.");
}
Console.WriteLine("Estado: ¡Aprobado para impresión!");
Console.WriteLine($"El costo total final será: ${costo_final:F2}");
}
else
{
Console.WriteLine("¡Error! La pieza excede la capacidad máxima de la impresora (500 ml).");
}