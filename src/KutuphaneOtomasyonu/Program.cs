using System;
using System.Windows.Forms;
namespace KutuphaneOtomasyonu;
internal static class Program
{
 [STAThread] static void Main(){ ApplicationConfiguration.Initialize(); Application.Run(new AnaForm()); }
}