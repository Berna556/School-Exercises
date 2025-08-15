import random

class Jugador:
    def __init__ (self, poder, hadas):
        self.poder = poder
        self.hadas = hadas
class Mago:
    def __init__ (self, poder):
        self.poder = poder

jugador = Jugador(100, 0)
mago = Mago(300)

def comenzar():
    if jugador.poder > 0:
        if mago.poder > 0:
            decision = input("Que deseas hacer? \n1. Construir casa\n2. Curarte\n")

            if decision == 1:
                construir()
            elif decision == 2:
                curarse()
            else:
                print("Valor invalido")
                comenzar()
        else:
            print("El mago perdio toda su vida, ganaste el juego")
    else:
        print("Perdiste el juego")

def construir():
    aleatorio = random.randint(0,9)

    if aleatorio < 5:
        print("No pudiste construir una casa, y el ogro te golpeo, perdiste 20 de poder")
        jugador.poder = jugador.poder - 20
        comenzar()
    else:
        if jugador.hadas < 10:
            print("Pudiste construir una casa, rescataste 1 hada, y le quitaste 30 de poder al mago")
            jugador.hadas = jugador.hadas + 1
            mago.poder = mago.poder - 30
            print(jugador.hadas)
            comenzar()
        else:
            print("Pudiste construir una casa, rescataste 1 hada, y le quitaste 60 de poder al mago")
            jugador.hadas = jugador.hadas + 1
            mago.poder = mago.poder - 60
            comenzar()
    

def curarse():
    print("Te has curado, obtuviste 10 de poder")
    jugador.poder = jugador.poder + 10
    comenzar()

comenzar()