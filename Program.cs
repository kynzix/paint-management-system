using PaintManagementSystem.Enums;
using PaintManagementSystem.Models;

PaintType paintType = PaintType.Basic;

Console.WriteLine((int)paintType);

Paint paint = new Paint(paintType);

Paint paint2 = new Paint(PaintType.LowSheen);

paint.SetPrice(100);
