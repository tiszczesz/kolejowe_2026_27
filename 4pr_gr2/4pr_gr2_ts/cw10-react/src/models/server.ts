export type Server = {
    id: string;
    name: string;
    description:string
    ip: string;
    isRun:boolean
}
export const servers:Server[] = [
    { id: "1", name: "Serwer aplikacji", description: "Główny serwer aplikacji", ip: "192.168.1.10", isRun: true },
    { id: "2", name: "Serwer bazy danych", description: "Przechowuje dane aplikacji", ip: "192.168.1.11", isRun: true },
    { id: "3", name: "Serwer plików", description: "Udostępnia pliki w sieci", ip: "192.168.1.12", isRun: false },
    { id: "4", name: "Serwer pocztowy", description: "Obsługuje pocztę elektroniczną", ip: "192.168.1.13", isRun: true },
    { id: "5", name: "Serwer kopii zapasowych", description: "Przechowuje kopie zapasowe", ip: "192.168.1.14", isRun: false },
    { id: "6", name: "Serwer WWW", description: "Hostuje strony internetowe", ip: "192.168.1.15", isRun: true },
    { id: "7", name: "Serwer DNS", description: "Odpowiada za rozwiązywanie nazw domen", ip: "192.168.1.16", isRun: true },
    { id: "8", name: "Serwer testowy", description: "Środowisko do testowania aplikacji", ip: "192.168.1.17", isRun: false },
    { id: "9", name: "Serwer monitoringu", description: "Monitoruje stan infrastruktury", ip: "192.168.1.18", isRun: true },
    { id: "10", name: "Serwer VPN", description: "Zapewnia zdalny dostęp do sieci", ip: "192.168.1.19", isRun: false }
]