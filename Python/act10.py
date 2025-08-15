from string import ascii_lowercase as letras

print("Insertar cadena de caracteres:")
cadena = input()

def cambia_car(cadena):
 indice = 0
 arr = list(cadena)
 for c in arr:
 	if indice < len(arr)-1:
 		arr[indice], arr[indice+1] = arr[indice+1], arr[indice]
 		indice += 1
 for c in arr:
 	print(c, end="")
cambia_car(cadena)
print("")
