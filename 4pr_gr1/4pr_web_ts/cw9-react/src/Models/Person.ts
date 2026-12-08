export type Person = {
    firstname:string;
    lastname:string;
    age:number;
    gender?:"male"|"female"
}
export const  persons : Person[] = [
    { firstname: "Anna", lastname: "Kowalska", age: 28, gender: "female" },
    { firstname: "Jan", lastname: "Nowak", age: 34, gender: "male" },
    { firstname: "Katarzyna", lastname: "Wiśniewska", age: 22, gender: "female" },
    { firstname: "Piotr", lastname: "Wójcik", age: 41, gender: "male" },
    { firstname: "Marta", lastname: "Kamińska", age: 31, gender: "female" },
    { firstname: "Tomasz", lastname: "Lewandowski", age: 26, gender: "male" },
    { firstname: "Agnieszka", lastname: "Zielińska", age: 37, gender: "female" },
    { firstname: "Michał", lastname: "Szymański", age: 19, gender: "male" },
    { firstname: "Joanna", lastname: "Dąbrowska", age: 45, gender: "female" },
    { firstname: "Paweł", lastname: "Woźniak", age: 30, gender: "male" }
] 