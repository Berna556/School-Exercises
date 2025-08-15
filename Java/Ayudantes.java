/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package com.mycompany.reto9;
import java.util.Random;

/**
 *
 * @author OMX 90699
 */
public class Ayudantes {
    int ojos;
    String piel;
    String altura;
    int nivel_objetos;
    int nivel_arreglar;
    int nivel_destructivo;
    
    public static void main(String[] args)
    {
        Ayudantes ayudantes = new Ayudantes();
        Ayudantes ayudantes2 = new Ayudantes();
        Ayudantes ayudantes3 = new Ayudantes();
        Ayudantes ayudantes4 = new Ayudantes();
        Ayudantes ayudantes5 = new Ayudantes();
        ayudantes.mostrarDatos();
        ayudantes2.mostrarDatos();
        ayudantes3.mostrarDatos();
        ayudantes4.mostrarDatos();
        ayudantes5.mostrarDatos();
    }
    
    public void mostrarDatos()
    {
       Random rand = new Random();
       int aleatorio = rand.nextInt(4);
        
        switch(aleatorio)
        {
            case 0:
                this.ojos = 2;
                this.piel = "amarilla";
                this.altura = "mediano";
                this.nivel_objetos = 1;
                this.nivel_arreglar = 4;
                this.nivel_destructivo = 2;
                break;
            case 1:
                this.ojos = 1;
                this.piel = "rojo";
                this.altura = "alto";
                this.nivel_objetos = 1;
                this.nivel_arreglar = 1;
                this.nivel_destructivo = 5;
                break;
            case 2:
                this.ojos = 2;
                this.piel = "verde";
                this.altura = "mediano";
                this.nivel_objetos = 4;
                this.nivel_arreglar = 5;
                this.nivel_destructivo = 1;
                break;
            case 3:
                this.ojos = 1;
                this.piel = "azul";
                this.altura = "alto";
                this.nivel_objetos = 5;
                this.nivel_arreglar = 5;
                this.nivel_destructivo = 1;
                break;
            case 4:
                this.ojos = 3;
                this.piel = "cafe";
                this.altura = "alto";
                this.nivel_objetos = 1;
                this.nivel_arreglar = 5;
                this.nivel_destructivo = 1;
                break;
        }
        
        System.out.println(this.ojos);
        System.out.println(this.piel);
        System.out.println(this.altura);
        System.out.println(this.nivel_objetos);
        System.out.println(this.nivel_arreglar);
        System.out.println(this.nivel_destructivo);
        System.out.println("");
    }
}
