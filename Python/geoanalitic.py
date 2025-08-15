import math

def distancia(x1, y1, x2, y2):
 return math.sqrt(pow(x2-x1, 2) + pow(y2-y1, 2))

def pendiente(x1, y1, x2, y2):
 return (y2-y1)/(x2-x1)
