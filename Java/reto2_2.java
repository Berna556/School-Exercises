/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package com.mycompany.reto2_2;
import java.util.Scanner;

/**
 *
 * @author OMX 90699
 */
public class reto2_2 {
    public static void boleto()
    {
        Scanner sc = new Scanner(System.in); //Se crea un Scanner para poder ingresar valores
        
        System.out.println("Tipo de boleto? ");
        String tipo_boleto = sc.nextLine(); //Donde se guarda el tipo de boleto
        System.out.println("El boleto cuesta? ");
        String costo = sc.nextLine();
        int costo_i = Integer.parseInt(costo); //Se convierte de un string a un int
        
        switch(tipo_boleto) //Posibilades de tipo de boleto
        {
            case "A":
                System.out.println("Adulto" + " $" + costo_i);
                break;
            case "N":
                System.out.println("Niño" + " $" + costo_i);
                break;
            case "I":
                System.out.println("INAPAM" + " $" + costo_i);
                break;
            case "B":
                System.out.println("Abuelito sin credencial" + " $" + costo_i);
                break;
        }
        
        System.out.println("Otro boleto (s/n)? ");
        String decision = sc.nextLine(); //Donde se guarda la decision del usuario
        
        if (decision.equals("n")) //Si el usuario no desea otro boleto
        {
            System.exit(0); //Se termina el codigo
        }
        else
        {
            boleto(); //Regresa desde el principio
        }
    }
    
    public static void main(String[] args)
    {
        boleto(); //Se va a la funcion boleto
    }
}
