/*
 * To change this license header, choose License Headers in Project Properties.
 * To change this template file, choose Tools | Templates
 * and open the template in the editor.
 */
package com.mycompany.reto1;

import java.util.Scanner;

/**
 *
 * @author OMX 90699
 */
public class reto1 {
    public static void main(String[] args)
    {
        Scanner sc = new Scanner(System.in);
        
        System.out.println("Enter operator");
        String operator = sc.nextLine();
        
        System.out.println("Enter first number");
        String num1 = sc.nextLine();
        
        System.out.println("Enter second number");
        String num2 = sc.nextLine();
        
        int i_num1 = Integer.parseInt(num1);
        int i_num2 = Integer.parseInt(num2);
        
        if (operator.equals("+"))
        {
            System.out.println(i_num1 + i_num2);
        }
        
        if (operator.equals("-"))
        {
            System.out.println(i_num1 - i_num2);
        }
        
        if (operator.equals("*"))
        {
            System.out.println(i_num1 * i_num2);
        }
        
        if (operator.equals("/"))
        {
            System.out.println(i_num1 / i_num2);
        }
    }
}
