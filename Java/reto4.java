/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package com.mycompany.reto4;

/**
 *
 * @author OMX 90699
 */
public class reto4 {
    public static void main(String[] args)
    {
        int[] chocolate = {111, 483, 471, 427};
        int[] vainilla = {192, 500, 355, 158};
        int[] fresa = {289, 470, 474, 160};
        int[] oreo = {415, 114, 161, 308};
        
        int chocolate_total = 0;
        int vainilla_total = 0;
        int fresa_total = 0;
        int oreo_total = 0;
        
        int trimestre_1 = (chocolate[0] + vainilla[0] + fresa[0] + oreo[0]);
        int trimestre_2 = (chocolate[1] + vainilla[1] + fresa[1] + oreo[1]);
        int trimestre_3 = (chocolate[2] + vainilla[2] + fresa[2] + oreo[2]);
        int trimestre_4 = (chocolate[3] + vainilla[3] + fresa[3] + oreo[3]);
        
        for (int i = 0; i < 4; i++)
        {
            chocolate_total += chocolate[i];
            vainilla_total += vainilla[i];
            fresa_total += fresa[i];
            oreo_total += oreo[i];
        }
        
        if ((chocolate_total > vainilla_total) && (chocolate_total > fresa_total) && (chocolate_total > oreo_total))
        {
            System.out.println("Sabor mas vendido: Chocolate | Precio = $" + chocolate_total);
        }
        
        if ((vainilla_total > chocolate_total) && (vainilla_total > fresa_total) && (vainilla_total > oreo_total))
        {
            System.out.println("Sabor mas vendido: Vainilla | Precio = $" + vainilla_total);
        }
        
        if ((fresa_total > chocolate_total) && (fresa_total > vainilla_total) && (fresa_total > oreo_total))
        {
            System.out.println("Sabor mas vendido: Fresa | Precio = $" + fresa_total);
        }
        
        if ((oreo_total > chocolate_total) && (oreo_total > vainilla_total) && (oreo_total > fresa_total))
        {
            System.out.println("Sabor mas vendido: Oreo | Precio = $" + oreo_total);
        }
        
        if ((trimestre_1 > trimestre_2) && ((trimestre_1 > trimestre_3)) && (trimestre_1 > trimestre_4))
        {
            System.out.println("Trimestre con mayor ganancia: Ene-Feb-Mar | $" + trimestre_1);
        }
        
        if ((trimestre_2 > trimestre_1) && ((trimestre_2 > trimestre_3)) && (trimestre_2 > trimestre_4))
        {
            System.out.println("Trimestre con mayor ganancia: Abr-May-Jun | $" + trimestre_2);
        }
        
        if ((trimestre_3 > trimestre_1) && ((trimestre_3 > trimestre_2)) && (trimestre_3 > trimestre_4))
        {
            System.out.println("Trimestre con mayor ganancia: Jul-Ago-Sep | $" + trimestre_3);
        }
        
        if ((trimestre_4 > trimestre_1) && ((trimestre_4 > trimestre_2)) && (trimestre_4 > trimestre_3))
        {
            System.out.println("Trimestre con mayor ganancia: Oct-Nov-Dic | $" + trimestre_4);
        }
    }
}
