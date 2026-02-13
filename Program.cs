using System;
using static System.Console;

class Program {
    static void Main() {
        int[] numbers = new int[30];
        Random random = new Random();
        
        Write("Numeri generati: ");
        for(int i = 0; i < 30; i++) {
            numbers[i] = random.Next(0, 101);
            Write(numbers[i] + " ");
        }
        WriteLine();
        
        Write("Coppie trovate: ");
        for(int i = 0; i < 30; i++) {
            if(numbers[i] % 2 == 0) {
                int meta = numbers[i] / 2;
                for(int j = 0; j < 30; j++) {
                    if(numbers[j] == meta) {
                        Write(numbers[i] + " " + numbers[j] + " / ");
                    }
                }
            }
        }
        WriteLine();
    }
}