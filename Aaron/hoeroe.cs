using System;
using System.Collections.Generic;
  public abstract class Heroe
        {
        private int puntosVida;
        public int PuntosVida
        {
        get {return puntosVida;}
        set {puntosVida = value < 0 ? 0 : value;}
        }
        public abstract void atacar();
        }
    public class Guerrero : Heroe
    {
    private int fuerza;
    public int Fuerza { get{return fuerza;} set{fuerza=value>0?value:0;} }
    public override void atacar()
    {
        Console.WriteLine($"El guerrero ataca con su espada usando {fuerza} de poder");
    }         
    }
public class Mago : Heroe
    {    public override void atacar()
    {
        Console.WriteLine("El mago lanza un hechizo");
    }         
    }
