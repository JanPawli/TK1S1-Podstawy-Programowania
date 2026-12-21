using System;

public class Automat {
    public static void Main(string[] args) {
        string[] kategorie = { "Kawa", "Herbata", "Batoniki", "Napoje zimne" };
        int[] limity = { 2, 2, 3, 2 };

        string[] przedmioty = {
            "Latte", "Espresso",
            "Cytrynowa", "Lipton",
            "Mars", "Snikers", "Lion",
            "Coca Cola", "Fanta", "Sprite"
        };
        int[] ilosci = { 5, 1, 5, 5, 5, 5, 4, 5, 3, 5 };
        decimal[] ceny = { 7.50m, 5.00m, 4.00m, 4.50m, 3.50m, 4.00m, 3.00m, 5.00m, 5.00m, 5.00m };
        int[] kategoriaProduktu = { 0, 0, 1, 1, 2, 2, 2, 3, 3, 3 };

        int[] koszyk = new int[10];
        int[] kupiono = new int[4];

        while (true) {
            if (!Console.IsOutputRedirected) {
                Console.Clear();
            }

            Console.WriteLine("_________________________________________");
            Console.WriteLine("\t\tAutomat VENDING PRO");
            Console.WriteLine("_________________________________________");

            Console.WriteLine("\n> Wybierz kategorie (pozostaly limit dzienny): ");
            for (int k = 0; k < 4; k++) {
                int wKoszyku = 0;
                for (int i = 0; i < 10; i++) {
                    if (kategoriaProduktu[i] == k) {
                        wKoszyku += koszyk[i];
                    }
                }
                int zostalo = limity[k] - kupiono[k] - wKoszyku;
                Console.WriteLine("\t" + (k + 1) + ". " + kategorie[k] + " (" + zostalo + " szt.)");
            }

            Console.WriteLine("\t5. Nastepny dzien");
            Console.WriteLine("\t6. Koszyk i platnosc");
            Console.WriteLine("\t0. Wylacz automat");

            string wpis = Console.ReadLine();
            if (wpis == null || wpis == "0") {
                break;
            }

            int opcja;
            if (!int.TryParse(wpis, out opcja)) {
                Console.WriteLine("\n> Niepoprawny wybor!");
                if (!Console.IsInputRedirected) {
                    Console.Write("\nNacisnij Enter...");
                    Console.ReadLine();
                }
                continue;
            }

            if (opcja == 5) {
                int razemWKoszyku = 0;
                for (int i = 0; i < 10; i++) {
                    razemWKoszyku += koszyk[i];
                }

                if (razemWKoszyku > 0) {
                    Console.WriteLine("\n> Najpierw zaplac albo oproznij koszyk w opcji 6!");
                } else {
                    for (int k = 0; k < 4; k++) {
                        kupiono[k] = 0;
                    }
                    Console.WriteLine("\n> Rozpoczeto nowy dzien! Limity zostaly zresetowane.");
                }

                if (!Console.IsInputRedirected) {
                    Console.Write("\nNacisnij Enter...");
                    Console.ReadLine();
                }
                continue;
            }

            if (opcja == 6) {
                if (!Console.IsOutputRedirected) {
                    Console.Clear();
                }
                Console.WriteLine("_________________________________________");
                Console.WriteLine("\t\tTWOJ KOSZYK");
                Console.WriteLine("_________________________________________");

                decimal suma = 0;
                for (int i = 0; i < 10; i++) {
                    if (koszyk[i] > 0) {
                        decimal koszt = koszyk[i] * ceny[i];
                        suma += koszt;
                        Console.WriteLine("\t" + przedmioty[i] + " x" + koszyk[i] + " = " + koszt.ToString("F2") + " zl");
                    }
                }

                if (suma == 0) {
                    Console.WriteLine("\n> Koszyk jest pusty.");
                    if (!Console.IsInputRedirected) {
                        Console.Write("\nNacisnij Enter...");
                        Console.ReadLine();
                    }
                    continue;
                }

                Console.WriteLine("\n> Do zaplaty: " + suma.ToString("F2") + " zl");
                Console.WriteLine("\t1. Zaplac");
                Console.WriteLine("\t2. Oproznij koszyk");
                Console.WriteLine("\t0. Wroc");
                string decyzja = Console.ReadLine();

                if (decyzja == "2") {
                    for (int i = 0; i < 10; i++) {
                        koszyk[i] = 0;
                    }
                    Console.WriteLine("\n> Oprozniono koszyk.");
                } else if (decyzja == "1") {
                    if (!Console.IsOutputRedirected) {
                        Console.Clear();
                    }
                    Console.WriteLine("_________________________________________");
                    Console.WriteLine("\t\tPLATNOSC");
                    Console.WriteLine("_________________________________________");
                    Console.WriteLine("\n> Do zaplaty: " + suma.ToString("F2") + " zl");
                    Console.WriteLine("\t1. Karta");
                    Console.WriteLine("\t2. Gotowka");
                    Console.WriteLine("\t0. Anuluj");
                    string metoda = Console.ReadLine();

                    bool zaplacono = false;

                    if (metoda == "1") {
                        Console.WriteLine("\n> Zaplacono karta: " + suma.ToString("F2") + " zl");
                        zaplacono = true;
                    } else if (metoda == "2") {
                        decimal wplacono = 0;
                        bool anulowano = false;

                        while (wplacono < suma) {
                            if (!Console.IsOutputRedirected) {
                                Console.Clear();
                            }
                            Console.WriteLine("_________________________________________");
                            Console.WriteLine("\t\tPLATNOSC GOTOWKA");
                            Console.WriteLine("_________________________________________");
                            Console.WriteLine("\n> Wplacono: " + wplacono.ToString("F2") + " zl");
                            Console.WriteLine("> Pozostalo: " + (suma - wplacono).ToString("F2") + " zl");
                            Console.WriteLine("> Podaj banknot (10, 20, 50, 100). 0 anuluje:");

                            string bWpis = Console.ReadLine();
                            if (bWpis == null || bWpis == "0") {
                                Console.WriteLine("\n> Anulowano. Zwrocono: " + wplacono.ToString("F2") + " zl");
                                anulowano = true;
                                break;
                            }

                            int banknot;
                            if (!int.TryParse(bWpis, out banknot) || (banknot != 10 && banknot != 20 && banknot != 50 && banknot != 100)) {
                                Console.WriteLine("\n> Nieobslugiwany banknot!");
                                if (!Console.IsInputRedirected) {
                                    Console.Write("\nNacisnij Enter...");
                                    Console.ReadLine();
                                }
                                continue;
                            }

                            wplacono += banknot;
                        }

                        if (!anulowano) {
                            decimal reszta = wplacono - suma;
                            Console.WriteLine("\n> Wplacono: " + wplacono.ToString("F2") + " zl");
                            Console.WriteLine("> Reszta: " + reszta.ToString("F2") + " zl");

                            int grosze = (int)(reszta * 100);
                            int[] monety = { 500, 200, 100, 50, 20, 10 };
                            for (int m = 0; m < monety.Length; m++) {
                                int ile = grosze / monety[m];
                                grosze = grosze % monety[m];
                                if (ile > 0) {
                                    if (monety[m] >= 100) {
                                        Console.WriteLine("\t" + (monety[m] / 100) + " zl x " + ile + " szt.");
                                    } else {
                                        Console.WriteLine("\t" + monety[m] + " gr x " + ile + " szt.");
                                    }
                                }
                            }
                            zaplacono = true;
                        }
                    } else if (metoda != "0") {
                        Console.WriteLine("\n> Niepoprawna metoda platnosci!");
                    }

                    if (zaplacono) {
                        Console.WriteLine("\n> Wydano produkty:");
                        for (int i = 0; i < 10; i++) {
                            if (koszyk[i] > 0) {
                                ilosci[i] -= koszyk[i];
                                kupiono[kategoriaProduktu[i]] += koszyk[i];
                                Console.WriteLine("\t" + przedmioty[i] + " x " + koszyk[i]);
                                koszyk[i] = 0;
                            }
                        }
                    }
                } else if (decyzja != "0") {
                    Console.WriteLine("\n> Niepoprawny wybor!");
                }

                if (!Console.IsInputRedirected) {
                    Console.Write("\nNacisnij Enter...");
                    Console.ReadLine();
                }
                continue;
            }

            if (opcja < 1 || opcja > 4) {
                Console.WriteLine("\n> Niepoprawna kategoria!");
                if (!Console.IsInputRedirected) {
                    Console.Write("\nNacisnij Enter...");
                    Console.ReadLine();
                }
                continue;
            }

            int kat = opcja - 1;
            int wKoszykuKat = 0;
            for (int i = 0; i < 10; i++) {
                if (kategoriaProduktu[i] == kat) {
                    wKoszykuKat += koszyk[i];
                }
            }

            if (kupiono[kat] + wKoszykuKat >= limity[kat]) {
                Console.WriteLine("\n> Wykorzystales limit dzienny dla tej kategorii!");
                if (!Console.IsInputRedirected) {
                    Console.Write("\nNacisnij Enter...");
                    Console.ReadLine();
                }
                continue;
            }

            if (!Console.IsOutputRedirected) {
                Console.Clear();
            }
            Console.WriteLine("_________________________________________");
            Console.WriteLine("\t\t" + kategorie[kat].ToUpper());
            Console.WriteLine("_________________________________________");
            Console.WriteLine("\n> Wybierz produkt:");

            int[] indeksy = new int[10];
            int licznik = 0;
            for (int i = 0; i < 10; i++) {
                if (kategoriaProduktu[i] == kat) {
                    indeksy[licznik] = i;
                    licznik++;
                    int dostepne = ilosci[i] - koszyk[i];
                    Console.WriteLine("\t" + licznik + ". " + przedmioty[i] + " - " + ceny[i].ToString("F2") + " zl (" + dostepne + " szt.)");
                }
            }
            Console.WriteLine("\t0. Wroc");

            string pWpis = Console.ReadLine();
            if (pWpis == null || pWpis == "0") {
                continue;
            }

            int opcjawew;
            if (!int.TryParse(pWpis, out opcjawew) || opcjawew < 1 || opcjawew > licznik) {
                Console.WriteLine("\n> Niepoprawny wybor!");
            } else {
                int idx = indeksy[opcjawew - 1];
                if (ilosci[idx] - koszyk[idx] <= 0) {
                    Console.WriteLine("\n> Brak towaru!");
                } else {
                    koszyk[idx]++;
                    Console.WriteLine("\n> Dodano do koszyka: " + przedmioty[idx]);
                }
            }

            if (!Console.IsInputRedirected) {
                Console.Write("\nNacisnij Enter...");
                Console.ReadLine();
            }
        }
    }
}