class Particula:
    def __init__ (self, x, y, vx, vy):
        self.x = x
        self.y = y
        self.vx = vx
        self.vy = vy

    def mover(self, t):
        self.x = self.x + (t*self.vx)
        self.y = self.y + (t*self.vy)

particula = Particula(3,2,2,2)

particula.mover(2)

print("Particula con posicion (" + str(particula.x) + ", " + str(particula.y) + ") y velocidad (" + str(particula.vx) + ", " + str(particula.vy) + ")")