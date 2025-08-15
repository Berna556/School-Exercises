/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package com.mycompany.reto2_1;
import java.util.Scanner;

/**
 *
 * @author OMX 90699
 */
public class reto2_1 {
    public static void imprimir(int lar) {
        int k = 0; //Se crea un nuevo int llamado k

        for (int i = 1; i <= lar; ++i, k = 0) {  //Para i que sea menor que el valor establecido del int que se escribio
          for (int espacio = 1; espacio <= lar - i; ++espacio) { //Para espacio que sea menor que el int que se escribio menos i
            System.out.print(" "); //Imprimir espacio
          }

          while (k != 2 * i - 1) { //Mientras que k no sea 2 por i menos 1
            System.out.print("*"); //Imprimir asterisco
            ++k; //Aumentar un valor a k
          }

          System.out.println(); //Nueva linea
        }
    }
    
    public static void main(String[] args)
    {
        Scanner sc = new Scanner(System.in);
        
        System.out.println("Insertar largo:");
        String largo_s = sc.nextLine(); //Primero se guarda en un string
        int largo = Integer.parseInt(largo_s); //Luego se convierte en un int
        imprimir(largo); //Luego se va a una función llamada imprimir
    }
}
