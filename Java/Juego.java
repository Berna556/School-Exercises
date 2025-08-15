package act_final;
import java.util.Scanner;
import java.util.Random;

public class Juego {
	static void construir(Jugador jugador, Mago mago)
	{
		Random rand = new Random();
		int numero_aleatorio = rand.nextInt(10);
		
		if (numero_aleatorio < 5) {
			System.out.println("No pudiste construir una casa, y el ogro te golpeo, perdiste 20 de poder");
			jugador.poder -= 20;
			comenzar(jugador, mago);
		}
		else {
			if (jugador.hadas < 10)
			{
				System.out.println("Pudiste construir una casa, rescataste 1 hada, y le quitaste 30 de poder al mago");
				jugador.hadas += 1;
				mago.poder = mago.poder - 30;
				comenzar(jugador, mago);
			}
			else {
				System.out.println("Pudiste construir una casa, rescataste 1 hada, y le quitaste 60 de poder al mago");
				jugador.hadas += 1;
				mago.poder = mago.poder - 60;
				comenzar(jugador, mago);
			}
		}
	}
	
	static void curarse(Jugador jugador, Mago mago)
	{
		System.out.println("Te has curado, obtuviste 10 de poder");
		jugador.poder += 10;
		comenzar(jugador, mago);
	}
	
	static void comenzar(Jugador jugador, Mago mago)
	{
		Scanner scanner = new Scanner(System.in);
		
		if (jugador.poder > 0)
		{
			if (mago.poder > 0)
			{
				System.out.println("Que deseas hacer? \n1. Construir casa \n2. Curarte\n");
				
				int decision = Integer.parseInt(scanner.nextLine());
				
				switch(decision)
				{
				case 1:
					construir(jugador, mago);
					break;
				case 2:
					curarse(jugador, mago);
					break;
				default:
					System.out.println("Valor invalido");
					break;
				}
			}
			else {
				System.out.println("El mago perdio toda su vida, ganaste el juego");
			}
		}
		else {
			System.out.println("Perdiste el juego");
		}
	}
	
	public static void main(String[] args) {
		Jugador jugador = new Jugador();
		Mago mago = new Mago();
		
		comenzar(jugador, mago);
	}
}
