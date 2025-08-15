/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package com.mycompany.reto5;
import java.util.Scanner;
import java.util.Arrays;

/**
 *
 * @author OMX 90699
 */
public class reto5 {
    public static void main(String[] args)
    {
        Scanner sc = new Scanner(System.in);
        String palabra = "";
        char[] palabra_por_adivinar = new char[2];
        
        boolean gano = false;
        boolean letra_correcta = false;
        
        System.out.println("Nivel de dificultad:");
        System.out.println("1: Facil");
        System.out.println("2: Intermedio");
        System.out.println("3: Avanzado");
        String dificultad = sc.nextLine();
        
        char[] palabra_dividida = new char[2];
        
        switch(dificultad)
        {
            case "1":
                palabra = "base";
                palabra_por_adivinar = new char[4];
                palabra_dividida = new char[palabra.length()];
                break;
            case "2":
                palabra = "capitulo";
                palabra_por_adivinar = new char[8];
                palabra_dividida = new char[palabra.length()];
                break;
            case "3":
                palabra = "genealogicas";
                palabra_por_adivinar = new char[12];
                palabra_dividida = new char[palabra.length()];
                break;
            case "0":
                System.exit(0);
            default:
                palabra = "base";
                break;
        }
        
        for (int i = 0; i < palabra.length(); i++)
        {
            try
            {
                palabra_por_adivinar[i] = '*';
                palabra_dividida[i] = palabra.charAt(i);
                System.out.print(palabra_por_adivinar[i]);
            }
            
            catch (ArrayIndexOutOfBoundsException e)
            {
                System.out.println(e);
                System.out.println("Difficultad no existente");
                System.exit(0);
            }
        }
        
        while(gano == false)
        {   
            System.out.println("\n");

            System.out.println("Introduce la letra: ");
            String letra = sc.nextLine();
            
            letra_correcta = false;
            
            for (int i = 0; i < palabra.length(); i++)
            {
                if (letra.charAt(0) == palabra_dividida[i])
                {
                    palabra_por_adivinar[i] = letra.charAt(0);
                    letra_correcta = true;
                }
                
                if (letra.charAt(0) == '0')
                {
                    System.exit(0);
                }
                
                System.out.print(palabra_por_adivinar[i]);
            }
            
            if (letra_correcta == false)
            {
                System.out.println("\nIntentalo de nuevo!");
            }
            
            if (Arrays.equals(palabra_por_adivinar, palabra_dividida))
            {
                gano = true;
            }
        }
        
    }
}
