using System;
using System.Threading.Channels;

public interface INotificacion 
{
    void Enviar(string mensaje);

}
public class NotificacionEmail : INotificacion 
{

    public void Enviar(string mensaje) 
    {
        Console.WriteLine($"Enviando Email : {mensaje}");
    }
}

    public class NotificacionSMS : INotificacion
{
    public void Enviar(string mensaje)
    {
        Console.WriteLine($"Enviando SMS : {mensaje}");
    }

}

 public static class NotificacionFactory
 {
    public static INotificacion Crear(string tipo) 
    {
        switch (tipo.ToLower()) 
        {
            case "email": return new NotificacionEmail();
            case "sms": return new NotificacionSMS();
            default: throw new ArgumentException("Tipo no soportado");
        }
    }
 }

class Program 
{
    static void Main(string[] args) 
    {
        Console.WriteLine("Ingrese tipo de notificacion (emain / sms) : ");
        string tipo = Console.ReadLine();
        INotificacion notificacion = NotificacionFactory.Crear(tipo);
        notificacion.Enviar("Su mensaje ha sido enviado");     
    }



}