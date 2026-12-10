// C# Training Day 2






// // Online C# compiler (editor) for free
// // Write and run C# online using this editor.

using System;


// class Student {
//     int a, b;
//     public Student () : this (10,20){}
//     // public Student () {
//     //     Console.WriteLine("Default Constructor");
//     // }
//     public Student (int a, int b) {
//         this.a = a;
//         this.b = b;
//     }
//     public void DisplayDetails() {
//         Console.WriteLine("Name is Krishna");
//         Console.WriteLine(a);
//         Console.WriteLine(b);
//     }
// }




// public class HelloWorld {
//     public static void Main(string[] args) {
//         Student obj = new Student ();
//         obj.DisplayDetails();
//         Student obj1 = new Student(1,2);
//         obj1.DisplayDetails();
        
//     }
// }




// class A {
//     public void ShowA() {
//         Console.WriteLine("This is class A");
//     }
// }



// class B : A {
//     public void ShowB() {
//         Console.WriteLine("This is class B");
//     }
// }
// class Bchild2 : B {
//     public void ShowBchild2() {
//         Console.WriteLine("This is child 2 of class B");
//     }
// }
// class Bchild1 : B {
//     public void ShowBchild1() {
//         Console.WriteLine("This is child 1 of class B");
//     }
// }

// class C : A {
//     public void ShowC() {
//         Console.WriteLine("This is class C");
//     }
// }


// class Parent {
//     int speed = 60;
//     public void virtual bike () { // virtual is not compulsory
//         Console.WriteLine("Splendor " + speed);
//     }
// }

// class Child : Parent {
//     int speed = 80;
//     public override void bike () { // override is not compulsory
//         Console.WriteLine("H B " + speed);
//     }
// }


// abstract class Animal {
//     public abstract void Sound();
//     public abstract void Size();
//     public void sleep () {
//         Console.WriteLine("Animal is Sleeping");
//     }
// }

// abstract class Dog : Animal {
//     public override void Sound() { // override is compulsory
//         Console.WriteLine("Dog barks");
//     }
//     public override abstract void Size();
//     public void sleep () {
//         Console.WriteLine("Dog sleeps at day");
//     }
// }

// class Puppy : Dog {
//     public override void Size() {
//         Console.WriteLine("Size of a puppy is small");
//     }
//     public void sleep () {
//         Console.WriteLine("puppies are Sleeping");
//     }
// }

interface IAnimal {
    void sound();
}

class Dog : IAnimal {
    public void sound() {
        Console.WriteLine("Dog barks ");
    }
}

enum Days {
    Monday=1, 
    Tuesday=2,
    Wednesday=3,
    Thursday=4,
    Friday=5,
    Saturday=6,
    Sunday=7
}


class Demo {
    public static void Main (string [] args) {
        // B obj = new B();
        // obj.ShowA();
        // obj.ShowB();
        // Bchild2 obj3 = new Bchild2();
        // obj3.ShowBchild2();
        // Bchild1 obj4 = new Bchild1();
        // obj4.ShowBchild1();
        // C obj1 = new C();
        // obj1.ShowA();
        // obj1.ShowC();

        // Parent p = new Parent ();
        // p.bike();
        // Child c = new Child ();
        // c.bike();

        // Dog d1 = new Dog();
        // d1.Sound();
        // d1.sleep();

        // Puppy p1 = new Puppy();
        // p1.sleep();
        // p1.Sound();
        // p1.Size();

        // Dog d1 = new Dog ();
        // d1.sound();

        Days today = Days.Monday;
        Console.WriteLine(today);
        int d = 3;
        Console.WriteLine((Days)d);
        
    }
}

