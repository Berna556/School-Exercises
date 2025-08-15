/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package com.mycompany.reto_3;
import java.util.Scanner;

/**
 *
 * @author OMX 90699
 */
public class reto3 {
    public static String conversionBase(String numero, int acBase, int baseC) //Convierte de una base a otra
    {
        return Integer.toString(Integer.parseInt(numero, acBase), baseC);
    }
    
    public static void main(String[] args)
    {
        Scanner sc = new Scanner(System.in);
        
        System.out.println("** Programa de Conversiones **");
        System.out.println("a. Convertir de decimal a binario");
        System.out.println("b. Convertir de decimal a octal");
        System.out.println("c. Convertir de decimal a hexadecimal");
        System.out.println("d. Convertir de binario a decimal");
        System.out.println("e. Convertir de octal a decimal");
        System.out.println("f. Convertir de hexadecimal a decimal");
        System.out.println("Tipo de conversion?");
        String conversion = sc.nextLine();
        System.out.println("Numero a convertir?");
        String numero;
        int valor = 0;
        int resultado = 0;
        
        if (conversion.equals("f")) //Si es hexadecimal a decimal
        {
            numero = sc.nextLine();
            valor = new Scanner(numero).nextInt(16);
        }
        else
        {
            numero = sc.nextLine();
            resultado = Integer.parseInt(numero);
        }
        
        
        switch(conversion)
        {
            case "a": //Decimal a Binario
                System.out.println(Integer.toString(resultado, 2));
                break;
            case "b": //Decimal a Octal
                System.out.println(Integer.toString(resultado, 8));
                break;
            case "c": //Decimal a Hexadecimal
                System.out.println(Integer.toString(resultado, 16));
                break;
            case "d": //Binario a Decimal
                System.out.println(conversionBase(numero, 2, 10));
                break;
            case "e": //Octal a Decimal
                System.out.println(conversionBase(numero, 8, 2));
                break;
            case "f": //Hexadecimal a Decimal
                System.out.println(valor);
                break;
        }
    }
}
